using System;

namespace OldRealWar.Nucleo;

public static class Angulos
{
    public static float GirarHacia(float actual, float objetivo, float maximo)
    {
        float diferencia = MathF.IEEERemainder(objetivo - actual, 360);
        return actual + Math.Clamp(diferencia, -maximo, maximo);
    }
}
