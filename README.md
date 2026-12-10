# Estudos para Testes Técnicos — .NET / C#

Repositório de estudos e práticas do José Luiz Fagundes para testes técnicos de desenvolvedor .NET Júnior.

## Objetivo

Não reprovar mais em teste técnico por falta de base teórica: dominar os conceitos que mais caem nas provas — testes, mock e injeção de dependência, design patterns, fundamentos de C#, Entity Framework, SQL, containers e mensageria — com prática curta e diária, e fechar com um simulado no formato real da prova.

## Por que este repositório existe

Em um teste técnico recente para uma vaga .NET Júnior, o resultado foi **63/100** (12 questões, em 23 minutos). Os pontos fortes foram APIs REST, testes automatizados, microsserviços, arquitetura distribuída, observabilidade e uso de IA. Os pontos fracos — e o que este plano ataca:

| Ponto fraco | Resultado | Dia que ataca |
|---|---|---|
| C# | 0% (2 questões) | Dia 3 |
| Design Patterns | 0% (2 questões) | Dia 2 |
| Containers | 0% (1 questão) | Dia 6 |
| Entity Framework | 0% numa parte, 50% na outra | Dia 4 |
| SQL | 50% | Dia 5 |
| Mensageria | 50% | Dia 6 |

## O plano: 7 dias, 30 minutos por dia

Um dia = uma pasta, um assunto, um projeto curto que dá para **iniciar e terminar em 30 minutos**.

| Dia | Pasta | Assunto | Ponto fraco |
|---|---|---|---|
| 1 | `dia-01-testes-mock-di` | Testes, Mock e Injeção de Dependência | A questão 1 que motivou o plano |
| 2 | `dia-02-design-patterns` | Design Patterns (Singleton, Factory, Abstract Factory, Builder, Strategy, Repository) | Design Patterns 0% |
| 3 | `dia-03-fundamentos-csharp` | Fundamentos de C#: valor x referência, async/await, LINQ, records, nullable | C# 0% |
| 4 | `dia-04-entity-framework` | Entity Framework: DbContext, tracking, Include, AsNoTracking, migrations | Entity Framework 0%/50% |
| 5 | `dia-05-sql` | SQL: JOIN, GROUP BY, HAVING, subquery, índices | SQL 50% |
| 6 | `dia-06-containers-mensageria` | Docker básico e mensageria, idempotência e retry | Containers 0%, Mensageria 50% |
| 7 | `dia-07-simulado-final` | Simulado final: 12 questões em 40 minutos | Revisão geral |

Cada pasta tem um `README.md` com o objetivo do dia e o passo a passo de 30 minutos.

Extra: preparação para desafios de código (coding challenge) chega num PR próprio, depois dos 7 dias.

## Como usar (a rotina de 30 min)

1. Abra a pasta do dia no VS Code.
2. Leia o `README.md` do dia (objetivo + passo a passo).
3. Faça o exercício cronometrado, sem consultar.
4. Confira o gabarito/respostas no fim do README.
5. Escreva a nota do dia em `biblioteca/` (veja abaixo) — é o que fixa o conteúdo e vira material de vídeo-aula depois.

**Estratégia de prova (vale para o simulado do Dia 7):** 12 questões em 40 minutos = ~3 minutos por questão. Passou de 4 minutos numa questão, pula e volta no final.

## A biblioteca (`biblioteca/`)

É a segunda parte do repositório: uma coleção de notas próprias, um arquivo por conceito, pensada para **futuras vídeo-aulas** — aprender ensinando.

Cada nota segue o `biblioteca/TEMPLATE.md`:

- **Conceito em linguagem simples** — explicado como se fosse para um colega que nunca viu o assunto.
- **Analogia do dia a dia** — um exemplo fora da programação.
- **Armadilha que cai em prova** — o detalhe que faz errar a questão.
- **Exemplo curto de código** — o mínimo que mostra o conceito funcionando.
- **Pontos para falar no vídeo** — o roteiro do que dizer quando for gravar.

Regra: terminou o dia, escreveu a nota. A nota do Dia 1 (`biblioteca/mock-injecao-dependencia.md`) já está preenchida como exemplo.

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download) instalado.
- VS Code com a extensão **C# Dev Kit** (ou C# da Microsoft).
- Para o Dia 5: SQL Server (local, Docker ou Azure Data Studio). Para o Dia 6: Docker instalado.

## Como funciona (um PR por dia)

O repositório é **público** e cada dia de estudo chega num PR próprio para a `main`:

```bash
# 1. Crie o repositório vazio no GitHub (pelo site, sem README inicial),
#    com o nome estudos-testes-tecnicos, público, e clone no VS Code:
git clone https://github.com/jlfagundes-dev/estudos-testes-tecnicos.git

# 2. Dentro da pasta, crie a branch do dia:
git checkout -b dia-01-testes-mock-di

# 3. Coloque os arquivos do dia e faça o primeiro commit (material como veio):
git add .
git commit -m "Dia 1: Testes, Mock e DI (material)"

# 4. Faça o exercício (corrija o código até os testes passarem) e commite a correção:
git add .
git commit -m "Dia 1: corrige CalculoTarifaService com DI (testes verdes)"

# 5. Envie a branch e abra o PR no GitHub (base: main):
git push -u origin dia-01-testes-mock-di
```

Depois de revisar, faça o merge do PR no GitHub e atualize a `main` local (`git checkout main && git pull`). No dia seguinte, o mesmo fluxo com a branch do dia (`dia-02-design-patterns`, e assim por diante).

> Dica: deixe o repositório **público** — ele serve também como portfólio de estudos, e é o material-base das futuras vídeo-aulas.
