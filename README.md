# Prismizor - A Port of Prism.js to Blazor [![NuGet Package](https://img.shields.io/nuget/v/Toolbelt.Blazor.Prismizor.svg)](https://www.nuget.org/packages/Toolbelt.Blazor.Prismizor/) [![unit tests](https://github.com/jsakamoto/Toolbelt.Blazor.Prismizor/actions/workflows/unit-tests.yml/badge.svg)](https://github.com/jsakamoto/Toolbelt.Blazor.Prismizor/actions/workflows/unit-tests.yml) [![Discord](https://img.shields.io/discord/798312431893348414?style=flat&logo=discord&logoColor=white&label=Blazor%20Community&labelColor=5865f2&color=gray)](https://discord.com/channels/798312431893348414/1202165955900473375)

## Summary

A syntax highlighting component for Blazor. It is a C# port of [Prism.js](https://prismjs.com/), so it has no JavaScript at all.

> **All the credit goes to Prism.js**  
> Prismizor is not an original work. The grammars of all the languages, the way the code is tokenized, the HTML that it makes, and the themes all come from [Prism.js](https://prismjs.com/). Every original idea in this package belongs to Prism.js. I only ported it to C#, because I wanted to use the power of Prism.js natively in the rendering lifecycle of Blazor and in server-side rendering.  
> My deepest thanks go to Lea Verou and [all the contributors of Prism.js](https://github.com/PrismJS/prism/graphs/contributors). Without their great work, this package would not exist.

```razor
<CodeBlock Code="@code" Language="@PrismizorLanguages.CSharp" />
```

- It works with Blazor Server, Blazor WebAssembly, and static SSR. The HTML is highlighted when the component is rendered, so even the first response from the server is already highlighted.
- It makes the same HTML as Prism.js 1.30.0. You can use the theme CSS files of Prism.js as they are.
- It supports all 288 languages of Prism.js, including the languages that embed other languages, such as PHP, Markdown, and JSX.
- It is small for Blazor WebAssembly. The languages that your app doesn't use are removed when you publish. For example, an app that uses only C# adds about 9 KB (Brotli compressed).

> **Note**  
> This library uses `new Regex(...)` with patterns that are given at run time. If your app already uses it, the library doesn't make your app bigger because of the regular expression engine.

Do you want to see how it looks before you install it? Open [Try it](https://jsakamoto.github.io/Toolbelt.Blazor.Prismizor/#try-it) on the demo site. You can pick a language and a theme, see the result highlighted right in your browser, and copy the code that makes the same result. When you are ready to use it in your own project, read on.

## Supported Blazor versions

This library supports ASP.NET Core Blazor version 8.0, 9.0, 10.0, and 11.0.

## How to install and use?

1. Add this package to your project like this.

```shell
dotnet add package Toolbelt.Blazor.Prismizor
```

2. Open the `Toolbelt.Blazor.Prismizor` namespace in the `_Imports.razor` file.

```razor
@* This is "_Imports.razor" *@
...
@using Toolbelt.Blazor.Prismizor
```

3. Add a link to a theme CSS file. The theme files of Prism.js are included in this package.

```html
<!-- This is "App.razor" or "index.html" -->
<link rel="stylesheet" href="_content/Toolbelt.Blazor.Prismizor/themes/prism.min.css" />
```

These themes are available. `prism`, `prism-coy`, `prism-dark`, `prism-funky`, `prism-okaidia`, `prism-solarizedlight`, `prism-tomorrow`, and `prism-twilight`. Each file name ends with `.min.css`. If you can't decide which one to use, you can compare them on the [Try it](https://jsakamoto.github.io/Toolbelt.Blazor.Prismizor/#try-it) page.

To switch the theme by the color scheme of the browser, use the `media` attribute.

```html
<link rel="stylesheet" href="_content/Toolbelt.Blazor.Prismizor/themes/prism.min.css" media="(prefers-color-scheme: light)" />
<link rel="stylesheet" href="_content/Toolbelt.Blazor.Prismizor/themes/prism-tomorrow.min.css" media="(prefers-color-scheme: dark)" />
```

4. Use the `CodeBlock` component, and give it the code and the language.

```razor
@code {
    private const string code = """
        var x = 1;
        Console.WriteLine(x);
        """;
}

<CodeBlock Code="@code" Language="@PrismizorLanguages.CSharp" />
```

The component makes a `<pre>` element that has a `<code>` element in it. Both have the `language-csharp` CSS class. If you add other attributes to the component, such as `class` or `id`, they go to the `<pre>` element.

## Languages

`PrismizorLanguages` has a property for each language, such as `CSharp`, `JavaScript`, `Markup` (HTML and XML), `Css`, and `Python`. The name is the Prism.js language ID in Pascal case. The ID is also in the `Id` property of the grammar. Prism.js aliases, such as `html`, `js`, and `md`, are not properties.

> **Warning**  
> Please don't make a dictionary that finds a language by its name in your app. It keeps every language that is in the dictionary, so the trimming can't remove them.

## Use the highlighter without the component

`PrismizorHighlighter.Highlight()` method returns the highlighted HTML as a string. It does the same thing as `Prism.highlight()` of Prism.js.

```csharp
var html = PrismizorHighlighter.Highlight("var x = 1;", PrismizorLanguages.CSharp);
```

To highlight the code blocks in Markdown with this method, make a language registry with `PrismizorLanguageRegistryBuilder`, and pass it as the third argument.

```csharp
var registry = new PrismizorLanguageRegistryBuilder()
    .Register(PrismizorLanguages.CSharp, "cs")
    .Register(PrismizorLanguages.JavaScript, "js")
    .Build();

var html = PrismizorHighlighter.Highlight(markdown, PrismizorLanguages.Markdown, registry);
```

## Code blocks in Markdown

Prism.js highlights the code blocks in Markdown with the languages that are loaded. This library does the same with the languages that you register. A code block of a language that is not registered stays plain text.

Register the languages with the `AddPrismizorLanguageRegistry()` extension method. The first argument of `Register()` is the language. The rest are the aliases that the code blocks can use, such as `cs` in `` ```cs ``. You can always use the Prism.js language ID, such as `csharp`, without giving it as an alias.

```csharp
// Program.cs
using Toolbelt.Blazor.Extensions.DependencyInjection;
using Toolbelt.Blazor.Prismizor;
...
builder.Services.AddPrismizorLanguageRegistry(registry =>
{
    registry.Register(PrismizorLanguages.CSharp, "cs");
    registry.Register(PrismizorLanguages.JavaScript, "js");
});
```

The `CodeBlock` component gets the registry from the services. If you don't call `AddPrismizorLanguageRegistry()`, the `CodeBlock` component still works, but the code blocks in Markdown stay plain text.

If your app uses prerendering or the Interactive Auto render mode, register the languages in both projects, the server project and the client project.

## Differences from Prism.js

- Prism.js changes the grammar of a language depending on the languages that are loaded. This library follows the state of `loadLanguages()` of Prism.js, which loads all languages. The plugins that change another language, such as `js-extras` and `jsdoc`, are not applied to the language they change.
- The plugin system of Prism.js is not supported. Plugins such as Line Numbers, Show Language, and Autoloader do not work with this library.
- The hooks of a language work only when you highlight that language.
- The word boundary `\b` and the space `\s` in the patterns follow .NET, so they may not work the same way as Prism.js for non-ASCII characters.

For the details, see [the design document](https://github.com/jsakamoto/Toolbelt.Blazor.Prismizor/blob/main/docs/design.md).

## Migrating from version 1.x

In version 1.x, you registered the languages for the code blocks in Markdown with the static `PrismizorLanguageRegistry` class. From version 2.0, register them as a service instead. The static class still works in version 2.x, but it is obsolete, and it will be removed in the next major version.

If your `Program.cs` has code like this,

```csharp
// Version 1.x
using Toolbelt.Blazor.Prismizor;
...
PrismizorLanguageRegistry.Register(PrismizorLanguages.CSharp, "cs");
PrismizorLanguageRegistry.Register(PrismizorLanguages.JavaScript, "js");
```

rewrite it like this.

```csharp
// Version 2.x
using Toolbelt.Blazor.Extensions.DependencyInjection;
using Toolbelt.Blazor.Prismizor;
...
builder.Services.AddPrismizorLanguageRegistry(registry =>
{
    registry.Register(PrismizorLanguages.CSharp, "cs");
    registry.Register(PrismizorLanguages.JavaScript, "js");
});
```

If you call `PrismizorHighlighter.Highlight()` directly and rely on the static class for the code blocks in Markdown, pass a registry to the method instead.

```csharp
// Version 1.x
PrismizorLanguageRegistry.Register(PrismizorLanguages.CSharp, "cs");
var html = PrismizorHighlighter.Highlight(markdown, PrismizorLanguages.Markdown);

// Version 2.x
var registry = new PrismizorLanguageRegistryBuilder()
    .Register(PrismizorLanguages.CSharp, "cs")
    .Build();
var html = PrismizorHighlighter.Highlight(markdown, PrismizorLanguages.Markdown, registry);
```

If you used `PrismizorLanguageRegistry.Clear()` to reset the languages between tests, you don't need it anymore. Make a new registry for each test instead.

## Release Notes

[Release notes](https://raw.githubusercontent.com/jsakamoto/Toolbelt.Blazor.Prismizor/main/RELEASE-NOTES.txt)

## License & Third Party Notices

- [MIT License](https://github.com/jsakamoto/Toolbelt.Blazor.Prismizor/blob/main/LICENSE)
- [Third party notices](https://github.com/jsakamoto/Toolbelt.Blazor.Prismizor/blob/main/src/Toolbelt.Blazor.Prismizor/THIRD-PARTY-NOTICES-PRISM.txt)
