# Conceito: Mock e Injeção de Dependência (DI)

## 1. Conceito em linguagem simples

Injeção de dependência é quando uma classe **recebe** aquilo que ela precisa
para trabalhar, em vez de criar ela mesma. Ela recebe pela porta da frente —
o construtor — e não precisa saber como aquilo foi construído.

Mock é uma **versão falsa e controlada** de uma dependência, usada só no teste.
Em vez de chamar o serviço de verdade (que pode mandar e-mail, cobrar no banco
ou depender de rede), o teste usa o mock e diz: "quando te chamarem com este
valor, devolva este outro valor". Assim o teste verifica só a classe que está
sendo testada, isolada do resto.

Juntando os dois: a classe recebe a dependência pelo construtor (DI), e no
teste a gente passa um mock no lugar da dependência real. Sem DI, não há
como trocar a dependência — e sem mock, não há como controlar o que ela faz.

## 2. Analogia do dia a dia

É como um cozinheiro que precisa de uma faca. Se ele **fabrica a própria
faca** dentro da cozinha (o `new` dentro da classe), ninguém consegue testar
o cozinheiro com uma faca de mentirinha — ele sempre vai usar a faca de
verdade e pode se cortar no teste.

Se a faca **chega pronta na mão dele** (injeção pelo construtor), no teste a
gente entrega uma faca de plástico (o mock): dá para ver se ele corta certo,
sem risco nenhum. Na cozinha de verdade, entrega a faca de verdade — e o
cozinheiro nem percebe a diferença, porque ele só precisa que corte.

## 3. Armadilha que cai em prova

- **`new` dentro da classe = não testável.** Se a questão mostra um service
  dando `new` em outro service dentro do método, a resposta é trocar por
  injeção de dependência. Foi exatamente a Questão 1 do teste da Localiza.
- **`Setup` x `Verify`:** `Setup` define o que o mock **devolve**;
  `Verify` confere se o método **foi chamado** (quantas vezes, com quais
  argumentos). `Verify` não confere o valor devolvido.
- **Mock x Stub:** stub só devolve um valor fixo. Mock (Moq) também verifica
  a chamada. Se a questão fala em "verificar se foi chamado", é mock.
- **DI não é framework:** é um padrão. O container (`AddScoped`, por
  exemplo) só automatiza o que você faria na mão.

## 4. Exemplo curto de código

```csharp
// A classe recebe a dependência pelo construtor — não dá `new` dentro dela.
public class CalculoTarifaService
{
    private readonly ITarifaService _tarifa;

    public CalculoTarifaService(ITarifaService tarifa)
    {
        _tarifa = tarifa;
    }

    public decimal Calcular(decimal valor) => _tarifa.Calcular(valor);
}

// No teste, o mock entra no lugar da dependência real:
var mock = new Mock<ITarifaService>();
mock.Setup(x => x.Calcular(It.IsAny<decimal>())).Returns(10m); // Setup: devolve 10

var service = new CalculoTarifaService(mock.Object);
var resultado = service.Calcular(100m);

Assert.Equal(10m, resultado);
mock.Verify(x => x.Calcular(It.IsAny<decimal>()), Times.Once); // Verify: foi chamado 1 vez?
```

## 5. Pontos para falar no vídeo

- Abrir com a história real: a Questão 1 do teste da Localiza e os 4 minutos perdidos nela.
- Mostrar o código errado (com `new`) e perguntar: "como você testaria isso sem mandar e-mail de verdade?"
- Explicar a analogia da faca do cozinheiro.
- Mostrar a correção: interface + construtor, linha por linha.
- Rodar o teste ao vivo: vermelho antes da correção, verde depois.
- Fechar com as 3 regras: `Setup` devolve, `Verify` confere, DI não é framework.
- Pergunta para o público: "onde você já viu um `new` escondido dentro de uma classe?"

---

*Dia do plano: Dia 1 — Testes, Mock e DI*
*Data da nota: 10/12/2026*
