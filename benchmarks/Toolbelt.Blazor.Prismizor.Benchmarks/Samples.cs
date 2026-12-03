namespace Toolbelt.Blazor.Prismizor.Benchmarks;

internal static class Samples
{
    internal static (string Code, Grammar Grammar) Get(string scenario) => scenario switch
    {
        "csharp" => (Read("sample.cs.txt"), PrismizorLanguages.CSharp),
        "html" => (Read("sample.html.txt"), PrismizorLanguages.Markup),
        _ => throw new ArgumentException($"Unknown scenario: {scenario}"),
    };

    private static string Read(string name) => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Samples", name));
}
