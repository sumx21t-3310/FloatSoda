using FloatSoda.OVR.Exceptions.Resources;

namespace FloatSoda.OVR.Exceptions;

/// <summary>
/// OpenVR のコンポジター操作が失敗した場合(<see cref="EVRCompositorError"/>)にスローされる例外です。
/// </summary>
public class VRCompositorException(string message, EVRCompositorError errorCode)
    : OpenVRSystemException<EVRCompositorError>(message, errorCode)
{
    /// <summary><paramref name="error"/> に対応するメッセージを持つ例外を作成します。</summary>
    public VRCompositorException(EVRCompositorError error)
        : this(GetMessage(error), error) { }

    private static string GetMessage(EVRCompositorError error) =>
        error switch
        {
            EVRCompositorError.RequestFailed =>
                ExceptionMessages.VRCompositorException_RequestFailed,
            EVRCompositorError.IncompatibleVersion =>
                ExceptionMessages.VRCompositorException_IncompatibleVersion,
            EVRCompositorError.DoNotHaveFocus =>
                ExceptionMessages.VRCompositorException_DoNotHaveFocus,
            EVRCompositorError.InvalidTexture =>
                ExceptionMessages.VRCompositorException_InvalidTexture,
            EVRCompositorError.IsNotSceneApplication =>
                ExceptionMessages.VRCompositorException_IsNotSceneApplication,
            EVRCompositorError.TextureIsOnWrongDevice =>
                ExceptionMessages.VRCompositorException_TextureIsOnWrongDevice,
            EVRCompositorError.TextureUsesUnsupportedFormat =>
                ExceptionMessages.VRCompositorException_TextureUsesUnsupportedFormat,
            EVRCompositorError.SharedTexturesNotSupported =>
                ExceptionMessages.VRCompositorException_SharedTexturesNotSupported,
            EVRCompositorError.IndexOutOfRange =>
                ExceptionMessages.VRCompositorException_IndexOutOfRange,
            EVRCompositorError.AlreadySubmitted =>
                ExceptionMessages.VRCompositorException_AlreadySubmitted,
            EVRCompositorError.InvalidBounds =>
                ExceptionMessages.VRCompositorException_InvalidBounds,
            EVRCompositorError.AlreadySet => ExceptionMessages.VRCompositorException_AlreadySet,
            _ => string.Format(ExceptionMessages.VRCompositorException_UnexpectedError, error),
        };

    /// <summary><paramref name="error"/> が失敗を示す場合に <see cref="VRCompositorException"/> をスローします。</summary>
    public static void ThrowIfError(EVRCompositorError error)
    {
        if (error == EVRCompositorError.None)
            return;

        throw new VRCompositorException(error);
    }
}
