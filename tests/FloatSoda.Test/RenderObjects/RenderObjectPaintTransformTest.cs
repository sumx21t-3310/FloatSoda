using System.Numerics;
using FloatSoda.Core;
using FloatSoda.Geometrics;
using FloatSoda.Geometry;
using FloatSoda.Gesture;
using FloatSoda.RenderObjects;
using FloatSoda.RenderObjects.Layout;
using FloatSoda.RenderObjects.Painting;
using SkiaSharp;

namespace FloatSoda.Test.RenderObjects;

public class RenderObjectPaintTransformTest
{
    private const float Tolerance = 1e-3f;

    private static RenderView BuildAndLayout(RenderBox child, SKSize? fixedSize = null)
    {
        var view = new RenderView { FixedSize = fixedSize, Child = child };
        var pipeline = new RenderPipeline { OnNeedVisualUpdate = () => { }, RenderView = view };
        view.PrepareInitialFrame();
        pipeline.FlushLayout();
        return view;
    }

    private static RenderColoredBox BuildHitTarget(float width, float height) =>
        new()
        {
            Child = new RenderConstrainedBox
            {
                AdditionalConstraints = BoxConstraints.Tight(width, height),
            },
        };

    private static Vector2 TransformPoint(Matrix3x2 matrix, float x, float y) =>
        Vector2.Transform(new Vector2(x, y), matrix);

    private static void AssertVectorEqual(Vector2 expected, Vector2 actual)
    {
        Assert.InRange(MathF.Abs(expected.X - actual.X), 0f, Tolerance);
        Assert.InRange(MathF.Abs(expected.Y - actual.Y), 0f, Tolerance);
    }

    private static void AssertMatrixEqual(Matrix3x2 expected, Matrix3x2 actual)
    {
        Assert.InRange(MathF.Abs(expected.M11 - actual.M11), 0f, Tolerance);
        Assert.InRange(MathF.Abs(expected.M12 - actual.M12), 0f, Tolerance);
        Assert.InRange(MathF.Abs(expected.M21 - actual.M21), 0f, Tolerance);
        Assert.InRange(MathF.Abs(expected.M22 - actual.M22), 0f, Tolerance);
        Assert.InRange(MathF.Abs(expected.M31 - actual.M31), 0f, Tolerance);
        Assert.InRange(MathF.Abs(expected.M32 - actual.M32), 0f, Tolerance);
    }

    [Fact]
    public void GetTransformTo_PaddingとStackとAlignの入れ子_平行移動が正しく合成される()
    {
        var target = BuildHitTarget(40, 20);
        var align = new RenderPositionedBox { Alignment = Alignment.BottomRight, Child = target };
        var sizedBox = new RenderConstrainedBox
        {
            AdditionalConstraints = BoxConstraints.Tight(100, 80),
            Child = align,
        };
        var stack = new RenderStack { Children = { sizedBox } };
        var stackData = (StackParentData)sizedBox.ParentData!;
        stackData.Left = 30;
        stackData.Top = 25;

        var padding = new RenderPadding
        {
            Padding = new EdgeInsets(Left: 12, Top: 8),
            Child = stack,
        };
        BuildAndLayout(padding, new SKSize(300, 300));

        // Padding(12, 8) + Stack(30, 25) + Align.BottomRight(100-40=60, 80-20=60) = (102, 93)
        var toRoot = target.GetTransformTo(null);
        AssertVectorEqual(new Vector2(102, 93), TransformPoint(toRoot, 0, 0));
        AssertVectorEqual(new Vector2(122, 103), TransformPoint(toRoot, 20, 10));

        // Stack を祖先に指定した場合は Padding 分を含まない: (30+60, 25+60) = (90, 85)
        var toStack = target.GetTransformTo(stack);
        AssertVectorEqual(new Vector2(90, 85), TransformPoint(toStack, 0, 0));
    }

