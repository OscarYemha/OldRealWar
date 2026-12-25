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
    public int Vida { get; private set; }
    public bool EstaVivo => Vida > 0;
    public Vector2 Posicion { get; private set; }
    public Vector2 Destino { get; private set; }

    public Unidad(TipoDeUnidad tipoDeUnidad, Bando bando, Vector2 posicion)
    {
        if (tipoDeUnidad.VidaMaxima <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tipoDeUnidad.VidaMaxima), "La vida inicial debe ser mayor a 0");
        }

        TipoDeUnidad = tipoDeUnidad;
        Bando = bando;
        Vida = tipoDeUnidad.VidaMaxima;
        Posicion = posicion;
        Destino = posicion;
    }

    public void RecibirDanio(int cantidad)
    {
        if (cantidad <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cantidad), "El daño debe ser mayor a 0");
        }

        Vida = Math.Max(0, Vida - cantidad);
    }

    public void MoverHacia(Vector2 destino)
    {
        Destino = destino;
    }

    public void Avanzar(float segundos)
    {
        float distanciaRecorrida = segundos * TipoDeUnidad.Velocidad;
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
