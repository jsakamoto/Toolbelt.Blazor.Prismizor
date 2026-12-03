using System.Text.RegularExpressions;

namespace Toolbelt.Blazor.Prismizor;

internal sealed class GrammarPattern(
    string pattern,
    RegexOptions options = RegexOptions.None,
    bool lookbehind = false,
    bool greedy = false,
    string[]? alias = null,
    Grammar? inside = null)
{
    private Regex? regex;

    // Created on first use so that patterns of unused tokens cost nothing at startup.
    internal Regex Regex => this.regex ??= this.Factory?.Invoke() ?? new Regex(this.Source, this.Options);

    // Set only when the language is built with PRISMIZOR_GENERATED_REGEX ([GeneratedRegex] methods).
    internal Func<Regex>? Factory { get; set; }

    internal string Source { get; } = pattern;

    internal RegexOptions Options { get; } = options;

    internal bool Lookbehind { get; } = lookbehind;

    internal bool Greedy { get; } = greedy;

    internal string[]? Alias { get; } = alias;

    internal Grammar? Inside { get; } = inside;
}
