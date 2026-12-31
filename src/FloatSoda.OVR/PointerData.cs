namespace FloatSoda.OVR;

/// <summary>オーバーレイの正規化テクスチャ座標で表したポインターイベントです。</summary>
/// <param name="X">水平方向のテクスチャ座標。</param>
/// <param name="Y">垂直方向のテクスチャ座標。</param>
/// <param name="Change">今回のポーリングで検出したポインターのフェーズ。</param>
public readonly record struct PointerData(float X, float Y, PointerChange Change);

/// <summary>ポインターの主ボタンがどう変化したかを表します。</summary>
public enum PointerChange
{
    /// <summary>今回のポーリングで主ボタンが離されました。</summary>
    Up,

    /// <summary>今回のポーリングで主ボタンが押されました。</summary>
    Down,

    /// <summary>ポインターがオーバーレイ上にあり、主ボタンの状態は変化していません。</summary>
    Hover,
}
