namespace OldRealWar.Nucleo;

public static class Escala
{
    public const float VelocidadDelJuego = 0.5f;
    public const float GiroDelJuego = 2f;

    public static float KmhAMetros(float kilometrosPorHora)
    {
        return (kilometrosPorHora / 3.6f) * VelocidadDelJuego;
    }

    public static float GiroAEscala(float gradosPorSegundo)
    {
        return gradosPorSegundo * GiroDelJuego;
    }
}