    [Fact]
    public void GetTransformTo_RenderConstraintsTransformBoxとFlexの入れ子_平行移動が正しく合成される()
    {
        var target = BuildHitTarget(50, 30);
        var constraintsTransformBox = new RenderConstraintsTransformBox
        {
            ConstraintsTransform = _ => BoxConstraints.Unbounded,
            Alignment = Alignment.Center,
            Child = target,
        };
        var sizedWrapper = new RenderConstrainedBox
        {
            AdditionalConstraints = BoxConstraints.Tight(110, 70),
            Child = constraintsTransformBox,
        };
        var flex = new RenderFlex
        {
            Direction = Axis.Horizontal,
            CrossAxisAlignment = CrossAxisAlignment.Start,
            Children =
            {
                new RenderConstrainedBox { AdditionalConstraints = BoxConstraints.Tight(40, 20) },
                sizedWrapper,
            },
        };
        BuildAndLayout(flex, new SKSize(300, 200));

        // Flex 2番目の子 offset = (40, 0) + ConstraintsTransformBox Center((110-50)/2=30, (70-30)/2=20) = (70, 20)
        var matrix = target.GetTransformTo(null);
        AssertVectorEqual(new Vector2(70, 20), TransformPoint(matrix, 0, 0));
    }

    [Fact]
    public void GetTransformTo_RenderTransformの回転スケール平行移動_有効変換が正しく合成される()
    {
        var target = BuildHitTarget(40, 20);
        var transformMatrix =
            Matrix3x2.CreateScale(2f, 3f)
            * Matrix3x2.CreateRotation(MathF.PI / 2f)
            * Matrix3x2.CreateTranslation(100, 50);
        var transform = new RenderTransform { Transform = transformMatrix, Child = target };
        BuildAndLayout(transform, new SKSize(400, 400));

        var actual = target.GetTransformTo(null);
        AssertMatrixEqual(transformMatrix, actual);
        // (10, 5) -> Scale(20, 15) -> Rot90(-15, 20) -> Translate(85, 70)
        AssertVectorEqual(new Vector2(85, 70), TransformPoint(actual, 10, 5));
    }

    [Fact]
    public void GetTransformTo_RenderTransformのOriginとAlignment指定_ピボット基準の変換が合成される()
    {
        var target = BuildHitTarget(40, 20);
        var transform = new RenderTransform
        {
            Transform = Matrix3x2.CreateScale(2f, 2f),
            Alignment = Alignment.Center,
            Origin = new Offset(5, -5),
            Child = target,
        };
        BuildAndLayout(transform, new SKSize(40, 20));

        // pivot = center(20, 10) + origin(5, -5) = (25, 5)
        // pivot 自身は不動、(0, 0) -> (-25, -5) * 2 + (25, 5) = (-25, -5)
        var actual = target.GetTransformTo(null);
        AssertVectorEqual(new Vector2(25, 5), TransformPoint(actual, 25, 5));
        AssertVectorEqual(new Vector2(-25, -5), TransformPoint(actual, 0, 0));
    }

    [Fact]
    public void GetTransformTo_RenderTransformのTransformHitTestsがfalseでも_描画変換が合成される()
    {
        var target = BuildHitTarget(40, 20);
        var translation = Matrix3x2.CreateTranslation(35, 15);
        var transform = new RenderTransform
        {
            Transform = translation,
            TransformHitTests = false,
            Child = target,
        };
        BuildAndLayout(transform, new SKSize(200, 200));

        var actual = target.GetTransformTo(null);
        AssertMatrixEqual(translation, actual);
    }

