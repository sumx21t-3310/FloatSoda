using FloatSoda.Elements;
using FloatSoda.Geometrics;
using FloatSoda.Geometry;
using FloatSoda.Gesture;
using FloatSoda.Widgets;
using FloatSoda.Widgets.Gesture;
using FloatSoda.Widgets.Layout;

namespace FloatSoda.Testing.Test;

/// <summary>
/// WidgetTester のポインタ入力(TapAt / MoveTo / StartGesture と TestPointer)のテスト。
/// 合成したイベントが、実機と同じ PointerController と WidgetBinding.HandlePointerEvent を通ることを確かめる。
/// </summary>
public class WidgetTesterPointerTest
{
    private sealed class TapCounter
    {
        public int Value;
    }

    private sealed record TapCounterWidget : StatefulWidget<TapCounterWidget>
    {
        public required TapCounter Counter { get; init; }

        public override State<TapCounterWidget> CreateState() => new TapCounterState();
    }

    private sealed class TapCounterState : State<TapCounterWidget>
    {
        public override Widget Build(IBuildContext context) =>
            new GestureDetector
            {
                Behaviour = HitTestBehaviour.Opaque,
                OnTap = () => SetState(() => Widget!.Counter.Value++),
                Child = new Text($"tapped {Widget!.Counter.Value}"),
            };
    }

    /// <summary>
    /// 左上に 100x100 の領域を置き、Enter/Exit、Listener のイベント、OnTap を順に記録するツリー。
    /// PointerInputIntegrationTest と同じ構成。
    /// </summary>
    private static Widget RecordingBox(List<string> received, Alignment? alignment = null) =>
        new Align
        {
            Alignment = alignment ?? Alignment.TopLeft,
            Child = new PointerRegion
            {
                OnPointerEnter = _ => received.Add("enter"),
                OnPointerExit = _ => received.Add("exit"),
                Child = new Listener
                {
                    Behaviour = HitTestBehaviour.Opaque,
                    OnPointerDown = _ => received.Add("down"),
                    OnPointerMove = _ => received.Add("move"),
                    OnPointerUp = _ => received.Add("up"),
                    OnPointerCancel = _ => received.Add("cancel"),
                    Child = new GestureDetector
                    {
                        Behaviour = HitTestBehaviour.Opaque,
                        OnTap = () => received.Add("tap"),
                        Child = new SizedBox { Width = 100, Height = 100 },
                    },
                },
            },
        };

    [Fact]
    public async Task TapAt_GestureDetectorの上をタップしたとき_OnTapが呼ばれること()
    {
        using var tester = new WidgetTester();
        var received = new List<string>();
        await tester.PumpWidget(RecordingBox(received));

        await tester.TapAt(new Offset(10, 10));

        Assert.Equal(["enter", "down", "up", "tap"], received);
    }

    [Fact]
    public async Task TapAt_領域の外をタップしたとき_OnTapが呼ばれないこと()
    {
        using var tester = new WidgetTester();
        var received = new List<string>();
        await tester.PumpWidget(RecordingBox(received));

        await tester.TapAt(new Offset(300, 300));

        Assert.Empty(received);
    }

    [Fact]
    public async Task TapAt_OnTapでSetStateしたとき_Pumpのあとに表示が変わること()
    {
        using var tester = new WidgetTester();
        var counter = new TapCounter();
        await tester.PumpWidget(new TapCounterWidget { Counter = counter });

        await tester.TapAt(new Offset(10, 10));
        await tester.Pump();

        Assert.Equal(1, counter.Value);
        Assert.Single(tester.Find.Text("tapped 1").Evaluate());
    }

    [Fact]
    public async Task TapAt_続けて2回タップしたとき_OnTapが2回呼ばれること()
    {
        using var tester = new WidgetTester();
        var received = new List<string>();
        await tester.PumpWidget(RecordingBox(received));

        await tester.TapAt(new Offset(10, 10));
        await tester.TapAt(new Offset(20, 20));

        // 2回目はポインタがすでに枠内にあるので、Enter ではなく Move から始まる。
        Assert.Equal(["enter", "down", "up", "tap", "down", "up", "tap"], received);
    }

    [Fact]
    public async Task Leave_押下中にLeaveしたとき_CancelとExitが届き_そのあとのタップが効くこと()
    {
        // PointerInputIntegrationTest.LeaveWhilePressed_DispatchesCancelAndExit_ThenNextTapStillWorks と同じシナリオ。
        using var tester = new WidgetTester();
        var received = new List<string>();
        await tester.PumpWidget(RecordingBox(received));

        var pointer = await tester.StartGesture(new Offset(10, 10));
        await pointer.Leave(new Offset(150, 150));

        Assert.Equal(["enter", "down", "cancel", "exit"], received);

        await tester.TapAt(new Offset(10, 10));

        Assert.Equal(["enter", "down", "cancel", "exit", "enter", "down", "up", "tap"], received);
    }

    [Fact]
    public async Task MoveTo_押下中に領域の外へ動かしたとき_押した位置のウィジェットへMoveとUpが届くこと()
    {
        using var tester = new WidgetTester();
        var received = new List<string>();
        await tester.PumpWidget(RecordingBox(received));

        var pointer = await tester.StartGesture(new Offset(10, 10));
        await pointer.MoveTo(new Offset(300, 300));
        await pointer.Up();

        // ポインターキャプチャで、領域の外でも Down 時のヒットパスへ届く。Exit はホバーの判定で届く。
        Assert.Equal(["enter", "down", "exit", "move", "up"], received);
    }

