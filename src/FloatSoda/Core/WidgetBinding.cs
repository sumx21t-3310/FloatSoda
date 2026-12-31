using System.Diagnostics;
using FloatSoda.Elements;
using FloatSoda.Engine;
using FloatSoda.Engine.Abstractions;
using FloatSoda.Engine.Abstractions.Input;
using FloatSoda.Exceptions.Resources;
using FloatSoda.Geometry;
using FloatSoda.Gesture;
using FloatSoda.OVR.Overlay;
using FloatSoda.Rendering.Layers;
using FloatSoda.RenderObjects;
using FloatSoda.Widgets;
using SkiaSharp;
using OverlayWindow = FloatSoda.Engine.OVR.OverlayWindow;

namespace FloatSoda.Core;

/// <summary>1つのウィンドウについてWidgetの再構築、レイアウト、描画、入力処理をフレーム単位で調整します。</summary>
/// <remarks>再構築またはRenderObjectのDirty通知で視覚更新を予約し、次のフレームで必要な処理だけを実行します。</remarks>
/// <seealso cref="RenderPipeline"/>
/// <seealso cref="BuildOwner"/>
public class WidgetBinding : IFrameScheduler, IHitTestTarget, IGestureBinding
{
    /// <summary>フレーム予約とジェスチャ処理をこのウィンドウへ関連付けたバインディングを初期化します。</summary>
    public WidgetBinding()
    {
        BuildOwner = new BuildOwner(EnsureVisualUpdate)
        {
            FrameScheduler = this,
            GestureBinding = this,
        };
    }

    internal WidgetBinding(RenderView renderView)
        : this()
    {
        Pipeline = new RenderPipeline
        {
            OnNeedVisualUpdate = EnsureVisualUpdate,
            RenderView = renderView,
        };

        renderView.PrepareInitialFrame();
    }

    /// <inheritdoc />
    public GestureArenaManager GestureArena { get; } = new();

    /// <inheritdoc />
    public PointerRouter PointerRouter { get; } = new();

    private RenderPipeline? Pipeline { get; set; }
    private BuildOwner BuildOwner { get; set; }

    /// <summary>ウィンドウのWidgetツリーをRenderViewへ接続するルートElementを取得します。</summary>
    /// <value>ルートWidgetが接続される前は<see langword="null"/>です。</value>
    public Element? RenderViewElement { get; private set; }
    private RenderPostTaskRunner? RenderThreadRunner { get; set; }
    private IEngineWindow? Window { get; set; }

    /// <summary>描画ウィンドウとパイプラインの初期化が開始済みかを取得します。</summary>
    public bool Initialized { get; private set; }

    /// <summary>次のフレームでレイアウトまたは描画を処理する必要があるかを取得します。</summary>
    /// <remarks>
    /// <see cref="EnsureVisualUpdate"/>で設定され、<see cref="DrawFrame"/>が更新処理を開始すると解除されます。
    /// バックグラウンドで完了したTaskからも設定されるため、フィールドは<see langword="volatile"/>です。
    /// </remarks>
    public bool NeedsVisualUpdate
    {
        get => _needsVisualUpdate;
        private set => _needsVisualUpdate = value;
    }

    private volatile bool _needsVisualUpdate;

    /// <summary>このバインディングが管理するウィンドウ名を取得します。</summary>
    /// <value>初期化前は<see langword="null"/>です。</value>
    public string? WindowName { get; private set; }

    /// <summary>直近のレイアウトで確定したウィンドウのピクセル単位の大きさを取得します。</summary>
    /// <value>パイプラインの初期化前は空のサイズです。</value>
    public SKSizeI Size => Pipeline?.RenderView.Size.ToSizeI() ?? SKSizeI.Empty;

    /// <summary>直近でレンダースレッドへ通知したオーバーレイサイズ。変化検知に使用する。</summary>
    private SKSizeI _lastPostedSize = SKSizeI.Empty;

    /// <summary>直近に発行したフレームコールバック識別子を取得します。初期値は0です。</summary>
    public int NextFrameCallbackId { get; private set; } = 0;

    private readonly Dictionary<int, Action<TimeSpan>> _transientCallbacks = [];

    /// <summary>フレームコールバックの発火中に取り消されたコールバック識別子の集合。</summary>
    private readonly HashSet<int> _removedFrameCallbackIds = [];

