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

    public void Deseleccionar()
    {
        _seleccionadas.Clear();
    }

    public void OrdenarMover(Vector2 destino)
    {
        foreach (Unidad unidad in _seleccionadas)
        {
            unidad.MoverHacia(destino);
        }
    }

    public bool EstaSeleccionada(Unidad unidad)
    {
        return _seleccionadas.Contains(unidad);
    }
}