    [Fact]
    public void GetTransformTo_PaddingとTransformの内外の順序違い_行ベクトル乗算順が正しい()
    {
        // ケース1: Transform(Scale 2) の中に Padding(10, 20)
        var innerTarget = BuildHitTarget(30, 10);
        var transformOuter = new RenderTransform
        {
            Transform = Matrix3x2.CreateScale(2f, 2f),
            Child = new RenderPadding
            {
                Padding = new EdgeInsets(Left: 10, Top: 20),
                Child = innerTarget,
            },
        };
        BuildAndLayout(transformOuter, new SKSize(200, 200));

        // (0, 0) -> Padding(10, 20) -> Scale(20, 40)
        AssertVectorEqual(
            new Vector2(20, 40),
            TransformPoint(innerTarget.GetTransformTo(null), 0, 0)
        );

        // ケース2: Padding(10, 20) の中に Transform(Scale 2)
        var outerTarget = BuildHitTarget(30, 10);
        var paddingOuter = new RenderPadding
        {
            Padding = new EdgeInsets(Left: 10, Top: 20),
            Child = new RenderTransform
            {
                Transform = Matrix3x2.CreateScale(2f, 2f),
                Child = outerTarget,
            },
        };
        BuildAndLayout(paddingOuter, new SKSize(200, 200));

        // (5, 3) -> Scale(10, 6) -> Padding(20, 26)
        AssertVectorEqual(
            new Vector2(20, 26),
            TransformPoint(outerTarget.GetTransformTo(null), 5, 3)
        );
    }

    [Theory]
    [InlineData(0, 10f, 5f, 10f, 5f)]
    [InlineData(1, 10f, 5f, 35f, 10f)]
    [InlineData(2, 10f, 5f, 90f, 35f)]
    [InlineData(3, 10f, 5f, 5f, 90f)]
    public void GetTransformTo_RenderRotatedBoxのQuarterTurnsごと_90度単位の回転と移動が合成される(
        int quarterTurns,
        float localX,
        float localY,
        float expectedX,
        float expectedY
    )
    {
        var target = BuildHitTarget(100, 40);
        var rotated = new RenderRotatedBox { QuarterTurns = quarterTurns, Child = target };
        BuildAndLayout(rotated);

        var actual = target.GetTransformTo(null);
        AssertVectorEqual(
            new Vector2(expectedX, expectedY),
            TransformPoint(actual, localX, localY)
        );
    }

    [Fact]
    public void GetTransformTo_RenderFittedBoxのContainとAlignment_拡大縮小と配置が合成される()
    {
        // 子サイズ 50x25 を 200x200 へ Contain + Center -> 拡大率4で 200x100、Yオフセット50
        var target = BuildHitTarget(50, 25);
        var fitted = new RenderFittedBox
        {
            Fit = BoxFit.Contain,
            Alignment = Alignment.Center,
            Child = target,
        };
        BuildAndLayout(fitted, new SKSize(200, 200));

        var actual = target.GetTransformTo(null);
        AssertVectorEqual(new Vector2(0, 50), TransformPoint(actual, 0, 0));
        AssertVectorEqual(new Vector2(100, 100), TransformPoint(actual, 25, 12.5f));
        AssertVectorEqual(new Vector2(200, 150), TransformPoint(actual, 50, 25));
    }

    [Fact]
    public void GetTransformTo_RenderFittedBoxのFill_軸ごとの拡大率が合成される()
    {
        var target = BuildHitTarget(50, 25);
        var fitted = new RenderFittedBox { Fit = BoxFit.Fill, Child = target };
        BuildAndLayout(fitted, new SKSize(150, 100));

        var actual = target.GetTransformTo(null);
        // scaleX = 3, scaleY = 4
        AssertVectorEqual(new Vector2(30, 40), TransformPoint(actual, 10, 10));
    }

    [Fact]
    public void ApplyPaintTransform_RenderFittedBox自身または子がゼロサイズ_ゼロ行列になる()
    {
        var zeroChild = BuildHitTarget(0, 0);
        var fittedWithZeroChild = new RenderFittedBox { Child = zeroChild };
        BuildAndLayout(fittedWithZeroChild, new SKSize(100, 100));

        var transform1 = Matrix3x2.Identity;
        fittedWithZeroChild.ApplyPaintTransform(zeroChild, ref transform1);
        Assert.Equal(default, transform1);

        var nonZeroChild = BuildHitTarget(50, 50);
        var zeroFitted = new RenderFittedBox { Child = nonZeroChild };
        BuildAndLayout(zeroFitted, new SKSize(0, 0));

        var transform2 = Matrix3x2.Identity;
        zeroFitted.ApplyPaintTransform(nonZeroChild, ref transform2);
        Assert.Equal(default, transform2);
    }

