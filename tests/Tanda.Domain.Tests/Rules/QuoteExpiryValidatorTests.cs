using System;
using FluentAssertions;
using Tanda.Domain.Rules;
using Xunit;

namespace Tanda.Domain.Tests.Rules;

public sealed class QuoteExpiryValidatorTests
{
    private static readonly DateTimeOffset QuotedAt = new(2026, 10, 10, 12, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(0, 0, 0, true)]
    [InlineData(23, 59, 0, true)]
    [InlineData(23, 59, 59, true)]
    [InlineData(24, 0, 0, false)]
    [InlineData(24, 1, 0, false)]
    [InlineData(48, 0, 0, false)]
    public void Validate_ElapsedTime_ReturnsExpectedValidity(
        int hours, int minutes, int seconds, bool expectedValidity)
    {
        var instant = QuotedAt.AddHours(hours).AddMinutes(minutes).AddSeconds(seconds);

        var result = QuoteExpiryValidator.Validate(QuotedAt, instant, 24);

        result.IsValid.Should().Be(expectedValidity);
    }

    [Fact]
    public void Validate_WhenInstantIsBeforeQuote_ThrowsArgumentException()
    {
        var instant = QuotedAt.AddTicks(-1);

        var action = () => QuoteExpiryValidator.Validate(QuotedAt, instant, 24);

        action.Should().Throw<ArgumentException>()
            .WithMessage("*no puede ser anterior*")
            .And.ParamName.Should().Be("instant");
    }

    [Fact]
    public void Validate_WhenValidityHoursIsZero_ThrowsArgumentOutOfRangeException()
    {
        var action = () => QuoteExpiryValidator.Validate(QuotedAt, QuotedAt, 0);

        action.Should().Throw<ArgumentOutOfRangeException>()
            .And.ParamName.Should().Be("validityHours");
    }

    [Fact]
    public void Validate_SameElapsedTimeInDifferentTimeZones_ReturnsSameResult()
    {
        var quotedAtUtc = new DateTimeOffset(2026, 10, 10, 12, 0, 0, TimeSpan.Zero);
        var instantUtc = quotedAtUtc.AddHours(23);
        var quotedAtOtherZone = quotedAtUtc.ToOffset(TimeSpan.FromHours(-5));
        var instantOtherZone = instantUtc.ToOffset(TimeSpan.FromHours(-5));

        var utcResult = QuoteExpiryValidator.Validate(quotedAtUtc, instantUtc, 24);
        var otherZoneResult = QuoteExpiryValidator.Validate(quotedAtOtherZone, instantOtherZone, 24);

        otherZoneResult.Should().Be(utcResult);
    }
}