    /// <summary><see cref="HandleFrameCallbacks"/>でコールバックを発火している最中かどうか。</summary>
    private bool _handlingFrameCallbacks;

    private readonly Dictionary<int, HitTestResult> _hitTests = [];

    private readonly PointerHoverTracker _pointerHoverTracker = new();

    private readonly Dictionary<int, Offset> _pointerPositions = [];

    private PointerController? _pointerController;

    private bool _hasScheduledFrame;

    /// <summary>このバインディングの描画パイプラインとエンジンウィンドウを初回だけ初期化します。</summary>
    /// <param name="windowName">作成するウィンドウの識別名。</param>
    /// <param name="renderPostTaskRunner">ウィンドウ作成と描画処理を実行するレンダースレッド。</param>
    /// <param name="windowFactory">初期化済みレンダラーからエンジンウィンドウを作成する処理。</param>
    /// <param name="visible">デスクトップウィンドウを作成時から表示する場合は<see langword="true"/>。既定値は<see langword="false"/>です。</param>
    /// <remarks>エンジンウィンドウの作成はレンダースレッドへ予約されるため、このメソッドから戻った時点では完了していない場合があります。</remarks>
    public void EnsureInitialized(
        string windowName,
        RenderPostTaskRunner renderPostTaskRunner,
        Func<Renderer, IEngineWindow> windowFactory,
        bool visible = false
    )
    {
        if (Initialized)
            return;
        Initialized = true;

        WindowName = windowName;

        RenderThreadRunner = renderPostTaskRunner;

        RenderThreadRunner.PostTask(() =>
        {
            var renderer = new Renderer { GLView = new GLView(Size, visible, windowName) };

            Window = windowFactory(renderer);
        });

        Pipeline = new RenderPipeline
        {
            OnNeedVisualUpdate = EnsureVisualUpdate,
            RenderView = new RenderView(),
        };

        Pipeline.RenderView.PrepareInitialFrame();
    }

    /// <summary>次のフレームで視覚更新が必要であることを記録します。</summary>
    /// <remarks>DirtyなElementまたはRenderObjectから呼び出され、<see cref="DrawFrame"/>による再構築、レイアウト、描画の実行を予約します。</remarks>
    public void EnsureVisualUpdate() => NeedsVisualUpdate = true;

    /// <summary>
    /// このウィンドウが <see cref="DeviceTrackedOverlayTransform"/> を持つ場合、Transform を再適用します。
    /// デバイス接続/ロール変更イベント（VREvent_TrackedDeviceActivated / VREvent_TrackedDeviceRoleChanged）を
    /// 受けて FloatSodaApp から呼ばれます。未接続だった場合の初回適用に加え、
    /// 再接続で device index が変わったケースの再バインドも兼ねます（未接続なら Apply 側で安全にスキップされます）。
    /// </summary>
    public void ReapplyDeviceTrackedTransform()
    {
        if (Window is not OverlayWindow overlayWindow)
            return;
        if (
            overlayWindow.Overlay
            is not IMovableOverlay { Transform: DeviceTrackedOverlayTransform transform }
        )
            return;

        RenderThreadRunner?.PostTask(transform.Apply);
    }

    /// <summary>指定されたWidgetをこのウィンドウのRenderViewへルートとして接続します。</summary>
    /// <param name="rootWidget">接続または更新するルートWidget。</param>
    /// <remarks>初回接続では視覚更新を予約します。接続済みの場合は既存Elementを再利用して更新します。</remarks>
    public void AttachRootWidget(Widget rootWidget)
    {
        var isBootStrapFrame = RenderViewElement is null;

        RenderViewElement = new RenderObjectToWidgetAdapter
        {
            Child = rootWidget,
            Container =
                Pipeline?.RenderView
                ?? throw new InvalidOperationException(
                    ExceptionMessages.WidgetBinding_NotInitialized
                ),
        }.AttachToRenderTree(
            BuildOwner,
            RenderViewElement as RenderObjectToWidgetElement<RenderView>
        );

        if (isBootStrapFrame)
        {
            EnsureVisualUpdate();
        }
    }

    /// <summary>
    /// ホットリロード時にWidgetツリー全体を再ビルド対象にする。
    /// 実際の再ビルドは次の<see cref="DrawFrame"/>のBuildScopeで行われる。
    /// </summary>
    public void Reassemble() => RenderViewElement?.Reassemble();

