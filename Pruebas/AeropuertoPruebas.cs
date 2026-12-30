using System.Numerics;
using OldRealWar.Nucleo;

namespace Pruebas;

public class AeropuertoPruebas
{
    [Fact]
    public void Aeropuerto_NoLeDaUnHelipuertoAUnAvion()
    {
        var aeropuerto = new Aeropuerto(Vector2.Zero);
        aeropuerto.AgregarPlaza(new Vector2(10, 0));

        var avion = new Aeronave(Catalogo.F16, Bando.Jugador, Vector2.Zero, EstadoDeVuelo.Estacionada);

        PlazaAeropuerto plaza = aeropuerto.PedirPlaza(avion);

        Assert.Null(plaza);
    }

    [Fact]
    public void Aeropuerto_LeDaPlazaAUnAvion()
    {
        var aeropuerto = new Aeropuerto(Vector2.Zero);
        aeropuerto.AgregarPlaza(new Vector2(10, 0), TipoDePlaza.Avion);

        var avion = new Aeronave(Catalogo.F16, Bando.Jugador, Vector2.Zero, EstadoDeVuelo.Estacionada);

        PlazaAeropuerto plaza = aeropuerto.PedirPlaza(avion);

        Assert.NotNull(plaza);
    }
}
