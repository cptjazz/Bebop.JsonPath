using System.Text.Json;

namespace Bebop.JsonPath.Internal;

internal sealed class ReverseSliceSelector(StartBound start, EndBound end, long step) : ISelector
{
    public string DebuggerDisplay => $"{start}:{end}:-{step}";

    public void Evaluate(in SelectorContext context, in ResultCollector results)
    {
        if (context.Current.ValueKind is not JsonValueKind.Array)
            return;

        var array = context.Current;

        long upper = start.GetReverseStart(array);
        long lower = end.GetReverseEnd(array);

        if (upper <= lower)
            return;

        // The lowest selected index must have the same step offset as upper.
        long first = lower + 1 + (upper - lower - 1) % step;
        int count = (int)(1 + (upper - lower - 1) / step);
        var destination = results.Reserve(count);
        using var enumerator = array.EnumerateArray();
        long position = 0;
        int written = 0;

        for (long index = first; index <= upper; index += step)
        {
            while (position < index)
            {
                if (!enumerator.MoveNext())
                    break;

                position++;
            }

            if (!enumerator.MoveNext())
                break;

            position++;
            destination[written++] = enumerator.Current;
        }

        destination[..written].Reverse();
        results.Advance(written);
    }
}
