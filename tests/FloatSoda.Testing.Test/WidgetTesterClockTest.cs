using FloatSoda.Animation;
using FloatSoda.Elements;
using FloatSoda.Geometrics;
using FloatSoda.Geometry;
using FloatSoda.Widgets;
using FloatSoda.Widgets.Gesture;
using FloatSoda.Widgets.Layout;

namespace FloatSoda.Testing.Test;

/// <summary>
/// WidgetTester のテスト時計(Clock / Pump(TimeSpan) / PumpUntilSettled)のテスト。
/// ツリー内の Ticker が、Element.Owner.FrameScheduler を通してテスト時計で動くことを確かめる。
/// </summary>
public class WidgetTesterClockTest
{
    private sealed class Probe
    {
        public AnimationController? Controller;
        public List<TimeSpan> Ticks { get; } = [];
    }

    /// <summary><see cref="Start"/>を呼ぶと、1秒で0から1へ進むアニメーションを始めるウィジェット。</summary>
    private sealed record AnimatedWidget : StatefulWidget<AnimatedWidget>
    {
        public required Probe Probe { get; init; }

        public bool StartInInitState { get; init; } = true;

        public override State<AnimatedWidget> CreateState() => new AnimatedState();
    }

    private sealed class AnimatedState : TickerProviderState<AnimatedWidget>
    {
        public override void InitState()
        {
            Widget!.Probe.Controller = new AnimationController
            {
                Vsync = this,
                Duration = TimeSpan.FromSeconds(1),
            };
            if (Widget.StartInInitState)
                Widget.Probe.Controller.Forward();
        }

        public override void Dispose() => Widget!.Probe.Controller?.Dispose();

        public override Widget Build(IBuildContext context) => new SizedBox();
    }

    /// <summary>止めずに Tick し続ける Ticker を持つウィジェット。受け取った経過時間を記録する。</summary>
    private sealed record EndlessTickerWidget : StatefulWidget<EndlessTickerWidget>
    {
        public required Probe Probe { get; init; }

        public override State<EndlessTickerWidget> CreateState() => new EndlessTickerState();
    }

    private sealed class EndlessTickerState : TickerProviderState<EndlessTickerWidget>
    {
        private WidgetTicker? _ticker;

        public override void InitState()
        {
            _ticker = CreateTicker(Widget!.Probe.Ticks.Add);
            _ticker.Start();
        }

        public override void Dispose() => _ticker?.Dispose();

        public override Widget Build(IBuildContext context) => new SizedBox();
    }

    /// <summary>
    /// State を Vsync として外へ渡すウィジェット。flutter_test の <c>vsync: tester</c> の代わりに使う。
    /// FloatSoda の WidgetTester は ITickerProvider ではないため、ツリー内の State から Ticker を作る。
    /// </summary>
    private sealed record VsyncHost : StatefulWidget<VsyncHost>
    {
        public required Action<ITickerProvider> OnVsync { get; init; }

        public override State<VsyncHost> CreateState() => new VsyncHostState();
    }

    private sealed class VsyncHostState : TickerProviderState<VsyncHost>
    {
        public override void InitState() => Widget!.OnVsync(this);

        public override Widget Build(IBuildContext context) => new SizedBox();
    }

    private static async Task<ITickerProvider> PumpVsyncHost(WidgetTester tester)
    {
        ITickerProvider? vsync = null;
        await tester.PumpWidget(new VsyncHost { OnVsync = v => vsync = v });
        return vsync!;
    }

