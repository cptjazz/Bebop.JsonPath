using System.Text.Json;

namespace Bebop.JsonPath.Internal;

internal readonly struct StartBound
{
    private readonly long? _value;

    public StartBound(long? value)
    {
        _value = value;
    }

    internal long GetStart(JsonElement array)
    {
        return _value.HasValue
            ? _value.Value < 0
                ? Math.Max(array.GetArrayLength() + _value.Value, 0)
                : _value.Value
            : 0;
    }

    internal long GetReverseStart(JsonElement array)
    {
        long length = array.GetArrayLength();
        if (!_value.HasValue)
            return length - 1;

        long value = _value.Value;
        return Math.Clamp(value < 0 ? length + value : value, -1, length - 1);
    }
}
