using System.Numerics;

namespace OldRealWar.Nucleo;

public class Pista
{
    public const float DistanciaDeFinal = 700f;
    public const float SeparacionDePistaEnInicial = 450f;
    public const float DistanciaDeToque = 70f;
    public Vector2 Inicio { get; }
    public Vector2 Fin { get; }
    public Vector2 Direccion => Vector2.Normalize(Fin - Inicio);
    public Vector2 Costado => new Vector2(Direccion.Y, -Direccion.X);
    public Vector2 EntradaAInicial => Fin + Costado * SeparacionDePistaEnInicial;
    public Vector2 VirajeAFinal => Inicio - Direccion * DistanciaDeFinal;
    public Vector2 VirajeABasica => VirajeAFinal + Costado * SeparacionDePistaEnInicial;
    public Vector2 VirajeAInicial => EntradaAInicial + RadioDeViraje * Direccion;
    public Vector2 PuntoDeToque => Inicio + Direccion * DistanciaDeToque;
    public const float RadioDeViraje = 200f;
    public const float LargoDeIncorporacion = 1100f;

    public Pista(Vector2 inicio, Vector2 fin)
    {
        Inicio = inicio;
        Fin = fin;
    }

    public Vector2 PuntoDelEje(Vector2 posicion, float adelante)
    {
        return Lineas.PuntoAdelante(Inicio, Fin, posicion, adelante);
    }

    public Vector2 PuntoDeEncuentro(Vector2 posicion)
    {
        float lado = Vector2.Dot(posicion - VirajeAInicial, Costado) >= 0 ? 1 : -1;

        return VirajeAInicial + Costado * lado * LargoDeIncorporacion;
    }
}
