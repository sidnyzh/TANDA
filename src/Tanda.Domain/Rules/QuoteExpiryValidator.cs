using System;
using System.Globalization;
using Tanda.Domain.Common;

namespace Tanda.Domain.Rules;

/// <summary>
/// Valida si una cotización sigue vigente en un instante explícito.
/// </summary>
public static class QuoteExpiryValidator
{
    public static ValidationResult Validate(DateTimeOffset quotedAt, DateTimeOffset instant, int validityHours)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(validityHours);

        if (instant < quotedAt)
        {
            throw new ArgumentException(
                "El instante de evaluación no puede ser anterior al de la cotización.",
                nameof(instant));
        }

        var elapsed = instant - quotedAt;
        var validity = TimeSpan.FromHours(validityHours);
        if (elapsed >= validity)
        {
            var expiryMoment = (quotedAt + validity).ToString("O", CultureInfo.InvariantCulture);
            return ValidationResult.Invalid($"La cotización venció el {expiryMoment}.");
        }

        return ValidationResult.Valid();
    }
}
