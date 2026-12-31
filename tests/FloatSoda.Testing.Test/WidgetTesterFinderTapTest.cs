using System.Numerics;
using FloatSoda.Core;
using FloatSoda.Elements;
using FloatSoda.Engine.Abstractions.Input;
using FloatSoda.Geometrics;
using FloatSoda.Geometry;
using FloatSoda.Gesture;
using FloatSoda.RenderObjects;
using FloatSoda.Widgets;
using FloatSoda.Widgets.Gesture;
using FloatSoda.Widgets.Layout;
using FloatSoda.Widgets.Paint;
using SkiaSharp;

namespace FloatSoda.Testing.Test;

/// <summary>
/// <see cref="WidgetTester.Tap(Finder)"/>、<see cref="WidgetTester.GetCenter(Finder)"/>、
/// <see cref="WidgetTester.GetTopLeft(Finder)"/> のテスト。
/// </summary>
public class WidgetTesterFinderTapTest
{
    private const double Tolerance = 1e-2;

    private static void AssertOffsetNear(Offset expected, Offset actual)
    {
        Assert.InRange(Math.Abs(expected.X - actual.X), 0, Tolerance);
        Assert.InRange(Math.Abs(expected.Y - actual.Y), 0, Tolerance);
    }

    [Fact]
    public async Task GetTopLeftとGetCenter_AlignとPaddingとStackで配置された要素_グローバル座標を返すこと()
    {
        using var tester = new WidgetTester();
        // ビューポート 800x600。Padding(Left: 20, Top: 30) 内の Stack(780x570) に
        // Positioned(Left: 50, Top: 40) で 200x100 を置き、その中の Align.BottomRight に 60x40 を置く。
        // グローバル左上 = (20+50+(200-60), 30+40+(100-40)) = (210, 130)
        // グローバル中心 = (210+30, 130+20) = (240, 150)
        var targetKey = new ValueKey<string>("target");
        await tester.PumpWidget(
            new Padding
            {
                Spacing = new EdgeInsets(Left: 20, Top: 30),
                Child = new Stack
                {
                    Children =
                    [
                        new Positioned
                        {
                            Left = 50,
                            Top = 40,
                            Width = 200,
                            Height = 100,
                            Child = new Align
                            {
                                Alignment = Alignment.BottomRight,
                                Child = new SizedBox
                                {
                                    Key = targetKey,
                                    Width = 60,
                                    Height = 40,
                                },
                            },
                        },
                    ],
                },
            }
        );

        var finder = tester.Find.ByKey(targetKey);
        AssertOffsetNear(new Offset(210, 130), tester.GetTopLeft(finder));
        AssertOffsetNear(new Offset(240, 150), tester.GetCenter(finder));
    }

    [Fact]
    public async Task Tap_AlignやStackで配置された要素をFinderで指定したとき_OnTapが呼ばれること()
    {
        using var tester = new WidgetTester();
        var tapped = false;
        var targetKey = new ValueKey<string>("tap-target");
        await tester.PumpWidget(
            new Padding
            {
                Spacing = new EdgeInsets(Left: 40, Top: 60),
                Child = new Stack
                {
                    Children =
                    [
                        new Positioned
                        {
                            Left = 120,
                            Top = 80,
                            Child = new GestureDetector
                            {
                                Key = targetKey,
                                Behaviour = HitTestBehaviour.Opaque,
                                OnTap = () => tapped = true,
                                Child = new SizedBox { Width = 80, Height = 40 },
                            },
                        },
                    ],
                },
            }
        );

        await tester.Tap(tester.Find.ByKey(targetKey));

        Assert.True(tapped);
    }

    [Fact]
    public async Task Tap_OnTapでSetStateしたとき_Pumpのあとに表示が変わること()
    {
        using var tester = new WidgetTester();
        await tester.PumpWidget(new Center { Child = new CounterButton() });

        await tester.Tap(tester.Find.Text("count 0"));
        await tester.Pump();

        Assert.Single(tester.Find.Text("count 1").Evaluate());
    }

    [Fact]
    public async Task Tap_Transformの回転スケール平行移動配下の要素_OnTapが呼ばれること()
    {
        using var tester = new WidgetTester();
        var tapped = false;
        var targetKey = new ValueKey<string>("transformed-target");

        // 元の位置 (0, 0)-(100, 40) を 45度回転 + 1.5倍拡大 + (250, 200) 平行移動する。
        // 変換前の中心 (50, 20) を押しても当たらない位置へ大きく動かしている。
        var matrix =
            Matrix3x2.CreateScale(1.5f, 1.5f)
            * Matrix3x2.CreateRotation(MathF.PI / 4f)
            * Matrix3x2.CreateTranslation(250, 200);
        await tester.PumpWidget(
            new Align
            {
                Alignment = Alignment.TopLeft,
                Child = new Transform
                {
                    Matrix = matrix,
                    Alignment = Alignment.Center,
                    Child = new GestureDetector
                    {
                        Key = targetKey,
                        Behaviour = HitTestBehaviour.Opaque,
                        OnTap = () => tapped = true,
                        Child = new SizedBox { Width = 100, Height = 40 },
                    },
                },
            }
        );

        await tester.Tap(tester.Find.ByKey(targetKey));

        Assert.True(tapped);
    }

