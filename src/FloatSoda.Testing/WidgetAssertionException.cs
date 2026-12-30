namespace FloatSoda.Testing;

/// <summary>
/// <see cref="WidgetTester"/>での確かめが失敗したときに投げられる例外です。
/// </summary>
/// <remarks>
/// 次のときに投げます。
/// <list type="bullet">
/// <item><description>
/// <see cref="WidgetTester.Widget{T}"/>で、<see cref="Finder"/>の一致が0件のとき、2件以上のとき、一致した1件が求めた型でないとき。
/// </description></item>
/// <item><description><see cref="WidgetTester.PumpUntilSettled"/>で、上限の時間を過ぎても落ち着かないとき。</description></item>
/// </list>
/// </remarks>
/// <param name="type">取り出そうとしたWidgetの型。特定の型を求めない確かめでは<see cref="Widgets.Widget"/>です。</param>
/// <param name="message">探した条件と、失敗した理由を含むメッセージ。</param>
public class WidgetAssertionException(Type type, string message) : Exception(message);
