using System.Collections.Generic;
using Tanda.Domain.Common;
using Tanda.Domain.Entities;

namespace Tanda.Domain.Rules;

public static class OrderStateMachine
{
    private static readonly HashSet<(OrderStatus From, OrderStatus To)> AllowedTransitions =
    [
        (OrderStatus.Quoted, OrderStatus.Confirmed),
        (OrderStatus.Confirmed, OrderStatus.InProduction),
        (OrderStatus.InProduction, OrderStatus.Ready),
        (OrderStatus.Ready, OrderStatus.Delivered),
        (OrderStatus.Quoted, OrderStatus.Cancelled),
        (OrderStatus.Confirmed, OrderStatus.Cancelled),
        (OrderStatus.InProduction, OrderStatus.Cancelled)
    ];

    public static bool CanTransition(OrderStatus from, OrderStatus to) =>
        AllowedTransitions.Contains((from, to));

    public static ValidationResult Validate(OrderStatus from, OrderStatus to)
    {
        if (CanTransition(from, to))
        {
            return ValidationResult.Valid();
        }

        return ValidationResult.Invalid($"No se permite la transición de {from} a {to}.");
    }
}
