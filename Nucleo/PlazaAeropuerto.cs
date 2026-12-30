using System.Numerics;

namespace OldRealWar.Nucleo;

public enum TipoDePlaza
{
    Helipuerto,
    Avion,
    Alerta,
}

public class PlazaAeropuerto
{
    public Vector2 Posicion { get; }
    public Aeronave AeronaveOcupante { get; private set; }
    public bool EstaLibre => AeronaveOcupante == null;
    public TipoDePlaza Tipo { get; }

    public PlazaAeropuerto(Vector2 posicion, TipoDePlaza tipo)
    {
        Posicion = posicion;
        Tipo = tipo;
    }

    public void ReservarPlaza(Aeronave aeronaveOcupante)
    {
        AeronaveOcupante = aeronaveOcupante;
    }

    public void LiberarPlaza()
    {
        AeronaveOcupante = null;
    }
}
