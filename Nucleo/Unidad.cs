using System;
using System.Numerics;

namespace OldRealWar.Nucleo;


public enum Bando
{
    Jugador,
    Enemigo
};

public enum EstadoDeVuelo
{
    Estacionada,
    Despegando,
    EnVuelo,
    Aterrizando,
}

public enum TramoDeCircuitoDeAterrizaje
{
    Ninguno,
    HaciaInicial,
    Inicial,
    Basica,
    Final
}

public class Unidad
{
    public TipoDeUnidad TipoDeUnidad { get; }
    public Bando Bando { get; }
    public const int VidaMaxima = 100;
    public const float DistanciaDeFrenado = 25f;
    public int Vida { get; private set; } = VidaMaxima;
    public bool EstaVivo => Vida > 0;
    public Vector2 Posicion { get; private set; }
    public Vector2 Destino { get; private set; }
    public float Rumbo { get; private set; }
    public float Altura { get; private set; }
    public EstadoDeVuelo EstadoDeVuelo { get; private set; }
    public float VelocidadActual { get; private set; }
    public const float RadioDeLlegada = 10f;
    public const float AlturaDeVuelo = 60f;
    public const float VelocidadDeAscenso = 10f;
    public const float FrenadoEnVueloParaEntrarACircuitoAterrizaje = 40f;
    private const float AlturaDeSalidaHelicoptero = 20f;
    private bool _enEspera;
    private bool _aterrizaAlLlegar;
    private const float TiempoDeArranqueMotor = 3f;
    public float Potencia { get; private set; }
    public TramoDeCircuitoDeAterrizaje Tramo { get; private set; }
    private Pista _pista;
    private float RadioDeGiroActual => Escala.KmhAMetros(VelocidadActual) / (Escala.GiroAEscala(TipoDeUnidad.VelocidadDeGiro) * MathF.PI / 180);
    public const float DistanciaDeDescenso = Pista.SeparacionDePistaEnInicial + Pista.DistanciaDeFinal;
    public const float FrenadoEnPista = 22f;
    public const float VelocidadDeApoyo = 1.5f;

    private Vector2 Frente
    {
        get
        {
            float radianes = Rumbo * MathF.PI / 180;
            return new Vector2(MathF.Cos(radianes), MathF.Sin(radianes));
        }
    }

    public Unidad(TipoDeUnidad tipoDeUnidad, Bando bando, Vector2 posicion, EstadoDeVuelo estadoDeVuelo = EstadoDeVuelo.EnVuelo)
    {
        TipoDeUnidad = tipoDeUnidad;
        Bando = bando;
        Posicion = posicion;
        Destino = posicion;
        EstadoDeVuelo = estadoDeVuelo;
        VelocidadActual = estadoDeVuelo == EstadoDeVuelo.Estacionada ? 0 : tipoDeUnidad.VelocidadCrucero;
        Altura = EstadoDeVuelo == EstadoDeVuelo.Estacionada ? 0 : AlturaDeVuelo;
        Potencia = EstadoDeVuelo == EstadoDeVuelo.Estacionada ? 0 : 1;
    }

    public void Despegar()
    {
        if (EstadoDeVuelo == EstadoDeVuelo.Estacionada || EstadoDeVuelo == EstadoDeVuelo.Aterrizando)
        {
            EstadoDeVuelo = EstadoDeVuelo.Despegando;
        }
    }

    private void ActualizarPotencia(float segundos)
    {
        float potenciaDeseada = EstadoDeVuelo == EstadoDeVuelo.Estacionada ? 0 : 1;
        float cambioMaximo = segundos / TiempoDeArranqueMotor;

        Potencia += Math.Clamp(potenciaDeseada - Potencia, -cambioMaximo, cambioMaximo);
    }

    private void CarreraPorPista(float segundos)
    {
        float aumentoMaximo = segundos * Escala.AceleracionDeDespegueAKmh(TipoDeUnidad.Aceleracion);
        VelocidadActual = Math.Min(TipoDeUnidad.VelocidadCrucero, VelocidadActual + aumentoMaximo);

        Posicion += Frente * segundos * Escala.KmhAMetros(VelocidadActual);

        if (VelocidadActual >= TipoDeUnidad.VelocidadDeDespegue)
        {
            Ascender(segundos);
        }
    }

