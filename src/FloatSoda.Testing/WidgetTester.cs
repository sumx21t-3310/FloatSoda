using System.Numerics;
using FloatSoda.Core;
using FloatSoda.Engine.Abstractions.Input;
using FloatSoda.Geometry;
using FloatSoda.RenderObjects;
using FloatSoda.Widgets;
using SkiaSharp;

namespace FloatSoda.Testing;

/// <summary>
/// Widgetをヘッドレスでマウントし、フレームを進め、ツリーを調べるテストハーネスです。
/// Flutterの<c>WidgetTester</c>に相当し、<c>pumpWidget</c>、<c>pump</c>、<c>find</c>と同じ書き方でテストを書けます。
/// 特定のテストフレームワークには依存しません。
/// </summary>
/// <remarks>
/// <para>
/// ウィンドウとSteamVRを使わずに、800x600のRenderViewへマウントします。
/// 使い終わったら<see cref="Dispose"/>を呼び、ツリー内のStateを破棄してください。
/// </para>
/// <para>
/// 時間は、実時間と無関係なテスト時計(<see cref="Clock"/>)で進みます。<see cref="Pump(TimeSpan)"/>で時計を進めると、
/// ツリー内のTickerとフレームコールバックが、その時刻で発火します。
/// </para>
/// <para>
/// ポインター入力は、実機のGLFWやOpenVRと同じ生ポインターイベントとして合成し、実機と同じ<see cref="PointerController"/>へ流します。
/// ポインターは1本だけで、VRコントローラーのレーザーに当たります。
/// </para>
/// このクラスはスレッドセーフではありません。1つのテストの中で、1つのスレッドから使ってください。
/// </remarks>
/// <seealso cref="Finder"/>
/// <seealso cref="CommonFinders"/>
public sealed class WidgetTester : IDisposable
{
    // Flutter の _kDefaultTestViewportSize と同じ大きさ。
    private const float DefaultViewportWidth = 800;
    private const float DefaultViewportHeight = 600;

    /// <summary>
    /// ウィンドウを持たないバインディング。
    /// 本番と同じく、FrameSchedulerとGestureBindingをBuildOwnerに渡します。
    /// </summary>
    /// <remarks>
    /// RenderViewの<see cref="RenderView.FixedSize"/>を800x600にし、ルートのWidgetをこの大きさのTight制約でレイアウトします。
    /// コンストラクターの引数は初期サイズにすぎず、FixedSizeがないと子に無限の制約が渡るためです。
    /// </remarks>
    private readonly WidgetBinding _binding = new(
        new RenderView(DefaultViewportWidth, DefaultViewportHeight)
        {
            FixedSize = new SKSize(DefaultViewportWidth, DefaultViewportHeight),
        }
    );

    /// <summary>
    /// <see cref="Dispose"/>を呼んだかどうか。<see langword="true"/>のあいだ、<see cref="PumpWidget"/>などは<see cref="ObjectDisposedException"/>を投げます。
    /// </summary>
    private bool _disposed;

    /// <summary>テストから生ポインターイベントを流し込む入力源。実機の<c>OverlayWindow.PointerSource</c>に当たります。</summary>
    private readonly FakeRawPointerSource _pointerSource = new();

    /// <summary>生ポインターイベントを<see cref="PointerEvent"/>へ変換する、実機と同じ状態機械。</summary>
    private readonly PointerController _pointerController;

    /// <summary>ポインターがオーバーレイの上にあるかどうか。Enterを流したあと、Leaveを流すまで<see langword="true"/>です。</summary>
    private bool _pointerInside;

    /// <summary><see cref="StartGesture"/>で作り、まだ<c>Up</c>も<c>Leave</c>もしていないポインター。</summary>
    private TestPointer? _activeGesture;

