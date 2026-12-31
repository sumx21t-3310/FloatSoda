namespace FloatSoda.OVR.Overlay;

/// <summary>トラッキングデバイスの論理的な役割を、現在の OpenVR デバイスインデックスに解決します。</summary>
public static class TrackedDeviceResolver
{
    /// <summary><paramref name="device"/> の現在の OpenVR インデックスを取得します。</summary>
    /// <param name="device">解決するデバイスの論理的な役割。</param>
    /// <returns>トラッキングデバイスのインデックス。該当するデバイスが接続されていない場合は <see cref="OpenVR.k_unTrackedDeviceIndexInvalid"/>。</returns>
    public static uint ResolveIndex(this TrackedDevice device) =>
        device switch
        {
            TrackedDevice.HMD => OpenVR.k_unTrackedDeviceIndex_Hmd,
            TrackedDevice.LeftController => OpenVR.System.GetTrackedDeviceIndexForControllerRole(
                ETrackedControllerRole.LeftHand
            ),
            TrackedDevice.RightController => OpenVR.System.GetTrackedDeviceIndexForControllerRole(
                ETrackedControllerRole.RightHand
            ),
            _ => OpenVR.k_unTrackedDeviceIndexInvalid,
        };
}

/// <summary>変動する OpenVR のインデックスではなく、論理的な役割でトラッキングデバイスを識別します。</summary>
public enum TrackedDevice
{
    /// <summary>現在、左手に割り当てられているコントローラー。</summary>
    LeftController,

    /// <summary>現在、右手に割り当てられているコントローラー。</summary>
    RightController,

    /// <summary>ヘッドマウントディスプレイ。</summary>
    HMD,
}
