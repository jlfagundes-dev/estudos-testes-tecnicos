namespace CalculoTarifa;

/// <summary>
/// Implementação real: a tarifa é 10% do valor.
/// </summary>
public class TarifaService : ITarifaService
{
    public decimal Calcular(decimal valor) => valor * 0.10m;
}
