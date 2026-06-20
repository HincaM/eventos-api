using Eventos.Infrastructure.Services;
using Xunit;

namespace Eventos.Tests.Infrastructure;

public class CodigoReservaGeneratorTests
{
    [Fact]
    public void GenerarCodigo_DevuelveFormatoEV6Digitos_RF04()
    {
        var generador = new CodigoReservaGenerator();

        var codigo = generador.GenerarCodigo();

        Assert.Matches(@"^EV-\d{6}$", codigo);
    }
}
