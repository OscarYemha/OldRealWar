using System;
using System.Numerics;
using System.Collections.Generic;

namespace OldRealWar.Nucleo;

public enum EstadoDeVuelo
{
    Estacionada,
    Despegando,
    EnVuelo,
    Aterrizando,
    Rodando,
}

public enum TramoDeCircuitoDeAterrizaje
{
    Ninguno,
    HaciaInicial,
    Inicial,
    Basica,
    Final,
    Incorporacion,
}

public class Aeronave : Unidad
{
    public const float DistanciaDeFrenado = 25f;
    private const float RumboEnPlaza = 90f;
    public float Altura { get; private set; }
    public EstadoDeVuelo EstadoDeVuelo { get; private set; }
    public const float RadioDeLlegada = 10f;
    public const float AlturaDeCircuitoDeAterrizaje = 60f;
    public const float VelocidadDeAscenso = 10f;
    public const float FrenadoEnVueloParaEntrarACircuitoAterrizaje = 80f;
    private const float AlturaDeSalidaHelicoptero = 20f;
    private bool _vaADespegar;
    private bool _enEspera;
    private bool _aterrizaAlLlegar;
    private const float TiempoDeArranqueMotor = 3f;
    public float Potencia { get; private set; }
    public TramoDeCircuitoDeAterrizaje Tramo { get; private set; }
    private Pista _pista;
    private Vector2 _inicioDeTramo;
    private Aeropuerto _aeropuerto;
    private const float DistanciaDeVistaEnCircuito = 100f;
    private bool SigueLinea => Tramo != TramoDeCircuitoDeAterrizaje.Ninguno && Tramo != TramoDeCircuitoDeAterrizaje.HaciaInicial;
    private bool PuedeEntrarAlCircuitoDeAterrizaje => Tramo != TramoDeCircuitoDeAterrizaje.HaciaInicial || VelocidadActual <= TipoDeUnidad.VelocidadMinima * 1.7f;
    private float VelocidadParaLlegarFrenado
    {
        get
        {
            float velocidadDeEntrada = TipoDeUnidad.VelocidadMinima * 1.6f;
            float distancia = Math.Max(0, Vector2.Distance(Posicion, Destino) - Pista.RadioDeViraje);

            return MathF.Sqrt(velocidadDeEntrada * velocidadDeEntrada + 2 * FrenadoEnVueloParaEntrarACircuitoAterrizaje * distancia / Escala.KmhAMetros(1));
        }
    }
    public const float DistanciaDeDescenso = Pista.SeparacionDePistaEnInicial + Pista.DistanciaDeFinal;
    public const float VelocidadDeApoyo = 1.5f;
    private float VelocidadVertical => Math.Clamp(Altura * 0.6f, VelocidadDeApoyo, VelocidadDeAscenso);
    private float AlturaFinDeDespegue => Math.Min(TipoDeUnidad.AlturaDeVuelo, AlturaDeCircuitoDeAterrizaje);
    public const float VelocidadDeRodaje = 75f;
    public const float VelocidadDeRodajeEnCurva = 30f;
    public const float GiroEnTierra = 20f;
    private const float DistanciaDeVista = 18f;
    private const float DistanciaDeVistaEnPista = 80f;
    private readonly Queue<Vector2> _ruta = new();

    public Aeronave(TipoDeUnidad tipoDeUnidad, Bando bando, Vector2 posicion, EstadoDeVuelo estadoDeVuelo = EstadoDeVuelo.EnVuelo) : base(tipoDeUnidad, bando, posicion)
    {
        EstadoDeVuelo = estadoDeVuelo;
        VelocidadActual = estadoDeVuelo == EstadoDeVuelo.Estacionada ? 0 : tipoDeUnidad.VelocidadCrucero;
        Altura = EstadoDeVuelo == EstadoDeVuelo.Estacionada ? 0 : TipoDeUnidad.AlturaDeVuelo;
        Potencia = EstadoDeVuelo == EstadoDeVuelo.Estacionada ? 0 : 1;
    }

    public void EstacionarEn(Aeropuerto aeropuerto, Vector2 plaza)
    {
        _aeropuerto = aeropuerto;
        _pista = aeropuerto.Pista;
        Posicion = plaza;
        Rumbo = RumboEnPlaza;
    }

    public void Rodar(IEnumerable<Vector2> ruta)
    {
        _ruta.Clear();

        foreach (Vector2 punto in Curvas.Redondear(Posicion, ruta, 20))
        {
            _ruta.Enqueue(punto);
        }

        EstadoDeVuelo = EstadoDeVuelo.Rodando;
    }

    private bool YaPaso(Vector2 punto)
    {
        return Vector2.Distance(Posicion, punto) <= 3f || Vector2.Dot(Frente, punto - Posicion) < 0;
    }

