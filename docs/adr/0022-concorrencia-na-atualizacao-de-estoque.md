# 0022 - Concorrência na atualização de estoque

## Status
Aceito — 2026-11-01

## Contexto
O checkout diminui o estoque de vários produtos, e o cancelamento devolve. O fluxo "ler o produto, calcular em memória, gravar o valor" perde atualizações: com estoque 10, duas compras simultâneas de 2 e 3 unidades leem 10 e gravam 8 e 7, em vez de 5. Duas compras do último item seriam ambas aprovadas. O estoque é um dos dados mais disputados do sistema, e a regra é simples: o saldo nunca fica negativo. A [0017](0017-dominio-rico-em-entidades-com-invariantes.md) manteve essa regra no banco.

A questão é como o estoque muda sem perder atualizações em compras simultâneas.

## Decisão
O estoque só muda por comandos atômicos e relativos, executados direto no banco, que conferem e gravam no mesmo comando:

```sql
UPDATE "Products" SET "StockBalance" = "StockBalance" - @q
WHERE "Id" = @id AND "StockBalance" >= @q   -- zero linhas: estoque insuficiente
```

Nenhum fluxo grava um saldo lido antes, e a edição do produto não altera o estoque. A baixa no checkout e o ajuste do vendedor só aplicam se o saldo não ficar negativo; a devolução no cancelamento não tem condição. As baixas de uma compra ficam na mesma transação, em ordem crescente de produto. Uma restrição no banco (`CHECK` de saldo não negativo) é a rede de segurança.

## Justificativa
**Não há intervalo entre decidir e gravar.** Sem esse intervalo, não há janela para outra requisição.

**Sem novas tentativas.** No nível de isolamento padrão do PostgreSQL, quem chega depois espera a trava da linha e é avaliado sobre o saldo já atualizado.

**A ordem crescente evita deadlock.** Duas transações nunca travam os mesmos produtos em ordens opostas.

**A validação em memória é só para responder rápido.** Ela lista os itens sem saldo antes de tentar; a garantia é o comando no banco.

**Por que não uma trava pessimista, com a regra na entidade.** Preservaria o domínio rico, mas travaria a linha desde a leitura até o fim da transação, e exigiria SQL escrito à mão.

**Por que não concorrência otimista no produto.** No cenário mais disputado, quase todas as tentativas falhariam e precisariam ser repetidas.

**Por que não uma trava na aplicação.** Não protege com mais de uma instância, nem contra outros processos que gravem no banco.

## Consequências
Fica mais fácil:
- Garantir o estoque em compras simultâneas, sem repetir tentativas.

Fica mais difícil:
- A regra "saldo não negativo" fica no banco, fora da entidade `Product`.
- O comando passa por fora do mecanismo normal de gravação: um produto já carregado em memória fica desatualizado, e uma futura auditoria ou evento não enxerga a mudança.
- "Zero linhas afetadas" não distingue produto inexistente de estoque insuficiente: a mensagem engana se o produto for excluído entre a carga e a baixa.
- A trava no produto dura até o fim da transação, depois da gravação da compra, dos pedidos e do carrinho.
- O comando não impede devolver o estoque em dobro: isso depende da concorrência nas transições de status ([0023](0023-concorrencia-otimista-nas-transicoes-de-status.md)).

## Gatilho de revisão
- Uma regra de estoque que não caiba num comando SQL, como reserva com prazo ou kits: migrar para trava pessimista.
- Disputa extrema num único produto, como um lançamento: dividir o estoque em várias linhas, ou enfileirar as baixas.
