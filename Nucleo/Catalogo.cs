namespace OldRealWar.Nucleo;

public static class Catalogo
{
    // Catálogo de Armas
    public static readonly Arma Canion = new Arma("Cañón", 5, 50, 400, 0.2f, TipoDeObjetivo.AireTierra);
    public static readonly Arma MisilAireAire = new Arma("Misil Aire-Aire", 40, 200, 250, 3, TipoDeObjetivo.Aire);
    public static readonly Arma MisilAireTierra = new Arma("Misil Aire-Tierra", 40, 200, 250, 3, TipoDeObjetivo.Tierra);
    public static readonly Arma BombaGuiada = new Arma("Bomba Guiada", 120, 80, 100, 4, TipoDeObjetivo.Tierra);

    // Catálogo de Tipo de Unidad

    // ---------- Aviones ----------
    public static readonly TipoDeUnidad F16 = new TipoDeUnidad("F-16", Categoria.Caza, 100, 60, 90, 300, 1, [new Armamento(Canion, 200), new Armamento(MisilAireAire, 6)]);
    public static readonly TipoDeUnidad F117 = new TipoDeUnidad("F-117", Categoria.Bombardero, 80, 45, 45, 200, 0.2f, [new Armamento(BombaGuiada, 2)]);

    public static readonly TipoDeUnidad Apache = new TipoDeUnidad("Apache", Categoria.Helicoptero, 120, 40, 120, 200, 0.8f, [new Armamento(Canion, 400), new Armamento(MisilAireAire, 8), new Armamento(MisilAireTierra, 8)]);

};