    private Vector2 PuntoAdelante()
    {
        Vector2 ultimo = Posicion;

        foreach (Vector2 punto in _ruta)
        {
            if (Vector2.Distance(Posicion, punto) > DistanciaDeVista)
            {
                return punto;
            }

            ultimo = punto;
        }

        return ultimo;
    }

    private float DesvioHacia(Vector2 punto)
    {
        if (Vector2.Distance(Posicion, punto) < 0.001f)
        {
            return 0;
        }

        Vector2 direccion = Vector2.Normalize(punto - Posicion);

        float coseno = Math.Clamp(Vector2.Dot(Frente, direccion), -1, 1);

        return MathF.Acos(coseno) * 180 / MathF.PI;
    }

    private void AvanzarRodando(float segundos)
    {
        if (_ruta.Count == 0)
        {
            VelocidadActual = 0;
            EstadoDeVuelo = EstadoDeVuelo.Estacionada;

            return;
        }

        while (_ruta.Count > 1 && YaPaso(_ruta.Peek()))
        {
            _ruta.Dequeue();
        }

        if (_vaADespegar && _ruta.Count == 1)
        {
            _vaADespegar = false;
            EstadoDeVuelo = EstadoDeVuelo.Despegando;

            return;
        }

        Vector2 punto = _ruta.Peek();
        bool esElUltimo = _ruta.Count == 1;
        float distancia = Vector2.Distance(Posicion, punto);

        if (esElUltimo && distancia <= 0.3f)
        {
            _ruta.Dequeue();

            return;
        }

        GirarEnTierra(punto, segundos);

        float desvioAdelante = DesvioHacia(PuntoAdelante());
        float cerrada = Math.Clamp((desvioAdelante - 12) / 12, 0, 1);
        float velocidadDeseada = float.Lerp(VelocidadDeRodaje, VelocidadDeRodajeEnCurva, cerrada);

        if (esElUltimo)
        {
            velocidadDeseada = Math.Min(velocidadDeseada, Math.Max(3f, distancia * 4));
        }

        VelocidadActual += Math.Clamp(velocidadDeseada - VelocidadActual, -40 * segundos, 20 * segundos);

        Posicion += Frente * segundos * Escala.KmhAMetros(VelocidadActual);
    }

    private void GirarEnTierra(Vector2 punto, float segundos)
    {
        Vector2 direccion = Vector2.Normalize(punto - Posicion);
        float rumboDeseado = MathF.Atan2(direccion.Y, direccion.X) * 180 / MathF.PI;

        float desvio = DesvioHacia(punto);
        float giroDisponible = Math.Min(GiroEnTierra, Escala.GiroAEscala(TipoDeUnidad.VelocidadDeGiro));
        float giroMaximo = segundos * Math.Min(giroDisponible, desvio * 2);
        Rumbo = Angulos.GirarHacia(Rumbo, rumboDeseado, giroMaximo);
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
        if (_pista != null)
        {
            GirarEnTierra(_pista.PuntoDelEje(Posicion, DistanciaDeVistaEnPista), segundos);
        }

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
        Altura = Math.Min(AlturaFinDeDespegue, Altura + segundos * VelocidadVertical);

        if (Altura == AlturaFinDeDespegue)
        {
            EstadoDeVuelo = EstadoDeVuelo.EnVuelo;
        }
    }

    private void Descender(float segundos)
    {
        Altura = Math.Max(0, Altura - segundos * VelocidadVertical);

        if (Altura == 0)
        {
            EstadoDeVuelo = EstadoDeVuelo.Estacionada;
        }
    }

    private void AjustarAltura(float segundos)
    {
        float alturaDeseada = Tramo == TramoDeCircuitoDeAterrizaje.Inicial ? AlturaDeCircuitoDeAterrizaje : TipoDeUnidad.AlturaDeVuelo;

        float cambioMaximo = segundos * VelocidadDeAscenso;
        Altura += Math.Clamp(alturaDeseada - Altura, -cambioMaximo, cambioMaximo);
    }

