using System;
using System.Globalization;
using Tanda.Domain.Common;

namespace Tanda.Domain.Rules;

/// <summary>
/// Valida el abono (depósito) contra el total del pedido y la tasa mínima requerida,
/// usando aritmética de <see cref="decimal"/> para evitar que la comparación del límite
/// dependa del redondeo de punto flotante.
/// </summary>
public static class DepositValidator
{
    public static ValidationResult Validate(decimal orderTotal,
                                            decimal depositAmount,
                                            decimal minimumRate)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(orderTotal);
        
        if (minimumRate <= 0 || minimumRate > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(minimumRate));
        }

        if (depositAmount < 0)
        {
            return ValidationResult.Invalid("El abono no puede ser negativo.");
        }

        if (depositAmount > orderTotal)
        {
            var totalFormatted = orderTotal.ToString("N0", CultureInfo.InvariantCulture);
            return ValidationResult.Invalid(
                $"El abono no puede superar el valor del pedido. Total: {totalFormatted}.");
        }

        var minimumDeposit = orderTotal * minimumRate;
        if (depositAmount >= minimumDeposit)
        {
            return ValidationResult.Valid();
        }

        var minimumFormatted = minimumDeposit.ToString("N0", CultureInfo.InvariantCulture);
        var shortfallFormatted = (minimumDeposit - depositAmount).ToString("N0", CultureInfo.InvariantCulture);
        
        return ValidationResult.Invalid(
            $"El abono debe ser al menos {minimumFormatted}. Faltan {shortfallFormatted}.");
    }
}
