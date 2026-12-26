using System.Numerics;
using OldRealWar.Nucleo;

namespace Pruebas;

public class AngulosPruebas
{
    [Fact]
    public void GirarHacia_NoSuperaElMaximo()
    {
        Assert.Equal(30f, Angulos.GirarHacia(0, 90, 30), 2);
    }

    [Fact]
    public void GirarHacia_NoSePasaDelObjetivo()
    {
        Assert.Equal(90f, Angulos.GirarHacia(80, 90, 30), 2);
    }

    [Fact]
    public void GirarHacia_TomaElCaminoMasCorto()
    {
        Assert.Equal(370f, Angulos.GirarHacia(350, 10, 30), 2);
    }
}