    /// <summary>
    /// ウィジェットをまだマウントしていないテストハーネスを初期化します。
    /// </summary>
    /// <remarks>
    /// 初期化した時点ではルートがありません。<see cref="PumpWidget"/>を呼ぶ前の<see cref="Finder.Evaluate"/>は、空の列を返します。
    /// テスト時計は<see cref="TimeSpan.Zero"/>から始まり、ポインターはオーバーレイの外にあります。
    /// </remarks>
    public WidgetTester()
    {
        Find = new CommonFinders(() => _binding.RenderViewElement);
        _pointerController = new PointerController(_pointerSource);
        _pointerController.OnPointerEvent += _binding.HandlePointerEvent;
    }

    /// <summary>
    /// テスト時計の現在の時刻を取得します。
    /// </summary>
    /// <value>
    /// <see cref="TimeSpan.Zero"/>から始まり、<see cref="Pump(TimeSpan)"/>に渡した時間だけ増える時刻。実時間とは無関係で、減ることはありません。
    /// </value>
    /// <remarks>フレームコールバックとTickerは、この時刻をタイムスタンプとして受け取ります。</remarks>
    public TimeSpan Clock { get; private set; }

    /// <summary>
    /// Elementツリーを探すためのFinderの入口を取得します。
    /// </summary>
    /// <value>
    /// このtesterに結び付いた<see cref="CommonFinders"/>。呼ぶたびに同じインスタンスを返します。
    /// 作ったFinderは、<see cref="Finder.Evaluate"/>のたびにこのtesterの現在のツリーを探し直します。
    /// </value>
    // 挙動:
    // - 作成済みのCommonFindersを返す。呼ぶたびに新しく作らない。
    // - CommonFindersが作るFinderは、Evaluate()のたびにこのtesterの現在のルートElementから探し直す。
    //   そのため、このプロパティはtesterのルートへの参照を持つ。
    public CommonFinders Find { get; }

    /// <summary>
    /// Widgetをルートとしてマウントし、1フレーム回します。
    /// 再び呼ぶと、ルートを新しいWidgetに差し替えます。
    /// </summary>
    /// <param name="widget">ルートとしてマウントするWidget。<see langword="null"/>は指定できません。</param>
    /// <returns>1フレームの処理が終わると完了するタスク。現在の実装では、完了済みのタスクを返します。</returns>
    /// <exception cref="ArgumentNullException"><paramref name="widget"/>が<see langword="null"/>のとき。</exception>
    /// <exception cref="ObjectDisposedException"><see cref="Dispose"/>のあとに呼んだとき。</exception>
    /// <remarks>
    /// 前のルートと<paramref name="widget"/>の型とキーが同じなら、ElementとStateを引き継ぎます。
    /// 違う場合は、前のツリーを破棄して作り直します。前のツリーのStateは、このフレームの中で破棄されます。
    /// </remarks>
    public Task PumpWidget(Widget widget)
    {
        // 挙動:
        // 1. widgetがnullならArgumentNullExceptionを投げる。破棄済みならObjectDisposedExceptionを投げる。
        // 2. 初回: ウィンドウを持たないWidgetBindingのRenderViewへ、widgetをルートとしてマウントする。
        // 3. 2回目以降: 同じルートElementのChildをwidgetに差し替えて再アタッチする。
        //    WidgetのCanUpdateが真ならElementとStateを引き継ぎ、偽なら作り直す。
        // 4. Pump()と同じ1フレームを回す。
        // RenderViewのサイズの既定値は800x600(Flutterの_kDefaultTestViewportSizeと同じ)。

        ArgumentNullException.ThrowIfNull(widget);
        ObjectDisposedException.ThrowIf(_disposed, this);

        _binding.AttachRootWidget(widget);

        return Pump();
    }

