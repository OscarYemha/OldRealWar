namespace OldRealWar.Nucleo;

public enum TipoDeObjetivo
{
    Aire,
    Tierra,
    AireTierra
};


public record Arma(string Nombre, int DanioCausado, float Alcance, float VelocidadDelProyectil, float TiempoEntreDisparos, TipoDeObjetivo TipoDeObjetivo);
