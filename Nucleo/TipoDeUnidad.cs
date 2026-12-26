using System.Collections.Generic;

namespace OldRealWar.Nucleo;

public enum Categoria
{
    Caza,
    Bombardero,
    Helicoptero
};

// Velocidades estan en Km/h y Blindaje va de 0 a 1.
public record TipoDeUnidad(string Nombre, Categoria Categoria, int VidaMaxima, float Blindaje, float VelocidadMinima, float VelocidadCrucero, float VelocidadMaxima, float Aceleracion, float VelocidadDeGiro, int InclinacionMaxima, float DistanciaDeDeteccion, float EcoRadar, IReadOnlyList<Armamento> Armamentos);
