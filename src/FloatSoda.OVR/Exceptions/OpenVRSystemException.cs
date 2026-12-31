namespace FloatSoda.OVR.Exceptions;

/// <summary>OpenVR のエラー列挙型に対応する例外の共通の基底クラスです。</summary>
/// <typeparam name="TError">OpenVR のエラー列挙型。</typeparam>
/// <param name="message">エラーの内容を説明するメッセージ。</param>
/// <param name="errorCode">OpenVR が返したエラーコード。</param>
public class OpenVRSystemException<TError>(string message, TError errorCode)
    : Exception($"{message} ({errorCode})")
    where TError : struct, Enum
{
    /// <summary>OpenVR が返したエラーコードを取得します。</summary>
    public TError ErrorCode { get; } = errorCode;
}
