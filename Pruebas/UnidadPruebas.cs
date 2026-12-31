using System.Numerics;
using OldRealWar.Nucleo;

namespace Pruebas;

public class UnidadPruebas
{
    [Fact]
    public void SR71_BajaA60ParaEntrarACircuitoDeAterrizaje()
    {
        var avion = new Aeronave(Catalogo.SR71, Bando.Jugador, new Vector2(-5000, 0));

        Assert.Equal(Catalogo.SR71.AlturaDeVuelo, avion.Altura);

        var pista = new Pista(new Vector2(-555, 95), new Vector2(555, 95));
        var aeropuerto = new Aeropuerto(Vector2.Zero, pista);

        avion.EntrarAlCircuitoDeAterrizaje(aeropuerto);

        avion.Avanzar(1);

        for (int i = 0; i < 2000 && avion.Tramo != TramoDeCircuitoDeAterrizaje.Basica; i++)
        {
            avion.Avanzar(0.1f);
        }

        Assert.Equal(TramoDeCircuitoDeAterrizaje.Basica, avion.Tramo);
        Assert.Equal(Aeronave.AlturaDeCircuitoDeAterrizaje, avion.Altura);
    }

    [Fact]
    public void F16_Creado_Tiene100DeVida()
    {
        var avion = new Aeronave(Catalogo.F16, Bando.Jugador, Vector2.Zero);

        Assert.Equal(100, avion.Vida);
    }

    [Fact]
    public void F16_Recibe40DeDanio_Queda60DeVida()
    {
        var avion = new Aeronave(Catalogo.F16, Bando.Jugador, Vector2.Zero);

        avion.RecibirDanio(40);

        Assert.Equal(64, avion.Vida);
    }

    [Fact]
    public void F16_Recibe500DeDanio_QuedaMuerto()
    {
        var avion = new Aeronave(Catalogo.F16, Bando.Jugador, Vector2.Zero);

        avion.RecibirDanio(500);

        Assert.Equal(0, avion.Vida);
        Assert.False(avion.EstaVivo);
    }

    [Fact]
    public void F16_AvanzaLoIndicado()
    {
        var avion = new Aeronave(Catalogo.F16, Bando.Jugador, Vector2.Zero);

        float velocidad = Catalogo.F16.VelocidadCrucero;
        float distancia = 2 * Escala.KmhAMetros(velocidad);

        avion.MoverHacia(new Vector2(10000, 0));
        avion.Avanzar(2);

        Assert.Equal(distancia, avion.Posicion.X, 2);
        Assert.Equal(velocidad, avion.VelocidadActual, 2);
    }

    [Fact]
    public void F16_VuelaDerechoAlDestino()
    {
        var avion = new Aeronave(Catalogo.F16, Bando.Jugador, Vector2.Zero);
        avion.MoverHacia(new Vector2(1000, 0));

        for (int cuadro = 0; cuadro < 300; cuadro++)
        {
            avion.Avanzar(1f / 60);
        }

        Assert.Equal(0, avion.Posicion.Y, 2);
    }

    [Fact]
    public void F16_VuelaEnCirculosAlLlegar()
    {
        var avion = new Aeronave(Catalogo.F16, Bando.Jugador, Vector2.Zero);
        avion.MoverHacia(new Vector2(500, 0));

        for (int cuadro = 0; cuadro < 3600; cuadro++)
        {
            avion.Avanzar(1f / 60);
        }

        float distancia = Vector2.Distance(avion.Posicion, avion.Destino);
        Assert.InRange(distancia, 200, 225);
    }

    [Fact]
    public void F16_EstacionadoArrancaQuietoEnElPiso()
    {
        var avion = new Aeronave(Catalogo.F16, Bando.Jugador, Vector2.Zero, EstadoDeVuelo.Estacionada);

        Assert.Equal(0, avion.Altura);
        Assert.Equal(0, avion.VelocidadActual);
    }

    [Fact]
    public void F16_DespegaCorriendoPorLaPista()
    {
        var avion = new Aeronave(Catalogo.F16, Bando.Jugador, Vector2.Zero, EstadoDeVuelo.Estacionada);
        avion.MoverHacia(new Vector2(1000, 0));
        avion.Avanzar(3);   // arranca el motor

        avion.Avanzar(5);
        Assert.Equal(0, avion.Altura);
        Assert.True(avion.Posicion.X > 0);
        Assert.Equal(EstadoDeVuelo.Despegando, avion.EstadoDeVuelo);

        avion.Avanzar(5);
        Assert.True(avion.Altura > 0);
        Assert.True(avion.VelocidadActual > 240);

        for (int i = 0; i < 10; i++)
        {
            avion.Avanzar(1);
        }
        Assert.Equal(60, avion.Altura);
        Assert.Equal(EstadoDeVuelo.EnVuelo, avion.EstadoDeVuelo);
    }

