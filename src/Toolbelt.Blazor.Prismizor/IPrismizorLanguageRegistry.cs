using System.Diagnostics.CodeAnalysis;

namespace Toolbelt.Blazor.Prismizor;

/// <summary>
/// Finds the languages that other languages look up by name while they are highlighted, such as the code blocks of Markdown.
/// It plays the role of <c>Prism.languages</c> in PrismJS. A language that is not registered is left plain, just as PrismJS
/// leaves the code block of a language that is not loaded.
/// </summary>
public interface IPrismizorLanguageRegistry
{
    /// <summary>
    /// Finds the language that has the given ID or alias.
    /// </summary>
    /// <param name="name">The ID of the language, such as "csharp", or one of its aliases, such as "cs".</param>
    /// <param name="grammar">The grammar of the language if it is found.</param>
    /// <returns><see langword="true"/> if the language is registered.</returns>
    bool TryGet(string name, [MaybeNullWhen(false)] out Grammar grammar);
}
