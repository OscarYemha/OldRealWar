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

    [Fact]
    public void Aeropuerto_ElCazaVaCercaYElTransporteLejos()
    {
        var pista = new Pista(new Vector2(-555, 95), new Vector2(555, 95));
        var aeropuerto = new Aeropuerto(Vector2.Zero, pista);

        var lejana = new Vector2(187, -88);
        var delMedio = new Vector2(-49, -88);
        var cercana = new Vector2(-187, -88);

        aeropuerto.AgregarPlaza(lejana, TipoDePlaza.Avion);
        aeropuerto.AgregarPlaza(delMedio, TipoDePlaza.Avion);
        aeropuerto.AgregarPlaza(cercana, TipoDePlaza.Avion);

        var f16 = new Aeronave(Catalogo.F16, Bando.Jugador, Vector2.Zero, EstadoDeVuelo.Estacionada);
        var c130 = new Aeronave(Catalogo.C130, Bando.Jugador, Vector2.Zero, EstadoDeVuelo.Estacionada);

        PlazaAeropuerto plaza1 = aeropuerto.PedirPlaza(f16);
        PlazaAeropuerto plaza2 = aeropuerto.PedirPlaza(c130);

        Assert.Equal(cercana, plaza1.Posicion);
        Assert.Equal(lejana, plaza2.Posicion);
    }
}
