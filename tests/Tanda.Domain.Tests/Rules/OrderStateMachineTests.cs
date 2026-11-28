using FluentAssertions;
using Tanda.Domain.Entities;
using Tanda.Domain.Rules;
using Xunit;

namespace Tanda.Domain.Tests.Rules;

public sealed class OrderStateMachineTests
{
    [Theory]
    [InlineData(OrderStatus.Quoted, OrderStatus.Confirmed)]
    [InlineData(OrderStatus.Confirmed, OrderStatus.InProduction)]
    [InlineData(OrderStatus.InProduction, OrderStatus.Ready)]
    [InlineData(OrderStatus.Ready, OrderStatus.Delivered)]
    [InlineData(OrderStatus.Quoted, OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Confirmed, OrderStatus.Cancelled)]
    [InlineData(OrderStatus.InProduction, OrderStatus.Cancelled)]
    public void CanTransition_AllowedTransition_ReturnsTrue(OrderStatus from, OrderStatus to)
    {
        OrderStateMachine.CanTransition(from, to).Should().BeTrue();
    }

    [Theory]
    [InlineData(OrderStatus.Quoted, OrderStatus.InProduction)]
    [InlineData(OrderStatus.Confirmed, OrderStatus.Ready)]
    [InlineData(OrderStatus.Delivered, OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Cancelled, OrderStatus.Quoted)]
    public void CanTransition_DocumentedForbiddenTransition_ReturnsFalse(OrderStatus from, OrderStatus to)
    {
        OrderStateMachine.CanTransition(from, to).Should().BeFalse();
    }

    [Theory]
    [InlineData(OrderStatus.Cancelled, OrderStatus.Quoted)]
    [InlineData(OrderStatus.Cancelled, OrderStatus.Confirmed)]
    [InlineData(OrderStatus.Cancelled, OrderStatus.InProduction)]
    [InlineData(OrderStatus.Cancelled, OrderStatus.Ready)]
    [InlineData(OrderStatus.Cancelled, OrderStatus.Delivered)]
    public void CanTransition_FromCancelledToAnyOtherState_ReturnsFalse(OrderStatus from, OrderStatus to)
    {
        OrderStateMachine.CanTransition(from, to).Should().BeFalse();
    }

    [Theory]
    [InlineData(OrderStatus.Quoted)]
    [InlineData(OrderStatus.Confirmed)]
    [InlineData(OrderStatus.InProduction)]
    [InlineData(OrderStatus.Ready)]
    [InlineData(OrderStatus.Delivered)]
    [InlineData(OrderStatus.Cancelled)]
    public void CanTransition_FromStateToItself_ReturnsFalse(OrderStatus status)
    {
        OrderStateMachine.CanTransition(status, status).Should().BeFalse();
    }

    [Fact]
    public void Validate_RejectedTransition_MessageNamesBothStates()
    {
        var result = OrderStateMachine.Validate(OrderStatus.Quoted, OrderStatus.InProduction);

        result.IsValid.Should().BeFalse();
        result.Reason.Should().Contain(nameof(OrderStatus.Quoted))
            .And.Contain(nameof(OrderStatus.InProduction));
    }
}
