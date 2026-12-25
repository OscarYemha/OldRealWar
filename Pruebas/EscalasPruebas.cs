using System.Numerics;
using OldRealWar.Nucleo;

namespace Pruebas;

public class EscalaPruebas
{
    [Fact]
    public void KmhAMetros_ConvierteYAplicaLaEscala()
    {
        Assert.Equal(36.81f, Escala.KmhAMetros(265), 2);
    }
}
