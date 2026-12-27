using System.Numerics;
using OldRealWar.Nucleo;

namespace Pruebas;

public class ComandantePruebas
{
    [Fact]
    public void OrdenarMover_SoloMueveALaSeleccionada()
    {
        var comandante = new Comandante();
        var avion = new Unidad(Catalogo.F16, Bando.Jugador, Vector2.Zero);
        var helicoptero = new Unidad(Catalogo.Apache, Bando.Jugador, Vector2.Zero);

        comandante.Seleccionar(avion);
        comandante.OrdenarMover(new Vector2(100, 50));

        Assert.Equal(new Vector2(100, 50), avion.Destino);
        Assert.Equal(Vector2.Zero, helicoptero.Destino);
    }

    [Fact]
    public void Deseleccionar_NadieObedece()
    {
        var comandante = new Comandante();
        var avion = new Unidad(Catalogo.F16, Bando.Jugador, Vector2.Zero);

        comandante.Seleccionar(avion);
        comandante.Deseleccionar();
        comandante.OrdenarMover(new Vector2(100, 50));

        Assert.Equal(Vector2.Zero, avion.Destino);
    }
}
