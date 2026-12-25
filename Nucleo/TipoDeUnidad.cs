using System.Collections.Generic;

namespace OldRealWar.Nucleo;

public enum Categoria
{
    Caza,
    Bombardero,
    Helicoptero
};

public record TipoDeUnidad(string Nombre, Categoria Categoria, int VidaMaxima, float Velocidad, float VelocidadDeGiro, float DistanciaDeDeteccion, float EcoRadar, IReadOnlyList<Armamento> Armamentos);
