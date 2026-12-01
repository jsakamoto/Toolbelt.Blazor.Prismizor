using System.Diagnostics.CodeAnalysis;

namespace Toolbelt.Blazor.Prismizor;

/// <summary>
/// Collects the languages, and makes an <see cref="IPrismizorLanguageRegistry"/> that finds them by name.
/// </summary>
public sealed class PrismizorLanguageRegistryBuilder
{
    private readonly Dictionary<string, Grammar> grammars = [];

    /// <summary>
    /// Makes the given language available by its ID and by the given aliases.
    /// </summary>
    /// <param name="grammar">The grammar of the language, such as <see cref="PrismizorLanguages.CSharp"/>.</param>
    /// <param name="aliases">The other names of the language, such as "cs".</param>
    /// <returns>This builder, so that you can chain the calls.</returns>
    public PrismizorLanguageRegistryBuilder Register(Grammar grammar, params string[] aliases)
    {
        ArgumentNullException.ThrowIfNull(grammar);
        ArgumentNullException.ThrowIfNull(aliases);

        if (grammar.Id is { } id) this.grammars[id] = grammar;
        foreach (var alias in aliases)
        {
            this.grammars[alias] = grammar;
        }
        return this;
    }

    /// <summary>
    /// Makes a registry that has the languages registered so far. Languages registered after this call are not in it.
    /// </summary>
    public IPrismizorLanguageRegistry Build() => new LanguageRegistry(new(this.grammars));

    // It is never changed after it is built, so it can be shared by threads without locks.
    private sealed class LanguageRegistry(Dictionary<string, Grammar> grammars) : IPrismizorLanguageRegistry
    {
        public bool TryGet(string name, [MaybeNullWhen(false)] out Grammar grammar) => grammars.TryGetValue(name, out grammar);
    }
}
