using System.Numerics;
using FloatSoda.OVR.Exceptions;
using FloatSoda.OVR.Math;

namespace FloatSoda.OVR.Overlay;

/// <summary>オーバーレイの不透明度を取得または変更します。</summary>
/// <param name="overlayHandle">操作対象のオーバーレイハンドル。</param>
public sealed class OverlayOpacity(ulong overlayHandle)
{
    /// <summary>オーバーレイのアルファ値を取得または設定します。</summary>
    public float Value
    {
        get
        {
            var value = 0.0f;
            OpenVR.Overlay.GetOverlayAlpha(overlayHandle, ref value).ThrowIfError();
            return value;
        }
        set => OpenVR.Overlay.SetOverlayAlpha(overlayHandle, value).ThrowIfError();
    }
}

/// <summary>オーバーレイに対応するレーザーポインター(OpenVR のレーザーマウス)に触覚フィードバックを発生させます。</summary>
/// <param name="overlayHandle">操作対象のオーバーレイハンドル。</param>
public sealed class OverlayVibration(ulong overlayHandle)
{
    /// <summary>振動を発生させます。</summary>
    /// <param name="duration">振動の継続時間。</param>
    /// <param name="frequency">振動の周波数。単位はヘルツです。</param>
    /// <param name="amplitude">振動の振幅。</param>
    public void Trigger(TimeSpan duration, float frequency, float amplitude)
    {
        OpenVR
            .Overlay.TriggerLaserMouseHapticVibration(
                overlayHandle,
                (float)duration.TotalSeconds,
                frequency,
                amplitude
            )
            .ThrowIfError();
    }

    /// <summary>定義済みの振動クリップを再生します。</summary>
    /// <param name="clip">使用する振動のパラメーター。</param>
    public void Trigger(VibrationClip clip) =>
        Trigger(clip.Duration, clip.Frequency, clip.Amplitude);
}

/// <summary>触覚フィードバックの継続時間、周波数、振幅を定義します。</summary>
/// <param name="Duration">振動の継続時間。</param>
/// <param name="Frequency">振動の周波数。単位はヘルツです。</param>
/// <param name="Amplitude">振動の振幅。</param>
public readonly record struct VibrationClip(
    TimeSpan Duration,
    float Frequency = 2000,
    float Amplitude = 0.25f
);

/// <summary>オーバーレイの物理的な幅を取得または変更します。</summary>
/// <param name="overlayHandle">操作対象のオーバーレイハンドル。</param>
public sealed class OverlayWidthInMeters(ulong overlayHandle)
{
    /// <summary>オーバーレイの幅を取得または設定します。単位はメートルです。</summary>
    public float Value
    {
        get
        {
            var value = 0.0f;
            OpenVR.Overlay.GetOverlayWidthInMeters(overlayHandle, ref value).ThrowIfError();
            return value;
        }
        set => OpenVR.Overlay.SetOverlayWidthInMeters(overlayHandle, value).ThrowIfError();
    }
}

/// <summary>オーバーレイに適用する曲率を取得または変更します。</summary>
/// <param name="overlayHandle">操作対象のオーバーレイハンドル。</param>
public sealed class OverlayCurvature(ulong overlayHandle)
{
    /// <summary>オーバーレイの曲率を取得または設定します。</summary>
    public float Value
    {
        get
        {
            var value = 0.0f;
            OpenVR.Overlay.GetOverlayCurvature(overlayHandle, ref value).ThrowIfError();
            return value;
        }
        set => OpenVR.Overlay.SetOverlayCurvature(overlayHandle, value).ThrowIfError();
    }
}

/// <summary>オーバーレイの位置と回転を表します。値を設定すると OpenVR に適用されます。</summary>
public abstract class OverlayTransform
{
    private Vector3 _position;
    private Quaternion _rotation = Quaternion.Identity;

    /// <summary>オーバーレイの位置を取得または設定します。単位はメートルです。</summary>
    public Vector3 Position
    {
        get => _position;
        set
        {
            _position = value;
            Apply();
        }
    }

    /// <summary>オーバーレイの向きを取得または設定します。</summary>
    public Quaternion Rotation
    {
        get => _rotation;
        set
        {
            _rotation = value;
            Apply();
        }
    }

    /// <summary>現在の位置と回転からアフィン変換行列を作成します。</summary>
    protected Matrix4x4 GetMatrix() =>
        Matrix4x4.CreateFromQuaternion(_rotation) * Matrix4x4.CreateTranslation(_position);

    /// <summary>現在のトランスフォームを OpenVR に適用します。</summary>
    public abstract void Apply();
}

