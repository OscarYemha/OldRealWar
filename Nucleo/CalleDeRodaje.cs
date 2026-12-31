using System;
using System.Collections.Generic;
using System.Numerics;

namespace OldRealWar.Nucleo;

public class CallesDeRodaje
{
    private readonly List<float> _columnas;     // la X de oeste, centro y este
    private readonly List<float> _lineas;       // la Y de las cuatro líneas
    private readonly float _calleDeRodaje;      // la Y de la calle principal

    public CallesDeRodaje(List<float> columnas, List<float> lineas, float calleDeRodaje)
    {
        _columnas = columnas;
        _lineas = lineas;
        _calleDeRodaje = calleDeRodaje;
    }

    private float LineaDeFondo(Vector2 plaza)
    {
        float mejor = float.MinValue;

        foreach (float linea in _lineas)
        {
            if (linea < plaza.Y && linea > mejor)
            {
                mejor = linea;
            }
        }

        return mejor;
    }

    private float LineaDeFrente(Vector2 plaza)
    {
        float mejor = float.MaxValue;

        foreach (float linea in _lineas)
        {
            if (linea > plaza.Y && linea < mejor)
            {
                mejor = linea;
            }
        }

        return mejor;
    }

    public List<Vector2> RutaDesde(Vector2 plaza, Vector2 hasta)
    {
        float columna = ColumnaMasCorta(plaza, hasta);
        float frente = LineaDeFrente(plaza);

        return
        [
            new Vector2(plaza.X, frente),
            new Vector2(columna, frente),
            new Vector2(columna, _calleDeRodaje)
        ];
    }

    public List<Vector2> RutaHasta(Vector2 desde, Vector2 plaza)
    {
        float columna = ColumnaMasCorta(desde, plaza);
        float fondo = LineaDeFondo(plaza);

        return
        [
          new Vector2(columna, _calleDeRodaje),
          new Vector2(columna, fondo),
          new Vector2(plaza.X, fondo),
          plaza
        ];
    }

    private float ColumnaMasCorta(Vector2 desde, Vector2 plaza)
    {
        float mejor = 0;
        float menorDistancia = float.MaxValue;

        foreach (float columna in _columnas)
        {
            float distancia = Math.Abs(desde.X - columna) + Math.Abs(columna - plaza.X);

            if (distancia < menorDistancia)
            {
                menorDistancia = distancia;
                mejor = columna;
            }
        }

        return mejor;
    }
}
