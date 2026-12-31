using FloatSoda.Engine.Abstractions.Input;

namespace FloatSoda.Testing;

/// <summary>
/// テストから生ポインターイベントを流し込む<see cref="IRawPointerSource"/>です。
/// 実機では<c>OverlayWindow.PointerSource</c>が担う、GLFWやOpenVRからの入力の代わりになります。
/// </summary>
/// <remarks>
/// <see cref="PointerController"/>に渡すと、実機と同じ変換(Add/Removeの合成、押下中のLeaveによるCancelの合成)を通せます。
/// <see cref="WidgetTester"/>も、ポインター入力の合成にこのクラスを使います。
/// </remarks>
public sealed class FakeRawPointerSource : IRawPointerSource
{
    /// <inheritdoc />
    public event Action<RawPointerEvent>? OnPointerEvent;

    /// <summary>
    /// 生ポインターイベントを1件、購読者へ通知します。
    /// </summary>
    /// <param name="rawEvent">通知する生ポインターイベント。</param>
    /// <remarks>
    /// 呼んだスレッドで、その場で通知します。<see cref="PointerController"/>はイベントをキューに積むだけなので、
    /// 変換したイベントを受け取るには<see cref="PointerController.Flush"/>を呼んでください。
    /// </remarks>
    public void Raise(RawPointerEvent rawEvent) => OnPointerEvent?.Invoke(rawEvent);

    /// <summary>何もしません。破棄が必要な資源を持たないためです。</summary>
    public void Dispose() { }
}
