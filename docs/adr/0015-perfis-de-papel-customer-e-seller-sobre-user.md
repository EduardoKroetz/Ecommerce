# 0015 - Papéis Customer e Seller sobre o User

## Status
Aceito — 2026-10-19

Complementa a [0013](0013-identificacao-do-vendedor-via-claim-seller-id.md): o `customer_id` segue o mesmo mecanismo de claim. Substitui parcialmente a [0014](0014-propriedade-verificada-na-consulta.md), no ponto em que o comprador era identificado pelo id de usuário da compra.

## Contexto
O comprador era representado direto pelo id do usuário (`UserId`). Como o vendedor também é um usuário, o `UserId` passou a ter dois significados, a identidade autenticada e o papel de comprador, e parâmetros e métodos ficaram ambíguos. Além disso, os dados futuros do comprador (endereço de entrega, CPF, celular) não tinham onde morar sem ficar presos ao usuário, que é compartilhado com o vendedor.

A questão é como representar os papéis de comprador e de vendedor.

## Decisão
O `User` representa só a identidade autenticada. Os papéis são entidades próprias, ligadas a ele:
- **`Customer`**, o comprador, é obrigatório: todo usuário tem exatamente um, criado na mesma transação do usuário.
- **`Seller`**, o vendedor, continua opcional, criado só no cadastro de vendedor. Esse cadastro cria o usuário, o comprador e o vendedor: vendedores também compram.

O token tem o claim `customer_id` para todo usuário. Fora da borda de autenticação, o `UserId` nunca representa um papel. Os dados do comprador são preenchidos sob demanda e validados no checkout, não no cadastro.

## Justificativa
**Os papéis ficam explícitos no modelo e nos nomes.** Um `customerId` não pode ser confundido com a identidade.

**Os dados do comprador ganham um lugar próprio**, separado do vendedor.

**Por que não só renomear, ou usar ids tipados.** Resolveriam a ambiguidade de nome e de tipo, mas não dariam lugar aos dados do comprador.

**Por que o Customer não é opcional.** Um vendedor que quisesse comprar precisaria de uma conversão posterior, trazendo de volta o problema do token sem o claim até ser reemitido. A única motivação para um usuário sem comprador, um administrador, ainda não existe.

**Por que não um papel por conta.** Impediria o vendedor de comprar com a mesma conta, contra o modelo de marketplace.

## Consequências
Fica mais fácil:
- Saber, pelo nome, de qual papel um id fala.
- Evoluir os dados do comprador sem mexer no usuário.
- Comprar sem conversão de perfil: todo usuário já é comprador.

Fica mais difícil:
- Quem nunca compra (um vendedor que só vende, um futuro administrador) tem um comprador vazio.
- O banco não garante que todo usuário tenha um comprador: a regra depende de um ponto único de criação de usuários.
- Um vendedor pode comprar o próprio produto, e a regra para isso ainda não foi decidida.

## Gatilho de revisão
- Um tipo de usuário que nunca compra, cujo comprador vazio passe a causar problema.
- A necessidade de criar o comprador depois do cadastro.
