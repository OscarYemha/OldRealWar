using System;

namespace OldRealWar.Nucleo;

public enum Modelo
{
    F16,
    F117,
    Apache,
    C130,
    Su27,
    SR71,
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
    public static readonly TipoDeUnidad F16 = new TipoDeUnidad(Nombre: "F-16", Categoria: Categoria.Caza, Blindaje: 0.1f, Envergadura: 10, VelocidadMinima: 240, VelocidadCrucero: 885, VelocidadMaxima: 2400, Aceleracion: 7, VelocidadDeGiro: 20, InclinacionMaxima: 80, DistanciaDeDeteccion: 300, EcoRadar: 1, Armamentos: [new Armamento(Canion, 500), new Armamento(MisilAireAire, 6)]);
    public static readonly TipoDeUnidad F117 = new TipoDeUnidad(Nombre: "F-117", Categoria: Categoria.Bombardero, Blindaje: 0.05f, Envergadura: 13.2f, VelocidadMinima: 280, VelocidadCrucero: 885, VelocidadMaxima: 990, Aceleracion: 4, Frenado: 22f, VelocidadDeGiro: 12, InclinacionMaxima: 70, DistanciaDeDeteccion: 200, EcoRadar: 0.2f, Armamentos: [new Armamento(BombaGuiada, 2)]);

    public static readonly TipoDeUnidad C130 = new TipoDeUnidad(Nombre: "C-130", Categoria: Categoria.TransporteAereo, Blindaje: 0.15f, Envergadura: 40.4f, VelocidadMinima: 200, VelocidadCrucero: 541, VelocidadMaxima: 589, Aceleracion: 2, Frenado: 18f, VelocidadDeGiro: 8, InclinacionMaxima: 30, DistanciaDeDeteccion: 100, EcoRadar: 2, Armamentos: []);

    public static readonly TipoDeUnidad Su27 = new TipoDeUnidad(Nombre: "Su-27", Categoria: Categoria.Caza, Blindaje: 0.12f, Envergadura: 14.7f, VelocidadMinima: 230, VelocidadCrucero: 900, VelocidadMaxima: 2500, Aceleracion: 7, VelocidadDeGiro: 20, InclinacionMaxima: 80, DistanciaDeDeteccion: 350, EcoRadar: 1.5f, Armamentos: [new Armamento(Canion, 150), new Armamento(MisilAireAire, 10)]);

    public static readonly TipoDeUnidad SR71 = new TipoDeUnidad(Nombre: "SR-71", Categoria: Categoria.Reconocimiento, Blindaje: 0.05f, Envergadura: 16.9f, VelocidadMinima: 270, VelocidadCrucero: 1500, VelocidadMaxima: 3500, Aceleracion: 2.5f, AlturaDeVuelo: 150, Frenado: 12f, FrenadoEnVuelo: 160f, VelocidadDeGiro: 10, InclinacionMaxima: 45, DistanciaDeDeteccion: 600, EcoRadar: 0.5f, Armamentos: []);

    // ---------- Helicópteros ----------
    public static readonly TipoDeUnidad Apache = new TipoDeUnidad(Nombre: "Apache", Categoria: Categoria.Helicoptero, Blindaje: 0.3f, Envergadura: 14.6f, VelocidadMinima: 0, VelocidadCrucero: 265, VelocidadMaxima: 293, Aceleracion: 6, AlturaDeVuelo: 40, VelocidadDeGiro: 60, InclinacionMaxima: 45, DistanciaDeDeteccion: 200, EcoRadar: 0.8f, Armamentos: [new Armamento(Canion, 1200), new Armamento(MisilAireAire, 8), new Armamento(MisilAireTierra, 8)]);

    public static TipoDeUnidad Obtener(Modelo modelo) => modelo switch
    {
        Modelo.F16 => F16,
        Modelo.F117 => F117,
        Modelo.Apache => Apache,
        Modelo.C130 => C130,
        Modelo.Su27 => Su27,
        Modelo.SR71 => SR71,
        _ => throw new ArgumentOutOfRangeException(nameof(modelo))
    };
};
