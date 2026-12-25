using System.Numerics;
using OldRealWar.Nucleo;

namespace Pruebas;

public class UnidadPruebas
{
    [Fact]
    public void F16_Creado_Tiene100DeVida()
    {
        var avion = new Unidad(Catalogo.F16, Bando.Jugador, Vector2.Zero);

        Assert.Equal(100, avion.Vida);
    }

    [Fact]
    public void F16_Recibe40DeDanio_Queda60DeVida()
    {
        var avion = new Unidad(Catalogo.F16, Bando.Jugador, Vector2.Zero);

        avion.RecibirDanio(40);

        Assert.Equal(60, avion.Vida);
    }

    [Fact]
    public void F16_Recibe500DeDanio_QuedaMuerto()
    {
        var avion = new Unidad(Catalogo.F16, Bando.Jugador, Vector2.Zero);

        avion.RecibirDanio(500);

        Assert.Equal(0, avion.Vida);
        Assert.False(avion.EstaVivo);
    }

    [Fact]
    public void F16_AvanzaLoIndicado()
    {
        var avion = new Unidad(Catalogo.F16, Bando.Jugador, Vector2.Zero);

        avion.MoverHacia(new Vector2(200, 0));
        avion.Avanzar(2);

        Assert.Equal(new Vector2(120, 0), avion.Posicion);
    }

    [Fact]
    public void Apache_NoSePasaDelDestino()
    {
        var helicoptero = new Unidad(Catalogo.Apache, Bando.Jugador, Vector2.Zero);

        helicoptero.MoverHacia(new Vector2(200, 0));
        helicoptero.Avanzar(10);

        Assert.Equal(new Vector2(200, 0), helicoptero.Posicion);
    }
}
