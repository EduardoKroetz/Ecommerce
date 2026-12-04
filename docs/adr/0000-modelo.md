# 0000 - Modelo de ADR

## Status
Aceito — 2026-12-02

## Para que serve um ADR
Um ADR registra uma decisão de arquitetura e, principalmente, o porquê dela, para quem não participou da discussão. Ele existe para que ninguém reverta a decisão sem saber o que ela resolve, nem a repita onde ela não se aplica.

Vale um ADR quando há alternativas reais e a escolha não é óbvia pelo código. O que não é decisão fica em outro lugar:

| Assunto | Onde fica |
|---|---|
| Como escrever o código (nomes, padrões) | `docs/Conventions.md` |
| Como modelar o domínio (agregados, onde mora cada regra) | `docs/domain-model.md` |
| O mecanismo que implementa a decisão | No próprio código, com o comentário `(ADR NNNN)` |
| As listas de regras que os sensores aplicam | `docs/quality.md` |
| Onde a decisão aparece no código | Coluna "Áreas afetadas" do [índice](README.md) |

## Uma decisão ou várias
Um ADR registra uma decisão significativa. Dois filtros, nesta ordem:

**1. Merece um ADR?** Merece quando cumpre pelo menos dois destes: há alternativas reais; é difícil de reverter ou afeta muitos lugares do código; alguém poderia "corrigir" o código e quebrá-la sem saber o porquê. O que não passa vai para outro lugar:

| Tipo | Destino | Exemplo |
|---|---|---|
| Regra de como escrever o código | `docs/Conventions.md` | Nome de métodos de repositório |
| Desdobramento de uma decisão maior | Dentro do ADR dela, na Decisão ou na Justificativa | Os DTOs com `required`, dentro da [0020](0020-projecoes-de-leitura-na-infra.md) |
| Lista de regras de um sensor | `docs/quality.md` | As regras de estilo, as APIs proibidas |

**2. É uma decisão ou várias?** O teste é o ciclo de vida: **uma parte poderia mudar sem as outras?** Se sim, é outra decisão e vai para outro ADR. Partes que só fazem sentido juntas, e seriam revertidas juntas, ficam no mesmo: é uma decisão-pacote, como a [0018](0018-ddd-tatico-leve-agregados-como-fronteira-de-consistencia.md), em que agregados, repositório por raiz e uma transação por agregado são desdobramentos de uma escolha só.

Sinais de que um ADR junta decisões separadas:
- **A pergunta:** o Contexto não fecha numa pergunta só ("A questão é X... e também Y").
- **As alternativas:** cada parte tem as próprias alternativas, independentes das da outra.
- **A justificativa:** um argumento sustenta só uma das partes, não a decisão inteira.
- **A substituição parcial:** quando um ADR precisa ser substituído só em parte, ele juntava decisões. Foi o caso do antigo ADR das navegações e projeções, dividido na [0019](0019-navegacoes-entre-agregados-internal.md) e na [0020](0020-projecoes-de-leitura-na-infra.md): as projeções mudaram ([0026](0026-projecoes-como-classes-estaticas.md)) e as navegações não.

Um ADR pequeno é bem-vindo: o tamanho certo é o da decisão. Vários ADRs curtos e independentes são mais fáceis de manter do que poucos longos que acabam parcialmente substituídos.

## Modelo

```markdown
# NNNN - Título

## Status
Aceito — AAAA-MM-DD

## Contexto
## Decisão
## Justificativa
## Consequências
## Quando não se aplica
## Gatilho de revisão
```

| Seção | O que contém | O que não contém |
|---|---|---|
| **Status** | A situação e a data, e a relação com outros ADRs. O formato está no [índice](README.md#status). | — |
| **Contexto** | O problema em prosa, com o efeito concreto que ele causa. Termina com a pergunta a decidir: "A questão é...". | A solução. |
| **Decisão** | De duas a quatro frases: o que foi decidido. | O mecanismo: configuração, nomes de métodos, passo a passo. |
| **Justificativa** | Um parágrafo por argumento, com um título em negrito que já é a conclusão ("**O compilador garante a fronteira.**"). As alternativas descartadas entram aqui, rebatidas com argumento ("**Por que não...**"). | Uma lista de opções sem o motivo. |
| **Consequências** | Duas listas: "Fica mais fácil" e "Fica mais difícil", do ponto de vista de quem usa e mantém o código. | Notas de implementação, como detalhes de migration. |
| **Quando não se aplica** | Opcional. Os limites da decisão e as exceções aceitas. | — |
| **Gatilho de revisão** | Opcional. A condição observável que reabre a decisão ("409 frequente em cancelamentos legítimos"). | Tarefas a fazer. |

## Como escrever
- **Para quem não conhece o código.** Um termo técnico é explicado pelo efeito: em vez de "relationship fixup do EF", "o EF preenche a navegação sozinho quando as duas entidades já estão carregadas".
- **Prosa nas seções de raciocínio.** Contexto, Decisão e Justificativa são parágrafos. Tópicos ficam para Consequências, Quando não se aplica e Gatilho de revisão.
- **Uma decisão por ADR.** Um assunto ligado entra como argumento da Justificativa, não como uma segunda decisão.
- **Nomes de código só quando o nome é a decisão** (`IAggregateRoot`, `internal`). O resto fica no código e nas Áreas afetadas.

## Código no ADR
O trecho de código entra quando mostra **o que** foi decidido. Quando mostraria **como** foi implementado, fica fora.

| Usar | Evitar |
|---|---|
| A decisão é uma forma de código: a navegação `internal`, uma interface marcadora, um construtor `internal` | Configuração e mecanismo: mapeamento do EF, registro no DI |
| O problema se vê em uma linha: uma navegação que vem nula num comando | Métodos inteiros ou trechos reais copiados do projeto |
| O contraste entre o certo e o errado, lado a lado | Mais de dois trechos por ADR |

- **Curto:** até umas cinco linhas.
- **Ilustrativo, não copiado:** mostra a forma e omite o resto (`...`). Assim ele só fica errado se a decisão mudar, e aí o caminho é um ADR novo.
- **Com um comentário curto** apontando o que observar.
- **Expressão curta vai em linha**, sem bloco: `o.Purchase.CustomerId`.

Exemplo, na Decisão de um ADR sobre navegações entre agregados:

```csharp
public class Order
{
    public IReadOnlyCollection<OrderItem> Items => ...;   // dentro do agregado: pública
    internal Purchase Purchase { get; private set; }      // outro agregado: internal
}
```
