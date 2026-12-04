# 0026 - Projeções como classes estáticas

## Status
Aceito — 2026-11-28

Substitui parcialmente a [0020](0020-projecoes-de-leitura-na-infra.md), no ponto em que as projeções eram classes injetadas.

## Contexto
A [0020](0020-projecoes-de-leitura-na-infra.md) colocou as projeções em classes registradas na injeção de dependência e injetadas nos repositórios e umas nas outras. Nenhuma delas tem dependência ou estado: são só descrições de mapeamento. A regra CA1822 do .NET, que aponta membros que poderiam ser estáticos, mostrou que a injeção não tinha função.

A questão é se as projeções precisam ser instâncias injetadas.

## Decisão
As projeções são classes estáticas, referenciadas direto pelos repositórios e umas pelas outras (`OrderProjections.ToResponse`), sem registro na injeção de dependência.

## Justificativa
**Injeção sem dependência é cerimônia.** Ela só acrescentava parâmetros aos construtores e registros que não configuravam nada.

## Consequências
Fica mais fácil:
- Ler os repositórios: menos parâmetros nos construtores e nenhum registro a manter.

Fica mais difícil:
- Uma projeção que passe a depender de um serviço ou de uma configuração volta a exigir uma instância injetada.

## Gatilho de revisão
- Uma projeção que dependa de um serviço ou de uma configuração.