    [Fact]
    public async Task GetTopLeftとGetCenter_Transformの平行移動と回転配下の要素_変換後の座標を返すこと()
    {
        using var tester = new WidgetTester();
        var targetKey = new ValueKey<string>("rotated-target");

        // 左上 (0, 0) を基準に 90度時計回り回転し、(300, 100) へ平行移動
        // (0, 0) -> (300, 100), center(40, 20) -> (-20, 40) + (300, 100) = (280, 140)
        var matrix =
            Matrix3x2.CreateRotation(MathF.PI / 2f) * Matrix3x2.CreateTranslation(300, 100);
        await tester.PumpWidget(
            new Align
            {
                Alignment = Alignment.TopLeft,
                Child = new Transform
                {
                    Matrix = matrix,
                    Child = new SizedBox
                    {
                        Key = targetKey,
                        Width = 80,
                        Height = 40,
                    },
                },
            }
        );

        var finder = tester.Find.ByKey(targetKey);
        AssertOffsetNear(new Offset(300, 100), tester.GetTopLeft(finder));
        AssertOffsetNear(new Offset(280, 140), tester.GetCenter(finder));
    }

    [Fact]
    public async Task Tap_RotatedBox配下の要素_OnTapが呼ばれること()
    {
        using var tester = new WidgetTester();
        var tapped = false;
        var targetKey = new ValueKey<string>("rotated-box-target");

        await tester.PumpWidget(
            new Align
            {
                Alignment = Alignment.BottomRight,
                Child = new RotatedBox
                {
                    QuarterTurns = 1,
                    Child = new GestureDetector
                    {
                        Key = targetKey,
                        Behaviour = HitTestBehaviour.Opaque,
                        OnTap = () => tapped = true,
                        Child = new SizedBox { Width = 120, Height = 40 },
                    },
                },
            }
        );

        await tester.Tap(tester.Find.ByKey(targetKey));

        Assert.True(tapped);
    }

    [Fact]
    public async Task Tap_FittedBox配下の要素_OnTapが呼ばれること()
    {
        using var tester = new WidgetTester();
        var tapped = false;
        var targetKey = new ValueKey<string>("fitted-box-target");

        await tester.PumpWidget(
            new Padding
            {
                Spacing = new EdgeInsets(Left: 50, Top: 40),
                Child = new SizedBox
                {
                    Width = 300,
                    Height = 200,
                    Child = new FittedBox
                    {
                        Fit = BoxFit.Contain,
                        Alignment = Alignment.BottomRight,
                        Child = new GestureDetector
                        {
                            Key = targetKey,
                            Behaviour = HitTestBehaviour.Opaque,
                            OnTap = () => tapped = true,
                            Child = new SizedBox { Width = 40, Height = 80 },
                        },
                    },
                },
            }
        );

        await tester.Tap(tester.Find.ByKey(targetKey));

        Assert.True(tapped);
    }

    [Fact]
    public async Task Tap_StatelessWidgetのFinderを指定したとき_内部のRenderBoxの中心をタップすること()
    {
        using var tester = new WidgetTester();
        var tapped = false;
        await tester.PumpWidget(
            new Center { Child = new TapButtonWrapper { OnTap = () => tapped = true } }
        );

        await tester.Tap(tester.Find.ByType<TapButtonWrapper>());

        Assert.True(tapped);
    }

    [Fact]
    public async Task TapとGetCenterとGetTopLeft_一致が0件のとき_WidgetAssertionExceptionを投げること()
    {
        using var tester = new WidgetTester();
        await tester.PumpWidget(new Text("hello"));
        var missing = tester.Find.Text("missing");

        Assert.Throws<WidgetAssertionException>(() => tester.GetTopLeft(missing));
        Assert.Throws<WidgetAssertionException>(() => tester.GetCenter(missing));
        await Assert.ThrowsAsync<WidgetAssertionException>(() => tester.Tap(missing));
    }

    [Fact]
    public async Task TapとGetCenterとGetTopLeft_一致が2件以上のとき_WidgetAssertionExceptionを投げること()
    {
        using var tester = new WidgetTester();
        await tester.PumpWidget(new Flex { Children = [new Text("dup"), new Text("dup")] });
        var multiple = tester.Find.Text("dup");

        Assert.Throws<WidgetAssertionException>(() => tester.GetTopLeft(multiple));
        Assert.Throws<WidgetAssertionException>(() => tester.GetCenter(multiple));
        await Assert.ThrowsAsync<WidgetAssertionException>(() => tester.Tap(multiple));
    }

