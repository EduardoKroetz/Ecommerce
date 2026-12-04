# 0004 - Preço vivo no carrinho, congelado no pedido

## Status
Aceito — 2026-10-06

## Contexto
O preço de um produto muda com o tempo. O item do carrinho e o item do pedido podem acompanhar essa mudança (preço vivo) ou fixar o preço de um momento (preço congelado).

A questão é em que momento o preço de um item é fixado.

## Decisão
O carrinho mostra sempre o preço atual do produto. O pedido congela, no momento da compra, o preço e o nome do produto.

## Justificativa
**O pedido é o registro do que foi cobrado.** Ele precisa ser auditável e imutável. Com preço vivo, seria impossível saber quanto foi cobrado numa compra antiga.

**O carrinho é uma intenção de compra.** Ele deve mostrar o preço atual. Com preço congelado, o cliente pagaria um preço desatualizado.

**O nome também é congelado.** Congelar só o número não basta: renomear um produto reescreveria o histórico dos pedidos antigos.

As alternativas descartadas não são piores; são incorretas.

## Consequências
Fica mais fácil:
- Saber o que foi cobrado em qualquer pedido.
- Mostrar no carrinho o preço que vale no catálogo.

Fica mais difícil:
- O item do pedido duplica dados: guarda o preço e o nome, além da referência ao produto.
- Um produto que já está em algum pedido não pode ser apagado: a API responde 409.
- O preço pode mudar entre adicionar o item e fazer o checkout, e o checkout cobra o preço atual sem avisar o cliente. Avisar essa mudança ficou pendente.
- O carrinho ainda não devolve o preço nem o subtotal ao cliente: o preço vivo existe no modelo, mas não chega à tela.
