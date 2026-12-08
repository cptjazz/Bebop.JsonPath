using System.Text.Json;

namespace Bebop.JsonPath.Internal;

internal sealed class ForwardSliceSelector(StartBound start, EndBound end, long step) : ISelector
{
    public string DebuggerDisplay => $"{start}:{end}:{step}";

    public void Evaluate(in SelectorContext context, in ResultCollector results)
    {
        if (context.Current.ValueKind is not JsonValueKind.Array)
            return;

        var array = context.Current;

        long s = start.GetStart(array);
        long e = Math.Min(end.GetEnd(array), array.GetArrayLength());

        if (s >= e)
            return;

        int count = (int)(1 + (e - s - 1) / step);
        var destination = results.Reserve(count);
        using var enumerator = array.EnumerateArray();

        // Position immediately before the first included element.
        for (long i = 0; i < s; i++)
        {
            if (!enumerator.MoveNext())
                return;
        }

        int written = 0;
        for (long i = s; i < e && enumerator.MoveNext(); i += step)
        {
            destination[written++] = enumerator.Current;

            for (long j = 1; j < step && enumerator.MoveNext(); j++)
            {
                // Skip elements until reaching the next step.
            }
        }

        results.Advance(written);
    }
}
