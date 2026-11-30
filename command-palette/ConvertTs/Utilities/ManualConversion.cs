using System;

namespace ConvertTs.Utilities;

public enum ConversionSource
{
    Seconds,
    Milliseconds,
    Utc,
    Local,
}

public static class ManualConversion
{
    /// <summary>
    /// Converts the value entered for <paramref name="source"/> to a <see cref="Timestamp"/>.
    /// </summary>
    public static bool TryConvert(ConversionSource source, string input, TimeZoneInfo localZone, out Timestamp result)
    {
        result = default;
        input = input.Trim();
        if (input.Length == 0)
        {
            return false;
        }

        switch (source)
        {
            case ConversionSource.Seconds:
                // A boundary of long.MaxValue forces the input to be treated as seconds.
                return UnixTimestampConverter.TryConvertFromTimestamp(input, long.MaxValue, out result);
            case ConversionSource.Milliseconds:
                if (!long.TryParse(input, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var ms))
                {
                    return false;
                }

                try
                {
                    result = new Timestamp(DateTimeOffset.FromUnixTimeMilliseconds(ms), Math.DivRem(ms, 1000L, out _), ms);
                    return true;
                }
                catch (ArgumentOutOfRangeException)
                {
                    return false;
                }

            case ConversionSource.Utc:
                return UnixTimestampConverter.TryConvertToTimestamp(input, TimeZoneInfo.Utc, out result);
            case ConversionSource.Local:
                return UnixTimestampConverter.TryConvertToTimestamp(input, localZone, out result);
            default:
                return false;
        }
    }
}
