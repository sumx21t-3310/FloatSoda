using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Text.RegularExpressions;
using FloatSoda.Exceptions.Resources;
using FloatSoda.Geometrics;
using FloatSoda.Geometry;
using FloatSoda.RenderObjects.Layout;
using FloatSoda.Widgets.Paint;

namespace FloatSoda.Test.Exceptions.Resources;

public class ExceptionMessagesTest
{
    private static readonly ResourceManager Resources = new(
        typeof(ExceptionMessages).FullName!,
        typeof(ExceptionMessages).Assembly
    );

    [Theory]
    [InlineData("en-US", "The opacity must be a finite value between 0 and 1.")]
    [InlineData("ja-JP", "不透明度には0から1までの有限値を指定してください。")]
    [InlineData("de-DE", "不透明度には0から1までの有限値を指定してください。")]
    public void Opacity_範囲外の値_CurrentUICultureの言語のメッセージになる(
        string culture,
        string expected
    )
    {
        using var _ = new UICultureScope(culture);

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new Opacity { Value = 2 });

        Assert.StartsWith(expected, exception.Message);
    }

    [Theory]
    [InlineData("en-US", "The color code format is invalid: #12345")]
    [InlineData("ja-JP", "無効なカラーコード形式です: #12345")]
    public void Parse_無効なカラーコード_入力値を埋め込んだCurrentUICultureの言語のメッセージになる(
        string culture,
        string expected
    )
    {
        using var _ = new UICultureScope(culture);

        var exception = Assert.Throws<FormatException>(() => Color.Parse("#12345"));

        Assert.Equal(expected, exception.Message);
    }

    [Theory]
    [InlineData("en-US", Axis.Horizontal, "The maximum width of the parent")]
    [InlineData("en-US", Axis.Vertical, "The maximum height of the parent")]
    [InlineData("ja-JP", Axis.Horizontal, "FractionallySizedBoxで幅のfactor")]
    [InlineData("ja-JP", Axis.Vertical, "FractionallySizedBoxで高さのfactor")]
    public void Layout_FractionallySizedの親の最大寸法が無限_対象の軸をCurrentUICultureの言語で示す(
        string culture,
        Axis axis,
        string expected
    )
    {
        using var _ = new UICultureScope(culture);
        var box = new RenderFractionallySizedOverflowBox
        {
            WidthFactor = axis == Axis.Horizontal ? 0.5 : null,
            HeightFactor = axis == Axis.Vertical ? 0.5 : null,
        };

        var exception = Assert.Throws<InvalidOperationException>(() =>
            box.Layout(new BoxConstraints(MinWidth: 0))
        );

        Assert.StartsWith(expected, exception.Message);
    }

    [Fact]
    public void Resources_ニュートラルと英語サテライト_キーの集合が一致する()
    {
        var neutral = ReadResources(CultureInfo.InvariantCulture);
        var english = ReadResources(CultureInfo.GetCultureInfo("en"));

        Assert.NotEmpty(neutral);
        Assert.Equal(neutral.Keys.Order(), english.Keys.Order());
    }

    [Theory]
    [InlineData("")]
    [InlineData("en")]
    public void Resources_すべてのキー_空のメッセージを含まない(string culture)
    {
        var messages = ReadResources(CultureInfo.GetCultureInfo(culture));

        Assert.All(
            messages,
            message => Assert.False(string.IsNullOrWhiteSpace(message.Value), message.Key)
        );
    }

    [Fact]
    public void Resources_ニュートラルと英語サテライト_プレースホルダーが一致する()
    {
        var english = ReadResources(CultureInfo.GetCultureInfo("en"));

        Assert.All(
            ReadResources(CultureInfo.InvariantCulture),
            message =>
                Assert.Equal(
                    FindPlaceholders(message.Value),
                    FindPlaceholders(english[message.Key])
                )
        );
    }

    [Fact]
    public void ExceptionMessages_すべてのアクセサ_同名のキーのメッセージを返す()
    {
        using var _ = new UICultureScope("ja-JP");
        var expected = ReadResources(CultureInfo.InvariantCulture);
        var accessors = typeof(ExceptionMessages)
            .GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .ToDictionary(method =>
                method.IsSpecialName ? method.Name["get_".Length..] : method.Name
            );

        Assert.Equal(expected.Keys.Order(), accessors.Keys.Order());
        Assert.All(
            accessors,
            accessor =>
            {
                object?[] arguments = [.. accessor.Value.GetParameters().Select(p => p.Name)];
                Assert.Equal(
                    string.Format(expected[accessor.Key], arguments),
                    accessor.Value.Invoke(null, arguments)
                );
            }
        );
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("ja-JP")]
    public void Get_存在しないキー_例外を投げずにキー文字列を返す(string culture)
    {
        using var _ = new UICultureScope(culture);

        Assert.Equal("Missing_Key", ExceptionMessages.Get("Missing_Key"));
    }

    // 親カルチャへフォールバックさせず、そのカルチャのリソースだけを読む。
    private static Dictionary<string, string> ReadResources(CultureInfo culture)
    {
        var resourceSet = Resources.GetResourceSet(
            culture,
            createIfNotExists: true,
            tryParents: false
        );
        Assert.NotNull(resourceSet);
        return resourceSet
            .Cast<DictionaryEntry>()
            .ToDictionary(entry => (string)entry.Key, entry => (string)entry.Value!);
    }

    private static IEnumerable<string> FindPlaceholders(string message) =>
        Regex.Matches(message, @"\{\d+\}").Select(match => match.Value).Distinct().Order();

    private sealed class UICultureScope : IDisposable
    {
        private readonly CultureInfo _previous = CultureInfo.CurrentUICulture;

        public UICultureScope(string culture) =>
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);

        public void Dispose() => CultureInfo.CurrentUICulture = _previous;
    }
}
