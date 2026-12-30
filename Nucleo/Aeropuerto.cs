using System.Numerics;
using System.Collections.Generic;
using System;

namespace OldRealWar.Nucleo;

public class Aeropuerto
{
    private readonly List<PlazaAeropuerto> _plazas = new();
    public Vector2 Posicion { get; }
    public Pista Pista { get; }
    public CallesDeRodaje Calles { get; }
    public const float MedioAncho = 600f;
    public const float LimiteFondo = -310f;
    public const float LimiteFrente = 120f;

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

        foreach (PlazaAeropuerto plazaAeropuerto in _plazas)
        {
            if (plazaAeropuerto.EstaLibre && plazaAeropuerto.Tipo == tipoBuscado)
            {
                plazaAeropuerto.ReservarPlaza(aeronaveOcupante);
                return plazaAeropuerto;
            }
        }

        return null;
    }

    public bool Contiene(Vector2 punto)
    {
        Vector2 distancia = punto - Posicion;

        return Math.Abs(distancia.X) <= MedioAncho
            && distancia.Y >= LimiteFondo
            && distancia.Y <= LimiteFrente;
    }
}
