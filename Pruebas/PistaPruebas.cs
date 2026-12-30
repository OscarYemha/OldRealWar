using System.Numerics;
using OldRealWar.Nucleo;
using Xunit;

namespace Pruebas;

public class PistaPruebas
{
    [Fact]
    public void Pista_CalcularPuntosDelCircuitoDeAterrizaje()
    {
        var pista = new Pista(new Vector2(-555, 95), new Vector2(555, 95));

        Assert.Equal(new Vector2(555, -505), pista.EntradaAInicial);
        Assert.Equal(new Vector2(-1255, -505), pista.VirajeABasica);
        Assert.Equal(new Vector2(-1255, 95), pista.VirajeAFinal);
    }
}