    /// <summary>予約済みのWidget再構築と視覚更新を処理し、完成したレイヤーをレンダースレッドへ送ります。</summary>
    /// <remarks>Elementの再構築は毎フレーム確認します。<see cref="NeedsVisualUpdate"/>が未設定の場合、またはウィンドウ作成前の場合はレイアウトと描画を行いません。</remarks>
    public void DrawFrame()
    {
        if (RenderViewElement is not null)
        {
            BuildOwner.BuildScope();
        }

        if (!NeedsVisualUpdate || Window is null)
            return;
        NeedsVisualUpdate = false;

        Pipeline?.FlushLayout();

        UpdatePointerHoverAfterLayout();

        // レイアウト結果サイズ = オーバーレイサイズ。変化していればレンダースレッドで GLView をリサイズする。
        // 初回生成時だけでなく、MarkNeedsLayout 起点の再レイアウト（テキスト変更やホットリロード）でも
        // FlushLayout 後にここで検知されるため、同じ経路でサイズ追従できる。
        PostResizeIfSizeChanged();

        Pipeline?.FlushPaint();

        if (Pipeline?.RenderView.Layer?.Clone() is not ContainerLayer layer)
            return;

        RenderThreadRunner?.PostRender(Window, layer);
    }

    private void PostResizeIfSizeChanged()
    {
        var newSize = Pipeline?.RenderView.Size.ToSizeI() ?? SKSizeI.Empty;

        if (newSize == _lastPostedSize || newSize is not { Width: > 0, Height: > 0 })
            return;

        _lastPostedSize = newSize;

        var window = Window;
        if (window is null)
            return;

        RenderThreadRunner?.PostTask(() => window.Resize(newSize));
    }

    /// <summary>1フレーム分の入力、コールバック、および描画処理を実行します。</summary>
    /// <param name="elapsedTime">アプリケーション開始からの単調な経過時間。</param>
    /// <remarks>未初期化の場合は何も行いません。登録済みの一時コールバックはこのフレームで一度だけ実行されます。</remarks>
    public void BeginFrame(TimeSpan elapsedTime)
    {
        if (!Initialized)
            return;
        FlushPointerEvents();
        HandleFrameCallbacks(elapsedTime);
        DrawFrame();
    }

    /// <summary>
    /// 登録済みの一時コールバックを、指定した時刻で1回ずつ発火します。
    /// <see cref="BeginFrame"/>と、ウィンドウを持たないテストハーネスが使います。
    /// </summary>
    /// <param name="elapsedTime">コールバックへ渡す、単調に増える経過時間。</param>
    /// <remarks>
    /// 発火の前に登録済みのコールバックを写し取り、登録を空にします。
    /// 発火中に登録されたコールバックは、このフレームでは発火せず、次の呼び出しで発火します。
    /// 発火中に<see cref="CancelFrameCallback"/>で取り消されたコールバックは、このフレームでも発火しません。
    /// </remarks>
    internal void HandleFrameCallbacks(TimeSpan elapsedTime)
    {
        _hasScheduledFrame = false;
        var callbacks = _transientCallbacks.ToList();
        _transientCallbacks.Clear();
        _removedFrameCallbackIds.Clear();
        _handlingFrameCallbacks = true;

        try
        {
            foreach (var (id, callback) in callbacks)
            {
                if (!_removedFrameCallbackIds.Contains(id))
                {
                    callback(elapsedTime);
                }
            }
        }
        finally
        {
            _handlingFrameCallbacks = false;
            _removedFrameCallbackIds.Clear();
        }
    }

    /// <summary>まだ発火していない一時コールバックの件数を取得します。</summary>
    internal int PendingFrameCallbackCount => _transientCallbacks.Count;

    /// <summary>再構築を予約されたまま、まだ再構築していないElementがあるかを取得します。</summary>
    internal bool HasDirtyElements => BuildOwner.HasDirtyElements;

    /// <summary>キューに積まれたまま、まだ処理していない継続Taskがあるかを取得します。</summary>
    internal bool HasPendingTasks => BuildOwner.HasPendingTasks;

