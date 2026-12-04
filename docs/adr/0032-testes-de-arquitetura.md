# 0032 - Testes de arquitetura

## Status
Aceito — 2026-11-29

Complementa a [0025](0025-estrategia-de-testes.md).

## Contexto
As regras de estrutura estão nos guias: a dependência entre camadas, a fronteira dos agregados, os nomes e assinaturas dos repositórios, a forma dos DTOs, o estilo das entidades e as convenções de teste. Os analisadores olham um trecho de código por vez: não enxergam que uma navegação aponta para outra raiz, que um repositório foi criado para uma entidade que não é raiz ou que um DTO está na pasta errada. A revisão é o único sensor dessas regras.

A questão é como verificar automaticamente as regras de estrutura.

## Decisão
Um projeto de testes próprio, `tests/Ecommerce.ArchitectureTests`, inspeciona todos os projetos, inclusive os de teste. A dependência entre camadas é verificada com a biblioteca NetArchTest (na versão mantida pela comunidade, eNhancedEdition), e as demais regras por reflexão.

O teste não usa listas para saber o papel de cada tipo: ele o deduz do código. A raiz de agregado é a entidade que implementa `IAggregateRoot`; a entidade rica é a que tem todos os setters privados. Quando uma regra quebra, a mensagem traz a regra, a fonte, a correção e todos os pontos que a violam.

As regras e a classificação completa estão no [`docs/quality.md`](../quality.md#testes-de-arquitetura).

## Justificativa
**Um projeto próprio.** Ele precisa referenciar todos os projetos. Dentro dos testes unitários, quebraria a regra de que eles testam só o domínio ([0025](0025-estrategia-de-testes.md)).

**A classificação vem do código.** Uma entidade, um repositório ou um DTO novos são verificados sem atualizar o teste, e o teste não duplica o `domain-model.md`.

**A mensagem de falha também é guia.** Quem quebra a regra, pessoa ou IA, recebe a correção na hora, sem procurar o guia.

**Por que o NetArchTest na versão eNhancedEdition.** O NetArchTest original não recebe versão desde 2021; o fork mantém a mesma API. O ArchUnitNET seria mais expressivo, mas tem uma API maior para aprender.

**Por que não um analisador próprio.** Rodaria no build, mas seria código a escrever e manter para cada regra.

## Consequências
Fica mais fácil:
- Pegar desvios de estrutura no `dotnet test`, na máquina de quem programa e no CI, inclusive nas alterações feitas pela IA.
- Corrigir o desvio: a mensagem diz o que fazer.

Fica mais difícil:
- É teste, não build: o desvio só aparece quando os testes rodam.
- A reflexão vê assinaturas, não o corpo dos métodos. Regras como "leituras antes da transação" continuam nos guias e nos testes de integração.
- Algumas regras dependem do prefixo do nome do método: um nome fora da convenção escapa da verificação.
- Uma exceção a uma regra fica em dois lugares: no guia que a registra e no teste.

## Gatilho de revisão
- Uma regra nova de estrutura nos guias: entra como teste.
- Uma exceção nova num guia: entra também no teste.
- Uma regra que dependa do corpo dos métodos e gere desvios recorrentes: avaliar um analisador próprio.
