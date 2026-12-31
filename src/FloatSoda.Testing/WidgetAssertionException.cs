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
/// <item><description><see cref="WidgetTester.PumpUntilSettled(TimeSpan, TimeSpan)"/>で、上限の時間を過ぎても落ち着かないとき。</description></item>
/// </list>
/// </remarks>
/// <param name="message">失敗した理由を含むメッセージ。<see cref="Finder"/>を使う確かめでは、探した条件も含みます。</param>
public class WidgetAssertionException(string message) : Exception(message);
