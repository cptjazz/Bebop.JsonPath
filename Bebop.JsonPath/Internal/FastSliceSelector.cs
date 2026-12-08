using System.Text.Json;

namespace Bebop.JsonPath.Internal;

internal class FastSliceSelector(long? start, long? end, long? step) : ISelector
{
    public string DebuggerDisplay => $"{start}:{end}:{step}";

    public void Evaluate(in SelectorContext context, in ResultCollector results)
    {
        if (context.Current.ValueKind is not JsonValueKind.Array)
            return;

        var array = context.Current;
        IEnumerable<JsonElement> enumerable = array.EnumerateArray();

        if (start.HasValue)
            enumerable = enumerable.Skip((int)start.Value);

        if (end.HasValue)
            enumerable = enumerable.Take((int)((end ?? array.GetArrayLength()) - (start ?? 0)));

        var enumerator = enumerable.GetEnumerator();

        var x = (step ?? 1);
        while (enumerator.MoveNext())
        {
            results.Add(enumerator.Current);

            for (long i = 1; i < x; i++)
                enumerator.MoveNext();
        }
    }
}