    /// <summary>
    /// テスト時計を進めずに、1フレーム回します。<see cref="Pump(TimeSpan)"/>に<see cref="TimeSpan.Zero"/>を渡したときと同じです。
    /// </summary>
    /// <returns>1フレームの処理が終わると完了するタスク。現在の実装では、完了済みのタスクを返します。</returns>
    /// <exception cref="InvalidOperationException"><see cref="PumpWidget"/>をまだ呼んでいないとき。</exception>
    /// <exception cref="ObjectDisposedException"><see cref="Dispose"/>のあとに呼んだとき。</exception>
    /// <remarks>
    /// 予約済みのフレームコールバックを現在の<see cref="Clock"/>で発火してから、
    /// <c>SetState</c>などで再構築を要求されたElementを再構築し、Layout DirtyとPaint DirtyのRenderObjectを処理します。
    /// </remarks>
    public Task Pump() => Pump(TimeSpan.Zero);

    /// <summary>
    /// テスト時計を<paramref name="duration"/>だけ進めて、1フレーム回します。
    /// Flutterの<c>pump(duration)</c>に相当します。
    /// </summary>
    /// <param name="duration">テスト時計を進める時間。0以上である必要があります。</param>
    /// <returns>1フレームの処理が終わると完了するタスク。現在の実装では、完了済みのタスクを返します。</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="duration"/>が負のとき。</exception>
    /// <exception cref="InvalidOperationException"><see cref="PumpWidget"/>をまだ呼んでいないとき。</exception>
    /// <exception cref="ObjectDisposedException"><see cref="Dispose"/>のあとに呼んだとき。</exception>
    /// <remarks>
    /// <para>1フレームは、次の順に処理します。</para>
    /// <list type="number">
    /// <item><description><see cref="Clock"/>を<paramref name="duration"/>だけ進める。</description></item>
    /// <item><description>予約済みのフレームコールバックを、進めたあとの<see cref="Clock"/>で1回ずつ発火する。</description></item>
    /// <item><description>再構築、レイアウト、ペイントを1回ずつ行う。</description></item>
    /// </list>
    /// <para>
    /// コールバックの発火中に予約されたコールバックは、このフレームでは発火せず、次のPumpで発火します。
    /// Tickerは、開始してから最初に受け取った時刻を開始時刻にします。
    /// <c>InitState</c>で始めたアニメーションは<see cref="PumpWidget"/>のフレームで開始時刻が決まり、
    /// そのあとに始めたアニメーションは次のPumpで開始時刻が決まります。
    /// </para>
    /// </remarks>
    public Task Pump(TimeSpan duration)
    {
        // 挙動:
        // 1. 破棄済みならObjectDisposedException、durationが負ならArgumentOutOfRangeException、
        //    PumpWidgetの前ならInvalidOperationExceptionを投げる。
        //    破棄済みの判定を先に行う。マウントせずに破棄したtesterでも、ObjectDisposedExceptionにするため。
        // 2. Clockをdurationだけ進める。
        // 3. 予約済みのフレームコールバックを、写し取ってから発火する(BeginFrameと同じ方式)。
        //    Flutterのpumpと同じく、durationが0でも発火する。
        // 4. 再構築、レイアウト、ペイントを1回ずつ行う。レイアウトのあと、ホバーを新しい配置で評価し直す。
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentOutOfRangeException.ThrowIfLessThan(duration, TimeSpan.Zero);

        if (_binding.RenderViewElement is null)
        {
            throw new InvalidOperationException(
                "PumpWidget を呼ぶ前に Pump が呼ばれました。先に PumpWidget でウィジェットをマウントしてください。"
            );
        }

        Clock += duration;

        // 処理は同期で終わる。await の付け忘れを検出する仕組み(TestAsyncUtils.guard 相当)は入れない。
        // 完了済みのタスクを返すので、await を忘れても処理の順番は狂わないため。
        _binding.HandleFrameCallbacks(Clock);
        _binding.FlushBuildLayoutAndPaint();
        return Task.CompletedTask;
    }