    [Fact]
    public void Avion_RuedaPorLaPistaYEstaciona()
    {
        var avion = new Aeronave(Catalogo.F16, Bando.Jugador, Vector2.Zero, EstadoDeVuelo.Estacionada);
        avion.Rodar([new Vector2(100, 0), new Vector2(100, 50)]);

        Assert.Equal(EstadoDeVuelo.Rodando, avion.EstadoDeVuelo);

        for (int i = 0; i < 3600; i++)
        {
            avion.Avanzar(1 / 60f);
        }

        Assert.Equal(EstadoDeVuelo.Estacionada, avion.EstadoDeVuelo);
        Assert.Equal(0, avion.VelocidadActual);
        Assert.True(Vector2.Distance(avion.Posicion, new Vector2(100, 50)) < 1);
    }

    [Fact]
    public void Apache_DespegaAlRecibirOrden()
    {
        var helicoptero = new Aeronave(Catalogo.Apache, Bando.Jugador, Vector2.Zero, EstadoDeVuelo.Estacionada);

        helicoptero.MoverHacia(new Vector2(500, 0));
        helicoptero.Avanzar(3);   // arranca el motor
        helicoptero.Avanzar(1);

        Assert.Equal(1.5f, helicoptero.Altura);
        Assert.Equal(new Vector2(0, 0), helicoptero.Posicion);
        Assert.Equal(EstadoDeVuelo.Despegando, helicoptero.EstadoDeVuelo);

        for (int i = 0; i < 15; i++)
        {
            helicoptero.Avanzar(1);
        }
        Assert.True(helicoptero.Posicion.X > 0);
        Assert.Equal(Catalogo.Apache.AlturaDeVuelo, helicoptero.Altura);
        Assert.Equal(EstadoDeVuelo.EnVuelo, helicoptero.EstadoDeVuelo);
    }

    [Fact]
    public void Apache_SubeMasRapidoAMedidaQueGanaAltura()
    {
        var helicoptero = new Aeronave(Catalogo.Apache, Bando.Jugador, Vector2.Zero, EstadoDeVuelo.Estacionada);

        helicoptero.MoverHacia(new Vector2(500, 0));
        helicoptero.Avanzar(3);   // arranca el motor
        helicoptero.Avanzar(1);
        float primeraSubida = helicoptero.Altura;

        for (int i = 0; i < 4; i++)
        {
            helicoptero.Avanzar(1);
        }

        float alturaAntes = helicoptero.Altura;
        helicoptero.Avanzar(1);
        float otraSubida = helicoptero.Altura - alturaAntes;

        Assert.True(otraSubida > primeraSubida);
    }

    [Fact]
    public void Apache_NoSePasaDelDestino()
    {
        var helicoptero = new Aeronave(Catalogo.Apache, Bando.Jugador, Vector2.Zero);

        helicoptero.MoverHacia(new Vector2(200, 0));
        helicoptero.Avanzar(10);

        Assert.Equal(new Vector2(200, 0), helicoptero.Posicion);
    }

    [Fact]
    public void Apache_LlegaAUnDestinoCercano()
    {
        var helicoptero = new Aeronave(Catalogo.Apache, Bando.Jugador, Vector2.Zero);
        helicoptero.MoverHacia(new Vector2(0, 3));

        for (int cuadro = 0; cuadro < 300; cuadro++)
        {
            helicoptero.Avanzar(1f / 60);
        }

        Assert.Equal(new Vector2(0, 3), helicoptero.Posicion);
    }

    [Fact]
    public void Apache_NoVuelaMarchaAtras()
    {
        var helicoptero = new Aeronave(Catalogo.Apache, Bando.Jugador, Vector2.Zero);

        helicoptero.MoverHacia(new Vector2(-200, 0));
        helicoptero.Avanzar(0.1f);

        Assert.Equal(0, helicoptero.Posicion.X, 2);
    }

    [Fact]
    public void Apache_AterrizaAlLlegar()
    {
        var helicoptero = new Aeronave(Catalogo.Apache, Bando.Jugador, Vector2.Zero);
        helicoptero.Aterrizar(helicoptero.Posicion);
        helicoptero.Avanzar(1);
        helicoptero.Avanzar(3);
        helicoptero.Avanzar(3);

        Assert.Equal(EstadoDeVuelo.Estacionada, helicoptero.EstadoDeVuelo);
        Assert.Equal(0, helicoptero.Altura);
        Assert.Equal(new Vector2(0, 0), helicoptero.Posicion);
    }

    [Fact]
    public void Apache_OrdenNuevaCancelaElAterrizaje()
    {
        var helicoptero = new Aeronave(Catalogo.Apache, Bando.Jugador, Vector2.Zero);
        helicoptero.Aterrizar(helicoptero.Posicion);
        helicoptero.Avanzar(1);
        helicoptero.Avanzar(2);
        helicoptero.MoverHacia(new Vector2(500, 0));

        Assert.Equal(EstadoDeVuelo.Despegando, helicoptero.EstadoDeVuelo);

        helicoptero.Avanzar(3);

        Assert.Equal(EstadoDeVuelo.EnVuelo, helicoptero.EstadoDeVuelo);
        Assert.Equal(Catalogo.Apache.AlturaDeVuelo, helicoptero.Altura);
    }
}
