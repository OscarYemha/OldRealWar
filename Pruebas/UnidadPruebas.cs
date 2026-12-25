using OldRealWar.Nucleo;

namespace Pruebas;

public class UnidadPruebas
{
    [Fact]
    public void F16_Creado_Tiene100DeVida()
    {
        var avion = new Unidad(Catalogo.F16, Bando.Jugador);

        Assert.Equal(100, avion.Vida);
    }

    [Fact]
    public void F16_Recibe40DeDanio_Queda60DeVida()
    {
        var avion = new Unidad(Catalogo.F16, Bando.Jugador);

        avion.RecibirDanio(40);

        Assert.Equal(60, avion.Vida);
    }

    [Fact]
    public void F16_Recibe500DeDanio_QuedaMuerto()
    {
        var avion = new Unidad(Catalogo.F16, Bando.Jugador);

        avion.RecibirDanio(500);

        Assert.Equal(0, avion.Vida);
        Assert.False(avion.EstaVivo);
    }
}
