namespace OldRealWar.Nucleo;

public static class Escala
{
    public const float VelocidadDelJuego = 0.5f;
    public const float GiroDelJuego = 2f;
    public const float AceleracionDelJuego = 6f;
    public const float AceleracionDeDespegue = 1.2f;

    public static float KmhAMetros(float kilometrosPorHora)
    {
        return (kilometrosPorHora / 3.6f) * VelocidadDelJuego;
    }

    public static float GiroAEscala(float gradosPorSegundo)
    {
        return gradosPorSegundo * GiroDelJuego;
    }

    public static float AceleracionAKmh(float metrosPorSegundo)
    {
        return (metrosPorSegundo * 3.6f) * AceleracionDelJuego;
    }

    public static float AceleracionDeDespegueAKmh(float metrosPorSegundo)
    {
        return (metrosPorSegundo * 3.6f) * AceleracionDeDespegue;
    }
}
