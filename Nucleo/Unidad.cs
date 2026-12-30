using System;

namespace OldRealWar.Nucleo;

public enum Bando
{
    Jugador,
    Enemigo
};

public abstract class Unidad
{
    public TipoDeUnidad TipoDeUnidad { get; }
    public Bando Bando { get; }
    public const int VidaMaxima = 100;
    public int Vida { get; private set; } = VidaMaxima;
    public bool EstaVivo => Vida > 0;

    protected Unidad(TipoDeUnidad tipoDeUnidad, Bando bando)
    {
        TipoDeUnidad = tipoDeUnidad;
        Bando = bando;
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
}
