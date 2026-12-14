// Dia 3 — Fundamentos de C#: valor x referência, async/await, LINQ, records e nullable (30 min)
//
// EXERCÍCIO: implemente os 3 TODOs abaixo e rode com:
//     dotnet run --project src/Fundamentos
//
// Lembrete do dia:
//   Tipo valor copia o dado; tipo referência copia o endereço (mesmo objeto).
//   LINQ só executa ao materializar (ToList, Count, First, foreach).
//   Método async com resultado retorna Task<T>; ?? dá o padrão quando é null.

public class Carrinho
{
    public List<string> Itens { get; set; } = new();
}

public record Aluno(string Nome, double Nota);

public static class Exercicios
{
    /// <summary>
    /// TODO 1 (valor x referência): devolva um NOVO Carrinho com os mesmos
    /// itens do original, mas independente dele: adicionar item no clone
    /// NÃO pode aparecer no original (e vice-versa).
    /// Dica: Carrinho e List são tipos referência — só atribuir copia o endereço.
    /// </summary>
    public static Carrinho ClonarCarrinho(Carrinho original)
    {
        // TODO: implementar.
        return new Carrinho { Itens = new List<string>(original.Itens) };
        throw new NotImplementedException("TODO 1: clone o carrinho sem compartilhar a lista.");
    }

    /// <summary>
    /// TODO 2 (LINQ): devolva os NOMES dos alunos com Nota maior ou igual a 7,
    /// ordenados por nome (A-Z), já materializados numa List.
    /// </summary>
    public static List<string> NomesDosAprovados(List<Aluno> alunos)
    {
        // TODO: implementar com LINQ (Where, OrderBy, Select, ToList).
        return alunos
            .Where(aluno => aluno.Nota >= 7)
            .OrderBy(aluno => aluno.Nome)
            .Select(aluno => aluno.Nome)
            .ToList();
        throw new NotImplementedException("TODO 2: filtre, ordene e projete com LINQ.");
    }

    /// <summary>
    /// TODO 3 (async/await + nullable): espere de forma assíncrona
    /// (await Task.Delay(10)) e devolva "Olá, {nome}!" — se nome for null,
    /// devolva "Olá, visitante!".
    /// </summary>
    public static async Task<string> SaudacaoAsync(string? nome)
    {
        // TODO: implementar com await e o operador ??.
        await Task.Delay(10);
        return $"Olá, {nome ?? "visitante"}!";
        throw new NotImplementedException("TODO 3: saudação assíncrona com padrão para null.");
    }
}

// ---------------------------------------------------------------------------
// Programa: confere os 3 TODOs e demonstra records. Não precisa mexer aqui.
// ---------------------------------------------------------------------------

public static class Program
{
    public static async Task Main()
    {
        Console.WriteLine("== TODO 1: referência x cópia ==");
        var original = new Carrinho { Itens = new List<string> { "teclado", "mouse" } };
        var clone = Exercicios.ClonarCarrinho(original);
        clone.Itens.Add("monitor");
        Console.WriteLine($"Original: {original.Itens.Count} itens (esperado: 2)");
        Console.WriteLine($"Clone:    {clone.Itens.Count} itens (esperado: 3)");
        if (original.Itens.Count != 2 || clone.Itens.Count != 3)
            throw new Exception("TODO 1: o clone ainda compartilha a lista com o original.");

        Console.WriteLine();
        Console.WriteLine("== TODO 2: LINQ ==");
        var alunos = new List<Aluno>
        {
            new("Carla", 8.5),
            new("Bruno", 5.0),
            new("Ana", 7.0),
            new("Diego", 9.2),
        };
        var aprovados = Exercicios.NomesDosAprovados(alunos);
        Console.WriteLine($"Aprovados: {string.Join(", ", aprovados)} (esperado: Ana, Carla, Diego)");
        if (!aprovados.SequenceEqual(new[] { "Ana", "Carla", "Diego" }))
            throw new Exception("TODO 2: resultado diferente do esperado.");

        Console.WriteLine();
        Console.WriteLine("== TODO 3: async/await + nullable ==");
        Console.WriteLine(await Exercicios.SaudacaoAsync("José")); // esperado: Olá, José!
        Console.WriteLine(await Exercicios.SaudacaoAsync(null));   // esperado: Olá, visitante!

        Console.WriteLine();
        Console.WriteLine("== Records: igualdade por valor ==");
        var a1 = new Aluno("Ana", 7.0);
        var a2 = new Aluno("Ana", 7.0);
        Console.WriteLine($"Dois records com os mesmos dados são iguais? {a1 == a2} (esperado: True)");

        Console.WriteLine();
        Console.WriteLine("Dia 3 concluído: referência copia endereço, LINQ materializa, async retorna Task<T>.");
    }
}
