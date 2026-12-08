namespace Bebop.JsonPath.Internal;

internal sealed class EmptySliceSelector(long? start, long? end, long? step) : ISelector
{
    public void Evaluate(in SelectorContext context, in ResultCollector results)
    {
        // Do nothing.
    }

    public string DebuggerDisplay => $"{start}:{end}:{step}";
}
