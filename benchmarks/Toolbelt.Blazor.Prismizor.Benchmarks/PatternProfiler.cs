using System.Collections;
using System.Diagnostics;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Toolbelt.Blazor.Prismizor.Benchmarks;

/// <summary>
/// Lists the patterns of a grammar that take the longest to scan the sample, with the class of their Regex.
/// </summary>
internal static class PatternProfiler
{
    private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

    internal static void Run(string scenario)
    {
        var (code, grammar) = Samples.Get(scenario);
        PrismizorHighlighter.Highlight(code, grammar);

        var regexes = new HashSet<Regex>();
        var visited = new HashSet<object>();
        Collect(grammar, regexes, visited);

        var results = new List<(double Ms, Regex Regex)>();
        foreach (var regex in regexes)
        {
            for (var i = 0; i < 30; i++) regex.Matches(code).Count.ToString();
            var sw = Stopwatch.StartNew();
            for (var i = 0; i < 20; i++) regex.Matches(code).Count.ToString();
            results.Add((sw.Elapsed.TotalMilliseconds / 20, regex));
        }

        var generated = regexes.Count(r => r.GetType() != typeof(Regex));
        Console.WriteLine($"{regexes.Count} regexes ({generated} generated), sum of scans = {results.Sum(r => r.Ms):F3} ms");
        foreach (var regex in regexes.Where(r => generated > 0 && r.GetType() == typeof(Regex)))
        {
            Console.WriteLine($"  not generated: {regex.ToString()[..Math.Min(80, regex.ToString().Length)]}");
        }
        foreach (var (ms, regex) in results.OrderByDescending(r => r.Ms).Take(5))
        {
            var source = regex.ToString();
            Console.WriteLine($"  {ms,8:F3} ms  {regex.GetType().Name,-20} {(source.Length > 90 ? source[..90] + "..." : source)}");
        }
    }

    // GrammarPattern and GrammarToken are internal, so they are reached by reflection.
    private static void Collect(object grammar, HashSet<Regex> regexes, HashSet<object> visited)
    {
        if (!visited.Add(grammar)) return;
        var tokens = (IEnumerable)grammar.GetType().GetProperty("Tokens", Instance)!.GetValue(grammar)!;
        foreach (var token in tokens)
        {
            foreach (var pattern in (IEnumerable)token.GetType().GetProperty("Patterns", Instance)!.GetValue(token)!)
            {
                regexes.Add((Regex)pattern.GetType().GetProperty("Regex", Instance)!.GetValue(pattern)!);
                if (pattern.GetType().GetProperty("Inside", Instance)!.GetValue(pattern) is { } inside) Collect(inside, regexes, visited);
            }
        }
    }
}
