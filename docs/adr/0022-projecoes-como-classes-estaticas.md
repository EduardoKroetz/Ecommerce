# 0022 - Projeções como classes estáticas

## Status
Aceito — 2026-11-28

Substitui parcialmente a [0016](0016-navegacoes-entre-agregados-internal-e-projecoes-na-infra.md), no ponto "projeções aninhadas por injeção".

## Contexto
A 0016 colocou as projeções em classes registradas no DI, injetadas nos repositórios e umas nas outras. Nenhuma tem dependência ou estado: são só `Expression`s. A análise CA1822 (membro que pode ser `static`) mostrou que a injeção não tinha função.

## Decisão
- Projeções são `static class` em `Infra/Projections/`, uma por agregado, com membros `static`.
- Repositórios e projeções aninhadas referenciam a classe diretamente (`OrderProjections.ToResponse`), sem registro no DI.

## Consequências
- ➕ Menos parâmetros nos construtores e nenhum registro no DI.
- ➖ Uma projeção que passe a depender de um serviço ou de configuração volta a exigir instância e injeção.

## Gatilho de revisão
- Projeção que dependa de serviço ou configuração.
