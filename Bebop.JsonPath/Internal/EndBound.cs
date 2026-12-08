using System.Text.Json;

namespace Bebop.JsonPath.Internal;

internal readonly struct EndBound
{
    private readonly long? _value;

    public EndBound(long? value)
    {
        _value = value;
    }

    public long GetEnd(JsonElement array)
    {
        if (_value.HasValue)
        {
            var value = _value.Value;

            if (value < 0)
                value = Math.Max(array.GetArrayLength() + value, 0);

            return value;
        }

        return array.GetArrayLength();
    }

    internal long GetReverseEnd(JsonElement array)
    {
        long length = array.GetArrayLength();
        if (!_value.HasValue)
            return -1;

        long value = _value.Value;
        return Math.Clamp(value < 0 ? length + value : value, -1, length - 1);
    }
}
