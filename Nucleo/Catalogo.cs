using System;

namespace OldRealWar.Nucleo;

public enum Modelo
{
    F16,
    F117,
    Apache    
}

public static class Catalogo
{
    // Catálogo de Armas
    public static readonly Arma Canion = new Arma("Cañón", 5, 50, 400, 0.2f, TipoDeObjetivo.AireTierra);
    public static readonly Arma MisilAireAire = new Arma("Misil Aire-Aire", 40, 200, 250, 3, TipoDeObjetivo.Aire);
    public static readonly Arma MisilAireTierra = new Arma("Misil Aire-Tierra", 40, 200, 250, 3, TipoDeObjetivo.Tierra);
    public static readonly Arma BombaGuiada = new Arma("Bomba Guiada", 120, 80, 100, 4, TipoDeObjetivo.Tierra);

    // Catálogo de Tipo de Unidad

    // ---------- Aviones ----------
    public static readonly TipoDeUnidad F16 = new TipoDeUnidad(Nombre: "F-16", Categoria: Categoria.Caza, VidaMaxima: 100, Blindaje: 0.1f, VelocidadMinima: 240, VelocidadCrucero: 885, VelocidadMaxima: 2400, Aceleracion: 7, VelocidadDeGiro: 20, InclinacionMaxima: 80, DistanciaDeDeteccion: 300, EcoRadar: 1, [new Armamento(Canion, 200), new Armamento(MisilAireAire, 6)]);
    public static readonly TipoDeUnidad F117 = new TipoDeUnidad(Nombre: "F-117", Categoria: Categoria.Bombardero, VidaMaxima: 100, Blindaje: 0.05f, VelocidadMinima: 280, VelocidadCrucero: 885, VelocidadMaxima: 990, Aceleracion: 4, VelocidadDeGiro: 12, InclinacionMaxima: 70, DistanciaDeDeteccion: 200, EcoRadar: 0.2f, [new Armamento(BombaGuiada, 2)]);

    // ---------- Helicópteros ----------
    public static readonly TipoDeUnidad Apache = new TipoDeUnidad(Nombre: "Apache", Categoria: Categoria.Helicoptero, VidaMaxima: 100, Blindaje: 0.3f, VelocidadMinima: 0, VelocidadCrucero: 265, VelocidadMaxima: 293, Aceleracion: 6, VelocidadDeGiro: 60, InclinacionMaxima: 45, DistanciaDeDeteccion: 200, EcoRadar: 0.8f, [new Armamento(Canion, 400), new Armamento(MisilAireAire, 8), new Armamento(MisilAireTierra, 8)]);

    public static TipoDeUnidad Obtener(Modelo modelo) => modelo switch
    {
        Modelo.F16 => F16,
        Modelo.F117 => F117,
        Modelo.Apache => Apache,
        _ => throw new ArgumentOutOfRangeException(nameof(modelo))
    };
};
