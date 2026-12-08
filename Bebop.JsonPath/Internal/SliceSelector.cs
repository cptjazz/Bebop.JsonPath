using System.Diagnostics;
using System.Text.Json;

namespace Bebop.JsonPath.Internal;

[DebuggerDisplay("[{DebuggerDisplay,nq}]")]
internal sealed class SliceSelector(long? start, long? end, long? step) : ISelector
{
    private readonly long? _end = end;
    private readonly long _step = step ?? 1;
    private readonly long _start = start ?? 0;

    public string DebuggerDisplay => $"{_start}:{_end}:{_step}";

    public void Evaluate(in SelectorContext context, in ResultCollector results)
    {
        if (context.Current.ValueKind is not JsonValueKind.Array)
            return;

        var array = context.Current;
        int length = array.GetArrayLength();
        long s = Math.Min(_start, length);
        long e = Math.Min(_end ?? length, length);
        for (long i = s; i < e; i += _step)
            results.Add(array[(int)i]);
    }
}