    /// <summary>
    /// 予約済みのフレームコールバックと再構築がなくなるまで、<paramref name="step"/>ずつ時計を進めてPumpを繰り返します。
    /// Flutterの<c>pumpAndSettle</c>に相当します。
    /// </summary>
    /// <param name="step">1回のPumpで時計を進める時間。0より大きい必要があります。</param>
    /// <param name="timeout">
    /// 待つ時間の上限。テスト時計で測り、実時間とは無関係です。0より大きい必要があります。
    /// </param>
    /// <returns>落ち着くまでに回したPumpの回数を結果に持つタスク。現在の実装では、完了済みのタスクを返します。</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="step"/>か<paramref name="timeout"/>が0以下のとき。</exception>
    /// <exception cref="InvalidOperationException"><see cref="PumpWidget"/>をまだ呼んでいないとき。</exception>
    /// <exception cref="ObjectDisposedException"><see cref="Dispose"/>のあとに呼んだとき。</exception>
    /// <exception cref="WidgetAssertionException">
    /// <paramref name="timeout"/>を過ぎても落ち着かないとき。繰り返し続けるアニメーションがあると、必ずこの例外になります。
    /// </exception>
    /// <remarks>
    /// 少なくとも1回はPumpします。Pumpのあと、未発火のフレームコールバック、再構築を待つElement、
    /// キューに残った未処理の継続Taskがいずれもなければ、落ち着いたとみなします。
    /// </remarks>
    public Task<int> PumpUntilSettled(TimeSpan step, TimeSpan timeout)
    {
        // 挙動(FlutterのpumpAndSettleと同じ順):
        // 1. 引数を確かめる。破棄済みとPumpWidgetの前は、Pumpが投げる例外のまま通す。
        // 2. 終了時刻 = 呼んだ時点のClock + timeout。
        // 3. 繰り返し: Clockが終了時刻を過ぎていたらWidgetAssertionExceptionを投げる。
        //    過ぎていなければPump(step)して回数を数え、未発火のコールバック、Dirty Element、未処理の継続Taskがあれば続ける。
        // 4. 回数を返す。
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(step, TimeSpan.Zero);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(timeout, TimeSpan.Zero);

        var endTime = Clock + timeout;
        var count = 0;
        do
        {
            if (Clock > endTime)
            {
                throw new WidgetAssertionException(
                    typeof(Widget),
                    $"PumpUntilSettled が {timeout} 以内に落ち着きませんでした({count}回 Pump しました)。"
                        + "繰り返し続けるアニメーションがあるときは、PumpUntilSettled ではなく Pump(TimeSpan) で必要な時間だけ進めてください。"
                );
            }

            Pump(step);
            count++;
        } while (
            _binding.PendingFrameCallbackCount > 0
            || _binding.HasDirtyElements
            || _binding.HasPendingTasks
        );

        return Task.FromResult(count);
    }

    /// <summary>
    /// <paramref name="finder"/>に一致した要素の中心をタップします。
    /// Flutterの<c>tap</c>に相当します。
    /// </summary>
    /// <param name="finder">タップする要素を探すFinder。<see langword="null"/>は指定できません。</param>
    /// <returns>イベントの配送が終わると完了するタスク。現在の実装では、完了済みのタスクを返します。</returns>
    /// <exception cref="ArgumentNullException"><paramref name="finder"/>が<see langword="null"/>のとき。</exception>
    /// <exception cref="ObjectDisposedException"><see cref="Dispose"/>のあとに呼んだとき。</exception>
    /// <exception cref="InvalidOperationException"><see cref="StartGesture"/>で作ったポインターの操作が終わっていないとき。</exception>
    /// <exception cref="WidgetAssertionException">
    /// 一致が0件、または2件以上のとき。一致した要素に対応する<see cref="RenderBox"/>がないときも投げます。
    /// </exception>
    /// <remarks>
    /// <para>
    /// <see cref="GetCenter(Finder)"/>で要素の中心のグローバル座標を求め、<see cref="TapAt(Offset)"/>へ委譲します。
    /// <c>Transform</c>、<c>RotatedBox</c>、<c>FittedBox</c>などの座標変換を挟んだ要素でも、変換後の位置をタップします。
    /// </para>
    /// <para>
    /// フレームは回しません。<c>OnTap</c>の中の<c>SetState</c>を画面に反映するには、続けて<see cref="Pump()"/>を呼んでください。
    /// </para>
    /// </remarks>
    /// <seealso cref="GetCenter(Finder)"/>
    /// <seealso cref="TapAt(Offset)"/>
    public Task Tap(Finder finder)
    {
        ArgumentNullException.ThrowIfNull(finder);
        ThrowIfGestureInProgress(nameof(Tap));
        return TapAt(GetCenter(finder));
    }