    [Fact]
    public async Task TapとGetCenterとGetTopLeft_finderがnullのとき_ArgumentNullExceptionを投げること()
    {
        using var tester = new WidgetTester();
        await tester.PumpWidget(new Text("hello"));

        Assert.Throws<ArgumentNullException>(() => tester.GetTopLeft(null!));
        Assert.Throws<ArgumentNullException>(() => tester.GetCenter(null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => tester.Tap(null!));
    }

    [Fact]
    public async Task TapとGetCenterとGetTopLeft_Disposeのあとに呼んだとき_ObjectDisposedExceptionを投げること()
    {
        var tester = new WidgetTester();
        await tester.PumpWidget(new Text("hello"));
        var finder = tester.Find.ByType<Text>();
        tester.Dispose();

        Assert.Throws<ObjectDisposedException>(() => tester.GetTopLeft(finder));
        Assert.Throws<ObjectDisposedException>(() => tester.GetCenter(finder));
        await Assert.ThrowsAsync<ObjectDisposedException>(() => tester.Tap(finder));
    }

    [Fact]
    public async Task Tap_StartGestureの操作中に呼んだとき_InvalidOperationExceptionを投げること()
    {
        using var tester = new WidgetTester();
        await tester.PumpWidget(
            new Center
            {
                Child = new SizedBox { Width = 100, Height = 100 },
            }
        );
        await tester.StartGesture(new Offset(10, 10));

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            tester.Tap(tester.Find.ByType<SizedBox>())
        );
    }

    [Fact]
    public async Task TapとGetCenterとGetTopLeft_一致したElementにRenderObjectがないとき_WidgetAssertionExceptionを投げること()
    {
        using var tester = new WidgetTester();
        await tester.PumpWidget(new EmptyElementWidget());
        var finder = tester.Find.ByType<EmptyElementWidget>();

        Assert.Throws<WidgetAssertionException>(() => tester.GetTopLeft(finder));
        Assert.Throws<WidgetAssertionException>(() => tester.GetCenter(finder));
        await Assert.ThrowsAsync<WidgetAssertionException>(() => tester.Tap(finder));
    }

    [Fact]
    public async Task TapとGetCenterとGetTopLeft_一致したElementのRenderObjectがRenderBoxでないとき_WidgetAssertionExceptionを投げること()
    {
        using var tester = new WidgetTester();
        await tester.PumpWidget(new Align { Child = new NonBoxWidget() });
        var finder = tester.Find.ByType<NonBoxWidget>();

        Assert.Throws<WidgetAssertionException>(() => tester.GetTopLeft(finder));
        Assert.Throws<WidgetAssertionException>(() => tester.GetCenter(finder));
        await Assert.ThrowsAsync<WidgetAssertionException>(() => tester.Tap(finder));
    }

    private sealed record TapButtonWrapper : StatelessWidget
    {
        public required Action OnTap { get; init; }

        public override Widget Build(IBuildContext context) =>
            new GestureDetector
            {
                Behaviour = HitTestBehaviour.Opaque,
                OnTap = OnTap,
                Child = new SizedBox { Width = 120, Height = 60 },
            };
    }

    private sealed record CounterButton : StatefulWidget<CounterButton>
    {
        public override State<CounterButton> CreateState() => new CounterButtonState();
    }

    private sealed class CounterButtonState : State<CounterButton>
    {
        private int _count;

        public override Widget Build(IBuildContext context) =>
            new GestureDetector
            {
                Behaviour = HitTestBehaviour.Opaque,
                OnTap = () => SetState(() => _count++),
                Child = new Text($"count {_count}"),
            };
    }

    private sealed record EmptyElementWidget : Widget
    {
        public override Element CreateElement() => new EmptyElement { Widget = this };
    }

    private sealed class EmptyElement : Element
    {
        public override void PerformRebuild() { }

        public override void VisitChildren(Action<Element> visitor) { }
    }

    private sealed record NonBoxWidget : LeafRenderObjectWidget<NonBoxRenderObject>
    {
        public override NonBoxRenderObject CreateRenderObject() => new();
    }

    private sealed class NonBoxRenderObject : RenderObject
    {
        public override SKSize Size { get; protected set; } = new(40, 40);

        public override void PerformLayout() => Size = Constraints.Constrain(40, 40);

        public override void Paint(PaintingContext context, Offset offset) { }

        public override void HandleEvent(PointerEvent pointerEvent, HitTestEntry entry) { }
    }
}
