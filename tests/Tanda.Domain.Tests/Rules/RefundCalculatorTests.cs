using System;
using FluentAssertions;
using Tanda.Domain.Rules;
using Xunit;

namespace Tanda.Domain.Tests.Rules;

public sealed class RefundCalculatorTests
{
    private static readonly DateTimeOffset DeliveryInstant =
        new(2026, 10, 20, 12, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(240, 0, 100)]
    [InlineData(72, 1, 100)]
    [InlineData(72, 0, 50)]
    [InlineData(48, 0, 50)]
    [InlineData(24, 0, 50)]
    [InlineData(23, 59, 0)]
    [InlineData(0, 0, 0)]
    [InlineData(-1, 0, 0)]
    public void GetRefundRate_LeadTime_ReturnsExpectedRate(int hours, int minutes, int expectedPercentage)
    {
        var cancellationInstant = DeliveryInstant.AddHours(-hours).AddMinutes(-minutes);

        var rate = RefundCalculator.GetRefundRate(DeliveryInstant, cancellationInstant, 3);

        rate.Should().Be(expectedPercentage / 100m);
    }

    [Theory]
    [InlineData(240, 100000, 100000)]
    [InlineData(48, 100000, 50000)]
    [InlineData(23, 100000, 0)]
    [InlineData(240, 0, 0)]
    public void Calculate_DepositAndLeadTime_ReturnsExpectedRefund(int hours, decimal depositPaid, decimal expectedRefund)
    {
        var cancellationInstant = DeliveryInstant.AddHours(-hours);

        var refund = RefundCalculator.Calculate(DeliveryInstant, cancellationInstant, depositPaid, 3);

        refund.Should().Be(expectedRefund);
    }

    [Fact]
    public void GetRefundRate_WhenFullRefundDaysIsZero_ThrowsArgumentOutOfRangeException()
    {
        var action = () => RefundCalculator.GetRefundRate(DeliveryInstant, DeliveryInstant.AddHours(-24), 0);

        action.Should().Throw<ArgumentOutOfRangeException>()
            .And.ParamName.Should().Be("fullRefundDays");
    }

    [Fact]
    public void Calculate_WhenDepositPaidIsNegative_ThrowsArgumentOutOfRangeException()
    {
        var action = () => RefundCalculator.Calculate(DeliveryInstant, DeliveryInstant.AddHours(-24), -1m, 3);

        action.Should().Throw<ArgumentOutOfRangeException>()
            .And.ParamName.Should().Be("depositPaid");
    }
}
