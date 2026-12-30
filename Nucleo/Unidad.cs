using System;
using System.Numerics;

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
    public Vector2 Posicion { get; protected set; }
    public Vector2 Destino { get; protected set; }
    public float Rumbo { get; protected set; }
    public float VelocidadActual { get; protected set; }
    protected Vector2 Frente
    {
        get
        {
            float radianes = Rumbo * MathF.PI / 180;
            return new Vector2(MathF.Cos(radianes), MathF.Sin(radianes));
        }
    }

    protected Unidad(TipoDeUnidad tipoDeUnidad, Bando bando, Vector2 posicion)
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

    public virtual void MoverHacia(Vector2 destino)
    {
        Destino = destino;
    }

    public abstract void Avanzar(float segundos);
}
