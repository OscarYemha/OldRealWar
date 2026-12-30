using System.Numerics;
using OldRealWar.Nucleo;

namespace Pruebas;

public class CallesDeRodajePruebas
{
    private static CallesDeRodaje CrearCalles()
    {
        return new CallesDeRodaje([-236, 0, 236], [-5, -50, -126, -202], -5);
    }

    [Fact]
    public void Ruta_EntraALaPlaza2DesdeAtras()
    {
        var calles = CrearCalles();

        List<Vector2> ruta = calles.RutaHasta(new Vector2(-130, -5), new Vector2(-141, -88));

        Assert.Equal(
        [
            new Vector2(-236, -5),
            new Vector2(-236, -126),
            new Vector2(-141, -126),
            new Vector2(-141, -88)
        ], ruta);
    }

    [Fact]
    public void Ruta_EligeLaColumnaMasConveniente()
    {
        var calles = CrearCalles();

        List<Vector2> ruta = calles.RutaHasta(new Vector2(-130, -5), new Vector2(-141, -88));

        Assert.Equal(new Vector2(-236, -5), ruta[0]);
    }

}