    private void DescenderEnCircuitoDeAterrizaje()
    {
        float distanciaAlPuntoDeToque = Vector2.Distance(Posicion, Destino);

        if (Tramo == TramoDeCircuitoDeAterrizaje.Basica)
        {
            distanciaAlPuntoDeToque += Vector2.Distance(_pista.VirajeAFinal, _pista.PuntoDeToque);
        }

        Altura = Math.Min(Altura, AlturaDeCircuitoDeAterrizaje * distanciaAlPuntoDeToque / DistanciaDeDescenso);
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

    public void EntrarAlCircuitoDeAterrizaje(Aeropuerto aeropuerto)
    {
        MoverHacia(aeropuerto.Pista.PuntoDeEncuentro(Posicion));
        _aeropuerto = aeropuerto;
        _pista = aeropuerto.Pista;
        Tramo = TramoDeCircuitoDeAterrizaje.HaciaInicial;
    }

    private void SiguienteTramoDeCircuitoDeAterrizaje()
    {
        _inicioDeTramo = Destino;

        switch (Tramo)
        {
            case TramoDeCircuitoDeAterrizaje.HaciaInicial:
                Tramo = TramoDeCircuitoDeAterrizaje.Incorporacion;
                Destino = _pista.VirajeAInicial;
                break;

            case TramoDeCircuitoDeAterrizaje.Incorporacion:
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

    public override void MoverHacia(Vector2 destino)
    {
        base.MoverHacia(destino);
        _enEspera = false;
        _aterrizaAlLlegar = false;
        Tramo = TramoDeCircuitoDeAterrizaje.Ninguno;

        if (EstadoDeVuelo == EstadoDeVuelo.Estacionada && !TipoDeUnidad.PuedeDetenerse)
        {
            List<Vector2> ruta = _aeropuerto?.RutaParaDespegar(this);

            if (ruta != null)
            {
                _vaADespegar = true;
                Rodar(ruta);
                return;
            }
        }

        Despegar();
    }

    public override void Avanzar(float segundos)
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

        if (EstadoDeVuelo == EstadoDeVuelo.Rodando)
        {
            if (motorListo)
            {
                AvanzarRodando(segundos);
            }

            return;
        }

        if (EstadoDeVuelo == EstadoDeVuelo.EnVuelo && Tramo != TramoDeCircuitoDeAterrizaje.Basica && Tramo != TramoDeCircuitoDeAterrizaje.Final)
        {
            AjustarAltura(segundos);
        }

        float distanciaRecorrida = segundos * Escala.KmhAMetros(TipoDeUnidad.VelocidadCrucero);

        if (Tramo != TramoDeCircuitoDeAterrizaje.Ninguno && Tramo != TramoDeCircuitoDeAterrizaje.Final && PuedeEntrarAlCircuitoDeAterrizaje && Vector2.Distance(Posicion, Destino) <= Pista.RadioDeViraje)
        {
            SiguienteTramoDeCircuitoDeAterrizaje();
        }

        float distanciaRestante = Vector2.Distance(Posicion, Destino);

        if (distanciaRestante <= distanciaRecorrida && TipoDeUnidad.PuedeDetenerse)
        {
            Posicion = Destino;
            VelocidadActual = TipoDeUnidad.VelocidadMinima;

            if (_aterrizaAlLlegar)
            {
                EstadoDeVuelo = EstadoDeVuelo.Aterrizando;
            }

            return;
        }

        Vector2 objetivo = SigueLinea ? Lineas.PuntoAdelante(_inicioDeTramo, Destino, Posicion, DistanciaDeVistaEnCircuito) : Destino;
        Vector2 direccion = distanciaRestante > 0 ? Vector2.Normalize(objetivo - Posicion) : Vector2.UnitX;

        float rumboDeseado = MathF.Atan2(direccion.Y, direccion.X) * 180 / MathF.PI;

        if (!TipoDeUnidad.PuedeDetenerse && distanciaRestante <= RadioDeLlegada && Tramo == TramoDeCircuitoDeAterrizaje.Ninguno)
        {
            _enEspera = true;
        }
        if (_enEspera)
        {
            float proporcion = TipoDeUnidad.RadioDeGiro * 1.2f / distanciaRestante;
            rumboDeseado += Math.Min(150, 90 * proporcion * proporcion);
        }

        float velocidadDeGiro = Escala.GiroAEscala(TipoDeUnidad.VelocidadDeGiro);

        if (SigueLinea)
        {
            velocidadDeGiro = Math.Min(velocidadDeGiro, Escala.KmhAMetros(VelocidadActual) / Pista.RadioDeViraje * 180 / MathF.PI);
        }

        float giroMaximo = segundos * velocidadDeGiro;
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
        TramoDeCircuitoDeAterrizaje.Incorporacion => TipoDeUnidad.VelocidadMinima * 1.6f,
        TramoDeCircuitoDeAterrizaje.HaciaInicial => Math.Min(TipoDeUnidad.VelocidadCrucero, VelocidadParaLlegarFrenado),
        _ => TipoDeUnidad.VelocidadCrucero
    };

    private void FrenarEnPista(float segundos)
    {
        GirarEnTierra(_pista.PuntoDelEje(Posicion, DistanciaDeVistaEnPista), segundos);

        VelocidadActual = Math.Max(0, VelocidadActual - segundos * TipoDeUnidad.Frenado);

        Posicion += Frente * segundos * Escala.KmhAMetros(VelocidadActual);

        if (VelocidadActual <= VelocidadDeRodaje)
        {
            List<Vector2> ruta = _aeropuerto.RutaDesdePista(this);

            if (ruta != null)
            {
                Rodar(ruta);
                return;
            }
        }

        if (VelocidadActual == 0)
        {
            EstadoDeVuelo = EstadoDeVuelo.Estacionada;
        }
    }
}
