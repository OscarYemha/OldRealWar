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
    public const float DistanciaDeFrenado = 25f;
    public int Vida { get; private set; } = VidaMaxima;
    public bool EstaVivo => Vida > 0;
    public Vector2 Posicion { get; private set; }
    public Vector2 Destino { get; private set; }
    public float Rumbo { get; private set; }
    public float VelocidadActual { get; private set; }

    public Unidad(TipoDeUnidad tipoDeUnidad, Bando bando, Vector2 posicion)
    {
        TipoDeUnidad = tipoDeUnidad;
        Bando = bando;
        Posicion = posicion;
        Destino = posicion;
        VelocidadActual = tipoDeUnidad.VelocidadMinima;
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
            VelocidadActual = TipoDeUnidad.VelocidadMinima;
            return;
        }

        Vector2 direccion = Vector2.Normalize(Destino - Posicion);

        float rumboDeseado = MathF.Atan2(direccion.Y, direccion.X) * 180 / MathF.PI;
        float giroMaximo = segundos * Escala.GiroAEscala(TipoDeUnidad.VelocidadDeGiro);
        Rumbo = Angulos.GirarHacia(Rumbo, rumboDeseado, giroMaximo);
        
        float radianes = Rumbo * MathF.PI / 180;
        Vector2 frente = new Vector2(MathF.Cos(radianes), MathF.Sin(radianes));
        float alineacion = Math.Max(0, Vector2.Dot(frente, direccion));
        float cercania = Math.Min(1, distanciaRestante / DistanciaDeFrenado);

        float velocidadDeseada = Math.Max(TipoDeUnidad.VelocidadMinima, TipoDeUnidad.VelocidadCrucero * alineacion * cercania);
        float aumentoMaximo = segundos * Escala.AceleracionAKmh(TipoDeUnidad.Aceleracion);
        VelocidadActual = Math.Min(velocidadDeseada, VelocidadActual + aumentoMaximo);

        Posicion += frente * segundos * Escala.KmhAMetros(VelocidadActual);
    }

};