    [Fact]
    public void GetTransformTo_ancestorに自身を指定_単位行列を返す()
    {
        var target = BuildHitTarget(40, 20);
        var padding = new RenderPadding { Padding = EdgeInsets.All(15), Child = target };
        BuildAndLayout(padding, new SKSize(200, 200));

        Assert.Equal(Matrix3x2.Identity, target.GetTransformTo(target));
        Assert.Equal(Matrix3x2.Identity, padding.GetTransformTo(padding));
    }

    [Fact]
    public void GetTransformTo_兄弟ノードや子孫ノードを指定_共通祖先を経由した変換を返す()
    {
        var childA = BuildHitTarget(20, 20);
        var childB = BuildHitTarget(20, 20);

        var branchA = new RenderTransform
        {
            Transform = Matrix3x2.CreateScale(2f, 2f),
            Child = childA,
        };
        var branchB = new RenderPadding
        {
            Padding = new EdgeInsets(Left: 10, Top: 30),
            Child = childB,
        };
        var stack = new RenderStack { Children = { branchA, branchB } };
        BuildAndLayout(stack, new SKSize(200, 200));

        // childA(5, 10) -> stack(10, 20) -> childB(0, -10)
        var aToB = childA.GetTransformTo(childB);
        AssertVectorEqual(new Vector2(0, -10), TransformPoint(aToB, 5, 10));

        // 逆方向: childB(0, -10) -> stack(10, 20) -> childA(5, 10)
        var bToA = childB.GetTransformTo(childA);
        AssertVectorEqual(new Vector2(5, 10), TransformPoint(bToA, 0, -10));
        AssertMatrixEqual(Matrix3x2.Identity, aToB * bToA);

        // 親から子孫への変換: stack(10, 20) -> childA(5, 10)
        var stackToA = stack.GetTransformTo(childA);
        AssertVectorEqual(new Vector2(5, 10), TransformPoint(stackToA, 10, 20));
    }

    [Fact]
    public void GetTransformTo_共通祖先から目標までの変換が特異行列_ゼロ行列を返す()
    {
        var childA = BuildHitTarget(20, 20);
        var childB = BuildHitTarget(20, 20);

        var branchA = new RenderPadding { Padding = EdgeInsets.All(10), Child = childA };
        var branchB = new RenderTransform
        {
            Transform = Matrix3x2.CreateScale(0f, 0f),
            Child = childB,
        };
        var stack = new RenderStack { Children = { branchA, branchB } };
        BuildAndLayout(stack, new SKSize(200, 200));

        Assert.Equal(default, childA.GetTransformTo(childB));
    }

    [Fact]
    public void GetTransformTo_別ツリーのノードを指定_ArgumentExceptionを投げる()
    {
        var target1 = BuildHitTarget(20, 20);
        var target2 = BuildHitTarget(20, 20);
        BuildAndLayout(target1, new SKSize(100, 100));
        BuildAndLayout(target2, new SKSize(100, 100));

        Assert.Throws<ArgumentException>(() => target1.GetTransformTo(target2));
    }

    [Fact]
    public void ApplyPaintTransform_childがnull_ArgumentNullExceptionを投げ変換を変更しない()
    {
        var padding = new RenderPadding { Padding = EdgeInsets.All(10) };
        var original = Matrix3x2.CreateTranslation(5, 6);
        var matrix = original;

        Assert.Throws<ArgumentNullException>(() => padding.ApplyPaintTransform(null!, ref matrix));
        Assert.Equal(original, matrix);
    }

