# 0008 - Mapeamento de DTOs por Expression

## Status
Aceito — 2026-10-06

## Contexto
As consultas de leitura transformam entidades em DTOs. Esse mapeamento pode ser um método C# comum, chamado dentro do `Select`, ou uma `Expression`, que o EF traduz para SQL. Com o método comum, o EF não enxerga o que acontece dentro dele, e a consulta quebra ao continuar depois do mapeamento:

```csharp
dbContext.Products
    .Select(p => ProductMapper.Map(p))   // método C# comum
    .OrderBy(dto => dto.CreatedAt);      // erro: o EF não traduz o DTO para SQL
```

Inverter a ordem, com o `OrderBy` antes do `Select`, resolve o erro, mas o banco passa a devolver todas as colunas da entidade, e os relacionamentos passam a exigir `Include`.

A questão é como mapear para o DTO sem perder a tradução para SQL.

## Decisão
O mapeamento das projeções é uma `Expression`, traduzida pelo EF para SQL junto com o resto da consulta.

## Justificativa
**O EF enxerga dentro da Expression.** Um método comum é uma caixa-preta; uma `Expression` é uma descrição que o EF traduz. A ordem das operações deixa de importar.

**O banco devolve só o que o DTO usa.** Só as colunas projetadas trafegam.

**Os relacionamentos dispensam Include.** Ao usar um campo de uma entidade relacionada, o EF gera o join só para aquele campo.

## Consequências
Fica mais fácil:
- Filtrar e ordenar sobre a projeção, em qualquer ordem.
- Trafegar menos dados entre o banco e a aplicação.

Fica mais difícil:
- A `Expression` só funciona dentro de consultas ao banco. Para mapear um objeto já em memória, é preciso compilá-la ou manter outro mapeamento.
- O mapeamento é mais verboso do que um método comum.
