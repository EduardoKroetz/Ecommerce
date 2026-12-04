# 0014 - Propriedade verificada na própria consulta

## Status
Parcialmente substituído — 2026-10-19

Parcialmente substituído pela [0015](0015-perfis-de-papel-customer-e-seller-sobre-user.md), no ponto em que o comprador era identificado pelo id de usuário da compra: hoje é o `Customer`.

## Contexto
Saber que o usuário é vendedor ([0013](0013-identificacao-do-vendedor-via-claim-seller-id.md)) não diz se ele é dono deste produto ou deste pedido. Um vendedor não pode editar o produto de outro, e um pedido só pode ser visto pelo comprador e pelo vendedor dele.

A questão é onde e como verificar o dono de um recurso.

## Decisão
O dono é verificado na própria consulta, como um filtro: o recurso é buscado já com a condição de pertencer a quem pede. Um recurso de outro dono simplesmente não é encontrado, e a resposta é 404, como se não existisse. Num pedido, têm acesso o comprador da compra e o vendedor do pedido; qualquer outro usuário recebe 404.

## Justificativa
**404 não revela que o recurso existe.** Um 403 diria "existe, mas não é seu".

**A regra é uma igualdade simples.** O filtro na consulta resolve, sem mecanismo extra.

**Por que não a autorização por recurso do ASP.NET Core.** É o mecanismo oficial para autorizar por dono, mas acoplaria a Application ao ASP.NET Core, ou obrigaria a Api a carregar o recurso antes de chamar o service. E o resultado natural dela é 403, que contradiz a decisão de responder 404.

## Consequências
Fica mais fácil:
- Buscar e autorizar numa consulta só.
- Manter a Application sem tipos do ASP.NET Core.

Fica mais difícil:
- A policy de vendedor não garante a propriedade: todo método de escrita de vendedor precisa do filtro. Esquecê-lo deixa um vendedor alterar dados de outro, e por isso esse caso precisa de um teste de integração em cada endpoint.

## Gatilho de revisão
- Regras de acesso compostas, como administrador, acesso delegado ou equipe do vendedor: autorização por recurso.
