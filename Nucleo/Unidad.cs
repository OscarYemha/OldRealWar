using System;
using System.Numerics;

namespace OldRealWar.Nucleo;


public enum Bando
{
    Jugador,
    Enemigo
};

public class Unidad
{
    public TipoDeUnidad TipoDeUnidad { get; }
    public Bando Bando { get; }
    public const int VidaMaxima = 100;
    public int Vida { get; private set; } = VidaMaxima;
    public bool EstaVivo => Vida > 0;
    public Vector2 Posicion { get; private set; }
    public Vector2 Destino { get; private set; }

    public Unidad(TipoDeUnidad tipoDeUnidad, Bando bando, Vector2 posicion)
    {
        TipoDeUnidad = tipoDeUnidad;
        Bando = bando;
        Posicion = posicion;
        Destino = posicion;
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
    }

    public void Avanzar(float segundos)
    {
        float distanciaRecorrida = segundos * Escala.KmhAMetros(TipoDeUnidad.VelocidadCrucero);
        float distanciaRestante = Vector2.Distance(Posicion, Destino);

        if(distanciaRestante <= distanciaRecorrida)
        {
            Posicion = Destino;
            return;
        }

        Vector2 direccion = Vector2.Normalize(Destino - Posicion);
        Posicion += direccion * distanciaRecorrida;
    }

};
