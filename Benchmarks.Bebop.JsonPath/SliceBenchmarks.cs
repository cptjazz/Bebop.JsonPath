using System.Text.Json;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using BebopJsonPath = Bebop.JsonPath.JsonPath;

namespace Benchmarks.Bebop.JsonPath;

public enum SliceArrayShape
{
    Primitive,
    Object
}

[SimpleJob(RuntimeMoniker.Net10_0)]
[MemoryDiagnoser]
public class SliceBenchmarks
{
    [Params(20, 1000)]
    public int Length { get; set; }

    [Params(SliceArrayShape.Primitive, SliceArrayShape.Object)]
    public SliceArrayShape Shape { get; set; }

    private JsonElement _array;
    private readonly BebopJsonPath _all = BebopJsonPath.Parse("$[:]");
    private readonly BebopJsonPath _forward = BebopJsonPath.Parse("$[::2]");
    private readonly BebopJsonPath _bounded = BebopJsonPath.Parse("$[2:-2]");
    private readonly BebopJsonPath _negativeBounds = BebopJsonPath.Parse("$[-15:-5]");
    private readonly BebopJsonPath _tail = BebopJsonPath.Parse("$[-10:]");
    private readonly BebopJsonPath _sparse = BebopJsonPath.Parse("$[::128]");
    private readonly BebopJsonPath _reverse = BebopJsonPath.Parse("$[::-1]");
    private readonly BebopJsonPath _reverseStep = BebopJsonPath.Parse("$[-2:1:-2]");
    private readonly BebopJsonPath _empty = BebopJsonPath.Parse("$[8:2]");
    private readonly BebopJsonPath _zeroStep = BebopJsonPath.Parse("$[::0]");

    [GlobalSetup]
    public void Setup()
    {
        var values = Enumerable.Range(0, Length)
            .Select(i => Shape == SliceArrayShape.Object ? $"{{\"value\":{i}}}" : i.ToString());
        using var document = JsonDocument.Parse($"[{string.Join(",", values)}]");
        _array = document.RootElement.Clone();
    }

    [Benchmark]
    public object All() => _all.Evaluate(_array);

    [Benchmark]
    public object Forward() => _forward.Evaluate(_array);

    [Benchmark]
    public object Bounded() => _bounded.Evaluate(_array);

    [Benchmark]
    public object NegativeBounds() => _negativeBounds.Evaluate(_array);

    [Benchmark]
    public object Tail() => _tail.Evaluate(_array);

    [Benchmark]
    public object Sparse() => _sparse.Evaluate(_array);

    [Benchmark]
    public object Reverse() => _reverse.Evaluate(_array);

    [Benchmark]
    public object ReverseStep() => _reverseStep.Evaluate(_array);

    [Benchmark]
    public object Empty() => _empty.Evaluate(_array);

    [Benchmark]
    public object ZeroStep() => _zeroStep.Evaluate(_array);
}
