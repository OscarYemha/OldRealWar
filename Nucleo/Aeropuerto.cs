using System.Numerics;
using System.Collections.Generic;
using System;

namespace OldRealWar.Nucleo;

public class Aeropuerto
{
    private readonly List<PlazaAeropuerto> _plazas = new();
    private readonly List<SalidaDePista> _salidas = new();
    public Vector2 Posicion { get; }
    public Pista Pista { get; }
    public CallesDeRodaje Calles { get; }
    public const float MedioAncho = 600f;
    public const float LimiteFondo = -310f;
    public const float LimiteFrente = 120f;
    public const float DistanciaParaDoblarEnCalle = 30f;
    public const float DistanciaDeViraje = 40f;

    public Aeropuerto(Vector2 posicion, Pista pista = null, CallesDeRodaje calles = null)
    {
        Posicion = posicion;
        Pista = pista;
        Calles = calles;
    }

    public void AgregarPlaza(Vector2 posicion, TipoDePlaza tipo = TipoDePlaza.Helipuerto)
    {
        _plazas.Add(new PlazaAeropuerto(posicion, tipo));
    }

    public void Recibir(Aeronave aeronave)
    {
        PlazaAeropuerto plazaAeropuerto = PedirPlaza(aeronave);
        if (plazaAeropuerto != null)
        {
            aeronave.EstacionarEn(this, plazaAeropuerto.Posicion);
        }
    }

    public void AgregarSalida(Vector2 enPista, Vector2 enRodaje, bool esDiagonal = false)
    {
        _salidas.Add(new SalidaDePista(enPista, enRodaje, esDiagonal));
    }

    private SalidaDePista ProximaSalida(Vector2 posicion)
    {
        SalidaDePista mejor = null;
        float menorDistancia = float.MaxValue;

        foreach (SalidaDePista salida in _salidas)
        {
            float distancia = salida.EnPista.X - posicion.X;

            if (distancia < menorDistancia && distancia > DistanciaParaDoblarEnCalle)
            {
                menorDistancia = distancia;
                mejor = salida;
            }
        }

        return mejor;
    }

    private SalidaDePista EntradaPorCabecera()
    {
        SalidaDePista mejor = null;
        float menorX = float.MaxValue;

        foreach (SalidaDePista salida in _salidas)
        {
            if (salida.EnPista.X < menorX && !salida.EsDiagonal)
            {
                menorX = salida.EnPista.X;
                mejor = salida;
            }
        }

        return mejor;
    }

    public List<Vector2> RutaParaDespegar(Aeronave aeronave)
    {
        SalidaDePista entrada = EntradaPorCabecera();

        if (Calles == null || entrada == null || !_plazas.Exists(plaza => plaza.AeronaveOcupante == aeronave))
        {
            return null;
        }

        List<Vector2> ruta = Calles.RutaDesde(aeronave.Posicion, entrada.EnRodaje);
        ruta.Add(entrada.EnRodaje);
        ruta.Add(entrada.EnPista);
        ruta.Add(entrada.EnPista + Pista.Direccion * 40);

        return ruta;
    }

    public List<Vector2> RutaDesdePista(Aeronave aeronave)
    {
        SalidaDePista salida = ProximaSalida(aeronave.Posicion);

        if (Calles == null || salida == null)
        {
            return null;
        }

        PlazaAeropuerto plaza = PedirPlaza(aeronave);

        if (plaza == null)
        {
            return null;
        }

        List<Vector2> hastaLaPlaza = Calles.RutaHasta(salida.EnRodaje, plaza.Posicion);
        bool doblaHaciaAtras = hastaLaPlaza[0].X < salida.EnRodaje.X;

        List<Vector2> ruta = [];
        Vector2 haciaElRodaje = Vector2.Normalize(salida.EnRodaje - salida.EnPista);

        if (salida.EsDiagonal)
        {
            ruta.Add(salida.EnPista - Pista.Direccion * 35);
            ruta.Add(salida.EnPista + haciaElRodaje * 30);
        }
        else
        {
            ruta.Add(salida.EnPista);
        }

        if (salida.EsDiagonal && doblaHaciaAtras)
        {
            Vector2 viraje = salida.EnRodaje - haciaElRodaje * DistanciaDeViraje;

            ruta.Add(viraje);
            ruta.Add(new Vector2(viraje.X, salida.EnRodaje.Y));
        }
        else
        {
            ruta.Add(salida.EnRodaje);
        }

        ruta.AddRange(hastaLaPlaza);

        return ruta;
    }

    public PlazaAeropuerto PedirPlaza(Aeronave aeronaveOcupante)
    {
        foreach (PlazaAeropuerto plazaAeropuerto in _plazas)
        {
            if (plazaAeropuerto.AeronaveOcupante == aeronaveOcupante)
            {
                return plazaAeropuerto;
            }
        }

        TipoDePlaza tipoBuscado = aeronaveOcupante.TipoDeUnidad.PuedeDetenerse
            ? TipoDePlaza.Helipuerto
            : TipoDePlaza.Avion;

        Vector2 cabecera = Pista?.Inicio ?? Posicion;
        bool seAsignaCerca = aeronaveOcupante.TipoDeUnidad.PuedeDetenerse
            || aeronaveOcupante.TipoDeUnidad.Categoria == Categoria.Caza;

        PlazaAeropuerto mejor = null;
        float menorPuntaje = float.MaxValue;


        foreach (PlazaAeropuerto plazaAeropuerto in _plazas)
        {
            float distancia = Vector2.Distance(plazaAeropuerto.Posicion, cabecera);
            float puntaje = seAsignaCerca ? distancia : -distancia;

            if (!plazaAeropuerto.EstaLibre || plazaAeropuerto.Tipo != tipoBuscado)
            {
                continue;
            }

            if (puntaje < menorPuntaje)
            {
                menorPuntaje = puntaje;
                mejor = plazaAeropuerto;
            }
        }
        
        mejor?.ReservarPlaza(aeronaveOcupante);

        return mejor;
    }

    public bool Contiene(Vector2 punto)
    {
        Vector2 distancia = punto - Posicion;

        return Math.Abs(distancia.X) <= MedioAncho
            && distancia.Y >= LimiteFondo
            && distancia.Y <= LimiteFrente;
    }

}
