using FloatSoda.OVR.Exceptions.Resources;

namespace FloatSoda.OVR.Exceptions;

/// <summary>
/// OpenVR のオーバーレイ操作が失敗した場合(<see cref="EVROverlayError"/>)にスローされる例外です。
/// </summary>
public class VROverlayException(string message, EVROverlayError errorCode)
    : OpenVRSystemException<EVROverlayError>(message, errorCode)
{
    /// <summary><paramref name="errorCode"/> に対応するメッセージを持つ例外を作成します。</summary>
    public VROverlayException(EVROverlayError errorCode)
        : this(GetMessage(errorCode), errorCode) { }

    private static string GetMessage(EVROverlayError error)
    {
        return error switch
        {
            EVROverlayError.UnknownOverlay => ExceptionMessages.VROverlayException_UnknownOverlay,
            EVROverlayError.InvalidHandle => ExceptionMessages.VROverlayException_InvalidHandle,
            EVROverlayError.PermissionDenied =>
                ExceptionMessages.VROverlayException_PermissionDenied,
            EVROverlayError.OverlayLimitExceeded =>
                ExceptionMessages.VROverlayException_OverlayLimitExceeded,
            EVROverlayError.WrongVisibilityType =>
                ExceptionMessages.VROverlayException_WrongVisibilityType,
            EVROverlayError.KeyTooLong => ExceptionMessages.VROverlayException_KeyTooLong,
            EVROverlayError.NameTooLong => ExceptionMessages.VROverlayException_NameTooLong,
            EVROverlayError.KeyInUse => ExceptionMessages.VROverlayException_KeyInUse,
            EVROverlayError.WrongTransformType =>
                ExceptionMessages.VROverlayException_WrongTransformType,
            EVROverlayError.InvalidTrackedDevice =>
                ExceptionMessages.VROverlayException_InvalidTrackedDevice,
            EVROverlayError.InvalidParameter =>
                ExceptionMessages.VROverlayException_InvalidParameter,
            EVROverlayError.ThumbnailCantBeDestroyed =>
                ExceptionMessages.VROverlayException_ThumbnailCantBeDestroyed,
            EVROverlayError.ArrayTooSmall => ExceptionMessages.VROverlayException_ArrayTooSmall,
            EVROverlayError.RequestFailed => ExceptionMessages.VROverlayException_RequestFailed,
            EVROverlayError.InvalidTexture => ExceptionMessages.VROverlayException_InvalidTexture,
            EVROverlayError.UnableToLoadFile =>
                ExceptionMessages.VROverlayException_UnableToLoadFile,
            EVROverlayError.KeyboardAlreadyInUse =>
                ExceptionMessages.VROverlayException_KeyboardAlreadyInUse,
            EVROverlayError.NoNeighbor => ExceptionMessages.VROverlayException_NoNeighbor,
            EVROverlayError.TooManyMaskPrimitives =>
                ExceptionMessages.VROverlayException_TooManyMaskPrimitives,
            EVROverlayError.BadMaskPrimitive =>
                ExceptionMessages.VROverlayException_BadMaskPrimitive,
            EVROverlayError.TextureAlreadyLocked =>
                ExceptionMessages.VROverlayException_TextureAlreadyLocked,
            EVROverlayError.TextureLockCapacityReached =>
                ExceptionMessages.VROverlayException_TextureLockCapacityReached,
            EVROverlayError.TextureNotLocked =>
                ExceptionMessages.VROverlayException_TextureNotLocked,
            _ => string.Format(ExceptionMessages.VROverlayException_UnexpectedError, error),
        };
    }

    /// <summary><paramref name="error"/> が失敗を示す場合に <see cref="VROverlayException"/> をスローします。</summary>
    public static void ThrowIfError(EVROverlayError error)
    {
        if (error == EVROverlayError.None)
            return;

        throw new VROverlayException(error);
    }

    /// <summary><paramref name="handle"/> が無効なオーバーレイハンドルの場合に <see cref="VROverlayException"/> をスローします。</summary>
    public static void ThrowIfInvalidHandle(ulong handle)
    {
        if (handle == OpenVR.k_ulOverlayHandleInvalid)
            throw new VROverlayException(EVROverlayError.InvalidHandle);
    }
}
