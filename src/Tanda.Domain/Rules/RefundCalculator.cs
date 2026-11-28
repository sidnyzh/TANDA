using System;

namespace Tanda.Domain.Rules;

public static class RefundCalculator
{
    public static decimal GetRefundRate(
        DateTimeOffset deliveryInstant,
        DateTimeOffset cancellationInstant,
        int fullRefundDays)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(fullRefundDays);

        if (cancellationInstant > deliveryInstant)
        {
            return 0.0m;
        }

        var leadTime = deliveryInstant - cancellationInstant;
        var fullRefundThreshold = TimeSpan.FromDays(fullRefundDays);
        if (leadTime > fullRefundThreshold)
        {
            return 1.0m;
        }

        if (leadTime >= TimeSpan.FromHours(24))
        {
            return 0.5m;
        }

        return 0.0m;
    }

    public static decimal Calculate(
        DateTimeOffset deliveryInstant,
        DateTimeOffset cancellationInstant,
        decimal depositPaid,
        int fullRefundDays)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(depositPaid);

        return depositPaid * GetRefundRate(deliveryInstant, cancellationInstant, fullRefundDays);
    }
}
