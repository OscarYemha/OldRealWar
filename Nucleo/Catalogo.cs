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
    public static readonly Arma Canion = new Arma(Nombre: "Cañón", DanioCausado: 5, Alcance: 50, VelocidadDelProyectil: 400, TiempoEntreDisparos: 0.2f, TipoDeObjetivo: TipoDeObjetivo.AireTierra);
    public static readonly Arma MisilAireAire = new Arma(Nombre: "Misil Aire-Aire", DanioCausado: 40, Alcance: 200, VelocidadDelProyectil: 250, TiempoEntreDisparos: 3, TipoDeObjetivo: TipoDeObjetivo.Aire);
    public static readonly Arma MisilAireTierra = new Arma(Nombre: "Misil Aire-Tierra", DanioCausado: 40, Alcance: 200, VelocidadDelProyectil: 250, TiempoEntreDisparos: 3, TipoDeObjetivo: TipoDeObjetivo.Tierra);
    public static readonly Arma BombaGuiada = new Arma(Nombre: "Bomba Guiada", DanioCausado: 120, Alcance: 80, VelocidadDelProyectil: 100, TiempoEntreDisparos: 4, TipoDeObjetivo: TipoDeObjetivo.Tierra);

    // Catálogo de Tipo de Unidad

    // ---------- Aviones ----------
    public static readonly TipoDeUnidad F16 = new TipoDeUnidad(Nombre: "F-16", Categoria: Categoria.Caza, Blindaje: 0.1f, VelocidadMinima: 240, VelocidadCrucero: 885, VelocidadMaxima: 2400, Aceleracion: 7, VelocidadDeGiro: 20, InclinacionMaxima: 80, DistanciaDeDeteccion: 300, EcoRadar: 1, [new Armamento(Canion, 500), new Armamento(MisilAireAire, 6)]);
    public static readonly TipoDeUnidad F117 = new TipoDeUnidad(Nombre: "F-117", Categoria: Categoria.Bombardero, Blindaje: 0.05f, VelocidadMinima: 280, VelocidadCrucero: 885, VelocidadMaxima: 990, Aceleracion: 4, VelocidadDeGiro: 12, InclinacionMaxima: 70, DistanciaDeDeteccion: 200, EcoRadar: 0.2f, [new Armamento(BombaGuiada, 2)]);

    // ---------- Helicópteros ----------
    public static readonly TipoDeUnidad Apache = new TipoDeUnidad(Nombre: "Apache", Categoria: Categoria.Helicoptero, Blindaje: 0.3f, VelocidadMinima: 0, VelocidadCrucero: 265, VelocidadMaxima: 293, Aceleracion: 6, VelocidadDeGiro: 60, InclinacionMaxima: 45, DistanciaDeDeteccion: 200, EcoRadar: 0.8f, [new Armamento(Canion, 1200), new Armamento(MisilAireAire, 8), new Armamento(MisilAireTierra, 8)]);

    public static TipoDeUnidad Obtener(Modelo modelo) => modelo switch
    {
        Modelo.F16 => F16,
        Modelo.F117 => F117,
        Modelo.Apache => Apache,
        _ => throw new ArgumentOutOfRangeException(nameof(modelo))
    };
};
