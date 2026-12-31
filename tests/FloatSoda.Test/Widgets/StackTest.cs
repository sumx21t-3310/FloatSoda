using FloatSoda.Core;
using FloatSoda.Elements;
using FloatSoda.Geometrics;
using FloatSoda.Geometry;
using FloatSoda.Rendering;
using FloatSoda.Rendering.Layers;
using FloatSoda.RenderObjects;
using FloatSoda.RenderObjects.Layout;
using FloatSoda.Testing;
using FloatSoda.Widgets;
using FloatSoda.Widgets.Layout;
using FloatSoda.Widgets.Paint;
using SkiaSharp;

namespace FloatSoda.Test.Widgets;

public class StackTest
{
    [Fact]
    public void WidgetUpdate_Positioned変更後にレイアウト結果を更新する()
    {
        var owner = new BuildOwner(() => { });
        var view = new RenderView();
        var pipeline = new RenderPipeline { OnNeedVisualUpdate = () => { }, RenderView = view };
        view.PrepareInitialFrame();

        var root = Attach(10, view, owner, null);
        pipeline.FlushLayout();
        var stack = GetStack(view);
        var child = Assert.Single(stack.Children);
        Assert.Equal(new Offset(10, 5), Assert.IsType<StackParentData>(child.ParentData).Offset);

        root = Attach(40, view, owner, root);
        owner.BuildScope();
        pipeline.FlushLayout();

        stack = GetStack(view);
        child = Assert.Single(stack.Children);
        Assert.Equal(new Offset(40, 5), Assert.IsType<StackParentData>(child.ParentData).Offset);
    }

    [Fact]
    public void UpdateRenderObject_AlignmentとFitを反映してLayoutDirtyにする()
    {
        var renderObject = new Stack
        {
            Alignment = Alignment.TopLeft,
            Fit = StackFit.Loose,
        }.CreateRenderObject();
        renderObject.Layout(BoxConstraints.Tight(100, 80));
        Assert.False(renderObject.NeedsLayout);

        new Stack { Alignment = Alignment.BottomRight, Fit = StackFit.Expand }.UpdateRenderObject(
            renderObject
        );

        Assert.Equal(Alignment.BottomRight, renderObject.Alignment);
        Assert.Equal(StackFit.Expand, renderObject.Fit);
        Assert.True(renderObject.NeedsLayout);
    }

    [Fact]
    public void ClipBehavior_既定_子が範囲を超えた部分を切り取る()
    {
        using var bitmap = Render(OverflowingStack());

        Assert.Equal(SKColors.Red, bitmap.GetPixel(35, 20));
        Assert.Equal(0, bitmap.GetPixel(45, 20).Alpha);
    }

    [Fact]
    public void ClipBehavior_None_子が範囲を超えた部分も描画する()
    {
        using var bitmap = Render(OverflowingStack() with { ClipBehavior = Clip.None });

        Assert.Equal(SKColors.Red, bitmap.GetPixel(35, 20));
        Assert.Equal(SKColors.Red, bitmap.GetPixel(45, 20));
    }

    [Fact]
    public void ClipBehavior_孫だけがはみ出す_切り取らない()
    {
        var stack = new Stack
        {
            Children =
            [
                new Positioned
                {
                    Left = 0,
                    Top = 0,
                    Width = 40,
                    Height = 40,
                    Child = OverflowingStack() with { ClipBehavior = Clip.None },
                },
            ],
        };

        using var bitmap = Render(stack);

        Assert.Equal(SKColors.Red, bitmap.GetPixel(45, 20));
    }

    [Fact]
    public void ClipBehavior_未定義の値_ArgumentOutOfRangeExceptionを投げる()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Stack { ClipBehavior = (Clip)99 });
    }

    [Fact]
    public void WidgetUpdate_ClipBehaviorだけ変更_再レイアウトせず描画結果を更新する()
    {
        var owner = new BuildOwner(() => { });
        var view = new RenderView(80, 40) { FixedSize = new SKSize(80, 40) };
        var pipeline = new RenderPipeline { OnNeedVisualUpdate = () => { }, RenderView = view };
        view.PrepareInitialFrame();
        var root = AttachWidget(Place(OverflowingStack()), view, owner, null);
        pipeline.FlushLayout();
        pipeline.FlushPaint();
        Assert.Equal(0, PixelOutside(view).Alpha);

        AttachWidget(
            Place(OverflowingStack() with { ClipBehavior = Clip.None }),
            view,
            owner,
            root
        );
        owner.BuildScope();
        Assert.Empty(pipeline.NodesNeedingLayout);
        pipeline.FlushPaint();
        Assert.Equal(SKColors.Red, PixelOutside(view));

        AttachWidget(Place(OverflowingStack()), view, owner, root);
        owner.BuildScope();
        pipeline.FlushPaint();
        Assert.Equal(0, PixelOutside(view).Alpha);
    }

    private static Stack OverflowingStack() =>
        new()
        {
            Children =
            [
                new Positioned
                {
                    Left = 30,
                    Top = 10,
                    Width = 20,
                    Height = 20,
                    Child = new ColoredBox { Color = new Color(255, 0, 0) },
                },
            ],
        };

    /// <summary>幅80の領域の左端へ、幅40の枠に入れたStackを置く。</summary>
    private static Widget Place(Stack stack) =>
        new Align
        {
            Alignment = Alignment.TopLeft,
            Child = new SizedBox
            {
                Width = 40,
                Height = 40,
                Child = stack,
            },
        };

    private static SKBitmap Render(Stack stack) =>
        new WidgetBitmapRenderer().Render(Place(stack), new SKSizeI(80, 40));

    private static SKColor PixelOutside(RenderView view)
    {
        using var bitmap = new LayerBitmapRenderer().Render(
            view.Layer!.Clone(),
            new SKSizeI(80, 40)
        );
        return bitmap.GetPixel(45, 20);
    }

    private static RenderObjectToWidgetElement<RenderView> AttachWidget(
        Widget widget,
        RenderView view,
        BuildOwner owner,
        RenderObjectToWidgetElement<RenderView>? element
    ) =>
        new RenderObjectToWidgetAdapter { Container = view, Child = widget }.AttachToRenderTree(
            owner,
            element
        );

    private static RenderObjectToWidgetElement<RenderView> Attach(
        double left,
        RenderView view,
        BuildOwner owner,
        RenderObjectToWidgetElement<RenderView>? element
    )
    {
        return new RenderObjectToWidgetAdapter
        {
            Container = view,
            Child = new SizedBox
            {
                Width = 200,
                Height = 100,
                Child = new Stack
                {
                    Children =
                    [
                        new Positioned
                        {
                            Left = left,
                            Top = 5,
                            Width = 30,
                            Height = 20,
                            Child = new SizedBox(),
                        },
                    ],
                },
            },
        }.AttachToRenderTree(owner, element);
    }

    private static RenderStack GetStack(RenderView view)
    {
        var constrainedBox = Assert.IsType<RenderConstrainedBox>(view.Child);
        return Assert.IsType<RenderStack>(constrainedBox.Child);
    }
}