/// <summary>オーバーレイをトラッキング空間内の絶対位置に配置します。</summary>
/// <param name="overlayHandle">操作対象のオーバーレイハンドル。</param>
public sealed class WorldOverlayTransform(ulong overlayHandle) : OverlayTransform
{
    /// <summary>トランスフォームの基準となるトラッキング空間を取得または設定します。</summary>
    public ETrackingUniverseOrigin Origin
    {
        get => _origin;
        set
        {
            _origin = value;
            Apply();
        }
    }

    private ETrackingUniverseOrigin _origin = ETrackingUniverseOrigin.TrackingUniverseStanding;

    /// <inheritdoc />
    public override void Apply()
    {
        var hmd = GetMatrix().ToHmdMatrix34_t();

        OpenVR.Overlay.SetOverlayTransformAbsolute(overlayHandle, _origin, ref hmd).ThrowIfError();
    }
}

/// <summary>オーバーレイをトラッキングデバイスからの相対位置に配置します。</summary>
/// <param name="overlayHandle">操作対象のオーバーレイハンドル。</param>
public sealed class DeviceTrackedOverlayTransform(ulong overlayHandle) : OverlayTransform
{
    /// <summary>オーバーレイを追従させるデバイスの論理的な役割を取得または設定します。</summary>
    /// <remarks>値を変更しても、<see cref="Apply"/> を呼び出すまでトランスフォームは適用されません。</remarks>
    public TrackedDevice Target { get; set; } = TrackedDevice.HMD;

    /// <summary><see cref="Target"/> が未接続だったために、直近の適用が保留されたかどうかを取得します。</summary>
    /// <remarks>デバイスの接続イベントを受けて <see cref="Apply"/> を再度呼び出すかどうかの判断に使います。</remarks>
    public bool PendingReapply { get; private set; }

    /// <inheritdoc />
    public override void Apply()
    {
        var deviceIndex = TrackedDeviceResolver.ResolveIndex(Target);
        if (deviceIndex == OpenVR.k_unTrackedDeviceIndexInvalid)
        {
            // Target未接続。例外にはせず、接続イベント（VREvent_TrackedDeviceActivated /
            // VREvent_TrackedDeviceRoleChanged）を受けた再適用に委ねる。
            PendingReapply = true;
            return;
        }

        var matrix = GetMatrix().ToHmdMatrix34_t();
        OpenVR
            .Overlay.SetOverlayTransformTrackedDeviceRelative(
                overlayHandle,
                deviceIndex,
                ref matrix
            )
            .ThrowIfError();

        PendingReapply = false;
    }
}

/// <summary>オーバーレイに表示するテクスチャを設定します。</summary>
/// <param name="overlayHandle">操作対象のオーバーレイハンドル。</param>
public sealed class OverlayTexture(ulong overlayHandle)
{
    /// <summary>画像ファイルからオーバーレイのテクスチャを読み込みます。</summary>
    /// <param name="path">OpenVR に渡す画像ファイルのパス。</param>
    public void FromFile(string path) =>
        OpenVR.Overlay.SetOverlayFromFile(overlayHandle, path).ThrowIfError();

    /// <summary>OpenVR のテクスチャ記述子からオーバーレイのテクスチャを設定します。</summary>
    /// <param name="texture">OpenVR に渡すテクスチャ記述子。</param>
    public void FromTexture_t(Texture_t texture) =>
        OpenVR.Overlay.SetOverlayTexture(overlayHandle, ref texture).ThrowIfError();
}

/// <summary>オーバーレイの表示、非表示、表示状態の取得を行います。</summary>
/// <param name="overlayHandle">操作対象のオーバーレイハンドル。</param>
public sealed class OverlayVisibility(ulong overlayHandle)
{
    /// <summary>オーバーレイを表示します。</summary>
    public void Show() => OpenVR.Overlay.ShowOverlay(overlayHandle).ThrowIfError();

    /// <summary>オーバーレイを非表示にします。</summary>
    public void Hide() => OpenVR.Overlay.HideOverlay(overlayHandle).ThrowIfError();

    /// <summary>オーバーレイが表示されているかどうかを取得または設定します。</summary>
    public bool Visible
    {
        get => OpenVR.Overlay.IsOverlayVisible(overlayHandle);
        set
        {
            if (value)
            {
                Show();
            }
            else
            {
                Hide();
            }
        }
    }
}

/// <summary>OpenVR のオーバーレイフラグを個別に取得または変更します。</summary>
/// <param name="overlayHandle">操作対象のオーバーレイハンドル。</param>
public sealed class OverlayState(ulong overlayHandle)
{
    private void SetState(VROverlayFlags flag, bool value)
    {
        OpenVR.Overlay.SetOverlayFlag(overlayHandle, flag, value).ThrowIfError();
    }

    private bool GetState(VROverlayFlags flag)
    {
        bool value = false;
        OpenVR.Overlay.GetOverlayFlag(overlayHandle, flag, ref value).ThrowIfError();
        return value;
    }