    private void Ascender(float segundos)
    {
        Altura = Math.Min(AlturaDeVuelo, Altura + segundos * VelocidadDeAscenso);

        if (Altura == AlturaDeVuelo)
        {
            EstadoDeVuelo = EstadoDeVuelo.EnVuelo;
        }
    }

    private void Descender(float segundos)
    {
        float velocidadDeDescenso = Math.Clamp(Altura * 0.6f, VelocidadDeApoyo, VelocidadDeAscenso);

        Altura = Math.Max(0, Altura - segundos * velocidadDeDescenso);

        if (Altura == 0)
        {
            EstadoDeVuelo = EstadoDeVuelo.Estacionada;
        }
    }

    private void DescenderEnCircuitoDeAterrizaje()
    {
        float distanciaAlPuntoDeToque = Vector2.Distance(Posicion, Destino);

        if (Tramo == TramoDeCircuitoDeAterrizaje.Basica)
        {
            distanciaAlPuntoDeToque += Vector2.Distance(_pista.VirajeAFinal, _pista.PuntoDeToque);
        }

        Altura = Math.Min(Altura, AlturaDeVuelo * distanciaAlPuntoDeToque / DistanciaDeDescenso);
    }

    public void Aterrizar(Vector2 lugar)
    {
        MoverHacia(lugar);
        _aterrizaAlLlegar = true;
    }

    private void TocarPista()
    {
        Altura = 0;
        Tramo = TramoDeCircuitoDeAterrizaje.Ninguno;
        EstadoDeVuelo = EstadoDeVuelo.Aterrizando;
    }

    public void EntrarAlCircuitoDeAterrizaje(Pista pista)
    {
        MoverHacia(pista.EntradaAInicial);
        _pista = pista;
        Tramo = TramoDeCircuitoDeAterrizaje.HaciaInicial;
    }

    private void SiguienteTramoDeCircuitoDeAterrizaje()
    {
        switch(Tramo)
        {
            case TramoDeCircuitoDeAterrizaje.HaciaInicial:
                Tramo = TramoDeCircuitoDeAterrizaje.Inicial;
                Destino = _pista.VirajeABasica;
                break;
            
            case TramoDeCircuitoDeAterrizaje.Inicial:
                Tramo = TramoDeCircuitoDeAterrizaje.Basica;
                Destino = _pista.VirajeAFinal;
                break;

            case TramoDeCircuitoDeAterrizaje.Basica:
                Tramo = TramoDeCircuitoDeAterrizaje.Final;
                Destino = _pista.PuntoDeToque;
                break;

            case TramoDeCircuitoDeAterrizaje.Final:
                Tramo = TramoDeCircuitoDeAterrizaje.Ninguno;
                break;

            default:
                break;
        }
    }

