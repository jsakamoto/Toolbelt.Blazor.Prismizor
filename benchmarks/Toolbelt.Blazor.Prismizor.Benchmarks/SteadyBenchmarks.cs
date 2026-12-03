using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Toolchains.InProcess.Emit;

namespace Toolbelt.Blazor.Prismizor.Benchmarks;

/// <summary>
/// Measures repeated highlighting after the regular expressions are created and warmed up.
/// </summary>
// In process, because the variant to measure is chosen when the app is built (-p:PrismizorGeneratedRegex=true).
[Config(typeof(InProcessConfig))]
[MemoryDiagnoser]
public class SteadyBenchmarks
{
    private string csharpCode = "";

    private string htmlCode = "";

    /// <summary>
    /// Reads the sample code.
    /// </summary>
    [GlobalSetup]
    public void Setup()
    {
        this.csharpCode = Samples.Get("csharp").Code;
        this.htmlCode = Samples.Get("html").Code;
    }

    /// <summary>
    /// Highlights the C# sample.
    /// </summary>
    [Benchmark]
    public string CSharp() => PrismizorHighlighter.Highlight(this.csharpCode, PrismizorLanguages.CSharp);

    /// <summary>
    /// Highlights the HTML sample, which has CSS and JavaScript in it.
    /// </summary>
    [Benchmark]
    public string Html() => PrismizorHighlighter.Highlight(this.htmlCode, PrismizorLanguages.Markup);

    private sealed class InProcessConfig : ManualConfig
    {
        public InProcessConfig() => this.AddJob(Job.Default.WithToolchain(InProcessEmitToolchain.Instance));
    }
}
