using System.Numerics;
using System.Collections.Generic;

namespace OldRealWar.Nucleo;

public class Aeropuerto
{
    private readonly List<PlazaAeropuerto> _plazas = new();
    public Vector2 Posicion { get; }

    public Aeropuerto(Vector2 posicion)
    {
        Posicion = posicion;
    }

    public void AgregarPlaza(Vector2 posicion)
    {
        _plazas.Add(new PlazaAeropuerto(posicion));
    }

    public PlazaAeropuerto PedirPlaza(Unidad aeronaveOcupante)
    {
        foreach (PlazaAeropuerto plazaAeropuerto in _plazas)
        {
            if (plazaAeropuerto.AeronaveOcupante == aeronaveOcupante)
            {
                return plazaAeropuerto;
            }
        }

        foreach (PlazaAeropuerto plazaAeropuerto in _plazas)
        {
            if (plazaAeropuerto.EstaLibre)
            {
                plazaAeropuerto.ReservarPlaza(aeronaveOcupante);
                return plazaAeropuerto;
            }
        }

        return null;
    }
}
