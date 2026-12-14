using Moq;
using Xunit;

namespace CalculoTarifa.Tests;

/// <summary>
/// Testes do Dia 1 — já prontos. NÃO mexa aqui antes de corrigir o código.
/// Eles esperam que CalculoTarifaService receba um ITarifaService
/// pelo construtor (injeção de dependência).
///
/// Hoje, antes da correção, o projeto nem compila — é o "vermelho".
/// Depois de corrigir src/CalculoTarifa/CalculoTarifaService.cs,
/// rode `dotnet test` na pasta dia-01-testes-mock-di e os 3 testes
/// devem passar ("verde").
///
/// O que cada teste ensina:
///   1. Setup: o mock devolve um valor controlado (10m) no lugar do cálculo real.
///   2. Verify: confere se o método foi chamado exatamente 1 vez.
///   3. Argumento: o mock recebe o valor certo (200m) e devolve o combinado (25m).
/// </summary>
public class CalculoTarifaServiceTests
{
    [Fact]
    public void Calcular_DeveRetornarOValorDefinidoNoMock()
    {
        // Arrange: o mock devolve 10m para qualquer valor de entrada.
        var mock = new Mock<ITarifaService>();
        mock.Setup(x => x.Calcular(It.IsAny<decimal>())).Returns(10m);

        var service = new CalculoTarifaService(mock.Object);

        // Act
        var resultado = service.Calcular(100m);

        // Assert: o service repassa o que o mock devolveu, sem calcular nada.
        Assert.Equal(10m, resultado);
    }

    [Fact]
    public void Calcular_DeveChamarATarifaExatamenteUmaVez()
    {
        // Arrange
        var mock = new Mock<ITarifaService>();
        mock.Setup(x => x.Calcular(It.IsAny<decimal>())).Returns(10m);

        var service = new CalculoTarifaService(mock.Object);

        // Act
        service.Calcular(100m);

        // Assert: Verify confere a CHAMADA, não o valor devolvido.
        mock.Verify(x => x.Calcular(It.IsAny<decimal>()), Times.Once);
    }

    [Fact]
    public void Calcular_DeveRepassarOValorRecebidoParaATarifa()
    {
        // Arrange: para a entrada 200m, o mock devolve 25m.
        var mock = new Mock<ITarifaService>();
        mock.Setup(x => x.Calcular(200m)).Returns(25m);

        var service = new CalculoTarifaService(mock.Object);

        // Act
        var resultado = service.Calcular(200m);

        // Assert: o valor de entrada chegou no mock e o retorno foi repassado.
        Assert.Equal(25m, resultado);
        mock.Verify(x => x.Calcular(200m), Times.Once);
    }
}