    /// <summary>
    /// <paramref name="finder"/>に一致した要素の中心のグローバル座標を返します。
    /// Flutterの<c>getCenter</c>に相当します。
    /// </summary>
    /// <param name="finder">位置を調べる要素を探すFinder。<see langword="null"/>は指定できません。</param>
    /// <returns>要素のローカル中心をオーバーレイのグローバル座標（ピクセル、原点は左上）へ変換した位置。</returns>
    /// <exception cref="ArgumentNullException"><paramref name="finder"/>が<see langword="null"/>のとき。</exception>
    /// <exception cref="ObjectDisposedException"><see cref="Dispose"/>のあとに呼んだとき。</exception>
    /// <exception cref="WidgetAssertionException">
    /// 一致が0件、または2件以上のとき。一致した要素に対応する<see cref="RenderBox"/>がないときも投げます。
    /// </exception>
    /// <remarks>呼んだ時点のツリーで<see cref="Finder.Evaluate"/>を1回実行します。ツリーやDirty状態は変更しません。</remarks>
    /// <seealso cref="GetTopLeft(Finder)"/>
    /// <seealso cref="Tap(Finder)"/>
    public Offset GetCenter(Finder finder) =>
        GetElementPoint(finder, size => new Vector2(size.Width / 2f, size.Height / 2f));

    /// <summary>
    /// <paramref name="finder"/>に一致した要素の左上のグローバル座標を返します。
    /// Flutterの<c>getTopLeft</c>に相当します。
    /// </summary>
    /// <param name="finder">位置を調べる要素を探すFinder。<see langword="null"/>は指定できません。</param>
    /// <returns>要素のローカル原点（0, 0）をオーバーレイのグローバル座標（ピクセル、原点は左上）へ変換した位置。</returns>
    /// <exception cref="ArgumentNullException"><paramref name="finder"/>が<see langword="null"/>のとき。</exception>
    /// <exception cref="ObjectDisposedException"><see cref="Dispose"/>のあとに呼んだとき。</exception>
    /// <exception cref="WidgetAssertionException">
    /// 一致が0件、または2件以上のとき。一致した要素に対応する<see cref="RenderBox"/>がないときも投げます。
    /// </exception>
    /// <remarks>呼んだ時点のツリーで<see cref="Finder.Evaluate"/>を1回実行します。ツリーやDirty状態は変更しません。</remarks>
    /// <seealso cref="GetCenter(Finder)"/>
    public Offset GetTopLeft(Finder finder) => GetElementPoint(finder, _ => Vector2.Zero);

    /// <summary>
    /// <paramref name="finder"/>に一致したただ1つの<see cref="RenderBox"/>について、指定したローカル点をグローバル座標へ変換して返します。
    /// </summary>
    /// <param name="finder">要素を探すFinder。</param>
    /// <param name="sizeToPoint">要素のサイズからローカル座標を求める変換。</param>
    /// <returns>変換後のグローバル座標。</returns>
    private Offset GetElementPoint(Finder finder, Func<SKSize, Vector2> sizeToPoint)
    {
        ArgumentNullException.ThrowIfNull(finder);
        ObjectDisposedException.ThrowIf(_disposed, this);

        var elements = finder.Evaluate().ToList();

        if (elements.Count == 0)
        {
            throw new WidgetAssertionException(
                typeof(Widget),
                $"{finder.Description} が見つかりませんでした。"
            );
        }

        if (elements.Count > 1)
        {
            throw new WidgetAssertionException(
                typeof(Widget),
                $"{finder.Description} が{elements.Count}件見つかりました。1件に絞り込んでください。"
            );
        }

        var renderObject = elements[0].RenderObject;
        if (renderObject is null)
        {
            throw new WidgetAssertionException(
                typeof(Widget),
                $"{finder.Description} に対応する RenderObject がありません。"
            );
        }

        if (renderObject is not RenderBox box)
        {
            throw new WidgetAssertionException(
                typeof(Widget),
                $"{finder.Description} に対応する RenderObject は {renderObject.GetType().Name} で、RenderBox ではありません。"
            );
        }

        var transform = box.GetTransformTo(null);
        var global = Vector2.Transform(sizeToPoint(box.Size), transform);
        return new Offset(global.X, global.Y);
    }

