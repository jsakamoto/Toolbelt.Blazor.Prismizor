using System.Collections.Concurrent;
using System.ComponentModel;

namespace Toolbelt.Blazor.Prismizor;

/// <summary>
/// The old way to register the languages that other languages look up by name, such as the code blocks of Markdown.
/// Use <see cref="Toolbelt.Blazor.Extensions.DependencyInjection.PrismizorServiceCollectionExtensions.AddPrismizorLanguageRegistry"/> instead.
/// </summary>
[Obsolete(ObsoleteMessage)]
[EditorBrowsable(EditorBrowsableState.Never)]
public static class PrismizorLanguageRegistry
{
    internal const string ObsoleteMessage =
        "This class will be removed in the next major version. " +
        "Register the languages with 'builder.Services.AddPrismizorLanguageRegistry(registry => registry.Register(PrismizorLanguages.CSharp, \"cs\"))' " +
        "of the 'Toolbelt.Blazor.Extensions.DependencyInjection' namespace instead. " +
        "To call PrismizorHighlighter.Highlight() directly, pass a registry made by 'new PrismizorLanguageRegistryBuilder().Register(...).Build()'.";

    private static readonly ConcurrentDictionary<string, Grammar> Grammars = new();

    /// <summary>
    /// Makes the given language available by its ID and by the given aliases.
    /// </summary>
    /// <param name="grammar">The grammar of the language, such as <see cref="PrismizorLanguages.CSharp"/>.</param>
    /// <param name="aliases">The other names of the language, such as "cs".</param>
    public static void Register(Grammar grammar, params string[] aliases)
    {
        ArgumentNullException.ThrowIfNull(grammar);
        ArgumentNullException.ThrowIfNull(aliases);

        if (grammar.Id is { } id) Grammars[id] = grammar;
        foreach (var alias in aliases)
        {
            Grammars[alias] = grammar;
        }
    }

    /// <summary>
    /// Removes all registered languages.
    /// </summary>
    public static void Clear() => Grammars.Clear();

    internal static bool TryGet(string id, out Grammar grammar) => Grammars.TryGetValue(id, out grammar!);
}
