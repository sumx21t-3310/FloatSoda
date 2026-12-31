using System.Globalization;
using System.Resources;

namespace FloatSoda.Exceptions.Resources;

/// <summary>
/// ExceptionMessages.resx(ニュートラル = 日本語)と ExceptionMessages.en.resx(英語サテライト)の
/// 例外メッセージを参照する、強い型付けアクセサです。
/// </summary>
/// <remarks>
/// 言語は<see cref="CultureInfo.CurrentUICulture"/>で決まります。
/// キーが見つからない場合は例外を投げず、キー文字列を返します。
/// </remarks>
internal static class ExceptionMessages
{
    private static readonly ResourceManager ResourceManager = new(
        "FloatSoda.Exceptions.Resources.ExceptionMessages",
        typeof(ExceptionMessages).Assembly
    );

    public static string IconData_InvalidCodePoint => Get("IconData_InvalidCodePoint");
    public static string FontProvider_EmptyFamilyName => Get("FontProvider_EmptyFamilyName");
    public static string FontProvider_EmptyPath => Get("FontProvider_EmptyPath");
    public static string FontResource_EmptyData => Get("FontResource_EmptyData");
    public static string FontResource_InvalidData => Get("FontResource_InvalidData");

    public static string FontResource_FamilyNotResolved(string? familyName) =>
        Format("FontResource_FamilyNotResolved", familyName);

    public static string ImageProvider_LoadReturnedNull(string providerName) =>
        Format("ImageProvider_LoadReturnedNull", providerName);

    public static string ImageProvider_DecodeFailed(string path) =>
        Format("ImageProvider_DecodeFailed", path);

    public static string WidgetBinding_NotInitialized => Get("WidgetBinding_NotInitialized");

    public static string FloatSodaApp_UnsupportedWindow(string windowName) =>
        Format("FloatSodaApp_UnsupportedWindow", windowName);

    public static string FloatSodaOptions_InvalidTargetFrameRate =>
        Get("FloatSodaOptions_InvalidTargetFrameRate");
    public static string BoxFit_Undefined => Get("BoxFit_Undefined");
    public static string Color_OpacityOutOfRange => Get("Color_OpacityOutOfRange");
    public static string Color_EmptyWebColor => Get("Color_EmptyWebColor");

    public static string Color_InvalidFormat(string webColor) =>
        Format("Color_InvalidFormat", webColor);

