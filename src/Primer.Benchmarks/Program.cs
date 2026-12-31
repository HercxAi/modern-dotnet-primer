using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Exporters;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Loggers;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Toolchains.InProcess.NoEmit;
using Primer.Benchmarks;

// BenchmarkDotNet 0.15.8 does not yet recognize the .NET 11 runtime moniker.
// Build an empty config so the CLI cannot add a second, out-of-process job.
var dryRun = args.Any(argument => argument.Equals("Dry", StringComparison.OrdinalIgnoreCase));
var job = (dryRun ? Job.Dry : Job.ShortRun).WithToolchain(InProcessNoEmitToolchain.Instance);
var filteredArgs = args
    .Where(argument => argument is not "-j" and not "--job" and not "Dry" and not "-i" and not "--inProcess")
    .ToArray();

var config = ManualConfig.CreateEmpty()
    .AddLogger(ConsoleLogger.Default)
    .AddColumnProvider(DefaultColumnProviders.Instance)
    .AddExporter(MarkdownExporter.GitHub)
    .AddDiagnoser(MemoryDiagnoser.Default)
    .AddJob(job)
    .WithOption(ConfigOptions.DisableOptimizationsValidator, true);

BenchmarkSwitcher.FromAssembly(typeof(FrozenDictionaryBenchmarks).Assembly).Run(filteredArgs, config);