    [Fact]
    public void ApplyPaintTransform_childが直接の子ではない_ArgumentExceptionを投げ変換を変更しない()
    {
        var padding = new RenderPadding { Padding = EdgeInsets.All(10) };
        var unrelated = BuildHitTarget(20, 20);
        var original = Matrix3x2.CreateTranslation(5, 6);
        var matrix = original;

        Assert.Throws<ArgumentException>(() => padding.ApplyPaintTransform(unrelated, ref matrix));
        Assert.Equal(original, matrix);
    }

    [Fact]
    public void ApplyPaintTransform_RenderBoxの子のParentDataがBoxParentDataではない_InvalidOperationExceptionを投げる()
    {
        var child = BuildHitTarget(20, 20);
        var box = new NonBoxParentDataRenderBox { Child = child };
        var matrix = Matrix3x2.Identity;

        Assert.Throws<InvalidOperationException>(() => box.ApplyPaintTransform(child, ref matrix));
    }

    [Fact]
    public void GetTransformTo_PaddingとStackとTransform回転の複合ツリー_得たグローバル座標でヒットテストが同じ要素に当たる()
    {
        var target = BuildHitTarget(60, 40);
        var transform = new RenderTransform
        {
            Transform = Matrix3x2.CreateRotation(MathF.PI / 4f) * Matrix3x2.CreateScale(1.5f, 1.5f),
            Alignment = Alignment.Center,
            Child = target,
        };
        var stack = new RenderStack { Children = { transform } };
        var stackData = (StackParentData)transform.ParentData!;
        stackData.Left = 80;
        stackData.Top = 60;

        var padding = new RenderPadding
        {
            Padding = new EdgeInsets(Left: 20, Top: 30),
            Child = stack,
        };
        var view = BuildAndLayout(padding, new SKSize(400, 400));

        var toGlobal = target.GetTransformTo(null);
        var globalCenter = TransformPoint(
            toGlobal,
            target.Size.Width / 2f,
            target.Size.Height / 2f
        );

        var hitResult = new HitTestResult();
        view.HitTest(hitResult, new Offset(globalCenter.X, globalCenter.Y));

        Assert.Contains(hitResult.Path, entry => ReferenceEquals(entry.Target, target));
    }

    [Fact]
    public void GetTransformTo_RotatedBoxとFittedBoxを含む複合ツリー_得たグローバル座標でヒットテストが同じ要素に当たる()
    {
        var target = BuildHitTarget(80, 40);
        var rotated = new RenderRotatedBox { QuarterTurns = 1, Child = target };
        var fitted = new RenderFittedBox
        {
            Fit = BoxFit.Contain,
            Alignment = Alignment.BottomRight,
            Child = rotated,
        };
        var padding = new RenderPadding
        {
            Padding = new EdgeInsets(Left: 25, Top: 15),
            Child = fitted,
        };
        var view = BuildAndLayout(padding, new SKSize(300, 300));

        var toGlobal = target.GetTransformTo(null);
        // 中心と内側の非対称な点の両方でヒットテスト往復を確認
        var globalPoints = new[]
        {
            TransformPoint(toGlobal, target.Size.Width / 2f, target.Size.Height / 2f),
            TransformPoint(toGlobal, 10f, 5f),
            TransformPoint(toGlobal, 70f, 35f),
        };

        foreach (var point in globalPoints)
        {
            var hitResult = new HitTestResult();
            view.HitTest(hitResult, new Offset(point.X, point.Y));
            Assert.Contains(hitResult.Path, entry => ReferenceEquals(entry.Target, target));
        }
    }

    private sealed class DummyParentData : IParentData;

    private sealed class NonBoxParentDataRenderBox : RenderBox
    {
        private readonly SingleChildContainer<RenderBox> _child;

        public NonBoxParentDataRenderBox() => _child = new SingleChildContainer<RenderBox>(this);

        public RenderBox? Child
        {
            get => _child.Child;
            set => _child.Child = value;
        }

        public override void SetupParentData(RenderObject child) =>
            child.ParentData = new DummyParentData();

        public override void PerformLayout() => Size = Constraints.Smallest;

        public override void Paint(PaintingContext context, Offset offset) { }
    }
}
