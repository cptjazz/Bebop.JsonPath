using System.Diagnostics;
using System.Text.Json;

namespace Bebop.JsonPath.Internal;

// Positive step, negative start, end is null or non-negative.
[DebuggerDisplay("[{DebuggerDisplay,nq}]")]
internal sealed class NegativeStartSliceSelector(long start, long? end, long step) : ISelector
{
    public string DebuggerDisplay => $"{start}:{end}:{step}";

    public void Evaluate(in SelectorContext context, in ResultCollector results)
    {
        if (context.Current.ValueKind is not JsonValueKind.Array)
            return;

        var array = context.Current;
        int length = array.GetArrayLength();
        long s = Math.Max(0, start + length);
        long e = Math.Min(end ?? length, length);
        for (long i = s; i < e; i += step)
            results.Add(array[(int)i]);
    }
}