    /// <inheritdoc />
    public int ScheduleFrameCallback(Action<TimeSpan> callback)
    {
        ScheduleFrame();
        NextFrameCallbackId++;

        _transientCallbacks[NextFrameCallbackId] = callback;

        return NextFrameCallbackId;
    }

    /// <inheritdoc />
    public void CancelFrameCallback(int id)
    {
        _transientCallbacks.Remove(id);
        if (_handlingFrameCallbacks)
        {
            _removedFrameCallbackIds.Add(id);
        }
    }

    /// <summary>次のフレーム処理が必要であることを記録します。</summary>
    /// <remarks>同一フレーム内で複数回呼び出しても予約状態は1件にまとめられ、<see cref="BeginFrame"/>の開始時に解除されます。</remarks>
    public void ScheduleFrame()
    {
        if (_hasScheduledFrame)
            return;

        _hasScheduledFrame = true;
    }

    /// <summary>
    /// ウィンドウ由来の生ポインタイベントをポンプ・変換し、ヒットテストへディスパッチします。
    /// Window はレンダースレッドで非同期に生成されるため、生成が観測できたフレームから配線されます。
    /// </summary>
    private void FlushPointerEvents()
    {
        var window = Window;
        if (window is null)
            return;

        (window as OverlayWindow)?.PollInputEvents();

        if (_pointerController is null && window.PointerSource is { } pointerSource)
        {
            _pointerController = new PointerController(pointerSource);
            _pointerController.OnPointerEvent += HandlePointerEvent;
        }

        _pointerController?.Flush();
    }

    internal void HandlePointerEvent(PointerEvent pointerEvent)
    {
        switch (pointerEvent.Phase)
        {
            case PointerEventPhase.Add:
            {
                _pointerPositions[pointerEvent.PointerId] = pointerEvent.Position;
                _pointerHoverTracker.Update(pointerEvent, HitTest(pointerEvent.Position));
                break;
            }
            case PointerEventPhase.Down:
            {
                _pointerPositions[pointerEvent.PointerId] = pointerEvent.Position;
                var result = HitTest(pointerEvent.Position);
                _pointerHoverTracker.Update(pointerEvent, result);
                _hitTests[pointerEvent.PointerId] = result;
                DispatchEvent(pointerEvent, result);
                break;
            }
            case PointerEventPhase.Move:
            {
                _pointerPositions[pointerEvent.PointerId] = pointerEvent.Position;
                _pointerHoverTracker.Update(pointerEvent, HitTest(pointerEvent.Position));

                // 押下中はDown時のヒットパスへ届け続ける（ポインターキャプチャ）。
                if (_hitTests.TryGetValue(pointerEvent.PointerId, out var result))
                {
                    DispatchEvent(pointerEvent, result);
                }

                break;
            }
            case PointerEventPhase.Up:
            {
                _pointerPositions[pointerEvent.PointerId] = pointerEvent.Position;
                _pointerHoverTracker.Update(pointerEvent, HitTest(pointerEvent.Position));

                // Down時のヒットパスへ届け続ける（ポインターキャプチャ）。配線前にDownが起きていた場合は捨てる。
                if (!_hitTests.TryGetValue(pointerEvent.PointerId, out var result))
                    return;
                DispatchEvent(pointerEvent, result);
                _hitTests.Remove(pointerEvent.PointerId);
                break;
            }
            case PointerEventPhase.Cancel:
            {
                if (_hitTests.Remove(pointerEvent.PointerId, out var result))
                {
                    DispatchEvent(pointerEvent, result);
                }
                else
                {
                    CancelPointerState(pointerEvent.PointerId);
                }

                break;
            }
            case PointerEventPhase.Remove:
                // 入力源がCancelを先に合成できなかった場合も、Removeだけで押下状態を残さない。
                if (_hitTests.Remove(pointerEvent.PointerId, out var capturedResult))
                {
                    DispatchEvent(
                        pointerEvent with
                        {
                            Phase = PointerEventPhase.Cancel,
                        },
                        capturedResult
                    );
                }

                _pointerPositions.Remove(pointerEvent.PointerId);
                _pointerHoverTracker.Update(pointerEvent, null);
                break;
            case PointerEventPhase.Enter:
            case PointerEventPhase.Exit:
            default:
                break;
        }
    }

    internal void FlushBuildAndLayout()
    {
        BuildOwner.BuildScope();
        Pipeline?.FlushLayout();
        UpdatePointerHoverAfterLayout();
    }

