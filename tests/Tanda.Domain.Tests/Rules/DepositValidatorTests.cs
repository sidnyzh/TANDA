using FluentAssertions;
using Tanda.Domain.Rules;
using Xunit;

namespace Tanda.Domain.Tests.Rules;

public sealed class DepositValidatorTests
{
    [Theory]
    [InlineData(100000)]  // Frontera exacta, el caso clave
    [InlineData(100001)]  // Válido, encima del mínimo
    [InlineData(99999)]   // Inválido, justo falta 1
    [InlineData(200000)]  // Válido, abono total
    [InlineData(0)]       // Inválido, cero
    [InlineData(-1)]      // Inválido, negativo
    [InlineData(200001)]  // Inválido, supera el total
    public void Validar_MontoDelAbono_RetornaValidezEsperada(decimal depositAmount)
    {
        const decimal orderTotal = 200000;
        const decimal minimumRate = 0.5m;

        var resultado = DepositValidator.Validate(orderTotal, depositAmount, minimumRate);

        var esValidoEsperado = depositAmount switch
        {
            100000 => true,
            100001 => true,
            99999 => false,
            200000 => true,
            0 => false,
            -1 => false,
            200001 => false,
            _ => false
        };

        resultado.IsValid.Should().Be(esValidoEsperado);
    }

    [Fact]
    public void Validar_CuandoAbonoInsuficiente_MensajeContieneMontoQueFalta()
    {
        const decimal orderTotal = 200000;
        const decimal depositAmount = 99999;
        const decimal minimumRate = 0.5m;

        var resultado = DepositValidator.Validate(orderTotal, depositAmount, minimumRate);

        resultado.IsValid.Should().BeFalse();
        resultado.Reason.Should().Contain("100,000") // mínimo requerido
            .And.Contain("1");                         // lo que falta
    }

    [Fact]
    public void Validar_ConOrderTotalCero_LanzaArgumentOutOfRangeException()
    {
        const decimal orderTotal = 0;
        const decimal depositAmount = 50000;
        const decimal minimumRate = 0.5m;

        var excepcion = Record.Exception(() => DepositValidator.Validate(orderTotal, depositAmount, minimumRate));

        excepcion.Should().BeOfType<ArgumentOutOfRangeException>()
            .Which.ParamName.Should().Be("orderTotal");
    }

    [Fact]
    public void Validar_ConMinimumRateMayorA1_LanzaArgumentOutOfRangeException()
    {
        const decimal orderTotal = 200000;
        const decimal depositAmount = 150000;
        const decimal minimumRate = 1.5m;

        var excepcion = Record.Exception(() => DepositValidator.Validate(orderTotal, depositAmount, minimumRate));

        excepcion.Should().BeOfType<ArgumentOutOfRangeException>()
            .Which.ParamName.Should().Be("minimumRate");
    }

    [Fact]
    public void Validar_ConAbonoNegativo_RetornaInvalidConMensaje()
    {
        const decimal orderTotal = 200000;
        const decimal depositAmount = -100;
        const decimal minimumRate = 0.5m;

        var resultado = DepositValidator.Validate(orderTotal, depositAmount, minimumRate);

        resultado.IsValid.Should().BeFalse();
        resultado.Reason.Should().Contain("negativo");
    }

    [Fact]
    public void Validar_ConAbonoMayorQueTotal_RetornaInvalidConTotalEnMensaje()
    {
        const decimal orderTotal = 200000;
        const decimal depositAmount = 250000;
        const decimal minimumRate = 0.5m;

        var resultado = DepositValidator.Validate(orderTotal, depositAmount, minimumRate);

        resultado.IsValid.Should().BeFalse();
        resultado.Reason.Should().Contain("200,000");
    }

    [Fact]
    public void Validar_ConAbonoExactamenteIgualAlMinimo_RetornaValido()
    {
        const decimal orderTotal = 200000;
        const decimal depositAmount = 100000;
        const decimal minimumRate = 0.5m;

        var resultado = DepositValidator.Validate(orderTotal, depositAmount, minimumRate);

        resultado.IsValid.Should().BeTrue();
    }
}
