using OldRealWar.Nucleo;

namespace Pruebas;

public class TipoDeUnidadPruebas
{
    [Fact]
    public void F16_CalculaSuRadioDeGiro()
    {
        Assert.Equal(176.07f, Catalogo.F16.RadioDeGiro, 2);
    }
}