    /// <summary>
    /// <paramref name="position"/>をタップします。ポインターを動かし、ボタンを押して離すまでを1回で行います。
    /// Flutterの<c>tapAt</c>に相当します。
    /// </summary>
    /// <param name="position">タップする位置。オーバーレイのローカル座標(ピクセル、原点は左上)。</param>
    /// <returns>イベントの配送が終わると完了するタスク。現在の実装では、完了済みのタスクを返します。</returns>
    /// <exception cref="InvalidOperationException"><see cref="StartGesture"/>で作ったポインターの操作が終わっていないとき。</exception>
    /// <exception cref="ObjectDisposedException"><see cref="Dispose"/>のあとに呼んだとき。</exception>
    /// <remarks>
    /// <para>
    /// ポインターがオーバーレイの外にあればEnterを、上にあればMoveを流してから、ボタンの押下と解放を流します。
    /// 実機でトリガーを引いたときと同じく、ヒットテスト、ポインターキャプチャ、ジェスチャアリーナの調停を通ります。
    /// </para>
    /// <para>
    /// フレームは回しません。<c>OnTap</c>の中の<c>SetState</c>を画面に反映するには、続けて<see cref="Pump()"/>を呼んでください。
    /// タップしたあとも、ポインターはオーバーレイの上の<paramref name="position"/>に残ります。
    /// </para>
    /// </remarks>
    public Task TapAt(Offset position)
    {
        // 挙動:
        // 1. 破棄済みならObjectDisposedException、StartGestureの操作中ならInvalidOperationExceptionを投げる。
        // 2. 枠外ならEnter、枠内ならMoveをpositionで流す。
        // 3. positionでButtonDown、ButtonUpを流す。
        // 4. PointerControllerをFlushし、変換したイベントをその場でHandlePointerEventへ配送する。
        ThrowIfGestureInProgress(nameof(TapAt));
        RaisePointerEvents(
            PointTo(position),
            new RawPointerEvent(RawPointerKind.ButtonDown, position),
            new RawPointerEvent(RawPointerKind.ButtonUp, position)
        );
        _pointerInside = true;
        return Task.CompletedTask;
    }

    /// <summary>
    /// ボタンを押さずに、ポインターを<paramref name="position"/>へ動かします。ホバーの確認に使います。
    /// </summary>
    /// <param name="position">移動先。オーバーレイのローカル座標(ピクセル、原点は左上)。</param>
    /// <returns>イベントの配送が終わると完了するタスク。現在の実装では、完了済みのタスクを返します。</returns>
    /// <exception cref="InvalidOperationException"><see cref="StartGesture"/>で作ったポインターの操作が終わっていないとき。</exception>
    /// <exception cref="ObjectDisposedException"><see cref="Dispose"/>のあとに呼んだとき。</exception>
    /// <remarks>
    /// <para>
    /// ポインターがオーバーレイの外にあればEnterを、上にあればMoveを流します。
    /// ポインターが入った<c>PointerRegion</c>には<c>OnPointerEnter</c>が、出た領域には<c>OnPointerExit</c>が届きます。
    /// </para>
    /// <para>
    /// Flutterの<c>WidgetTester</c>には、この操作に当たるメソッドがありません。
    /// </para>
    /// </remarks>
    public Task MoveTo(Offset position)
    {
        // 挙動:
        // 1. 破棄済みならObjectDisposedException、StartGestureの操作中ならInvalidOperationExceptionを投げる。
        // 2. 枠外ならEnter、枠内ならMoveをpositionで流し、Flushする。
        ThrowIfGestureInProgress(nameof(MoveTo));
        RaisePointerEvents(PointTo(position));
        _pointerInside = true;
        return Task.CompletedTask;
    }

