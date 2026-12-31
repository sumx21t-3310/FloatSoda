using FloatSoda.Geometrics;
using FloatSoda.Geometry;
using FloatSoda.Rendering.Layers;
using FloatSoda.RenderObjects;
using FloatSoda.RenderObjects.Layout;
using FloatSoda.RenderObjects.Painting;
using FloatSoda.Widgets.Layout;
using SkiaSharp;

namespace FloatSoda.Test.RenderObjects;

public class RenderStackTest
{
    [Fact]
    public void PerformLayout_非Positioned子をAlignmentで配置する()
    {
        var child = Box(40, 20);
        var stack = new RenderStack { Alignment = Alignment.BottomRight, Children = { child } };

        stack.Layout(BoxConstraints.Tight(200, 100));

        Assert.Equal(new SKSize(200, 100), stack.Size);
        Assert.Equal(new SKSize(40, 20), child.Size);
        Assert.Equal(new Offset(160, 80), Assert.IsType<StackParentData>(child.ParentData).Offset);
    }

    [Fact]
    public void PerformLayout_FitExpandで非Positioned子をStack全体へ広げる()
    {
        var child = Box(40, 20);
        var stack = new RenderStack { Fit = StackFit.Expand, Children = { child } };

        stack.Layout(BoxConstraints.Tight(200, 100));

        Assert.Equal(new SKSize(200, 100), child.Size);
        Assert.Equal(Offset.Zero, Assert.IsType<StackParentData>(child.ParentData).Offset);
    }

    [Fact]
    public void PerformLayout_FitPassthroughで親の最小制約も子へ渡す()
    {
        var child = Box(40, 20);
        var stack = new RenderStack { Fit = StackFit.Passthrough, Children = { child } };

        stack.Layout(new BoxConstraints(80, 200, 60, 100));

        Assert.Equal(new SKSize(80, 60), child.Size);
        Assert.Equal(new SKSize(80, 60), stack.Size);
    }

    [Fact]
    public void PerformLayout_LeftRightとTopHeightからPositioned子を配置する()
    {
        var child = Box(10, 10);
        var stack = new RenderStack { Children = { child } };
        var parentData = Assert.IsType<StackParentData>(child.ParentData);
        parentData.Left = 10;
        parentData.Right = 20;
        parentData.Top = 5;
        parentData.Height = 30;

        stack.Layout(BoxConstraints.Tight(200, 100));

        Assert.Equal(new SKSize(170, 30), child.Size);
        Assert.Equal(new Offset(10, 5), parentData.Offset);
    }

    [Fact]
    public void PerformLayout_RightBottomと寸法からPositioned子を配置する()
    {
        var child = Box(10, 10);
        var stack = new RenderStack { Children = { child } };
        var parentData = Assert.IsType<StackParentData>(child.ParentData);
        parentData.Right = 15;
        parentData.Bottom = 10;
        parentData.Width = 50;
        parentData.Height = 20;

        stack.Layout(BoxConstraints.Tight(200, 100));

        Assert.Equal(new SKSize(50, 20), child.Size);
        Assert.Equal(new Offset(135, 70), parentData.Offset);
    }

    [Fact]
    public void PerformLayout_Positionedの未指定軸をAlignmentで配置する()
    {
        var child = Box(10, 10);
        var stack = new RenderStack { Alignment = Alignment.BottomRight, Children = { child } };
        var parentData = Assert.IsType<StackParentData>(child.ParentData);
        parentData.Left = 10;
        parentData.Width = 20;
        parentData.Height = 30;

        stack.Layout(BoxConstraints.Tight(200, 100));

        Assert.Equal(new Offset(10, 70), parentData.Offset);
    }

    [Fact]
    public void ApplyParentData_Positioned変更時に親をLayoutDirtyにする()
    {
        var child = Box(20, 20);
        var stack = new RenderStack { Children = { child } };
        var initial = new Positioned
        {
            Left = 10,
            Top = 5,
            Child = new SizedBox(),
        };
        initial.ApplyParentData(child);
        stack.Layout(BoxConstraints.Tight(100, 80));
        Assert.False(stack.NeedsLayout);

        var updated = initial with { Left = 30 };
        updated.ApplyParentData(child);

        Assert.True(stack.NeedsLayout);
        stack.Layout(BoxConstraints.Tight(100, 80));
        Assert.Equal(new Offset(30, 5), Assert.IsType<StackParentData>(child.ParentData).Offset);
    }

    [Fact]
    public void ApplyParentData_水平軸を3項目指定するとInvalidOperationExceptionを投げる()
    {
        var child = Box(20, 20);
        var stack = new RenderStack { Children = { child } };
        var positioned = new Positioned
        {
            Left = 0,
            Right = 0,
            Width = 20,
            Child = new SizedBox(),
        };

        Assert.Throws<InvalidOperationException>(() => positioned.ApplyParentData(child));
    }

    [Fact]
    public void ApplyParentData_幅が負ならArgumentOutOfRangeExceptionを投げる()
    {
        var child = Box(20, 20);
        var stack = new RenderStack { Children = { child } };
        var positioned = new Positioned { Width = -1, Child = new SizedBox() };

        Assert.Throws<ArgumentOutOfRangeException>(() => positioned.ApplyParentData(child));
    }

