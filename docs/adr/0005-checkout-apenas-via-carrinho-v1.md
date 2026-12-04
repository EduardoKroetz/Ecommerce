# 0005 - Checkout apenas via carrinho na v1

## Status
Aceito — 2026-10-06

## Contexto
Um pedido pode nascer de dois caminhos: do checkout do carrinho ou de uma compra avulsa, em que o cliente compra um produto direto, sem passar pelo carrinho.

A questão é quais caminhos de compra a v1 oferece.

## Decisão
Na v1, o pedido só nasce do checkout do carrinho. Não existe compra avulsa.

## Justificativa
**O fluxo tradicional basta.** Não há necessidade comprovada da compra avulsa: ela é escopo para depois.

**Um caminho só mantém a criação do pedido num lugar.** Com dois caminhos, a montagem do pedido (itens e total) teria que ser compartilhada entre eles.

## Consequências
Fica mais fácil:
- Testar e manter um único fluxo de criação de pedido.

Fica mais difícil:
- Comprar um único item exige passar pelo carrinho.

## Gatilho de revisão
- Necessidade comprovada de compra avulsa.
