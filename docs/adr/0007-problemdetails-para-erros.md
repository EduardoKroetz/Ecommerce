# 0007 - ProblemDetails para as respostas de erro

## Status
Aceito — 2026-10-06

## Contexto
A API precisa de um formato único para as respostas de erro. Ele pode ser um DTO próprio do sistema ou o `ProblemDetails`, o formato do ASP.NET Core definido pela RFC 9457.

A questão é em que formato a API devolve os erros.

## Decisão
Todas as respostas de erro usam o `ProblemDetails`.

## Justificativa
**Um formato padronizado dispensa documentação.** O `ProblemDetails` tem campos previsíveis (`type`, `title`, `status`, `detail`), e qualquer consumidor da API já sabe interpretá-lo. Um DTO próprio obrigaria cada cliente a aprender o contrato do sistema.

**Já vem pronto no framework.** Os erros de validação, o `NotFound()`, o `Problem(...)` e as exceções não tratadas já produzem `ProblemDetails`, sem tipos novos.

**O custo de aprender foi aceito.** O formato não era conhecido antes. Ele foi escolhido por ser o padrão, no lugar do DTO próprio, que já era familiar.

## Consequências
Fica mais fácil:
- Consumir os erros da API sem documentação extra.
- Manter: não há contrato de erro próprio.

Fica mais difícil:
- Erros com dados ricos, como a lista de itens sem estoque, vão no campo `extensions`, menos claro do que um DTO desenhado para o caso.
- Um formato muito específico obrigaria a fugir do padrão ou a conviver com dois formatos.
