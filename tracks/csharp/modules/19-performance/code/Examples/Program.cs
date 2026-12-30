// Entry point for the benchmarks: dotnet run -c Release --project Examples -- --filter "*Buffers*"
using BenchmarkDotNet.Running;

BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);
