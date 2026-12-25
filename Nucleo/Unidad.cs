using System;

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

    public Unidad(TipoDeUnidad tipoDeUnidad, Bando bando)
    {
        if (tipoDeUnidad.VidaMaxima <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tipoDeUnidad.VidaMaxima), "La vida inicial debe ser mayor a 0");
        }

        TipoDeUnidad = tipoDeUnidad;
        Bando = bando;
        Vida = tipoDeUnidad.VidaMaxima;
    }

    public void RecibirDanio(int cantidad)
    {
        if (cantidad <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cantidad), "El daño debe ser mayor a 0");
        }

        Vida = Math.Max(0, Vida - cantidad);
    }

};
