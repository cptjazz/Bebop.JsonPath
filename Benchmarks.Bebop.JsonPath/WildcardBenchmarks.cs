using System.Text.Json;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using BebopJsonPath = Bebop.JsonPath.JsonPath;

namespace Benchmarks.Bebop.JsonPath;

[SimpleJob(RuntimeMoniker.Net10_0)]
[MemoryDiagnoser]
public class WildcardBenchmarks
{
    [Params(0, 20, 1000)]
    public int Length { get; set; }

    private JsonElement _array;
    private JsonElement _object;
    private readonly BebopJsonPath _query = BebopJsonPath.Parse("$[*]");

    [GlobalSetup]
    public void Setup()
    {
        var values = Enumerable.Range(0, Length).ToArray();
        using var arrayDocument = JsonDocument.Parse($"[{string.Join(",", values)}]");
        using var objectDocument = JsonDocument.Parse($"{{{string.Join(",", values.Select(i => $"\"p{i}\":{i}"))}}}");
        _array = arrayDocument.RootElement.Clone();
        _object = objectDocument.RootElement.Clone();
    }

    [Benchmark]
    public object Array() => _query.Evaluate(_array);

    [Benchmark]
    public object Object() => _query.Evaluate(_object);
}
