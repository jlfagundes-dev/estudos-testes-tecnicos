namespace CalculoTarifa;

/// <summary>
/// Calcula a tarifa de um valor.
/// A interface existe para que o cálculo possa ser trocado no teste
/// por um mock — sem ela, não há como testar quem depende dela.
/// </summary>
public interface ITarifaService
{
    decimal Calcular(decimal valor);
}
