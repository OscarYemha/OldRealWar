using System.Numerics;

namespace OldRealWar.Nucleo;

public class PlazaAeropuerto
{
    public Vector2 Posicion { get; }
    public Unidad AeronaveOcupante { get; private set; }
    public bool EstaLibre => AeronaveOcupante == null;

    public PlazaAeropuerto(Vector2 posicion)
    {
        Posicion = posicion;
    }

    public void ReservarPlaza(Unidad aeronaveOcupante)
    {
        AeronaveOcupante = aeronaveOcupante;
    }

    public void LiberarPlaza()
    {
        AeronaveOcupante = null;
    }
}
