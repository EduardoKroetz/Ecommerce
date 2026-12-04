# 0021 - Relação entre Purchase e Order

## Status
Aceito — 2026-10-24

## Contexto
A compra (`Purchase`) e o pedido (`Order`) são agregados separados ([0018](0018-ddd-tatico-leve-agregados-como-fronteira-de-consistencia.md)), porque o pedido é alterado pelo vendedor de forma independente. Mas a compra só existe a partir dos seus pedidos, e os totais dela vêm deles. O cálculo dos totais estava no service, e havia um ciclo na criação: o construtor do pedido exigia o id da compra, e a compra precisaria dos pedidos para se construir.

A questão é como os dois se referenciam e em que ordem nascem.

## Decisão
Os pedidos são criados primeiro, e a compra é construída a partir deles. O pedido conhece a compra pelo id; a compra nunca guarda os pedidos, e quando precisa deles para decidir algo, recebe-os por parâmetro. O vínculo é feito uma única vez, depois que a compra é gravada e ganha um id.

O construtor da compra garante as regras de criação: pelo menos um pedido, um pedido por vendedor e todos aguardando pagamento. O total original é congelado na criação. O total atual é guardado na compra e recalculado em cada ponto que altera os pedidos, listados no `domain-model.md`. Quando um agregado afeta o outro (cancelar um pedido altera a compra; pagar a compra altera os pedidos), a coordenação fica na Application.

## Justificativa
**A compra deriva dos pedidos, então nasce depois deles.** Isso desfaz o ciclo na criação.

**As regras de criação ficam no domínio.** "Um pedido por vendedor" passa a ser garantido pelo construtor da compra, não pelo service.

**Por que a compra não contém os pedidos.** O vendedor teria que carregar a compra inteira para enviar o próprio pedido.

**Por que não criar a compra vazia e preencher depois.** A compra existiria, e seria gravada, sem pedidos e sem total.

**Por que não calcular o total só na leitura.** A regra se repetiria em cada consulta que mostra a compra.

## Consequências
Fica mais fácil:
- Achar os totais e as regras de criação da compra: ficam na própria compra.

Fica mais difícil:
- O pedido existe por um instante sem compra. O vínculo é garantido pelo método que o faz e pela chave estrangeira obrigatória.
- A compra confia nos pedidos recebidos: a correspondência com o carrinho é responsabilidade do service.
- Cancelamentos simultâneos de pedidos da mesma compra entram em conflito na compra: o segundo recebe 409 e precisa repetir ([0023](0023-concorrencia-otimista-nas-transicoes-de-status.md)).

## Quando não se aplica
- À navegação `internal` dos pedidos dentro da compra ([0019](0019-navegacoes-entre-agregados-internal.md)). Ela existe só para as consultas da Infra: a entidade nunca a preenche nem a usa.

## Gatilho de revisão
- A criação da compra ganhar mais regras, como cupom ou frete: extrair uma fábrica no domínio.
