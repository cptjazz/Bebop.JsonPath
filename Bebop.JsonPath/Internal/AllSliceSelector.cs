using System.Text.Json;

namespace Bebop.JsonPath.Internal;

internal class AllSliceSelector : ISelector
{
    public string DebuggerDisplay => "::";

    public void Evaluate(in SelectorContext context, in ResultCollector results)
    {
        if (context.Current.ValueKind is not JsonValueKind.Array)
            return;

        var array = context.Current;
        results.Add(array.EnumerateArray());
    }
}
