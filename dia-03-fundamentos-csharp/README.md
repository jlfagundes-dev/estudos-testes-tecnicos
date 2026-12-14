# Dia 3 — Fundamentos de C# (30 min)

**Ponto fraco que ataca:** C# — 0% no teste (2 questões).

## Objetivo do dia

Fixar os fundamentos que caem em questão teórica de múltipla escolha: valor x referência, async/await, LINQ, records e nullable.

## Os 5 fundamentos

### 1. Valor x referência

- **Tipo valor** (`int`, `bool`, `struct`, `DateTime`): guarda o valor direto; ao atribuir, **copia**.
- **Tipo referência** (`class`, `string`, arrays): guarda um endereço; ao atribuir, **copia o endereço** — duas variáveis apontam para o mesmo objeto.

```csharp
int a = 5;
int b = a;   // b é uma cópia: mudar b não muda a
b = 10;      // a continua 5

var lista1 = new List<int> { 1, 2 };
var lista2 = lista1; // mesmo objeto: mudar lista2 muda lista1
lista2.Add(3);       // lista1 agora tem 3 itens também
```

### 2. async/await

- `async` marca um método que pode esperar sem travar a thread.
- `await` pausa o método até a tarefa terminar — e **devolve a thread** nesse meio tempo.
- Regra de prova: método `async` quase sempre retorna `Task` ou `Task<T>`; `async void` só em manipulador de evento.

```csharp
public async Task<string> BuscarNomeAsync(int id)
{
    var cliente = await _repo.BuscarAsync(id); // espera sem travar
    return cliente.Nome;
}
```

### 3. LINQ

Consultas sobre coleções, com execução **adiada** (deferred): nada roda até você materializar com `ToList()`, `First()` ou `Count()`.

```csharp
var caros = produtos.Where(p => p.Preco > 100)   // ainda não executou
                    .OrderBy(p => p.Nome)
                    .Select(p => p.Nome)
                    .ToList();                    // aqui executa
```

### 4. Records

Tipo referência com **igualdade por valor**: dois records com os mesmos dados são iguais. Ideal para DTOs.

```csharp
public record ClienteDto(int Id, string Nome);

var a = new ClienteDto(1, "Ana");
var b = new ClienteDto(1, "Ana");
Console.WriteLine(a == b); // True — em class seria False
```

### 5. Nullable

- `int?` aceita `null` (é um `Nullable<int>`).
- `string?` avisa o compilador que a string pode ser nula.
- `??` devolve o valor da esquerda, ou o da direita se for nulo; `?.` só acessa se não for nulo.

```csharp
string? nome = BuscarNomeOuNulo();
var exibicao = nome ?? "sem nome";
var tamanho = nome?.Length; // null se nome for null, sem estourar exceção
```

## Passo a passo (30 min)

| Minutos | O que fazer |
|---|---|
| 0–10 | Leia os 5 fundamentos acima e rode cada trecho de cabeça: o que cada `Console.WriteLine` imprime? |
| 10–25 | No projeto `src/Fundamentos/`: implemente os 3 TODOs do `Program.cs` — clonar sem compartilhar a lista (referência), filtrar/ordenar com LINQ e saudação `async` com `??` para `null`. Rode com `dotnet run` até ver "Dia 3 concluído". |
| 25–30 | Escreva a nota do dia em `biblioteca/` (crie `fundamentos-csharp.md` a partir do `TEMPLATE.md`). |

### Comandos

```bash
# dentro da pasta dia-03-fundamentos-csharp
dotnet run --project src/Fundamentos
```

## Como saber que terminou o dia

- [ ] Explica, sem olhar, a diferença entre tipo valor e tipo referência.
- [ ] Sabe o que é execução adiada do LINQ e quando ela acontece.
- [ ] Os 3 TODOs do projeto estão implementados e o `dotnet run` mostra "Dia 3 concluído".
- [ ] Nota do dia escrita em `biblioteca/`.