    /// <summary>OpenVR のオーバーレイフラグを取得または設定します。</summary>
    /// <param name="flag">取得または変更するフラグ。</param>
    public bool this[VROverlayFlags flag]
    {
        get => GetState(flag);
        set => SetState(flag, value);
    }
}

/// <summary>オーバーレイの入力動作を設定し、状態を取得します。</summary>
/// <param name="overlayHandle">操作対象のオーバーレイハンドル。</param>
public sealed class OverlayInput(ulong overlayHandle)
{
    /// <summary>オーバーレイが現在ホバー対象かどうかを取得します。</summary>
    public bool IsHovered => OpenVR.Overlay.IsHoverTargetOverlay(overlayHandle);

    /// <summary>オーバーレイが入力を受け取る方法を取得または設定します。</summary>
    public VROverlayInputMethod Method
    {
        get
        {
            var value = VROverlayInputMethod.None;
            OpenVR.Overlay.GetOverlayInputMethod(overlayHandle, ref value).ThrowIfError();
            return value;
        }
        set => OpenVR.Overlay.SetOverlayInputMethod(overlayHandle, value).ThrowIfError();
    }

    /// <summary>オーバーレイに届くポインターイベント(OpenVR のマウスイベント)の座標範囲を設定します。通常はテクスチャのピクセルサイズを指定します。</summary>
    /// <param name="width">X 座標の最大値。</param>
    /// <param name="height">Y 座標の最大値。</param>
    public void SetMouseScale(float width, float height)
    {
        var scale = new HmdVector2_t { v0 = width, v1 = height };
        OpenVR.Overlay.SetOverlayMouseScale(overlayHandle, ref scale).ThrowIfError();
    }
}

/// <summary>レイがオーバーレイと交差した位置の情報を表します。</summary>
/// <param name="UV">交差点の正規化テクスチャ座標。</param>
/// <param name="Normal">交差点での面の法線。</param>
/// <param name="Point">トラッキング空間の座標で表した交差点。</param>
/// <param name="Distance">レイの始点から交差点までの距離。</param>
public readonly record struct OverlayHit(Vector2 UV, Vector3 Normal, Vector3 Point, float Distance)
{
    /// <summary>OpenVR の交差判定結果を <see cref="OverlayHit"/> に変換します。</summary>
    /// <param name="result">OpenVR のネイティブな交差判定結果。</param>
    /// <returns>変換後の交差情報。</returns>
    public static OverlayHit FromVROverlayIntersectionResults(
        VROverlayIntersectionResults_t result
    ) =>
        new()
        {
            UV = new Vector2(result.vUVs.v0, result.vUVs.v1),
            Normal = new Vector3(result.vNormal.v0, result.vNormal.v1, result.vNormal.v2),
            Point = new Vector3(result.vPoint.v0, result.vPoint.v1, result.vPoint.v2),
            Distance = result.fDistance,
        };
}

/// <summary>オーバーレイとの交差判定に使うレイを定義します。</summary>
/// <param name="Origin">トラッキング空間の座標で表したレイの始点。</param>
/// <param name="Direction">レイの方向。</param>
/// <param name="TrackingOrigin">レイの座標の基準となるトラッキング空間。</param>
public readonly record struct IntersectionParams(
    Vector3 Origin,
    Vector3 Direction,
    ETrackingUniverseOrigin TrackingOrigin
)
{
    /// <summary>この値を OpenVR の交差判定パラメーターに変換します。</summary>
    /// <returns>変換後の OpenVR のネイティブパラメーター。</returns>
    public VROverlayIntersectionParams_t ToVROverlayIntersectionParams() =>
        new()
        {
            vSource = new HmdVector3_t
            {
                v0 = Origin.X,
                v1 = Origin.Y,
                v2 = Origin.Z,
            },
            vDirection = new HmdVector3_t
            {
                v0 = Direction.X,
                v1 = Direction.Y,
                v2 = Direction.Z,
            },
            eOrigin = TrackingOrigin,
        };
}

/// <summary>レイとオーバーレイの面との交差を判定します。</summary>
/// <param name="overlayHandle">交差判定の対象となるオーバーレイハンドル。</param>
public sealed class OverlayIntersection(ulong overlayHandle)
{
    /// <summary>レイとオーバーレイの最も近い交差点を計算します。</summary>
    /// <param name="intersectionParams">レイの始点、方向、基準となるトラッキング空間。</param>
    /// <returns>交差情報。レイがヒットしない場合は <see langword="null"/>。</returns>
    public OverlayHit? TryIntersect(IntersectionParams intersectionParams)
    {
        var param = intersectionParams.ToVROverlayIntersectionParams();

        var result = new VROverlayIntersectionResults_t();

        if (!OpenVR.Overlay.ComputeOverlayIntersection(overlayHandle, ref param, ref result))
        {
            return null;
        }

        return OverlayHit.FromVROverlayIntersectionResults(result);
    }
}
