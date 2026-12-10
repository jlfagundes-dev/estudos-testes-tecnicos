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
    public decimal Calcular(decimal valor)
    {
        var tarifa = new TarifaService(); // não dá para trocar no teste
        return tarifa.Calcular(valor);
    }
}
