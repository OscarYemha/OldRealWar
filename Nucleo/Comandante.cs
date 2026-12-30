using System.Collections.Generic;
using System.Numerics;

namespace OldRealWar.Nucleo;

public class Comandante
{
    private readonly List<Aeronave> _seleccionadas = new();

    public void Seleccionar(Aeronave unidad)
    {
        _seleccionadas.Clear();
        _seleccionadas.Add(unidad);
    }

    public void SumarASeleccion(Aeronave unidad)
    {
        if (!EstaSeleccionada(unidad))
        {
            _seleccionadas.Add(unidad);
        }
    }

    public void Deseleccionar()
    {
        _seleccionadas.Clear();
    }

    public void OrdenarMover(Vector2 destino)
    {
        foreach (Aeronave unidad in _seleccionadas)
        {
            unidad.MoverHacia(destino);
        }
    }

    public bool EstaSeleccionada(Aeronave unidad)
    {
        return _seleccionadas.Contains(unidad);
    }

    public void OrdenarAterrizar(Aeropuerto aeropuerto)
    {
        foreach (Aeronave unidad in _seleccionadas)
        {
            if (unidad.TipoDeUnidad.PuedeDetenerse)
            {
                PlazaAeropuerto plazaAeropuerto = aeropuerto.PedirPlaza(unidad);

                if (plazaAeropuerto != null)
                {
                    unidad.Aterrizar(plazaAeropuerto.Posicion);
                }
                else
                {
                    unidad.MoverHacia(aeropuerto.Posicion);
                }
            }
            else
            {
                unidad.EntrarAlCircuitoDeAterrizaje(aeropuerto.Pista);
            }
        }
    }
}
