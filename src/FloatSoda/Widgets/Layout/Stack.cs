using FloatSoda.Geometrics;
using FloatSoda.Rendering.Layers;
using FloatSoda.RenderObjects.Layout;

namespace FloatSoda.Widgets.Layout;

/// <summary>複数の子を同じ領域へ重ねて配置します。</summary>
/// <seealso cref="RenderStack"/>
public sealed record Stack : MultiChildRenderObjectWidget<RenderStack>
{
    /// <summary>非Positioned子と未指定軸のPositioned子を配置する基準位置を取得します。</summary>
    public Alignment Alignment { get; init; } = Alignment.TopLeft;

    /// <summary>非Positioned子へ渡す制約の方式を取得します。</summary>
    public StackFit Fit { get; init; } = StackFit.Loose;

    /// <summary>子が自身の領域からはみ出す場合の切り抜き方法を取得します。</summary>
    /// <value>既定値は<see cref="Clip.HardEdge"/>です。<see cref="Clip.None"/>の場合は、はみ出した部分も描画します。</value>
    /// <remarks>
    /// はみ出しの判定には、直接の子の位置とサイズだけを使用します。
    /// 子が自身のサイズの外側へ描画する内容や、孫のはみ出しは判定に含みません。
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">定義されていない値です。</exception>
    public Clip ClipBehavior
    {
        get;
        init
        {
            RenderFittedBox.ValidateClipBehavior(value, nameof(ClipBehavior));
            field = value;
        }
    } = Clip.HardEdge;

    /// <inheritdoc/>
    public override RenderStack CreateRenderObject() =>
        new()
        {
            Alignment = Alignment,
            Fit = Fit,
            ClipBehavior = ClipBehavior,
        };

    /// <inheritdoc/>
    public override void UpdateRenderObject(RenderStack renderObject)
    {
        renderObject.Alignment = Alignment;
        renderObject.Fit = Fit;
        renderObject.ClipBehavior = ClipBehavior;
    }
}
