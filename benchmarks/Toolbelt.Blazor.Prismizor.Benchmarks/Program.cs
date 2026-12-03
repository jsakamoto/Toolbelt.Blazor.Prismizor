using System.Diagnostics;
using System.Globalization;
using BenchmarkDotNet.Running;
using Toolbelt.Blazor.Prismizor;
using Toolbelt.Blazor.Prismizor.Benchmarks;

// Usage:
//   info                          Shows the library dll and the number of [GeneratedRegex] classes in it.
//   cold <csharp|html>            Highlights once and twice in a fresh process, and prints the times.
//   cold-driver <runs> <dir>...   Runs "cold" in new processes of the published apps in the given folders.
//   steady [BenchmarkDotNet args] Measures repeated highlighting with BenchmarkDotNet (in process).

var mode = args.FirstOrDefault() ?? "info";
switch (mode)
{
    case "info": ShowInfo(); break;
    case "cold": RunCold(args[1]); break;
    case "cold-driver": RunColdDriver(int.Parse(args[1], CultureInfo.InvariantCulture), args[2..]); break;
    case "top-patterns": PatternProfiler.Run(args[1]); break;
    case "steady":BenchmarkSwitcher.FromAssembly(typeof(SteadyBenchmarks).Assembly).Run(args[1..]); break;
    default: throw new ArgumentException($"Unknown mode: {mode}");
}

static void ShowInfo()
{
    var assembly = typeof(PrismizorHighlighter).Assembly;
    var generatedTypes = assembly.GetTypes().Count(t => t.Namespace == "System.Text.RegularExpressions.Generated" && t.BaseType?.FullName == "System.Text.RegularExpressions.Regex");
    Console.WriteLine($"dll={assembly.Location} size={new FileInfo(assembly.Location).Length} generatedRegexClasses={generatedTypes}");
}

static void RunCold(string scenario)
{
    var (code, grammar) = Samples.Get(scenario);
    var sw = Stopwatch.StartNew();
    PrismizorHighlighter.Highlight(code, grammar);
    var first = sw.Elapsed.TotalMilliseconds;
    sw.Restart();
    PrismizorHighlighter.Highlight(code, grammar);
    var second = sw.Elapsed.TotalMilliseconds;
    var total = (DateTime.Now - Process.GetCurrentProcess().StartTime).TotalMilliseconds;
    Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"first={first:F2} second={second:F3} total={total:F1}"));
}

static void RunColdDriver(int runs, string[] dirs)
{
    string[] scenarios = ["csharp", "html"];
    var results = new Dictionary<(string Dir, string Scenario), List<double[]>>();

    double[] RunOnce(string dir, string scenario)
    {
        var exe = Path.Combine(dir, "Toolbelt.Blazor.Prismizor.Benchmarks.exe");
        using var process = Process.Start(new ProcessStartInfo(exe, ["cold", scenario]) { RedirectStandardOutput = true })!;
        var output = process.StandardOutput.ReadToEnd().Trim();
        process.WaitForExit();
        return [.. output.Split(' ').Select(kv => double.Parse(kv.Split('=')[1], CultureInfo.InvariantCulture))];
    }

    // The first run of each app only warms up the disk cache.
    foreach (var dir in dirs) RunOnce(dir, "csharp");

    // Interleave the apps so that a change in the machine load affects them all alike.
    for (var i = 0; i < runs; i++)
    {
        foreach (var dir in dirs)
        {
            foreach (var scenario in scenarios)
            {
                var key = (dir, scenario);
                if (!results.TryGetValue(key, out var list)) results[key] = list = [];
                list.Add(RunOnce(dir, scenario));
            }
        }
    }

    Console.WriteLine($"Median of {runs} runs (ms). first = the first Highlight call, second = the next call, total = from the process start to the end.");
    Console.WriteLine("| App | Scenario | first | second | total |");
    Console.WriteLine("|---|---|---:|---:|---:|");
    foreach (var ((dir, scenario), list) in results)
    {
        double Median(int index)
        {
            var sorted = list.Select(r => r[index]).Order().ToArray();
            return sorted.Length % 2 == 1 ? sorted[sorted.Length / 2] : (sorted[sorted.Length / 2 - 1] + sorted[sorted.Length / 2]) / 2;
        }
        Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"| {Path.GetFileName(dir.TrimEnd('\\', '/'))} | {scenario} | {Median(0):F2} | {Median(1):F3} | {Median(2):F1} |"));
    }
}
