using FloatSoda.Engine.Abstractions.Input;
using FloatSoda.Geometry;

namespace FloatSoda.Testing;

/// <summary>
/// 押下中のポインター1本を、テストから手動で動かします。
/// Flutterの<c>TestGesture</c>に相当します。
/// </summary>
/// <remarks>
/// <para>
/// インスタンスは<see cref="WidgetTester.StartGesture"/>で作ります。作った時点で、ポインターはオーバーレイに入り、ボタンを押した状態です。
/// <see cref="Up"/>か<see cref="Leave"/>を呼ぶと操作が終わり、以後のメソッドは<see cref="InvalidOperationException"/>を投げます。
/// </para>
/// <para>
/// 各メソッドは、生ポインターイベントを実機と同じ<see cref="PointerController"/>へ流し、その場でウィジェットへ配送します。
/// フレームは回さないので、<c>SetState</c>の結果を画面に反映するには<see cref="WidgetTester.Pump()"/>を呼んでください。
/// </para>
/// </remarks>
/// <seealso cref="WidgetTester.StartGesture"/>
public sealed class TestPointer
{
    private readonly WidgetTester _tester;

    /// <summary>直近にポインターを置いた位置。<see cref="Up"/>はこの位置でボタンを離します。</summary>
    private Offset _position;

    /// <summary><see cref="Up"/>か<see cref="Leave"/>を呼んで、操作が終わったかどうか。</summary>
    private bool _ended;

    /// <summary>押下済みのポインターを表すインスタンスを初期化します。</summary>
    /// <param name="tester">生ポインターイベントを流し込むtester。</param>
    /// <param name="position">ボタンを押した位置。</param>
    internal TestPointer(WidgetTester tester, Offset position)
    {
        _tester = tester;
        _position = position;
    }

    /// <summary>
    /// ボタンを押したまま、ポインターを<paramref name="position"/>へ動かします。
    /// </summary>
    /// <param name="position">移動先。オーバーレイのローカル座標(ピクセル、原点は左上)。</param>
    /// <returns>イベントの配送が終わると完了するタスク。現在の実装では、完了済みのタスクを返します。</returns>
    /// <exception cref="InvalidOperationException"><see cref="Up"/>か<see cref="Leave"/>のあとに呼んだとき。</exception>
    /// <exception cref="ObjectDisposedException">作成元のtesterを破棄したあとに呼んだとき。</exception>
    /// <remarks>移動のイベントは、押した位置でヒットしたウィジェットへ届きます(ポインターキャプチャ)。</remarks>
    public Task MoveTo(Offset position)
    {
        // 挙動:
        // 1. 終わった操作ならInvalidOperationException、testerが破棄済みならObjectDisposedExceptionを投げる。
        // 2. 配送前に移動先を記録する。移動コールバックが例外を投げても、続くUpが最後の移動先で離すため。
        // 3. RawPointerKind.Moveを流す。PointerControllerは押下中なのでPointerEventPhase.Moveにする。
        ThrowIfEnded();
        _position = position;
        _tester.RaisePointerEvents(new RawPointerEvent(RawPointerKind.Move, position));
        return Task.CompletedTask;
    }

    /// <summary>
    /// 直近の位置でボタンを離し、操作を終えます。
    /// </summary>
    /// <returns>イベントの配送が終わると完了するタスク。現在の実装では、完了済みのタスクを返します。</returns>
    /// <exception cref="InvalidOperationException"><see cref="Up"/>か<see cref="Leave"/>のあとに呼んだとき。</exception>
    /// <exception cref="ObjectDisposedException">作成元のtesterを破棄したあとに呼んだとき。</exception>
    /// <remarks>離したあとも、ポインターはオーバーレイの上に残ります。ホバーの状態は、離した位置のまま続きます。</remarks>
    public Task Up()
    {
        // 挙動:
        // 1. 終わった操作ならInvalidOperationException、testerが破棄済みならObjectDisposedExceptionを投げる。
        // 2. 直近の位置でRawPointerKind.ButtonUpを流す。
        // 3. 操作を終えたことをtesterへ伝える。以後、testerのTapAtなどを使える。
        ThrowIfEnded();
        _tester.RaisePointerEvents(new RawPointerEvent(RawPointerKind.ButtonUp, _position));
        End(pointerInside: true);
        return Task.CompletedTask;
    }

    /// <summary>
    /// ボタンを押したまま、ポインターをオーバーレイの外へ出し、操作を終えます。
    /// VRで、押下中にレーザーがオーバーレイの枠外へ抜けたときの動きです。
    /// </summary>
    /// <param name="position">枠外へ出たときの位置。オーバーレイのローカル座標(ピクセル、原点は左上)。</param>
    /// <returns>イベントの配送が終わると完了するタスク。現在の実装では、完了済みのタスクを返します。</returns>
    /// <exception cref="InvalidOperationException"><see cref="Up"/>か<see cref="Leave"/>のあとに呼んだとき。</exception>
    /// <exception cref="ObjectDisposedException">作成元のtesterを破棄したあとに呼んだとき。</exception>
    /// <remarks>
    /// 実機と同じく、押下中のウィジェットには<c>Cancel</c>が、ホバー中の領域には<c>Exit</c>が届きます。<c>OnTap</c>は発火しません。
    /// Flutterの<c>TestGesture</c>には、この操作に当たるメソッドがありません。
    /// </remarks>
    public Task Leave(Offset position)
    {
        // 挙動:
        // 1. 終わった操作ならInvalidOperationException、testerが破棄済みならObjectDisposedExceptionを投げる。
        // 2. RawPointerKind.Leaveを流す。PointerControllerが、押下中なのでCancelを、続けてRemoveを合成する。
        // 3. 操作を終えたことと、ポインターが枠外にいることをtesterへ伝える。
        ThrowIfEnded();
        _tester.RaisePointerEvents(new RawPointerEvent(RawPointerKind.Leave, position));
        End(pointerInside: false);
        return Task.CompletedTask;
    }

    /// <summary>すでに<see cref="Up"/>か<see cref="Leave"/>で操作を終えているときに<see cref="InvalidOperationException"/>を投げます。</summary>
    private void ThrowIfEnded()
    {
        if (_ended)
        {
            throw new InvalidOperationException(
                "この TestPointer の操作は Up か Leave で終わっています。続けて操作するには、WidgetTester.StartGesture で新しく作ってください。"
            );
        }
    }

    /// <summary>このポインターの操作終了を記録し、作成元の<see cref="WidgetTester"/>へ通知します。</summary>
    /// <param name="pointerInside">終了後にポインターがオーバーレイの上に残るなら<see langword="true"/>。</param>
    private void End(bool pointerInside)
    {
        _ended = true;
        _tester.EndGesture(this, pointerInside);
    }
}
