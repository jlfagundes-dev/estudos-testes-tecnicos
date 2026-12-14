# Dia 1 — Testes, Mock e Injeção de Dependência (30 min)

**Ponto fraco que ataca:** a Questão 1 do teste da Localiza (Coodesh, 09/12/2026).
Era exatamente isto: um `CalculoTarifaService` que dá `new` em outro service dentro dele.
Ele perdeu a questão por tempo — 4 minutos nela.

## Objetivo do dia

Entender, na prática, por que o `new` dentro da classe quebra o teste — e corrigir com injeção de dependência (DI) + mock (Moq + xUnit).

## O problema, em 5 minutos

```csharp
// Errado para testar: a classe cria a dependência dentro dela
public class CalculoTarifaService
{
    public decimal Calcular(decimal valor)
    {
        var tarifa = new TarifaService(); // não dá para trocar no teste
        return tarifa.Calcular(valor);
    }
}

// Certo: recebe a dependência pelo construtor
public class CalculoTarifaService
{
    private readonly ITarifaService _tarifa;

    public CalculoTarifaService(ITarifaService tarifa)
    {
        _tarifa = tarifa;
    }

    public decimal Calcular(decimal valor) => _tarifa.Calcular(valor);
}
```

No teste, passa-se um mock (uma versão falsa, controlada) no lugar da dependência real:

```csharp
var mock = new Mock<ITarifaService>();
mock.Setup(x => x.Calcular(It.IsAny<decimal>())).Returns(10m);

var service = new CalculoTarifaService(mock.Object);
var resultado = service.Calcular(100m);

Assert.Equal(10m, resultado);
mock.Verify(x => x.Calcular(It.IsAny<decimal>()), Times.Once);
```

**Regras que caem em prova:**

- **Mock** = objeto falso que simula o comportamento de uma dependência.
- **Stub** = mock simples, só devolve um valor fixo; **Mock (Moq)** = também verifica se o método foi chamado, quantas vezes e com quais argumentos.
- **Setup** define o que o mock devolve; **Verify** confere se foi chamado.
- **DI** não é um framework: é o padrão de receber a dependência por fora. O container (ex.: `AddScoped` no ASP.NET Core) só automatiza isso.
- O que a prova cobra é o nome do conceito e o porquê — igual ao caso do "idempotente".

## Passo a passo (30 min)

| Minutos | O que fazer |
|---|---|
| 0–5 | Leia "O problema, em 5 minutos" acima. |
| 5–10 | Rode `dotnet test` na pasta deste dia. Vai **falhar** (o projeto nem compila) — é proposital: os testes já esperam a versão com DI. É o estado "vermelho". |
| 10–20 | Corrija `src/CalculoTarifa/CalculoTarifaService.cs`: receba `ITarifaService` no construtor e use-o em `Calcular`. Não mude a assinatura do método. |
| 20–25 | Rode `dotnet test` de novo. Os 3 testes devem passar — estado "verde". Leia os comentários dos testes: cada um ensina um conceito (Setup, Verify, argumento). |
| 25–30 | Responda as 3 questões de treino abaixo, sem consultar, marcando o tempo. Depois confira as respostas. |

### Comandos

```bash
# dentro da pasta dia-01-testes-mock-di
dotnet restore
dotnet test
```

## Treino rápido (estilo Coodesh)

**1.** Um service dá `new EmailService()` dentro do método `Enviar()`. Para testar `Enviar()` sem enviar e-mail de verdade, o correto é:

- a) Criar uma subclasse de `EmailService` e sobrescrever o método
- b) Receber `IEmailService` no construtor e passar um mock no teste
- c) Deixar o `new` e marcar o teste com `[Fact(Skip = "envia e-mail")]`
- d) Trocar `EmailService` por uma classe estática

**2.** No código abaixo, o que `mock.Verify(x => x.Buscar(5), Times.Once)` confere?

```csharp
var mock = new Mock<IClienteRepository>();
mock.Setup(x => x.Buscar(5)).Returns(new Cliente { Id = 5 });
```

- a) Se `Buscar(5)` devolveu um cliente com Id 5
- b) Se `Buscar` foi chamado exatamente 1 vez com o argumento 5
- c) Se o repositório real foi chamado 1 vez
- d) Se o mock foi criado corretamente

**3.** Qual é a diferença entre `Setup` e `Verify` no Moq?

- a) `Setup` cria o mock; `Verify` executa o teste
- b) `Setup` define o retorno/comportamento; `Verify` confere se o método foi chamado
- c) São sinônimos, tanto faz usar um ou outro
- d) `Setup` só serve para métodos `void`; `Verify`, só para métodos com retorno

### Respostas

1. **b** — injeção de dependência + mock. É exatamente a Questão 1 do teste dele.
2. **b** — `Verify` confere a chamada (1 vez, argumento 5), não o valor devolvido.
3. **b** — `Setup` = comportamento; `Verify` = conferência da chamada.

## Como saber que terminou o dia

- [ ] `dotnet test` com 3 testes passando.
- [ ] Consegue explicar, sem olhar, por que o `new` dentro da classe quebra o teste.
- [ ] Acertou as 3 questões de treino (ou entendeu por que errou).
- [ ] Escreveu a nota do dia em `biblioteca/mock-injecao-dependencia.md` (já preenchida — revise e complete com suas palavras).

## Estratégia de prova (vale para o simulado do Dia 7)

12 questões em 40 minutos = ~3 minutos por questão. Se passar de 4 minutos numa questão, pula e volta no final. No teste da Localiza ele terminou em 23 minutos — tempo não é o problema; travar na primeira é.
