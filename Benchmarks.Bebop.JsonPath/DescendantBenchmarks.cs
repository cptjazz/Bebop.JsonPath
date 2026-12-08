using System.Text.Json;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using BebopJsonPath = Bebop.JsonPath.JsonPath;

namespace Benchmarks.Bebop.JsonPath;

[SimpleJob(RuntimeMoniker.Net10_0)]
[MemoryDiagnoser]
public class DescendantBenchmarks
{
    private JsonElement _tree;
    private readonly BebopJsonPath _query = BebopJsonPath.Parse("$..match");

    [GlobalSetup]
    public void Setup()
    {
        var values = Enumerable.Range(0, 1000)
            .Select(i => $"{{\"id\":{i},\"children\":[{{\"score\":1}},{{\"score\":2}},{{\"score\":3}}]{(i % 25 == 0 ? $",\"match\":{i}" : "")}}}");
        using var document = JsonDocument.Parse($"[{string.Join(",", values)}]");
        _tree = document.RootElement.Clone();
    }

    [Benchmark]
    public object LargeTree() => _query.Evaluate(_tree);
}