    [Fact]
    public async Task PumpUntilSettled_Flutterのpumpingと同じ手順のとき_同じ回数を返すこと()
    {
        // flutter_test の test/widget_tester_test.dart「pumping」を移植したもの。
        using var tester = new WidgetTester();
        var vsync = await PumpVsyncHost(tester);
        var timeout = TimeSpan.FromMinutes(10);
        using var test = new AnimationController
        {
            Vsync = vsync,
            Duration = TimeSpan.FromMilliseconds(5100),
        };

        // 少なくとも1フレームは回す。
        Assert.Equal(1, await tester.PumpUntilSettled(TimeSpan.FromSeconds(1), timeout));

        test.Forward(from: 0.0);
        // t=0 で開始し、t=1〜5 を経て、t=6 で終わる。
        Assert.Equal(7, await tester.PumpUntilSettled(TimeSpan.FromSeconds(1), timeout));

        test.Forward(from: 0.0);
        await tester.Pump(); // アニメーションを開始する
        Assert.Equal(6, await tester.PumpUntilSettled(TimeSpan.FromSeconds(1), timeout));

        test.Forward(from: 0.0);
        await tester.Pump(); // アニメーションを開始する
        await tester.Pump(); // 時計が進まないので、経過時間は変わらない
        Assert.Equal(6, await tester.PumpUntilSettled(TimeSpan.FromSeconds(1), timeout));
    }

    [Fact]
    public async Task PumpUntilSettled_FlutterのpumpAndSettle_control_testと同じ手順のとき_同じ結果になること()
    {
        // flutter_test の test/widget_tester_test.dart「pumpAndSettle control test」を移植したもの。
        // FloatSoda の Duration は init 専用なので、Duration を変える箇所ではコントローラーを作り直す。
        using var tester = new WidgetTester();
        var vsync = await PumpVsyncHost(tester);
        using var endless = new AnimationController
        {
            Vsync = vsync,
            Duration = TimeSpan.FromMinutes(525600),
        };

        Assert.Equal(1, await tester.PumpUntilSettled());

        endless.Forward();
        await Assert.ThrowsAsync<WidgetAssertionException>(() => tester.PumpUntilSettled());

        endless.Stop();
        Assert.Equal(1, await tester.PumpUntilSettled());

        using var oneSecond = new AnimationController
        {
            Vsync = vsync,
            Duration = TimeSpan.FromSeconds(1),
        };
        oneSecond.Forward();
        // 0, 300, 600, 900, 1200ms
        Assert.Equal(5, await tester.PumpUntilSettled(TimeSpan.FromMilliseconds(300)));
    }

    [Fact]
    public void Clock_初期化したとき_Zeroであること()
    {
        using var tester = new WidgetTester();

        Assert.Equal(TimeSpan.Zero, tester.Clock);
    }

    [Fact]
    public async Task Pump_時間を渡したとき_その分だけClockが進むこと()
    {
        using var tester = new WidgetTester();
        await tester.PumpWidget(new SizedBox());

        await tester.Pump(TimeSpan.FromMilliseconds(100));
        await tester.Pump(TimeSpan.FromMilliseconds(250));
        await tester.Pump();

        Assert.Equal(TimeSpan.FromMilliseconds(350), tester.Clock);
    }

