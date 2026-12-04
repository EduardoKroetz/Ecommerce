# 0023 - Concorrência otimista nas transições de status

## Status
Aceito — 2026-11-01

## Contexto
Cancelar, pagar, enviar e entregar seguem o mesmo roteiro: o service lê a entidade, a entidade valida se a transição é permitida, e o service grava. Entre a leitura e a gravação, nada garante que o status lido ainda vale. Se duas requisições mexem no mesmo pedido ao mesmo tempo, as duas validam contra o mesmo estado, e a última a gravar vence.

Na prática, dois cancelamentos do mesmo pedido devolvem o estoque em dobro, e cancelar dois pedidos da mesma compra ao mesmo tempo pode gravar um total errado. A [0022](0022-concorrencia-na-atualizacao-de-estoque.md) deixou para cá a decisão de *se* o estoque deve ser devolvido.

A questão é como impedir que uma transição seja gravada sobre um estado que já mudou, sem tirar a regra de transição da entidade.

## Decisão
`Order` e `Purchase` usam concorrência otimista: a gravação confere se a linha ainda está na versão que foi lida. Se outra requisição gravou antes, a transação inteira é desfeita e o cliente recebe 409 (Conflict). Não há nova tentativa automática. Por isso, as duas só mudam pelos métodos da entidade, nunca por atualização direta no banco.

## Justificativa
**A regra continua na entidade.** O fluxo não muda: a entidade decide se a transição vale, e o banco só confere, na gravação, que ninguém alterou a linha no meio do caminho. A alternativa de colocar o status esperado na condição do `UPDATE` tiraria a regra da entidade, e ainda deixaria o total da compra desprotegido.

**Sem trava enquanto não há conflito.** Uma trava pessimista prende a linha desde a leitura e enfileira até requisições que não conflitam. O conflito real é raro: o custo seria pago em toda requisição para evitar um caso eventual.

**A compra protege as decisões que dependem dos pedidos.** Cancelar um pedido pode mudar o total da compra, ou até cancelá-la. Se dois pedidos da mesma compra são cancelados ao mesmo tempo, cada requisição só vê o próprio pedido mudar. Por isso todo fluxo que decide com base nos pedidos também altera a compra: o conflito aparece nela, que é a linha que as duas requisições compartilham.

**Falhar inteiro é mais seguro do que corrigir no meio.** O conflito desfaz tudo, inclusive o estoque já devolvido. Tratar o erro dentro da transação deixaria metade do efeito gravado.

## Consequências
Fica mais fácil:
- Transições simultâneas nunca gravam sobre um estado antigo: o estoque não volta em dobro e o total da compra não se perde.
- A regra de transição continua num lugar só.

Fica mais difícil:
- Dois cancelamentos legítimos de pedidos diferentes da mesma compra, ao mesmo tempo: o segundo recebe 409 e precisa repetir.
- A mesma ação feita duas vezes responde 409 se for simultânea, ou 422 se a segunda chegar depois.
- `Product`, `Cart` e `ProductCategory` não têm essa proteção: em edições simultâneas, a última vence.

## Quando não se aplica
- Às mudanças de estoque, que usam comandos atômicos relativos ([0022](0022-concorrencia-na-atualizacao-de-estoque.md)).

## Gatilho de revisão
- 409 frequente em cancelamentos legítimos: avaliar nova tentativa automática.
- Integração com um gateway de pagamento: avaliar idempotência, porque um pagamento repetido passaria a cobrar duas vezes.
