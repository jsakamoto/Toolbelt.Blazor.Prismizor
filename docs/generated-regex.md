# Why Prismizor does not use `[GeneratedRegex]`

People sometimes ask for a version of Prismizor that uses the Regex source generator (`[GeneratedRegex]`), especially for Blazor Server. I built a prototype and measured it on 2026-12-04. This page explains the result.

## Conclusion

Prismizor keeps the patterns as strings and creates them with `new Regex` at the first use. The source-generated version is not worth it, even for Blazor Server, for these reasons.

- **The first call gets much slower** unless the app is published with ReadyToRun. The generated matching code is large, and the JIT compiler has to compile it at the first call. For C#, the first call took 270 ms instead of 23 ms.
- **With ReadyToRun, the first call is not faster.** It was the same as the string version, or a little slower.
- **Repeated calls get faster only for some languages.** HTML (with CSS and JavaScript) was about 3.3 times faster. C# was not faster at all.
- **The dll gets much bigger.** Five grammars added 0.74 MB. Prismizor has 289 grammars with 6,830 patterns, so the generated version of all languages would be tens of MB. This is a rough estimate, not a measurement.
- **Native AOT is not a reason here.** Blazor Server does not support Native AOT ([ASP.NET Core support for Native AOT](https://learn.microsoft.com/aspnet/core/fundamentals/native-aot)). Also, `new Regex` works in Native AOT apps. It runs on the Regex interpreter there.

## How Prismizor uses regular expressions

- The generated language classes (`Languages/*.g.cs`) keep each pattern as a string.
- `GrammarPattern.Regex` calls `new Regex(pattern, options)` the first time the pattern is used. It does not use `RegexOptions.Compiled`, so the pattern runs on the Regex interpreter.
- Nothing happens at app startup. Each pattern pays for parsing once, at its first use.
- This design keeps the library small for Blazor WebAssembly. An app that already uses `new Regex` gets no extra Regex engine code.

## The prototype

The code is in the [`experiment/generated-regex`](https://github.com/jsakamoto/Toolbelt.Blazor.Prismizor/tree/experiment/generated-regex) branch.

- The generator writes a `*Language.Regex.g.cs` file with `[GeneratedRegex]` methods for five grammars. They are `csharp`, `clike`, `markup`, `css`, and `javascript`. These have 156 patterns, and the source generator makes 125 Regex classes from them, because the same pattern shares one class.
- When the library is built with `-p:PrismizorGeneratedRegex=true`, `GrammarPattern` gets its Regex from these methods. Without the property, the library is the same as before.
- All 334 tests pass with the generated version too, so the output is the same.
- The project `benchmarks/Toolbelt.Blazor.Prismizor.Benchmarks` measures the first call, repeated calls (with BenchmarkDotNet), and the slowest patterns.

The inputs were the C# source of the Prismizor tokenizer (8 KB) and an HTML page with `<style>` and `<script>` blocks (5 KB). The app was built in Release for .NET 10 (win-x64). The machine was a Windows 11 laptop with an AMD Ryzen AI 9 HX 370. I measured on one machine only, so take the numbers as a rough guide.

## Results

### The first call in a new process

Each value is the median of 20 runs. Each run started a new process and highlighted the input once.

| Publish | Input | String version | Generated version |
|---|---|---:|---:|
| Without ReadyToRun | C# | 23 ms | 270 ms |
| Without ReadyToRun | HTML | 22 ms | 83 ms |
| With ReadyToRun | C# | 18 ms | 20 ms |
| With ReadyToRun | HTML | 19 ms | 27 ms |

### Repeated calls

BenchmarkDotNet, after warm-up.

| Input | String version | Generated version |
|---|---:|---:|
| C# | 3.90 ms | 3.66 ms (median 3.89 ms) |
| HTML | 1.80 ms | 0.55 ms |

Most of the C# time goes to a few large patterns for generic type names, with many nested groups. The generated code did not make them faster, and some of them were slower.

In the HTML input, the regular expression literals in JavaScript are highlighted by the `regex` grammar. It was not in the prototype, so those patterns used `new Regex` in both versions.

### Size of the dll

| Build | String version | Generated version |
|---|---:|---:|
| Release (IL only) | 1.59 MB | 2.33 MB |
| ReadyToRun | 3.67 MB | 6.43 MB |

## When to think about it again

The faster repeated calls may matter for a busy server that highlights a lot of HTML or JavaScript. In that case, an optional package that uses `[GeneratedRegex]` for a few chosen languages could be an option. I will think about it when there is a real need for it.
