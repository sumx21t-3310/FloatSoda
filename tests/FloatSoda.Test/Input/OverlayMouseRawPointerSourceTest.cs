using FloatSoda.Core;
using FloatSoda.Engine.Abstractions.Input;
using FloatSoda.Engine.OVR;
using FloatSoda.Geometry;
using FloatSoda.OVR;
using FloatSoda.RenderObjects;
using FloatSoda.Widgets.Gesture;
using FloatSoda.Widgets.Layout;

namespace FloatSoda.Test.Input;

/// <summary>
/// OpenVR のマウスイベントから <see cref="PointerController"/> と <see cref="WidgetBinding"/> までを、
/// 実機と同じ順でつないで検証します。
/// </summary>
public class OverlayMouseRawPointerSourceTest
{
    [Fact]
    public void OnPointerEvent_FocusEnterのみ_AddもhoverのEnterも発生しない()
    {
        using var harness = new Harness();

        harness.FocusEnter();
        harness.Flush();

        Assert.Empty(harness.PointerEvents);
        Assert.Empty(harness.HoverLog);
    }

    [Fact]
    public void OnPointerEvent_FocusEnter後に最初のMouseMove_その座標でAddとMoveが発生する()
    {
        using var harness = new Harness();

        harness.FocusEnter();
        harness.MouseMove(150, 20);
        harness.Flush();

        Assert.Equal(
            [
                new PointerEvent(1, PointerEventPhase.Add, new Offset(150, 20)),
                new PointerEvent(1, PointerEventPhase.Move, new Offset(150, 20)),
            ],
            harness.PointerEvents
        );
        Assert.Equal(["right:enter"], harness.HoverLog);
    }

    [Fact]
    public void OnPointerEvent_FocusEnter後に最初のButtonDown_その座標でAddとDownが発生する()
    {
        using var harness = new Harness();

        harness.FocusEnter();
        harness.LeftButtonDown(150, 20);
        harness.Flush();

        Assert.Equal(
            [
                new PointerEvent(1, PointerEventPhase.Add, new Offset(150, 20)),
                new PointerEvent(1, PointerEventPhase.Down, new Offset(150, 20)),
            ],
            harness.PointerEvents
        );
        Assert.Equal(["right:enter"], harness.HoverLog);
    }

    [Fact]
    public void OnPointerEvent_座標イベントを挟まずFocusLeave_hoverのEnterもExitも発生しない()
    {
        using var harness = new Harness();

        harness.FocusEnter();
        harness.FocusLeave();
        harness.Flush();

        Assert.Empty(harness.PointerEvents);
        Assert.Empty(harness.HoverLog);
    }

    [Fact]
    public void OnPointerEvent_前回のsessionと別の領域に再入_前回の座標の領域はhoverにならない()
    {
        using var harness = new Harness();
        harness.FocusEnter();
        harness.MouseMove(20, 20);
        harness.FocusLeave();
        harness.Flush();
        Assert.Equal(["left:enter", "left:exit"], harness.HoverLog);
        harness.ClearLogs();

        // 座標が届く前にフレームが進んでも、前回の座標では hit-test しない。
        harness.FocusEnter();
        harness.Flush();
        Assert.Empty(harness.HoverLog);

        harness.MouseMove(150, 20);
        harness.Flush();

        Assert.Equal(["right:enter"], harness.HoverLog);
        Assert.Equal(
            [
                new PointerEvent(2, PointerEventPhase.Add, new Offset(150, 20)),
                new PointerEvent(2, PointerEventPhase.Move, new Offset(150, 20)),
            ],
            harness.PointerEvents
        );
    }

    [Fact]
    public void OnPointerEvent_前回のsession後に座標なしで出入り_次のsessionは正しく始まる()
    {
        using var harness = new Harness();
        harness.FocusEnter();
        harness.MouseMove(20, 20);
        harness.FocusLeave();
        harness.Flush();
        harness.ClearLogs();

        harness.FocusEnter();
        harness.FocusLeave();
        harness.Flush();
        Assert.Empty(harness.PointerEvents);
        Assert.Empty(harness.HoverLog);

        harness.FocusEnter();
        harness.MouseMove(150, 20);
        harness.FocusLeave();
        harness.Flush();

        Assert.Equal(
            [PointerEventPhase.Add, PointerEventPhase.Move, PointerEventPhase.Remove],
            harness.PointerEvents.Select(e => e.Phase)
        );
        Assert.Equal(["right:enter", "right:exit"], harness.HoverLog);
    }

    /// <summary>
    /// 100x100 の <see cref="PointerRegion"/> を左右に並べたツリーへ、OpenVR イベントを流し込みます。
    /// 左は原点 (0, 0) を含むため、座標の初期値で hit-test すると左が hover になります。
    /// </summary>
    private sealed class Harness : IDisposable
    {
        private readonly FakeEventDispatcher _dispatcher = new();
        private readonly OverlayMouseRawPointerSource _source;
        private readonly PointerController _controller;
        private readonly WidgetBinding _binding = new(new RenderView());

        public List<PointerEvent> PointerEvents { get; } = [];

        public List<string> HoverLog { get; } = [];

        public Harness()
        {
            _binding.AttachRootWidget(
                new SizedBox
                {
                    Width = 200,
                    Height = 100,
                    Child = new Row { Children = [BuildRegion("left"), BuildRegion("right")] },
                }
            );
            _binding.FlushBuildAndLayout();

            _source = new OverlayMouseRawPointerSource(_dispatcher);
            _controller = new PointerController(_source);
            _controller.OnPointerEvent += PointerEvents.Add;
            _controller.OnPointerEvent += _binding.HandlePointerEvent;
        }

        public void FocusEnter() => _dispatcher.Raise(EVREventType.VREvent_MouseEnter);

        public void FocusLeave() => _dispatcher.Raise(EVREventType.VREvent_MouseLeave);

        public void MouseMove(float x, float y) =>
            _dispatcher.Raise(EVREventType.VREvent_MouseMove, new VREvent_Mouse_t { x = x, y = y });

        public void LeftButtonDown(float x, float y) =>
            _dispatcher.Raise(
                EVREventType.VREvent_MouseButtonDown,
                new VREvent_Mouse_t
                {
                    x = x,
                    y = y,
                    button = (uint)EVRMouseButton.Left,
                }
            );

        public void Flush() => _controller.Flush();

        public void ClearLogs()
        {
            PointerEvents.Clear();
            HoverLog.Clear();
        }

        public void Dispose()
        {
            _controller.Dispose();
            _source.Dispose();
        }

        private PointerRegion BuildRegion(string name) =>
            new()
            {
                OnPointerEnter = _ => HoverLog.Add($"{name}:enter"),
                OnPointerExit = _ => HoverLog.Add($"{name}:exit"),
                Child = new SizedBox { Width = 100, Height = 100 },
            };
    }

    /// <summary>OpenVR のキューの代わりに、テストから渡したイベントを配る<see cref="VREventDispatcher"/>です。</summary>
    private sealed class FakeEventDispatcher : VREventDispatcher
    {
        public void Raise(EVREventType type, VREvent_Mouse_t mouse = default) =>
            Dispatch(
                new VREvent_t
                {
                    eventType = (uint)type,
                    data = new VREvent_Data_t { mouse = mouse },
                }
            );

        public override void PollEvents() { }
    }
}
