# 0011 - Separação de leitura e escrita no acesso a dados

## Status
Aceito — 2026-10-08

## Contexto
Os métodos de repositório precisam decidir o que recebem e o que devolvem. A escrita precisa da entidade, com o seu comportamento e as suas regras. A leitura precisa só dos dados, na forma da tela.

Um modelo único, a entidade, servindo os dois lados leva a carregar entidades inteiras só para exibir, ou a consultas com cada vez mais `Include` a cada relacionamento novo.

A questão é o que cada tipo de método de repositório devolve.

## Decisão
Leitura e escrita usam modelos separados, num CQRS leve: sem barramentos, handlers ou bancos separados. Quem opera uma regra recebe e devolve a entidade, e a alteração passa pelo domínio. Quem lê para exibir devolve um DTO projetado direto do banco ([0008](0008-mapeamento-dto-via-expression.md)), sem carregar a entidade.

Cada método se classifica por dois eixos, a direção do dado e a presença de uma regra:

| | Tem regra | Sem regra |
|---|---|---|
| **Escrita** | Carrega a entidade e opera no domínio | Operação em lote, direto no banco |
| **Leitura** | Consulta de validação | DTO projetado |

## Justificativa
**A escrita sempre passa pela entidade.** O caminho de um comando não tem atalho que contorne a regra.

**A leitura não paga pelo agregado.** A projeção traz só os campos da tela, sem `Include` nem a entidade inteira.

**Classificar um método novo é direto.** Ele cai numa das quatro células.

## Consequências
Fica mais fácil:
- Escrever consultas de leitura rápidas, sem carregar entidades.
- Proteger as regras: todo comando passa pela entidade.

Fica mais difícil:
- O mesmo dado tem dois caminhos (`GetByIdAsync` devolve a entidade, `GetDetailByIdAsync` devolve o DTO). É separação por propósito, não duplicação, mas exige saber qual usar.
- As projeções da leitura são mantidas à parte: não reaproveitam nada do lado da escrita.
