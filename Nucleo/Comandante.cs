using System.Collections.Generic;
using System.Numerics;

namespace OldRealWar.Nucleo;

public class Comandante
{
    private readonly List<Unidad> _seleccionadas = new();

    public void Seleccionar(Unidad unidad)
    {
        _seleccionadas.Clear();
        _seleccionadas.Add(unidad);
    }

    public void SumarASeleccion(Unidad unidad)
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

    public bool EstaSeleccionada(Unidad unidad)
    {
        return _seleccionadas.Contains(unidad);
    }

    public void OrdenarAterrizar(Aeropuerto aeropuerto)
    {
        foreach (Unidad unidad in _seleccionadas)
        {
            if (unidad is not Aeronave aeronave)
            {
                continue;
            }

            if (aeronave.TipoDeUnidad.PuedeDetenerse)
            {
                PlazaAeropuerto plazaAeropuerto = aeropuerto.PedirPlaza(aeronave);

                if (plazaAeropuerto != null)
                {
                    aeronave.Aterrizar(plazaAeropuerto.Posicion);
                }
                else
                {
                    aeronave.MoverHacia(aeropuerto.Posicion);
                }
            }
            else
            {
                aeronave.EntrarAlCircuitoDeAterrizaje(aeropuerto.Pista);
            }
        }
    }
}
