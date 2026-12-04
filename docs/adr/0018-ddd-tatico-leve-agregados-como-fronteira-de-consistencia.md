# 0018 - DDD tático leve: agregados como fronteira de consistência

## Status
Aceito — 2026-10-24

## Contexto
A [0017](0017-dominio-rico-em-entidades-com-invariantes.md) definiu onde fica o comportamento, mas não a fronteira entre as entidades. Na refatoração, os comandos passaram a navegar livremente de uma entidade para outra: o cancelamento de um pedido carregava os outros pedidos da compra pela navegação e devolvia o estoque pelo produto de cada item, sobrescrevendo baixas de estoque feitas ao mesmo tempo por outros checkouts.

A questão é até onde um comando pode alcançar a partir de uma entidade.

## Decisão
O projeto adota um DDD tático leve: entidades ricas, agregados como fronteira de consistência, um repositório por raiz de agregado e a linguagem do domínio definida no `domain-model.md`.

Um agregado é o conjunto que precisa estar consistente ao fim de uma transação; o critério para definir um está no `domain-model.md`. Entre agregados, a referência é pelo id. Uma transação altera um agregado, e as exceções ficam listadas no `domain-model.md`. Uma regra que decide o estado de um agregado usando dados de outros é um método dele, que recebe esses dados por parâmetro (`purchase.RecalculateTotal(orders)`); a coordenação de vários agregados fica na Application.

Ficam de fora, por enquanto: bounded contexts, serviços de domínio e eventos de domínio.

## Justificativa
**As regras entre entidades ganham um dono.** Cada regra pertence a um agregado, ou à Application quando coordena vários.

**Cada comando carrega e grava só o que altera.** Sem navegar para outros agregados, um comando não sobrescreve o que não deveria tocar.

**Por que a compra não contém os pedidos.** O vendedor teria que carregar a compra inteira para enviar o próprio pedido.

**Por que não só o domínio rico, sem agregados.** As regras entre entidades ficariam sem dono.

**Por que não serviços de domínio.** Não há hoje nenhuma regra que precise de um.

## Consequências
Fica mais fácil:
- Saber onde mora cada regra entre entidades.
- Escrever comandos que alteram só o próprio agregado.

Fica mais difícil:
- Os dados de outro agregado precisam ser carregados explicitamente, pelo repositório dele.
- As leituras que cruzam agregados precisam de um mecanismo próprio ([0019](0019-navegacoes-entre-agregados-internal.md), [0020](0020-projecoes-de-leitura-na-infra.md)).
- O checkout, o pagamento e os cancelamentos ainda alteram mais de um agregado por transação.

## Gatilho de revisão
- Adoção de mensageria: trocar as exceções da regra "uma transação, um agregado" por eventos de domínio.
- Uma regra pura, sem agregado dono, usada por vários services: serviço de domínio.
