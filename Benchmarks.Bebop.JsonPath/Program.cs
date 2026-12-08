using BenchmarkDotNet.Running;
using Benchmarks.Bebop.JsonPath;

BenchmarkSwitcher.FromTypes([
    typeof(ParsingBenchmarks),
    typeof(EvaluationBenchmarks),
    typeof(SliceBenchmarks),
    typeof(DescendantBenchmarks),
    typeof(WildcardBenchmarks)
]).Run(args);