    [Fact]
    public async Task Pump_負の時間を渡したとき_ArgumentOutOfRangeExceptionを投げること()
    {
        using var tester = new WidgetTester();
        await tester.PumpWidget(new SizedBox());

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            tester.Pump(TimeSpan.FromMilliseconds(-1))
        );
        Assert.Equal(TimeSpan.Zero, tester.Clock);
    }

    [Fact]
    public async Task Pump_時間を渡したときにPumpWidgetの前なら_InvalidOperationExceptionを投げること()
    {
        using var tester = new WidgetTester();

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            tester.Pump(TimeSpan.FromMilliseconds(100))
        );
    }

    [Fact]
    public async Task Pump_アニメーションの途中まで進めたとき_中間値になること()
    {
        using var tester = new WidgetTester();
        var probe = new Probe();
        // InitState は PumpWidget の中で走るので、PumpWidget のフレームで Ticker の開始時刻が決まる(Flutter の pumpWidget と同じ)。
        await tester.PumpWidget(new AnimatedWidget { Probe = probe });

        await tester.Pump(TimeSpan.FromMilliseconds(500));

        Assert.Equal(0.5, probe.Controller!.Value, 6);
        Assert.Equal(AnimationStatus.Forward, probe.Controller.Status);
    }

    [Fact]
    public async Task Pump_時計を進めてからアニメーションを始めたとき_開始した時刻を基準に進むこと()
    {
        using var tester = new WidgetTester();
        var probe = new Probe();
        await tester.PumpWidget(new AnimatedWidget { Probe = probe, StartInInitState = false });
        await tester.Pump(TimeSpan.FromSeconds(10));

        probe.Controller!.Forward();
        await tester.Pump();
        await tester.Pump(TimeSpan.FromMilliseconds(250));

        // 基準が Clock の 0 なら、経過時間は 10.25 秒になり、終端の 1 になる。
        Assert.Equal(0.25, probe.Controller.Value, 6);
    }

    [Fact]
    public async Task Pump_時間を渡さないとき_予約済みのコールバックを現在の時刻で発火すること()
    {
        using var tester = new WidgetTester();
        var probe = new Probe();
        await tester.PumpWidget(new EndlessTickerWidget { Probe = probe });
        await tester.Pump(TimeSpan.FromSeconds(1));

        await tester.Pump();

        // PumpWidget の Tick で開始時刻が 0 に決まる。時計を進めない最後の Pump でも、1 秒の時点で発火する。
        Assert.Equal(
            [TimeSpan.Zero, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(1)],
            probe.Ticks
        );
    }

    [Fact]
    public async Task Pump_発火中に次のコールバックを予約したとき_次のPumpまで発火しないこと()
    {
        using var tester = new WidgetTester();
        var probe = new Probe();
        await tester.PumpWidget(new EndlessTickerWidget { Probe = probe });

        await tester.Pump(TimeSpan.FromMilliseconds(100));
        await tester.Pump(TimeSpan.FromMilliseconds(100));
        await tester.Pump(TimeSpan.FromMilliseconds(100));

        // Ticker は Tick の中で次の Tick を予約する。写し取ってから発火するので、PumpWidget と3回の Pump で1回ずつ発火する。
        Assert.Equal(
            [
                TimeSpan.Zero,
                TimeSpan.FromMilliseconds(100),
                TimeSpan.FromMilliseconds(200),
                TimeSpan.FromMilliseconds(300),
            ],
            probe.Ticks
        );
    }

    [Fact]
    public async Task PumpUntilSettled_アニメーションが終わるとき_終端値になりPumpの回数を返すこと()
    {
        using var tester = new WidgetTester();
        var probe = new Probe();
        await tester.PumpWidget(new AnimatedWidget { Probe = probe });

        var count = await tester.PumpUntilSettled(
            TimeSpan.FromMilliseconds(100),
            TimeSpan.FromSeconds(10)
        );

        // PumpWidget(0秒)で開始時刻が決まり、経過時間が 1 秒を超える 11 回目(1.1秒)で終わる。
        // 補間の終了判定は「経過時間 > Duration」なので、ちょうど 1 秒の 10 回目では終わらない。
        Assert.Equal(11, count);
        Assert.Equal(TimeSpan.FromMilliseconds(1100), tester.Clock);
        Assert.Equal(1.0, probe.Controller!.Value);
        Assert.Equal(AnimationStatus.Completed, probe.Controller.Status);
    }

    [Fact]
    public async Task PumpUntilSettled_引数を省略したとき_100ms刻みで落ち着くまで進めること()
    {
        using var tester = new WidgetTester();
        var probe = new Probe();
        await tester.PumpWidget(new AnimatedWidget { Probe = probe });

        var count = await tester.PumpUntilSettled();

        Assert.Equal(11, count);
        Assert.Equal(TimeSpan.FromMilliseconds(1100), tester.Clock);
        Assert.Equal(AnimationStatus.Completed, probe.Controller!.Status);
    }

    [Fact]
    public async Task PumpUntilSettled_引数を省略して止まらないTickerがあるとき_10分を過ぎるとWidgetAssertionExceptionを投げること()
    {
        using var tester = new WidgetTester();
        await tester.PumpWidget(new EndlessTickerWidget { Probe = new Probe() });

        await Assert.ThrowsAsync<WidgetAssertionException>(() => tester.PumpUntilSettled());

        Assert.Equal(TimeSpan.FromMinutes(10) + TimeSpan.FromMilliseconds(100), tester.Clock);
    }

    [Fact]
    public async Task PumpUntilSettled_stepだけ渡したとき_stepずつ進み上限は10分になること()
    {
        using var tester = new WidgetTester();
        await tester.PumpWidget(new EndlessTickerWidget { Probe = new Probe() });

        await Assert.ThrowsAsync<WidgetAssertionException>(() =>
            tester.PumpUntilSettled(TimeSpan.FromMinutes(1))
        );

        // ちょうど 10 分では投げず、次の 1 分を進めた 11 分で投げる。
        Assert.Equal(TimeSpan.FromMinutes(11), tester.Clock);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task PumpUntilSettled_stepだけ渡してstepが0以下のとき_ArgumentOutOfRangeExceptionを投げること(
        int milliseconds
    )
    {
        using var tester = new WidgetTester();
        await tester.PumpWidget(new SizedBox());

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            tester.PumpUntilSettled(TimeSpan.FromMilliseconds(milliseconds))
        );
    }

    [Fact]
    public async Task PumpUntilSettled_何も予約されていないとき_1回だけPumpすること()
    {
        using var tester = new WidgetTester();
        await tester.PumpWidget(new SizedBox());

        var count = await tester.PumpUntilSettled(
            TimeSpan.FromMilliseconds(100),
            TimeSpan.FromSeconds(10)
        );

        Assert.Equal(1, count);
        Assert.Equal(TimeSpan.FromMilliseconds(100), tester.Clock);
    }

    [Fact]
    public async Task PumpUntilSettled_止まらないTickerがあるとき_WidgetAssertionExceptionを投げること()
    {
        using var tester = new WidgetTester();
        var probe = new Probe();
        await tester.PumpWidget(new EndlessTickerWidget { Probe = probe });

        await Assert.ThrowsAsync<WidgetAssertionException>(() =>
            tester.PumpUntilSettled(TimeSpan.FromMilliseconds(100), TimeSpan.FromSeconds(1))
        );

        // Flutter の pumpAndSettle と同じく、上限を過ぎた時刻を確かめてから投げる。
        Assert.Equal(TimeSpan.FromMilliseconds(1100), tester.Clock);
    }

    [Fact]
    public async Task PumpUntilSettled_stepかtimeoutが0以下のとき_ArgumentOutOfRangeExceptionを投げること()
    {
        using var tester = new WidgetTester();
        await tester.PumpWidget(new SizedBox());

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            tester.PumpUntilSettled(TimeSpan.Zero, TimeSpan.FromSeconds(1))
        );
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            tester.PumpUntilSettled(TimeSpan.FromMilliseconds(100), TimeSpan.Zero)
        );
    }

    [Fact]
    public async Task PumpUntilSettled_Disposeのあとに呼んだとき_ObjectDisposedExceptionを投げること()
    {
        var tester = new WidgetTester();
        await tester.PumpWidget(new SizedBox());
        tester.Dispose();

        await Assert.ThrowsAsync<ObjectDisposedException>(() =>
            tester.PumpUntilSettled(TimeSpan.FromMilliseconds(100), TimeSpan.FromSeconds(1))
        );
        await Assert.ThrowsAsync<ObjectDisposedException>(() =>
            tester.Pump(TimeSpan.FromMilliseconds(100))
        );
    }

    [Fact]
    public async Task PumpUntilSettled_PumpWidgetの前のとき_InvalidOperationExceptionを投げること()
    {
        using var tester = new WidgetTester();

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            tester.PumpUntilSettled(TimeSpan.FromMilliseconds(100), TimeSpan.FromSeconds(1))
        );
    }

    /// <summary>Shift() の再レイアウトで起きたホバー解除の中で SetState するウィジェット。HasDirtyElements による継続判定を確かめる。</summary>
    private sealed record HoverShiftWidget : StatefulWidget<HoverShiftWidget>
    {
        public required Action<HoverShiftState> OnCreated { get; init; }

        public override State<HoverShiftWidget> CreateState() => new HoverShiftState();
    }

    private sealed class HoverShiftState : State<HoverShiftWidget>
    {
        private bool _shifted;
        private bool _exited;

        public override void InitState() => Widget!.OnCreated(this);

        public void Shift() => SetState(() => _shifted = true);

        public override Widget Build(IBuildContext context) =>
            new Align
            {
                Alignment = _shifted ? Alignment.BottomRight : Alignment.TopLeft,
                Child = new PointerRegion
                {
                    OnPointerExit = _ => SetState(() => _exited = true),
                    Child = new SizedBox
                    {
                        Width = 100,
                        Height = 100,
                        Child = new Text(_exited ? "exited" : "inside"),
                    },
                },
            };
    }

    [Fact]
    public async Task PumpUntilSettled_レイアウト後のホバー変化でSetStateされたとき_再構築が終わるまでPumpを続けること()
    {
        using var tester = new WidgetTester();
        HoverShiftState? state = null;
        await tester.PumpWidget(new HoverShiftWidget { OnCreated = s => state = s });
        await tester.MoveTo(new Offset(10, 10));

        // 1回目の Pump のレイアウト後に OnPointerExit が走り、その中で SetState されて Dirty Element が残る。
        // 2回目の Pump で再構築が完了して落ち着く。
        state!.Shift();

        var count = await tester.PumpUntilSettled(
            TimeSpan.FromMilliseconds(100),
            TimeSpan.FromSeconds(1)
        );

        Assert.Equal(2, count);
        Assert.Single(tester.Find.Text("exited").Evaluate());
    }

    [Fact]
    public async Task Pump_コールバック発火中に別のTickerをStopしたとき_停止したTickerが発火しないこと()
    {
        using var tester = new WidgetTester();
        var vsync = await PumpVsyncHost(tester);
        var secondTicked = false;
        WidgetTicker? second = null;
        using var first = vsync.CreateTicker(_ => second!.Stop());
        second = vsync.CreateTicker(_ => secondTicked = true);
        using var secondDisposable = second;

        first.Start();
        second.Start();
        await tester.Pump(TimeSpan.FromMilliseconds(16));

        Assert.False(secondTicked);
    }

    /// <summary>Shift() の再レイアウトで起きたホバー解除の中で Task を完了させ、TaskBuilder の継続がキューに残る状況を再現する。</summary>
    private sealed record HoverTaskShiftWidget : StatefulWidget<HoverTaskShiftWidget>
    {
        public required Action<HoverTaskShiftState> OnCreated { get; init; }

        public override State<HoverTaskShiftWidget> CreateState() => new HoverTaskShiftState();
    }

    private sealed class HoverTaskShiftState : State<HoverTaskShiftWidget>
    {
        private readonly TaskCompletionSource<string> _tcs = new();
        private bool _shifted;

        public override void InitState() => Widget!.OnCreated(this);

        public void Shift() => SetState(() => _shifted = true);

        public override Widget Build(IBuildContext context) =>
            new Align
            {
                Alignment = _shifted ? Alignment.BottomRight : Alignment.TopLeft,
                Child = new PointerRegion
                {
                    OnPointerExit = _ => _tcs.TrySetResult("done"),
                    Child = new SizedBox
                    {
                        Width = 100,
                        Height = 100,
                        Child = new TaskBuilder<string>
                        {
                            Task = _tcs.Task,
                            Builder = (_, snapshot) =>
                                new Text(snapshot.HasData ? snapshot.Data! : "waiting"),
                        },
                    },
                },
            };
    }

    [Fact]
    public async Task PumpUntilSettled_レイアウト後のホバー変化でTaskが完了したとき_継続の再構築まで終わること()
    {
        using var tester = new WidgetTester();
        HoverTaskShiftState? state = null;
        await tester.PumpWidget(new HoverTaskShiftWidget { OnCreated = s => state = s });
        await tester.MoveTo(new Offset(10, 10));

        // 1回目の Pump のレイアウト後に OnPointerExit が走り、TaskBuilder の継続が BuildOwner のキューへ積まれる。
        // HasPendingTasks により2回目の Pump が回り、継続の SetState と再構築まで完了する。
        state!.Shift();

        var count = await tester.PumpUntilSettled(
            TimeSpan.FromMilliseconds(100),
            TimeSpan.FromSeconds(1)
        );

        Assert.Equal(2, count);
        Assert.Single(tester.Find.Text("done").Evaluate());
    }
}
