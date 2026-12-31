using System;
using System.Collections.Generic;

namespace OldRealWar.Nucleo;

public enum Categoria
{
    Caza,
    Bombardero,
    Helicoptero,
    TransporteAereo,
    Reconocimiento,
};

// Velocidades estan en Km/h y Blindaje va de 0 a 1.
public record TipoDeUnidad(string Nombre, Categoria Categoria, float Blindaje, float Envergadura, float VelocidadMinima, float VelocidadCrucero, float VelocidadMaxima, float Aceleracion, float VelocidadDeGiro, float InclinacionMaxima, float DistanciaDeDeteccion, float EcoRadar, IReadOnlyList<Armamento> Armamentos, float Frenado = 16f, float AlturaDeVuelo = 60f, float FrenadoEnVuelo = 80f)
{
    public bool PuedeDetenerse => VelocidadMinima == 0;
    public float VelocidadDeDespegue => VelocidadMinima * 1.2f;
    public float RadioDeGiro => Escala.KmhAMetros(VelocidadCrucero) / (Escala.GiroAEscala(VelocidadDeGiro) * MathF.PI / 180);
}
