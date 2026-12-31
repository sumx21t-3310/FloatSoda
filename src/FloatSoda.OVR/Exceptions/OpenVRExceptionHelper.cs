namespace FloatSoda.OVR.Exceptions;

/// <summary>OpenVR のエラー値を、対応する型の例外に変換する拡張メソッドを提供します。</summary>
public static class OpenVRExceptionHelper
{
    /// <summary><paramref name="error"/> がアプリケーションのエラーを示す場合に例外をスローします。</summary>
    public static void ThrowIfError(this EVRApplicationError error) =>
        VRApplicationException.ThrowIfError(error);

    /// <summary><paramref name="error"/> が初期化のエラーを示す場合に例外をスローします。</summary>
    public static void ThrowIfError(this EVRInitError error) =>
        VRInitializeException.ThrowIfError(error);

    /// <summary><paramref name="error"/> が入力のエラーを示す場合に例外をスローします。</summary>
    public static void ThrowIfError(this EVRInputError error) =>
        VRInputException.ThrowIfError(error);

    /// <summary><paramref name="error"/> がオーバーレイのエラーを示す場合に例外をスローします。</summary>
    public static void ThrowIfError(this EVROverlayError error) =>
        VROverlayException.ThrowIfError(error);

    /// <summary><paramref name="handle"/> が OpenVR の無効なオーバーレイハンドルの場合に例外をスローします。</summary>
    public static void ThrowIfInvalidHandle(this ulong handle) =>
        VROverlayException.ThrowIfInvalidHandle(handle);

    /// <summary><paramref name="error"/> がコンポジターのエラーを示す場合に例外をスローします。</summary>
    public static void ThrowIfError(this EVRCompositorError error) =>
        VRCompositorException.ThrowIfError(error);

    /// <summary><paramref name="error"/> が設定のエラーを示す場合に例外をスローします。</summary>
    public static void ThrowIfError(this EVRSettingsError error) =>
        VRSettingsException.ThrowIfError(error);

    /// <summary><paramref name="error"/> が通知のエラーを示す場合に例外をスローします。</summary>
    public static void ThrowIfError(this EVRNotificationError error) =>
        VRNotificationException.ThrowIfError(error);

    /// <summary><paramref name="error"/> がトラッキングデバイスのプロパティのエラーを示す場合に例外をスローします。</summary>
    public static void ThrowIfError(this ETrackedPropertyError error) =>
        TrackedPropertyException.ThrowIfError(error);

    /// <summary><paramref name="error"/> がスクリーンショットのエラーを示す場合に例外をスローします。</summary>
    public static void ThrowIfError(this EVRScreenshotError error) =>
        VRScreenshotException.ThrowIfError(error);

    /// <summary><paramref name="error"/> がレンダーモデルのエラーを示す場合に例外をスローします。</summary>
    public static void ThrowIfError(this EVRRenderModelError error) =>
        VRRenderModelException.ThrowIfError(error);
}
