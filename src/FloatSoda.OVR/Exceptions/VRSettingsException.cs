using FloatSoda.OVR.Exceptions.Resources;

namespace FloatSoda.OVR.Exceptions;

/// <summary>
/// OpenVR の設定操作が失敗した場合(<see cref="EVRSettingsError"/>)にスローされる例外です。
/// </summary>
public class VRSettingsException(string message, EVRSettingsError errorCode)
    : OpenVRSystemException<EVRSettingsError>(message, errorCode)
{
    /// <summary><paramref name="errorCode"/> に対応するメッセージを持つ例外を作成します。</summary>
    public VRSettingsException(EVRSettingsError errorCode)
        : this(GetMessage(errorCode), errorCode) { }

    private static string GetMessage(EVRSettingsError error) =>
        error switch
        {
            EVRSettingsError.None => ExceptionMessages.VRSettingsException_None,
            EVRSettingsError.IPCFailed => ExceptionMessages.VRSettingsException_IPCFailed,
            EVRSettingsError.WriteFailed => ExceptionMessages.VRSettingsException_WriteFailed,
            EVRSettingsError.ReadFailed => ExceptionMessages.VRSettingsException_ReadFailed,
            EVRSettingsError.JsonParseFailed =>
                ExceptionMessages.VRSettingsException_JsonParseFailed,
            EVRSettingsError.UnsetSettingHasNoDefault =>
                ExceptionMessages.VRSettingsException_UnsetSettingHasNoDefault,
            EVRSettingsError.AccessDenied => ExceptionMessages.VRSettingsException_AccessDenied,
            _ => string.Format(ExceptionMessages.VRSettingsException_UnexpectedError, error),
        };

    /// <summary><paramref name="error"/> が失敗を示す場合に <see cref="VRSettingsException"/> をスローします。</summary>
    public static void ThrowIfError(EVRSettingsError error)
    {
        if (error == EVRSettingsError.None)
            return;

        throw new VRSettingsException(error);
    }
}
