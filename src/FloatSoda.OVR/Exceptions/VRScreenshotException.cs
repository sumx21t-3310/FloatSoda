using FloatSoda.OVR.Exceptions.Resources;

namespace FloatSoda.OVR.Exceptions;

/// <summary>
/// OpenVR のスクリーンショット操作が失敗した場合(<see cref="EVRScreenshotError"/>)にスローされる例外です。
/// </summary>
public class VRScreenshotException(string message, EVRScreenshotError errorCode)
    : OpenVRSystemException<EVRScreenshotError>(message, errorCode)
{
    /// <summary><paramref name="errorCode"/> に対応するメッセージを持つ例外を作成します。</summary>
    public VRScreenshotException(EVRScreenshotError errorCode)
        : this(GetMessage(errorCode), errorCode) { }

    private static string GetMessage(EVRScreenshotError error) =>
        error switch
        {
            EVRScreenshotError.None => ExceptionMessages.VRScreenshotException_None,
            EVRScreenshotError.RequestFailed =>
                ExceptionMessages.VRScreenshotException_RequestFailed,
            EVRScreenshotError.IncompatibleVersion =>
                ExceptionMessages.VRScreenshotException_IncompatibleVersion,
            EVRScreenshotError.NotFound => ExceptionMessages.VRScreenshotException_NotFound,
            EVRScreenshotError.BufferTooSmall =>
                ExceptionMessages.VRScreenshotException_BufferTooSmall,
            EVRScreenshotError.ScreenshotAlreadyInProgress =>
                ExceptionMessages.VRScreenshotException_ScreenshotAlreadyInProgress,

            _ => string.Format(ExceptionMessages.VRScreenshotException_UnexpectedError, error),
        };

    /// <summary><paramref name="error"/> が失敗を示す場合に <see cref="VRScreenshotException"/> をスローします。</summary>
    public static void ThrowIfError(EVRScreenshotError error)
    {
        if (error == EVRScreenshotError.None)
            return;

        throw new VRScreenshotException(error);
    }
}