    public void RecibirDanio(int cantidad)
    {
        if (cantidad <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cantidad), "El daño debe ser mayor a 0");
        }

        int danioFinal = (int)MathF.Round(cantidad * (1 - TipoDeUnidad.Blindaje));
        Vida = Math.Max(0, Vida - danioFinal);
    }

    public void MoverHacia(Vector2 destino)
    {
        Destino = destino;
        _enEspera = false;
        _aterrizaAlLlegar = false;
        Tramo = TramoDeCircuitoDeAterrizaje.Ninguno;

        Despegar();
    }

    public void Avanzar(float segundos)
    {
        bool motorListo = Potencia == 1;
        ActualizarPotencia(segundos);

        if (EstadoDeVuelo == EstadoDeVuelo.Estacionada)
        {
            return;
        }

        if (EstadoDeVuelo == EstadoDeVuelo.Despegando)
        {
            if (!motorListo)
            {
                return;
            }

            if (TipoDeUnidad.PuedeDetenerse)
            {
                Ascender(segundos);
                if (Altura < AlturaDeSalidaHelicoptero)
                {
                    return;
                }
            }
            else
            {
                CarreraPorPista(segundos);
                return;
            }
        }

        if (EstadoDeVuelo == EstadoDeVuelo.Aterrizando)
        {
            if (TipoDeUnidad.PuedeDetenerse)
            {
                Descender(segundos);
            }
            else
            {
                FrenarEnPista(segundos);
            }

            return;
        }

        float distanciaRecorrida = segundos * Escala.KmhAMetros(TipoDeUnidad.VelocidadCrucero);

        if (Tramo != TramoDeCircuitoDeAterrizaje.Ninguno && Vector2.Distance(Posicion, Destino) <= RadioDeGiroActual && Tramo != TramoDeCircuitoDeAterrizaje.Final)
        {
            SiguienteTramoDeCircuitoDeAterrizaje();
        }

        float distanciaRestante = Vector2.Distance(Posicion, Destino);

        if(distanciaRestante <= distanciaRecorrida && TipoDeUnidad.PuedeDetenerse)
        {
            Posicion = Destino;
            VelocidadActual = TipoDeUnidad.VelocidadMinima;

            if (_aterrizaAlLlegar)
            {
                EstadoDeVuelo = EstadoDeVuelo.Aterrizando;
            }

            return;
        }

        Vector2 direccion = distanciaRestante > 0 ? Vector2.Normalize(Destino - Posicion) : Vector2.UnitX;

        float rumboDeseado = MathF.Atan2(direccion.Y, direccion.X) * 180 / MathF.PI;

        if (!TipoDeUnidad.PuedeDetenerse && distanciaRestante <= RadioDeLlegada && Tramo == TramoDeCircuitoDeAterrizaje.Ninguno)
        {
            _enEspera = true;
        }
        if(_enEspera)
        {
            float proporcion = TipoDeUnidad.RadioDeGiro * 1.2f / distanciaRestante;
            rumboDeseado += Math.Min(150, 90 * proporcion * proporcion);
        }

        float giroMaximo = segundos * Escala.GiroAEscala(TipoDeUnidad.VelocidadDeGiro);
        Rumbo = Angulos.GirarHacia(Rumbo, rumboDeseado, giroMaximo);
        
        float alineacion = Math.Max(0, Vector2.Dot(Frente, direccion));
        float cercania = Math.Min(1, distanciaRestante / DistanciaDeFrenado);

        float velocidadSegunTipo = TipoDeUnidad.PuedeDetenerse ? TipoDeUnidad.VelocidadCrucero * alineacion * cercania : VelocidadDeTramoCircuitoDeAterrizaje;
        float velocidadDeseada = Math.Max(TipoDeUnidad.VelocidadMinima, velocidadSegunTipo);
        float aumentoMaximo = segundos * Escala.AceleracionAKmh(TipoDeUnidad.Aceleracion);
        float frenadoMaximo = TipoDeUnidad.PuedeDetenerse ? VelocidadActual : segundos * FrenadoEnVueloParaEntrarACircuitoAterrizaje;
        VelocidadActual += Math.Clamp(velocidadDeseada - VelocidadActual, -frenadoMaximo, aumentoMaximo);

        Posicion += Frente * segundos * Escala.KmhAMetros(VelocidadActual);

        if (Tramo == TramoDeCircuitoDeAterrizaje.Basica || Tramo == TramoDeCircuitoDeAterrizaje.Final)
        {
            DescenderEnCircuitoDeAterrizaje();
        }

        if (Tramo == TramoDeCircuitoDeAterrizaje.Final
                && Vector2.Dot(Destino - Posicion, _pista.Direccion) <= 0)
        {
            TocarPista();
        }

    }

    private float VelocidadDeTramoCircuitoDeAterrizaje => Tramo switch
    {
        TramoDeCircuitoDeAterrizaje.Inicial => TipoDeUnidad.VelocidadMinima * 1.6f,
        TramoDeCircuitoDeAterrizaje.Basica => TipoDeUnidad.VelocidadMinima * 1.4f,
        TramoDeCircuitoDeAterrizaje.Final => TipoDeUnidad.VelocidadMinima * 1.3f,
        _ => TipoDeUnidad.VelocidadCrucero
    };

    private void FrenarEnPista(float segundos)
    {
        VelocidadActual = Math.Max(0, VelocidadActual - segundos * FrenadoEnPista);

        Posicion += Frente * segundos * Escala.KmhAMetros(VelocidadActual);

        if (VelocidadActual == 0)
        {
            EstadoDeVuelo = EstadoDeVuelo.Estacionada;
        }
    }
};
