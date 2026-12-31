using System.Numerics;

namespace OldRealWar.Nucleo;

public static class Lineas
{
    public static Vector2 PuntoAdelante(Vector2 desde, Vector2 hasta, Vector2 posicion, float adelante)
    {
        Vector2 direccion = Vector2.Normalize(hasta - desde);
        float recorrido = Vector2.Dot(posicion - desde, direccion);

        return desde + direccion * (recorrido + adelante);
    }
}