    [Theory]
    [InlineData(null, Clip.HardEdge)]
    [InlineData(Clip.HardEdge, Clip.HardEdge)]
    [InlineData(Clip.Antialias, Clip.Antialias)]
    public void Paint_Positioned子がはみ出す_指定した方法のクリップレイヤーを積む(
        Clip? clipBehavior,
        Clip expected
    )
    {
        var stack = OverflowingStack();
        if (clipBehavior is { } value)
            stack.ClipBehavior = value;
        stack.Layout(BoxConstraints.Tight(100, 80));

        var layer = Assert.IsType<ClipRectLayer>(Assert.Single(PaintLayers(stack, new(10, 20))));

        Assert.Equal(expected, layer.ClipBehavior);
        Assert.Equal(SKRect.Create(10, 20, 100, 80), layer.ClipRect);
    }

    [Fact]
    public void Paint_ClipNoneで子がはみ出す_クリップレイヤーを積まない()
    {
        var stack = OverflowingStack();
        stack.ClipBehavior = Clip.None;
        stack.Layout(BoxConstraints.Tight(100, 80));

        Assert.IsType<PictureLayer>(Assert.Single(PaintLayers(stack)));
        Assert.Null(stack.Layer);
    }

    [Theory]
    [InlineData(-1, 0, true)]
    [InlineData(0, -1, true)]
    [InlineData(81, 0, true)]
    [InlineData(0, 61, true)]
    [InlineData(0, 0, false)]
    [InlineData(80, 60, false)]
    public void Paint_Positioned子が各辺をまたぐか接する_またぐときだけクリップレイヤーを積む(
        double left,
        double top,
        bool clipped
    )
    {
        var stack = StackWithPositioned(left, top);
        stack.Layout(BoxConstraints.Tight(100, 80));

        Assert.Equal(clipped, Assert.Single(PaintLayers(stack)) is ClipRectLayer);
    }

    [Fact]
    public void Paint_子サイズの丸めで端をわずかに超える_クリップレイヤーを積まない()
    {
        var child = PaintedBox(10, 10);
        var stack = new RenderStack { Children = { child } };
        var parentData = Assert.IsType<StackParentData>(child.ParentData);
        parentData.Left = 20.2;
        parentData.Right = 0;
        parentData.Top = 0;
        stack.Layout(BoxConstraints.Tight(200, 80));
        // 前提の確認: 幅がfloatへ丸められ、右端がStackの幅をわずかに超える。
        Assert.True(20.2 + child.Size.Width > stack.Size.Width);

        Assert.IsType<PictureLayer>(Assert.Single(PaintLayers(stack)));
    }

    [Fact]
    public void Paint_子がない_クリップレイヤーを積まない()
    {
        var stack = new RenderStack();
        stack.Layout(BoxConstraints.Tight(100, 80));

        Assert.Empty(PaintLayers(stack));
    }

    [Fact]
    public void Paint_はみ出しの有無が変わる_クリップレイヤーを付け外しする()
    {
        var stack = OverflowingStack();
        stack.Layout(BoxConstraints.Tight(100, 80));
        Assert.IsType<ClipRectLayer>(Assert.Single(PaintLayers(stack)));

        stack.Layout(BoxConstraints.Tight(300, 300));
        Assert.IsType<PictureLayer>(Assert.Single(PaintLayers(stack)));
        Assert.Null(stack.Layer);

        stack.Layout(BoxConstraints.Tight(100, 80));
        Assert.IsType<ClipRectLayer>(Assert.Single(PaintLayers(stack)));
    }

    [Fact]
    public void Paint_はみ出したまま再描画_クリップレイヤーを再利用して内容を重複させない()
    {
        var stack = OverflowingStack();
        stack.Layout(BoxConstraints.Tight(100, 80));
        var first = Assert.IsType<ClipRectLayer>(Assert.Single(PaintLayers(stack)));

        var second = Assert.IsType<ClipRectLayer>(Assert.Single(PaintLayers(stack)));

        Assert.Same(first, second);
        Assert.Single(second.Children);
    }

    [Fact]
    public void ClipBehavior_値を変更_LayoutDirtyにせずPaintDirtyにする()
    {
        var stack = OverflowingStack();
        stack.Layout(BoxConstraints.Tight(100, 80));
        stack.NeedsPaint = false;

        stack.ClipBehavior = Clip.HardEdge;
        Assert.False(stack.NeedsPaint);

        stack.ClipBehavior = Clip.None;
        Assert.True(stack.NeedsPaint);
        Assert.False(stack.NeedsLayout);
    }

    [Fact]
    public void ClipBehavior_未定義の値_ArgumentOutOfRangeExceptionを投げる()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new RenderStack { ClipBehavior = (Clip)99 }
        );
    }

    private static RenderStack OverflowingStack() => StackWithPositioned(90, 70);

    private static RenderStack StackWithPositioned(double left, double top)
    {
        var child = PaintedBox(20, 20);
        var stack = new RenderStack { Children = { child } };
        var parentData = Assert.IsType<StackParentData>(child.ParentData);
        parentData.Left = left;
        parentData.Top = top;
        return stack;
    }

    private static List<ILayer> PaintLayers(RenderStack stack, Offset offset = default)
    {
        var root = new TransformLayer();
        var context = new PaintingContext(root, SKRect.Create(400, 400));
        stack.Paint(context, offset);
        context.StopRecordingIfNeeded();
        return root.Children;
    }

    private static RenderColoredBox PaintedBox(double width, double height) =>
        new() { Color = new Color(255, 0, 0), Child = Box(width, height) };

    private static RenderConstrainedBox Box(double width, double height) =>
        new() { AdditionalConstraints = BoxConstraints.Tight(width, height) };
}
