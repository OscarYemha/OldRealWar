using System;
using System.Collections.Generic;
using System.Numerics;

namespace OldRealWar.Nucleo;

public static class Curvas
{
    public static List<Vector2> Redondear(Vector2 inicio, IEnumerable<Vector2> ruta, float radio)
    {
        List<Vector2> puntos = [inicio, .. ruta];
        var curva = new List<Vector2>();

        for (int i = 1; i < puntos.Count - 1; i++)
        {
            Vector2 esquina = puntos[i];
            float antes = Vector2.Distance(puntos[i - 1], esquina);
            float despues = Vector2.Distance(esquina, puntos[i + 1]);
            float recorte = Math.Min(radio, Math.Min(antes, despues) / 2);

            if (recorte < 0.5f)
            {
                curva.Add(esquina);
                continue;
            }

            Vector2 entrada = Vector2.Lerp(esquina, puntos[i - 1], recorte / antes);
            Vector2 salida = Vector2.Lerp(esquina, puntos[i + 1], recorte / despues);

            for (int paso = 0; paso <= 40; paso++)
            {
                float t = paso / 40f;
                curva.Add(Vector2.Lerp(Vector2.Lerp(entrada, esquina, t), Vector2.Lerp(esquina, salida, t), t));
            }
        }

        curva.Add(puntos[^1]);
        return curva;
    }
}
