namespace FloatSoda.OVR.Overlay;

/// <summary>すべての OpenVR オーバーレイに共通する機能を公開します。</summary>
public interface IOverlay : IDisposable
{
    /// <summary>ネイティブオーバーレイハンドルを所有する識別情報を取得します。</summary>
    IOverlayIdentity Identity { get; }

    /// <summary>オーバーレイの不透明度を操作するオブジェクトを取得します。</summary>
    OverlayOpacity Opacity { get; }

    /// <summary>オーバーレイの物理的な幅を操作するオブジェクトを取得します。</summary>
    OverlayWidthInMeters WidthInMeters { get; }

    /// <summary>オーバーレイの曲率を操作するオブジェクトを取得します。</summary>
    OverlayCurvature Curvature { get; }

    /// <summary>オーバーレイのテクスチャを操作するオブジェクトを取得します。</summary>
    OverlayTexture Texture { get; }

    /// <summary>OpenVR のオーバーレイフラグを操作するオブジェクトを取得します。</summary>
    OverlayState State { get; }

    /// <summary>触覚フィードバックを操作するオブジェクトを取得します。</summary>
    OverlayVibration Vibration { get; }

    /// <summary>入力の設定と状態を扱うオブジェクトを取得します。</summary>
    OverlayInput Input { get; }

    /// <summary>このオーバーレイ宛てのイベントだけを扱うディスパッチャーを取得します。</summary>
    OverlayEventDispatcher EventDispatcher { get; }
}

/// <summary>オーバーレイの共通機能を、型付きの識別情報とともに公開します。</summary>
/// <typeparam name="TIdentity">オーバーレイの識別情報の型。</typeparam>
public interface IOverlay<out TIdentity> : IOverlay
    where TIdentity : IOverlayIdentity
{
    /// <summary>オーバーレイの型付きの識別情報を取得します。</summary>
    new TIdentity Identity { get; }
}

/// <summary>
/// ダッシュボードオーバーレイ。位置はSteamVRが管理するため
/// IMovableOverlay を継承しない。
/// </summary>
public interface IDashboardOverlay : IOverlay<DashboardOverlayIdentity>
{
    /// <summary>ダッシュボードのサムネイルのテクスチャを操作するオブジェクトを取得します。</summary>
    OverlayTexture Thumbnail { get; }
}

/// <summary>位置を指定でき、明示的に表示・非表示を切り替えられるオーバーレイを表します。</summary>
public interface IMovableOverlay : IOverlay
{
    /// <summary>オーバーレイの表示状態を操作するオブジェクトを取得します。</summary>
    OverlayVisibility Visibility { get; }

    /// <summary>レイとの交差判定を行うオブジェクトを取得します。</summary>
    OverlayIntersection Intersection { get; }

    /// <summary>オーバーレイのトランスフォームを取得します。</summary>
    OverlayTransform Transform { get; }
}

/// <summary>型付きのトランスフォームを持つ、移動可能なオーバーレイを表します。</summary>
/// <typeparam name="TTransform">オーバーレイが対応するトランスフォームの型。</typeparam>
public interface IMovableOverlay<out TTransform> : IMovableOverlay
    where TTransform : OverlayTransform
{
    /// <summary>オーバーレイの型付きのトランスフォームを取得します。</summary>
    new TTransform Transform { get; }
}

/// <summary>SteamVR ダッシュボードオーバーレイの各機能を操作するオブジェクトを提供します。</summary>
/// <param name="identity">ダッシュボードのハンドルを所有する識別情報。</param>
public class DashboardOverlay(DashboardOverlayIdentity identity) : IDashboardOverlay
{
    /// <inheritdoc />
    public void Dispose() => Identity.Dispose();

    IOverlayIdentity IOverlay.Identity => Identity;

    /// <inheritdoc />
    public DashboardOverlayIdentity Identity { get; } = identity;

    /// <inheritdoc />
    public OverlayOpacity Opacity { get; } = new(identity.Handle);

    /// <inheritdoc />
    public OverlayWidthInMeters WidthInMeters { get; } = new(identity.Handle);

    /// <inheritdoc />
    public OverlayCurvature Curvature { get; } = new(identity.Handle);

    /// <inheritdoc />
    public OverlayTexture Texture { get; } = new(identity.Handle);

    /// <inheritdoc />
    public OverlayState State { get; } = new(identity.Handle);

    /// <inheritdoc />
    public OverlayVibration Vibration { get; } = new(identity.Handle);

    /// <inheritdoc />
    public OverlayInput Input { get; } = new(identity.Handle);

    /// <inheritdoc />
    public OverlayEventDispatcher EventDispatcher { get; } = new(identity.Handle);

    /// <inheritdoc />
    public OverlayTexture Thumbnail { get; } = new(identity.ThumbnailHandle);
}

/// <summary>トランスフォームを明示的に指定するオーバーレイの、共通機能を操作するオブジェクトを提供します。</summary>
/// <typeparam name="TTransform">オーバーレイが対応するトランスフォームの型。</typeparam>
/// <param name="identity">オーバーレイハンドルを所有する識別情報。</param>
public abstract class MovableOverlay<TTransform>(OverlayIdentity identity)
    : IMovableOverlay<TTransform>
    where TTransform : OverlayTransform
{
    /// <inheritdoc />
    public void Dispose() => Identity.Dispose();

    /// <inheritdoc />
    public IOverlayIdentity Identity { get; } = identity;

    /// <inheritdoc />
    public OverlayOpacity Opacity { get; } = new(identity.Handle);

    /// <inheritdoc />
    public OverlayWidthInMeters WidthInMeters { get; } = new(identity.Handle);

    /// <inheritdoc />
    public OverlayCurvature Curvature { get; } = new(identity.Handle);

    /// <inheritdoc />
    public OverlayTexture Texture { get; } = new(identity.Handle);

    /// <inheritdoc />
    public OverlayState State { get; } = new(identity.Handle);

    /// <inheritdoc />
    public OverlayVibration Vibration { get; } = new(identity.Handle);

    /// <inheritdoc />
    public OverlayInput Input { get; } = new(identity.Handle);

    /// <inheritdoc />
    public OverlayEventDispatcher EventDispatcher { get; } = new(identity.Handle);

    /// <inheritdoc />
    public OverlayVisibility Visibility { get; } = new(identity.Handle);

    /// <inheritdoc />
    public OverlayIntersection Intersection { get; } = new(identity.Handle);

    OverlayTransform IMovableOverlay.Transform => Transform;

    /// <inheritdoc />
    public abstract TTransform Transform { get; }
}

/// <summary>トラッキングデバイスからの相対位置に配置されるオーバーレイを表します。</summary>
/// <param name="identity">オーバーレイハンドルを所有する識別情報。</param>
public class DeviceTrackedOverlay(OverlayIdentity identity)
    : MovableOverlay<DeviceTrackedOverlayTransform>(identity)
{
    /// <inheritdoc />
    public override DeviceTrackedOverlayTransform Transform { get; } = new(identity.Handle);
}

/// <summary>トラッキング空間内の絶対位置に配置されるオーバーレイを表します。</summary>
/// <param name="identity">オーバーレイハンドルを所有する識別情報。</param>
public class WorldSpaceOverlay(OverlayIdentity identity)
    : MovableOverlay<WorldOverlayTransform>(identity)
{
    /// <inheritdoc />
    public override WorldOverlayTransform Transform { get; } = new(identity.Handle);
}