    /// <summary>
    /// <paramref name="position"/>でボタンを押し、押したままのポインターを返します。
    /// Flutterの<c>startGesture</c>に相当します。
    /// </summary>
    /// <param name="position">ボタンを押す位置。オーバーレイのローカル座標(ピクセル、原点は左上)。</param>
    /// <returns>押下済みのポインターを結果に持つタスク。現在の実装では、完了済みのタスクを返します。</returns>
    /// <exception cref="InvalidOperationException">前に作ったポインターの操作が終わっていないとき。</exception>
    /// <exception cref="ObjectDisposedException"><see cref="Dispose"/>のあとに呼んだとき。</exception>
    /// <remarks>
    /// ポインターがオーバーレイの外にあればEnterを、上にあればMoveを流してから、ボタンの押下を流します。
    /// ポインターは1本だけなので、返したポインターを<see cref="TestPointer.Up"/>か<see cref="TestPointer.Leave"/>で終えるまで、
    /// <see cref="TapAt"/>、<see cref="MoveTo"/>、このメソッドは使えません。
    /// </remarks>
    public Task<TestPointer> StartGesture(Offset position)
    {
        // 挙動:
        // 1. 破棄済みならObjectDisposedException、前の操作中ならInvalidOperationExceptionを投げる。
        // 2. 枠外ならEnter、枠内ならMoveを流し、続けてButtonDownを流してFlushする。
        // 3. 押下中のポインターとして記録し、返す。
        ThrowIfGestureInProgress(nameof(StartGesture));
        RaisePointerEvents(
            PointTo(position),
            new RawPointerEvent(RawPointerKind.ButtonDown, position)
        );
        _pointerInside = true;
        _activeGesture = new TestPointer(this, position);
        return Task.FromResult(_activeGesture);
    }

    /// <summary>
    /// 生ポインターイベントを順に流し、<see cref="PointerController"/>で変換して、その場でウィジェットへ配送します。
    /// </summary>
    /// <param name="rawEvents">流す生ポインターイベント。</param>
    /// <exception cref="ObjectDisposedException"><see cref="Dispose"/>のあとに呼んだとき。</exception>
    internal void RaisePointerEvents(params ReadOnlySpan<RawPointerEvent> rawEvents)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        foreach (var rawEvent in rawEvents)
        {
            _pointerSource.Raise(rawEvent);
        }