    [Fact]
    public async Task StartGesture_操作中にTapAtを呼んだとき_InvalidOperationExceptionを投げること()
    {
        using var tester = new WidgetTester();
        await tester.PumpWidget(RecordingBox([]));

        await tester.StartGesture(new Offset(10, 10));

        await Assert.ThrowsAsync<InvalidOperationException>(() => tester.TapAt(new Offset(10, 10)));
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            tester.MoveTo(new Offset(10, 10))
        );
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            tester.StartGesture(new Offset(10, 10))
        );
    }

    [Fact]
    public async Task Up_操作を終えたあとに呼んだとき_InvalidOperationExceptionを投げること()
    {
        using var tester = new WidgetTester();
        await tester.PumpWidget(RecordingBox([]));

        var pointer = await tester.StartGesture(new Offset(10, 10));
        await pointer.Up();

        await Assert.ThrowsAsync<InvalidOperationException>(() => pointer.Up());
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            pointer.MoveTo(new Offset(20, 20))
        );
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            pointer.Leave(new Offset(20, 20))
        );
    }

    [Fact]
    public async Task Leave_操作を終えたあとに呼んだとき_InvalidOperationExceptionを投げること()
    {
        using var tester = new WidgetTester();
        await tester.PumpWidget(RecordingBox([]));

        var pointer = await tester.StartGesture(new Offset(10, 10));
        await pointer.Leave(new Offset(150, 150));

        await Assert.ThrowsAsync<InvalidOperationException>(() => pointer.Up());
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            pointer.MoveTo(new Offset(20, 20))
        );
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            pointer.Leave(new Offset(20, 20))
        );
    }

    [Fact]
    public async Task StartGesture_前の操作をUpで終えたとき_新しく始められること()
    {
        using var tester = new WidgetTester();
        var received = new List<string>();
        await tester.PumpWidget(RecordingBox(received));

        var first = await tester.StartGesture(new Offset(10, 10));
        await first.Up();
        var second = await tester.StartGesture(new Offset(10, 10));
        await second.Up();

        Assert.Equal(["enter", "down", "up", "tap", "down", "up", "tap"], received);
    }

    [Fact]
    public async Task MoveTo_領域の内外へ動かしたとき_EnterとExitが届くこと()
    {
        using var tester = new WidgetTester();
        var received = new List<string>();
        await tester.PumpWidget(RecordingBox(received));

        await tester.MoveTo(new Offset(10, 10));
        await tester.MoveTo(new Offset(20, 20));
        await tester.MoveTo(new Offset(300, 300));

        // ボタンを押していないので、Listener には Move が届かない(ヒットパスへの配送は押下中だけ)。
        Assert.Equal(["enter", "exit"], received);
    }

    [Fact]
    public async Task Pump_レイアウトの変化でウィジェットがポインタの下から外れたとき_Exitが届くこと()
    {
        using var tester = new WidgetTester();
        var received = new List<string>();
        await tester.PumpWidget(RecordingBox(received, Alignment.TopLeft));
        await tester.MoveTo(new Offset(10, 10));

        await tester.PumpWidget(RecordingBox(received, Alignment.BottomRight));

        Assert.Equal(["enter", "exit"], received);
    }

    [Fact]
    public async Task Pump_レイアウトの変化でウィジェットがポインタの下へ来たとき_Enterが届くこと()
    {
        using var tester = new WidgetTester();
        var received = new List<string>();
        await tester.PumpWidget(RecordingBox(received, Alignment.BottomRight));
        await tester.MoveTo(new Offset(10, 10));

        await tester.PumpWidget(RecordingBox(received, Alignment.TopLeft));

        Assert.Equal(["enter"], received);
    }

    [Fact]
    public async Task TapAt_PumpWidgetの前に呼んだとき_例外を投げないこと()
    {
        using var tester = new WidgetTester();

        await tester.TapAt(new Offset(10, 10));
        await tester.MoveTo(new Offset(20, 20));
    }

    [Fact]
    public async Task TapAt_Disposeのあとに呼んだとき_ObjectDisposedExceptionを投げること()
    {
        var tester = new WidgetTester();
        await tester.PumpWidget(RecordingBox([]));
        tester.Dispose();

        await Assert.ThrowsAsync<ObjectDisposedException>(() => tester.TapAt(new Offset(10, 10)));
        await Assert.ThrowsAsync<ObjectDisposedException>(() => tester.MoveTo(new Offset(10, 10)));
        await Assert.ThrowsAsync<ObjectDisposedException>(() =>
            tester.StartGesture(new Offset(10, 10))
        );
    }

    [Fact]
    public async Task MoveTo_Disposeのあとに押下中のポインタを動かしたとき_ObjectDisposedExceptionを投げること()
    {
        var tester = new WidgetTester();
        await tester.PumpWidget(RecordingBox([]));
        var pointer = await tester.StartGesture(new Offset(10, 10));
        tester.Dispose();

        await Assert.ThrowsAsync<ObjectDisposedException>(() => pointer.MoveTo(new Offset(20, 20)));
    }

    [Fact]
    public async Task Up_MoveToのコールバックが例外を投げたあと_移動先の座標で解放されること()
    {
        using var tester = new WidgetTester();
        var threw = false;
        Offset? upPosition = null;
        await tester.PumpWidget(
            new Align
            {
                Alignment = Alignment.TopLeft,
                Child = new Listener
                {
                    Behaviour = HitTestBehaviour.Opaque,
                    OnPointerMove = _ =>
                    {
                        if (!threw)
                        {
                            threw = true;
                            throw new InvalidOperationException("move failed");
                        }
                    },
                    OnPointerUp = e => upPosition = e.Position,
                    Child = new SizedBox { Width = 100, Height = 100 },
                },
            }
        );

        var pointer = await tester.StartGesture(new Offset(10, 10));
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            pointer.MoveTo(new Offset(20, 20))
        );
        await pointer.Up();

        Assert.Equal(new Offset(20, 20), upPosition);
    }
}