    public static string BorderSide_InvalidWidth => Get("BorderSide_InvalidWidth");
    public static string BorderRadius_InvalidRadius => Get("BorderRadius_InvalidRadius");
    public static string TextStyle_InvalidFontSize => Get("TextStyle_InvalidFontSize");
    public static string TextStyle_InvalidFontWeight => Get("TextStyle_InvalidFontWeight");
    public static string Positioned_OffsetNotFinite => Get("Positioned_OffsetNotFinite");
    public static string Alignment_NotFinite => Get("Alignment_NotFinite");
    public static string ClipBehavior_Undefined => Get("ClipBehavior_Undefined");
    public static string Axis_Undefined => Get("Axis_Undefined");
    public static string OverflowBoxFit_Undefined => Get("OverflowBoxFit_Undefined");
    public static string FlexFit_Undefined => Get("FlexFit_Undefined");
    public static string OverflowBox_InvalidMinimum => Get("OverflowBox_InvalidMinimum");
    public static string OverflowBox_InvalidMaximum => Get("OverflowBox_InvalidMaximum");
    public static string OverflowBox_MinimumExceedsMaximum =>
        Get("OverflowBox_MinimumExceedsMaximum");
    public static string OverflowBox_MaxFitRequiresFiniteConstraints =>
        Get("OverflowBox_MaxFitRequiresFiniteConstraints");
    public static string AspectRatio_Unconstrained => Get("AspectRatio_Unconstrained");
    public static string AspectRatio_InvalidValue => Get("AspectRatio_InvalidValue");
    public static string ConstraintsTransformBox_InvalidConstraints =>
        Get("ConstraintsTransformBox_InvalidConstraints");
    public static string Flex_NegativeFlex => Get("Flex_NegativeFlex");
    public static string Flex_NonPositiveFlex => Get("Flex_NonPositiveFlex");
    public static string Flex_MissingParentData => Get("Flex_MissingParentData");
    public static string Flex_UnboundedWidth => Get("Flex_UnboundedWidth");
    public static string Flex_UnboundedHeight => Get("Flex_UnboundedHeight");
    public static string FractionallySizedBox_UnboundedWidth =>
        Get("FractionallySizedBox_UnboundedWidth");
    public static string FractionallySizedBox_UnboundedHeight =>
        Get("FractionallySizedBox_UnboundedHeight");
    public static string FractionallySizedBox_WidthOverflow =>
        Get("FractionallySizedBox_WidthOverflow");
    public static string FractionallySizedBox_HeightOverflow =>
        Get("FractionallySizedBox_HeightOverflow");
    public static string FractionallySizedBox_InvalidFactor =>
        Get("FractionallySizedBox_InvalidFactor");
    public static string Align_InvalidFactor => Get("Align_InvalidFactor");
    public static string IndexedStack_NegativeIndex => Get("IndexedStack_NegativeIndex");
    public static string IndexedStack_IndexOutOfRange => Get("IndexedStack_IndexOutOfRange");
    public static string IntrinsicHeight_NotFinite => Get("IntrinsicHeight_NotFinite");
    public static string IntrinsicWidth_NotFinite => Get("IntrinsicWidth_NotFinite");
    public static string IntrinsicWidth_InvalidStep => Get("IntrinsicWidth_InvalidStep");
    public static string LimitedBox_InvalidMaximum => Get("LimitedBox_InvalidMaximum");
    public static string RotatedBox_QuarterTurnsNotNormalized =>
        Get("RotatedBox_QuarterTurnsNotNormalized");
    public static string SizedOverflowBox_InvalidSize => Get("SizedOverflowBox_InvalidSize");
    public static string Wrap_InvalidSpacing => Get("Wrap_InvalidSpacing");
    public static string Wrap_UndefinedValue => Get("Wrap_UndefinedValue");
    public static string Opacity_OutOfRange => Get("Opacity_OutOfRange");
    public static string Transform_MatrixNotFinite => Get("Transform_MatrixNotFinite");
    public static string Transform_OriginNotFinite => Get("Transform_OriginNotFinite");
    public static string RenderBox_InvalidIntrinsicInput => Get("RenderBox_InvalidIntrinsicInput");
    public static string RenderBox_InvalidDryLayoutConstraints =>
        Get("RenderBox_InvalidDryLayoutConstraints");

    public static string RenderBox_IntrinsicNotSupported(string typeName) =>
        Format("RenderBox_IntrinsicNotSupported", typeName);

    public static string RenderBox_DryLayoutRequiresRenderBoxChild(string typeName) =>
        Format("RenderBox_DryLayoutRequiresRenderBoxChild", typeName);

    public static string RenderBox_IntrinsicRequiresRenderBoxChild(string typeName) =>
        Format("RenderBox_IntrinsicRequiresRenderBoxChild", typeName);

    public static string MultiChildrenCollection_MoveUnknownChild =>
        Get("MultiChildrenCollection_MoveUnknownChild");
    public static string MultiChildrenCollection_MoveAfterItself =>
        Get("MultiChildrenCollection_MoveAfterItself");
    public static string MultiChildrenCollection_UnknownAfter =>
        Get("MultiChildrenCollection_UnknownAfter");
    public static string DefaultTextStyle_FallbackInTree => Get("DefaultTextStyle_FallbackInTree");
    public static string GestureDetector_MissingGestureBinding =>
        Get("GestureDetector_MissingGestureBinding");
    public static string Container_InvalidPadding => Get("Container_InvalidPadding");
    public static string Container_ColorAndDecoration => Get("Container_ColorAndDecoration");
    public static string Dimension_Invalid => Get("Dimension_Invalid");
    public static string Positioned_TooManyHorizontalValues =>
        Get("Positioned_TooManyHorizontalValues");
    public static string Positioned_TooManyVerticalValues =>
        Get("Positioned_TooManyVerticalValues");
    public static string ListenableBuilder_NotifiedFromAnotherThread =>
        Get("ListenableBuilder_NotifiedFromAnotherThread");
    public static string ServiceScope_NotFound => Get("ServiceScope_NotFound");
    public static string WindowWidget_NotFound => Get("WindowWidget_NotFound");
    public static string OverlayWindow_NotFound => Get("OverlayWindow_NotFound");
    public static string DesktopWindow_NotFound => Get("DesktopWindow_NotFound");

    internal static string Get(string key) =>
        ResourceManager.GetString(key, CultureInfo.CurrentUICulture) ?? key;

    private static string Format(string key, object? argument) =>
        string.Format(CultureInfo.CurrentCulture, Get(key), argument);
}