        _pointerController.Flush();
    }

    /// <summary><see cref="StartGesture"/>で作ったポインターの操作が終わったことを記録します。</summary>
    /// <param name="pointer">操作を終えたポインター。</param>
    /// <param name="pointerInside">終えたあと、ポインターがオーバーレイの上に残るなら<see langword="true"/>。</param>
    internal void EndGesture(TestPointer pointer, bool pointerInside)
    {
        if (ReferenceEquals(_activeGesture, pointer))
            _activeGesture = null;
        _pointerInside = pointerInside;
    }

    /// <summary>ポインターを<paramref name="position"/>へ置く生ポインターイベントを作ります。枠外ならEnter、枠内ならMoveです。</summary>
    private RawPointerEvent PointTo(Offset position) =>
        new(_pointerInside ? RawPointerKind.Move : RawPointerKind.Enter, position);

    /// <summary>破棄済み、または<see cref="StartGesture"/>の操作が終わっていないときに例外を投げます。</summary>
    /// <param name="operation">呼び出された操作名。例外メッセージに含めます。</param>
    private void ThrowIfGestureInProgress(string operation)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (_activeGesture is not null)
        {
            throw new InvalidOperationException(
                $"StartGesture で作ったポインターを押したまま {operation} が呼ばれました。ポインターは1本だけなので、先に TestPointer.Up か TestPointer.Leave で操作を終えてください。"
            );
        }
    }

    /// <summary>
    /// <paramref name="finder"/>に一致したWidgetを返します。
    /// </summary>
    /// <typeparam name="T">取り出すWidgetの型。一致したWidgetが、この型か派生型である必要があります。</typeparam>
    /// <param name="finder">Widgetを探すFinder。<see langword="null"/>は指定できません。</param>
    /// <returns>一致したただ1つのWidget。</returns>
    /// <exception cref="ArgumentNullException"><paramref name="finder"/>が<see langword="null"/>のとき。</exception>
    /// <exception cref="ObjectDisposedException"><see cref="Dispose"/>のあとに呼んだとき。</exception>
    /// <exception cref="WidgetAssertionException">
    /// 一致が0件、または2件以上のとき。一致した1件が<typeparamref name="T"/>でないときも投げます。
    /// </exception>
    /// <remarks>呼んだ時点のツリーで<see cref="Finder.Evaluate"/>を1回実行します。ツリーは変更しません。</remarks>
    public T Widget<T>(Finder finder)
        where T : Widget
    {
        // 挙動:
        // 1. finder.Evaluate()の結果を数える。
        // 2. 0件なら、探した条件を含むメッセージでWidgetAssertionExceptionを投げる。
        // 3. 2件以上なら、件数を含むメッセージでWidgetAssertionExceptionを投げる。
        // 4. 1件なら、そのElementのWidgetをTにキャストして返す。
        //    Tに合わないときはWidgetAssertionExceptionを投げる。
        // 【未決】WidgetAssertionExceptionの第1引数(type)の使い道。現状は未使用。

        ArgumentNullException.ThrowIfNull(finder);
        ObjectDisposedException.ThrowIf(_disposed, this);

        var elements = finder.Evaluate().ToList();

        if (elements.Count == 0)
        {
            throw new WidgetAssertionException(
                typeof(T),
                $"{finder.Description} が見つかりませんでした。"
            );
        }

        if (elements.Count > 1)
        {
            throw new WidgetAssertionException(
                typeof(T),
                $"{finder.Description} が{elements.Count}件見つかりました。1件に絞り込んでください。"
            );
        }

        var found = elements[0].Widget;
        if (found is not T widget)
        {
            throw new WidgetAssertionException(
                typeof(T),
                $"{finder.Description} は {found?.GetType().Name} で、{typeof(T).Name} ではありません。"
            );
        }

        return widget;
    }

    /// <summary>
    /// マウントしたツリーを破棄します。
    /// </summary>
    /// <remarks>
    /// ルートの子を外し、ツリー内のすべてのStateの<c>Dispose</c>を呼びます。
    /// 2回目以降の呼び出しは何もしません。
    /// 以後、<see cref="PumpWidget"/>、Pump系のメソッド、ポインター操作のメソッド、<see cref="Widget{T}"/>は<see cref="ObjectDisposedException"/>を投げます。
    /// </remarks>
    public void Dispose()
    {
        // 挙動:
        // 1. 2回目以降の呼び出しは何もしない。
        // 2. ルートの子をnullに差し替えて再アタッチし、BuildOwner.BuildScopeを回す。
        //    これでStateが破棄される(WidgetBitmapRenderer.Renderのfinallyと同じ)。
        // 3. PointerControllerの購読を外す。
        // 4. 以後、PumpWidget、Pump、ポインター操作はObjectDisposedExceptionを投げる。

        if (_disposed)
            return;

        // 先に立てる。ツリーを外す途中で例外が出ても、2回目の Dispose で二重に破棄しないため。
        _disposed = true;

        _binding.DetachRootWidget();
        _pointerController.Dispose();
    }
}
