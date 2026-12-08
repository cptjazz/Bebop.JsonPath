using System.Diagnostics;
using System.Text.Json;

namespace Bebop.JsonPath.Internal;

// Positive step, non-negative start, negative end.
[DebuggerDisplay("[{DebuggerDisplay,nq}]")]
internal sealed class NegativeEndSliceSelector(long start, long end, long step) : ISelector
{
    public string DebuggerDisplay => $"{start}:{end}:{step}";

    public void Evaluate(in SelectorContext context, in ResultCollector results)
    {
        if (context.Current.ValueKind is not JsonValueKind.Array)
            return;

        var array = context.Current;
        int length = array.GetArrayLength();
        long s = Math.Min(start, length);
        long e = Math.Max(0, end + length);
        for (long i = s; i < e; i += step)
            results.Add(array[(int)i]);
    }
}
