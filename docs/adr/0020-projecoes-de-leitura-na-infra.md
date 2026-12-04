# 0020 - Projeções de leitura na Infra

## Status
Parcialmente substituído — 2026-11-28

Parcialmente substituído pela [0026](0026-projecoes-como-classes-estaticas.md), no ponto em que as projeções eram classes injetadas: hoje são classes estáticas.

## Contexto
Com as navegações entre agregados restritas à Infra ([0019](0019-navegacoes-entre-agregados-internal.md)), as leituras que cruzam agregados, como a compra com os seus pedidos, precisam de um lugar onde possam usá-las. Essas leituras montam as respostas da API.

A questão é onde ficam essas leituras e que forma têm as respostas que elas montam.

## Decisão
As leituras ficam em projeções na Infra, uma classe por agregado, e a projeção de um agregado reaproveita a de outro quando a resposta aninha os dois (a compra com os seus pedidos). Na época, as classes eram registradas no DI e injetadas umas nas outras. Cada projeção monta um DTO de resposta que é só dados, com todas as propriedades obrigatórias (`required`).

## Justificativa
**A Infra é onde a navegação existe.** As projeções usam o EF do jeito natural, com os joins gerados pelas navegações.

**DTOs só de dados tornam a projeção verificável.** Com todas as propriedades obrigatórias, esquecer um campo na projeção vira erro de compilação, em vez de um valor zerado chegando ao cliente.

**Uma por agregado.** A resposta de um agregado é escrita uma vez e reaproveitada onde ele aparece aninhado.

## Consequências
Fica mais fácil:
- Escrever leituras que cruzam agregados, sem joins à mão.
- Descobrir um campo esquecido: ele aparece na compilação.

Fica mais difícil:
- Um campo novo numa resposta exige mudar o DTO e a projeção.

## Gatilho de revisão
- Muitas leituras se acumulando nos repositórios: separar as consultas numa interface própria (`IXQueries`).
