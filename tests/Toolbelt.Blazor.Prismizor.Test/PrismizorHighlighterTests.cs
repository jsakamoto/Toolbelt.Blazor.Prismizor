using System.Reflection;
using Toolbelt;

namespace Toolbelt.Blazor.Prismizor.Test;

public class PrismizorHighlighterTests
{
    // Every language of the library, found by reflection so that the tests cover the languages that are added later.
    internal static readonly Dictionary<string, Grammar> GrammarsById = typeof(PrismizorLanguages)
        .GetProperties(BindingFlags.Public | BindingFlags.Static)
        .Where(property => property.PropertyType == typeof(Grammar))
        .Select(property => (Grammar)property.GetValue(null)!)
        .ToDictionary(grammar => grammar.Id!);

    // The same as PrismJS after loadLanguages(), which loads every language.
    internal static readonly IPrismizorLanguageRegistry AllLanguagesRegistry = GrammarsById.Values
        .Aggregate(new PrismizorLanguageRegistryBuilder(), (builder, grammar) => builder.Register(grammar))
        .Build();

    private static IEnumerable<TestCaseData> Fixtures()
    {
        var solutionDir = FileIO.FindContainerDirToAncestor("*.slnx");
        var fixturesDir = Path.Combine(solutionDir, "tests", "Toolbelt.Blazor.Prismizor.Test", "Fixtures");
        return Directory.GetFiles(fixturesDir, "*.txt", SearchOption.AllDirectories)
            .Order()
            .Select(path => new TestCaseData(path).SetArgDisplayNames($"{Path.GetFileName(Path.GetDirectoryName(path))}/{Path.GetFileName(path)}"));
    }

    [TestCaseSource(nameof(Fixtures))]
    public void Highlight_MatchesPrismJs(string inputPath)
    {
        // ReadAllText keeps the line endings, which matters for the CRLF fixture.
        var code = File.ReadAllText(inputPath);
        var expected = File.ReadAllText(Path.ChangeExtension(inputPath, ".expected.html"));
        var languageId = Path.GetFileName(Path.GetDirectoryName(inputPath))!;
        var grammar = GrammarsById[languageId];

        // PrismJS highlights the code blocks of Markdown with the languages that are loaded, and the fixtures load all.
        var html = PrismizorHighlighter.Highlight(code, grammar, AllLanguagesRegistry);

        html.Is(expected);
    }

    [Test]
    public void Highlight_EmptyCode()
    {
        PrismizorHighlighter.Highlight("", PrismizorLanguages.CSharp).Is("");
    }

    [Test]
    public void Highlight_Plain_OnlyEncodesTheCode()
    {
        // The same as "plain" of prism-core.js, which has no tokens.
        PrismizorHighlighter.Highlight("<b>int x = 1; // & \"str\"</b>", PrismizorLanguages.Plain)
            .Is("&lt;b>int x = 1; // &amp; \"str\"&lt;/b>");
        PrismizorLanguages.Plain.Id.Is("plain");
    }

    [Test]
    public void Highlight_EncodesPlainText()
    {
        PrismizorHighlighter.Highlight("a < b & c > d", PrismizorLanguages.Css).Is("a &lt; b &amp; c > d");
    }

    [Test]
    public void Highlight_Markdown_LeavesCodeBlockPlain_WhenTheLanguageIsNotRegistered()
    {
        var html = PrismizorHighlighter.Highlight("```csharp\nvar x = 1;\n```\n", PrismizorLanguages.Markdown);

        html.Is(
            "<span class=\"token code\"><span class=\"token punctuation\">```</span><span class=\"token code-language\">csharp</span>\n" +
            "<span class=\"token code-block language-csharp\">var x = 1;</span>\n" +
            "<span class=\"token punctuation\">```</span></span>\n");
    }

    [Test]
    public void Highlight_Markdown_HighlightsCodeBlock_WhenTheLanguageIsRegistered()
    {
        var registry = new PrismizorLanguageRegistryBuilder().Register(PrismizorLanguages.CSharp).Build();

        var html = PrismizorHighlighter.Highlight("```csharp\nvar x = 1;\n```\n", PrismizorLanguages.Markdown, registry);

        html.Contains("<span class=\"token keyword\">var</span>").IsTrue();
    }

    [Test]
    public void Highlight_Markdown_FindsRegisteredLanguageByAlias()
    {
        var registry = new PrismizorLanguageRegistryBuilder().Register(PrismizorLanguages.CSharp, "cs").Build();

        var html = PrismizorHighlighter.Highlight("```cs\nvar x = 1;\n```\n", PrismizorLanguages.Markdown, registry);

        html.Contains("<span class=\"token keyword\">var</span>").IsTrue();
    }

    [Test]
    public void Highlight_Markdown_LeavesCodeBlockPlain_WhenAnotherLanguageIsRegistered()
    {
        var registry = new PrismizorLanguageRegistryBuilder().Register(PrismizorLanguages.JavaScript).Build();

        var html = PrismizorHighlighter.Highlight("```csharp\nvar x = 1;\n```\n", PrismizorLanguages.Markdown, registry);

        html.Contains("<span class=\"token code-block language-csharp\">var x = 1;</span>").IsTrue();
    }

    [Test]
    public void Highlight_Markdown_FindsLanguageInObsoleteStaticRegistry()
    {
#pragma warning disable CS0618
        PrismizorLanguageRegistry.Register(PrismizorLanguages.CSharp, "cs");
        try
        {
            // The static registry is still searched when no registry is passed, until the next major version.
            var html = PrismizorHighlighter.Highlight("```cs\nvar x = 1;\n```\n", PrismizorLanguages.Markdown);

            html.Contains("<span class=\"token keyword\">var</span>").IsTrue();
        }
        finally
        {
            PrismizorLanguageRegistry.Clear();
        }
#pragma warning restore CS0618
    }

    [Test]
    public void RegistryBuilder_Build_IsNotChangedByLaterRegistrations()
    {
        var builder = new PrismizorLanguageRegistryBuilder().Register(PrismizorLanguages.CSharp, "cs");
        var registry = builder.Build();
        builder.Register(PrismizorLanguages.JavaScript, "js");

        registry.TryGet("csharp", out var byId).IsTrue();
        byId.IsSameReferenceAs(PrismizorLanguages.CSharp);
        registry.TryGet("cs", out var byAlias).IsTrue();
        byAlias.IsSameReferenceAs(PrismizorLanguages.CSharp);
        registry.TryGet("js", out _).IsFalse();
    }

    [Test]
    public void Highlight_Liquid_DoesNotKeepTheRawStateOfThePreviousCall()
    {
        const string code = "{{ a }} {% endraw %}{{ b }}";
        var first = PrismizorHighlighter.Highlight(code, PrismizorLanguages.Liquid);

        // An unclosed raw tag leaves the state inside raw mode. The next call has to start outside of it.
        PrismizorHighlighter.Highlight("{% raw %}{{ a }}", PrismizorLanguages.Liquid);
        var second = PrismizorHighlighter.Highlight(code, PrismizorLanguages.Liquid);

        second.Is(first);
    }
}
