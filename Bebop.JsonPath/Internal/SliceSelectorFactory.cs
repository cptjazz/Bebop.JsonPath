using System.Text.Json;

namespace Bebop.JsonPath.Internal;

internal static class SliceSelectorFactory
{
    public static ISelector Create(long? start, long? end, long? step)
    {
        if (step.HasValue && step.Value == 0)
            return new EmptySliceSelector(start, end, step);

        var sb = new StartBound(start);
        var eb = new EndBound(end);

        var s = step ?? 1;

        return s < 0
            ? new ReverseSliceSelector(sb, eb, -s)
            : new ForwardSliceSelector(sb, eb, s);
    }
}
