# 0006 - Lógica do pedido no controller, sem OrderService

## Status
Substituído — 2026-10-24

Substituído pela [0017](0017-dominio-rico-em-entidades-com-invariantes.md): a montagem do pedido passou para as entidades.

## Contexto
Montar o pedido, com os itens e o total, é uma regra. Ela pode ficar no próprio controller ou numa camada de serviço. Com a [0005](0005-checkout-apenas-via-carrinho-v1.md), só existe um caminho que cria pedidos.

A questão é se essa lógica justifica um serviço próprio na v1.

## Decisão
A lógica de criação do pedido fica no próprio controller, sem um `OrderService`.

## Justificativa
**Um serviço com um único uso é abstração preventiva.** Seria um tipo técnico a mais, usado num só lugar, sem a duplicação que justificaria a sua existência.

**O momento de extrair tem um gatilho claro.** Quando houver um segundo caminho criando pedidos, a regra não pode ficar duplicada. Esse é o momento do serviço, não antes.

## Consequências
Fica mais fácil:
- Ler a criação do pedido: menos código e menos indireção.

Fica mais difícil:
- Quando o segundo caminho chegar, a lógica precisará ser extraída do controller.
- Adiar exige disciplina: se o gatilho passar despercebido, a lógica acaba duplicada entre controllers.

## Gatilho de revisão
- Um segundo caminho de criação de pedido, como a compra avulsa: extrair o `OrderService` antes de duplicar a regra.