    /// <summary>
    /// ウィンドウを持たないまま、ビルド、レイアウト、ペイントを1回ずつ実行します。
    /// <see cref="DrawFrame"/>はウィンドウの作成前にレイアウトとペイントを飛ばすため、ヘッドレスのテストではこちらを使います。
    /// </summary>
    /// <remarks>
    /// <see cref="NeedsVisualUpdate"/>を<see langword="false"/>に戻し、再構築を要求されたElementと、
    /// Layout DirtyおよびPaint DirtyのRenderObjectを処理します。
    /// レイアウトのあと、ポインターのホバー状態を新しい配置で更新します。
    /// 作ったレイヤーはレンダースレッドへ送りません。フレームコールバックも発火しません。
    /// </remarks>
    internal void FlushBuildLayoutAndPaint()
    {
        NeedsVisualUpdate = false;
        FlushBuildAndLayout();
        Pipeline?.FlushPaint();
    }

    /// <summary>
    /// ルートWidgetを外し、ツリー内のStateを破棄します。
    /// </summary>
    /// <remarks>
    /// ルートElementは残し、その子だけを外します。外した子孫のElementはアンマウントされ、Stateの<c>Dispose</c>が呼ばれます。
    /// ルートを接続していないとき、またはパイプラインがないときは何もしません。
    /// </remarks>
    internal void DetachRootWidget()
    {
        if (
            RenderViewElement is not RenderObjectToWidgetElement<RenderView> root
            || Pipeline is null
        )
            return;

        new RenderObjectToWidgetAdapter
        {
            Container = Pipeline.RenderView,
            Child = null,
        }.AttachToRenderTree(BuildOwner, root);
        BuildOwner.BuildScope();
    }

    private void UpdatePointerHoverAfterLayout()
    {
        foreach (var (pointerId, position) in _pointerPositions)
        {
            var pointerEvent = new PointerEvent(pointerId, PointerEventPhase.Move, position);
            _pointerHoverTracker.Update(pointerEvent, HitTest(position));
        }
    }

    private HitTestResult HitTest(Offset position)
    {
        var hitTestResult = new HitTestResult();
        Pipeline?.RenderView.HitTest(hitTestResult, position);

        hitTestResult.Add(new HitTestEntry(this));
        return hitTestResult;
    }

    /// <summary>
    /// ヒットパスを通過したポインターイベントを認識器へ配送し、フェーズに応じてアリーナを進行します。
    /// </summary>
    /// <param name="pointerEvent">認識器へ配送するポインターイベント。</param>
    /// <param name="entry">このバインディングに対応するヒットテストエントリ。</param>
    /// <remarks>
    /// Downフェーズでは認識器の参加受付を締め切り、Upフェーズでは未確定アリーナの既定勝者を確定します。
    /// </remarks>
    public void HandleEvent(PointerEvent pointerEvent, HitTestEntry entry)
    {
        // ヒットパス末尾のこのエントリで、ジェスチャ認識器へのルーティングとアリーナ調停を行う
        // (Flutter の GestureBinding.handleEvent 相当)。Down のディスパッチ中に各認識器が
        // AddPointer でルータ購読・アリーナ参加済みなので、ここでの Route が Down を届ける。
        PointerRouter.Route(pointerEvent);

        switch (pointerEvent.Phase)
        {
            case PointerEventPhase.Down:
                GestureArena.Close(pointerEvent.PointerId);
                break;
            case PointerEventPhase.Up:
                GestureArena.Sweep(pointerEvent.PointerId);
                break;
            case PointerEventPhase.Cancel:
                CancelPointerState(pointerEvent.PointerId);
                break;
        }
    }

    private void CancelPointerState(int pointerId)
    {
        GestureArena.Cancel(pointerId);
        PointerRouter.Clear(pointerId);
    }

    private void DispatchEvent(PointerEvent pointerEvent, HitTestResult? hitTestResult)
    {
        if (hitTestResult is null)
        {
            Debug.Assert(pointerEvent.Phase is PointerEventPhase.Add or PointerEventPhase.Remove);
            return;
        }

        foreach (var entry in hitTestResult.Path)
        {
            entry.Target.HandleEvent(pointerEvent with { Transform = entry.Transform }, entry);
        }
    }
}
