# 0003 - Carrinho como entidade própria

## Status
Aceito — 2026-10-06

## Contexto
Os itens do carrinho podem ficar soltos, cada `CartItem` com o id do seu dono, ou dentro de uma entidade `Cart`, um por dono, com os itens numa relação 1:N.

A questão é se o carrinho é uma entidade própria ou só um conjunto de itens.

## Decisão
O carrinho é uma entidade própria, `Cart`, com os itens numa relação 1:N.

## Justificativa
**Uma identidade própria ancora o que um carrinho tende a precisar.** Datas de criação e de atualização (para detectar carrinho abandonado), carrinho de convidado, sem usuário, e mais de um carrinho por pessoa. Com itens soltos, cada uma dessas vira uma refatoração espalhada; com o `Cart`, a mudança fica concentrada numa entidade.

**O ganho não é de graça em todos os casos.** As datas são só colunas. Mas convidado e mais de um carrinho ainda exigem mudar as restrições atuais (o dono é obrigatório e único por carrinho) e definir qual carrinho está ativo.

**O modelo fala a língua do negócio.** O negócio fala em "o carrinho", não em "os itens do usuário".

## Consequências
Fica mais fácil:
- Acrescentar comportamentos ao carrinho, concentrados numa entidade.

Fica mais difícil:
- As consultas têm uma tabela e um join a mais.
- A complexidade é paga antes: nenhuma dessas capacidades existe ainda, e o retorno é uma aposta.
