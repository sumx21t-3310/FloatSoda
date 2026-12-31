using FloatSoda.OVR.Exceptions.Resources;

namespace FloatSoda.OVR.Exceptions;

/// <summary>
/// OpenVR の通知操作が失敗した場合(<see cref="EVRNotificationError"/>)にスローされる例外です。
/// </summary>
public class VRNotificationException(string message, EVRNotificationError errorCode)
    : OpenVRSystemException<EVRNotificationError>(message, errorCode)
{
    /// <summary><paramref name="errorCode"/> に対応するメッセージを持つ例外を作成します。</summary>
    public VRNotificationException(EVRNotificationError errorCode)
        : this(GetMessage(errorCode), errorCode) { }

    private static string GetMessage(EVRNotificationError error) =>
        error switch
        {
            EVRNotificationError.InvalidNotificationId =>
                ExceptionMessages.VRNotificationException_InvalidNotificationId,
            EVRNotificationError.NotificationQueueFull =>
                ExceptionMessages.VRNotificationException_NotificationQueueFull,
            EVRNotificationError.InvalidOverlayHandle =>
                ExceptionMessages.VRNotificationException_InvalidOverlayHandle,
            EVRNotificationError.SystemWithUserValueAlreadyExists =>
                ExceptionMessages.VRNotificationException_SystemWithUserValueAlreadyExists,
            EVRNotificationError.ServiceUnavailable =>
                ExceptionMessages.VRNotificationException_ServiceUnavailable,
            _ => string.Format(ExceptionMessages.VRNotificationException_UnexpectedError, error),
        };

    /// <summary><paramref name="error"/> が失敗を示す場合に <see cref="VRNotificationException"/> をスローします。</summary>
    public static void ThrowIfError(EVRNotificationError error)
    {
        if (error == EVRNotificationError.OK)
            return;

        throw new VRNotificationException(error);
    }
}
