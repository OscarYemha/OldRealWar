using System.Numerics;
using OldRealWar.Nucleo;

namespace Pruebas;

public class ComandantePruebas
{
    [Fact]
    public void OrdenarMover_SoloMueveALaSeleccionada()
    {
        var comandante = new Comandante();
        var avion = new Aeronave(Catalogo.F16, Bando.Jugador, Vector2.Zero);
        var helicoptero = new Aeronave(Catalogo.Apache, Bando.Jugador, Vector2.Zero);

        comandante.Seleccionar(avion);
        comandante.OrdenarMover(new Vector2(100, 50));

        Assert.Equal(new Vector2(100, 50), avion.Destino);
        Assert.Equal(Vector2.Zero, helicoptero.Destino);
    }

    [Fact]
    public void Deseleccionar_NadieObedece()
    {
        var comandante = new Comandante();
        var avion = new Aeronave(Catalogo.F16, Bando.Jugador, Vector2.Zero);

        comandante.Seleccionar(avion);
        comandante.Deseleccionar();
        comandante.OrdenarMover(new Vector2(100, 50));

        Assert.Equal(Vector2.Zero, avion.Destino);
    }

    [Fact]
    public void Aterrizar_CadaApacheVaAUnaPlazaDistinta()
    {
        var comandante = new Comandante();

        var helicoptero1 = new Aeronave(Catalogo.Apache, Bando.Jugador, Vector2.Zero);
        var helicoptero2 = new Aeronave(Catalogo.Apache, Bando.Jugador, Vector2.Zero);
        var helicoptero3 = new Aeronave(Catalogo.Apache, Bando.Jugador, Vector2.Zero);
        comandante.Seleccionar(helicoptero1);
        comandante.SumarASeleccion(helicoptero2);
        comandante.SumarASeleccion(helicoptero3);

        var aeropuerto = new Aeropuerto(new Vector2(50, 50));

        var plazaAeropuerto1 = new Vector2(100, 0);
        var plazaAeropuerto2 = new Vector2(200, 0);
        aeropuerto.AgregarPlaza(plazaAeropuerto1);
        aeropuerto.AgregarPlaza(plazaAeropuerto2);

        comandante.OrdenarAterrizar(aeropuerto);

        Assert.Equal(plazaAeropuerto1, helicoptero1.Destino);
        Assert.Equal(plazaAeropuerto2, helicoptero2.Destino);
        Assert.Equal(aeropuerto.Posicion, helicoptero3.Destino);
    }
}
