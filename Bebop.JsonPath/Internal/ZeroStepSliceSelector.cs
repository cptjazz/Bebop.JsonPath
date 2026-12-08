namespace Bebop.JsonPath.Internal;

internal sealed class ZeroStepSliceSelector(long? start, long? end) : ISelector
{
    public void Evaluate(in SelectorContext context, in ResultCollector results)
    {
        // Do nothing, as step is zero.
    }

    public string DebuggerDisplay => $"{start}:{end}:0";
}
