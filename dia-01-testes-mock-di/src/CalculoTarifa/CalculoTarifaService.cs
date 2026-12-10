namespace CalculoTarifa;

/// <summary>
/// EXERCÍCIO — Dia 1: Testes, Mock e DI (30 min)
///
/// Este é o código ERRADO, igual ao da Questão 1 do teste da Localiza:
/// a classe cria a própria dependência com `new` dentro dela.
/// Por isso o teste não consegue trocar a dependência por um mock.
///
/// SUA TAREFA: corrigir esta classe usando injeção de dependência.
/// Receba um ITarifaService pelo construtor e use-o no método Calcular.
/// Os testes em tests/CalculoTarifa.Tests já estão escritos e esperam
/// exatamente essa versão corrigida — hoje o projeto nem compila,
/// e é proposital: é o estado "vermelho" do exercício.
/// Depois da correção, rode `dotnet test` e veja tudo ficar verde.
///
/// Dica: não mude a assinatura do método Calcular, só o construtor.
/// </summary>
public class CalculoTarifaService
{
    // Foi feita a injeção de dependência DI na classe calculoTarifaService
    // Para que não dependa da classe e sim da interface ITarifaService
    // Porque dai ele funciona com o mock do teste que cria a classe do mock
    // E passa para o construtor da classe calculoTarifaService
    private readonly ITarifaService _tarifaService;
    
    public CalculoTarifaService(ITarifaService tarifaService)
    {
        _tarifaService = tarifaService;
    }

    public decimal Calcular(decimal valor)
    {
        return _tarifaService.Calcular(valor);
    }
}
