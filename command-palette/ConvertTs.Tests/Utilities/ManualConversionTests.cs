using ConvertTs.Utilities;

namespace ConvertTs.Tests.Utilities;

public class ManualConversionTests
{
    [Fact]
    public void Seconds_AreNeverTreatedAsMilliseconds()
    {
        Assert.True(ManualConversion.TryConvert(ConversionSource.Seconds, "99999999999", TimeZoneInfo.Utc, out var ts));
        Assert.Equal(99999999999L, ts.Seconds);
    }

    [Fact]
    public void Milliseconds_AreNeverTreatedAsSeconds()
    {
        Assert.True(ManualConversion.TryConvert(ConversionSource.Milliseconds, "1500", TimeZoneInfo.Utc, out var ts));
        Assert.Equal(1L, ts.Seconds);
        Assert.Equal(1500L, ts.Milliseconds);
    }

    [Fact]
    public void Local_UsesSuppliedZone()
    {
        var zone = TimeZoneInfo.CreateCustomTimeZone("t", TimeSpan.FromHours(2), "t", "t");
        Assert.True(ManualConversion.TryConvert(ConversionSource.Local, "2024-01-01T02:00:00", zone, out var ts));
        Assert.Equal(DateTimeOffset.Parse("2024-01-01T00:00:00Z"), ts.Utc);
    }

    [Theory]
    [InlineData(ConversionSource.Seconds, "abc")]
    [InlineData(ConversionSource.Utc, "nope")]
    [InlineData(ConversionSource.Local, "  ")]
    public void InvalidInput_Fails(ConversionSource source, string input)
    {
        Assert.False(ManualConversion.TryConvert(source, input, TimeZoneInfo.Utc, out _));
    }
}
