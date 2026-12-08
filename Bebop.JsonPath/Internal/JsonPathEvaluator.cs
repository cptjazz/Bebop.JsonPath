using System.Text.Json;

namespace Bebop.JsonPath.Internal;

internal static class JsonPathEvaluator
{
    internal static IReadOnlyList<JsonElement> Evaluate(IReadOnlyList<Segment> segments, in JsonElement root)
    {
        var countHelper = new CountHelper();

        ReadOnlySpan<JsonElement> nodeSet = [root];

        foreach (var segment in segments)
        {
            var c = new ResultCollector(countHelper);

            if (segment.IsDescendant)
            {
                foreach (var n in nodeSet)
                    _EvaluateDescendants(n, root, segment, c);
            }
            else
            {
                foreach (var n in nodeSet)
                    segment.Evaluate(new SelectorContext(n, root), c);
            }

            nodeSet = c.Results;
        }

        return [.. nodeSet]; // materialize IEnumerable!
    }

    private static void _EvaluateDescendants(
        in JsonElement current,
        in JsonElement root,
        Segment segment,
        in ResultCollector results)
    {
        segment.Evaluate(new SelectorContext(current, root), results);
        if (current.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in current.EnumerateObject())
            {
                _EvaluateDescendants(property.Value, root, segment, results);
            }
        }
        else if (current.ValueKind == JsonValueKind.Array)
        {
            foreach (var element in current.EnumerateArray())
            {
                _EvaluateDescendants(element, root, segment, results);
            }
        }
    }
}
