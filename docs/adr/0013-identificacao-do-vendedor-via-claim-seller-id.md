# 0013 - Identificação do vendedor pelo claim seller_id

## Status
Aceito — 2026-10-18

Complementado pela [0015](0015-perfis-de-papel-customer-e-seller-sobre-user.md): o `customer_id` segue o mesmo mecanismo.

## Contexto
O sistema passa a funcionar como marketplace. Cada vendedor (`Seller`) está ligado a um único usuário, e produtos e pedidos pertencem a um vendedor. Para decidir quem pode gerenciar produtos, uma requisição precisa responder duas coisas: o usuário é vendedor? E qual vendedor ele é? Se o vendedor é dono de um recurso específico é outra pergunta ([0014](0014-propriedade-verificada-na-consulta.md)).

A questão é como uma requisição identifica o vendedor.

## Decisão
Ao emitir o token (JWT), se o usuário tem um vendedor, o token recebe o claim `seller_id`. Uma policy, `RequireSeller`, exige esse claim na escrita de produtos e de categorias; a leitura do catálogo continua pública, e as categorias são globais, gerenciadas por qualquer vendedor. O id do vendedor usado pela aplicação vem sempre do token, nunca do corpo da requisição.

O perfil de vendedor é definido no cadastro da conta: um usuário comum não vira vendedor depois. Não existe papel nem policy de comprador.

## Justificativa
**Um claim responde às duas perguntas.** Se o claim existe, o usuário é vendedor; o valor diz qual. Sem acesso ao banco.

**O claim existe desde o primeiro token.** Como o vendedor é definido no cadastro, nunca há um token antigo sem o claim.

**Por que não uma role "Seller".** Ela diria só se o usuário é vendedor. Saber qual vendedor exigiria uma consulta a mais.

**Por que não consultar o banco a cada requisição.** Seria sempre consistente, e o custo, uma busca indexada, é desprezível nesta escala. Foi descartada por simplicidade, não por desempenho.

## Consequências
Fica mais fácil:
- Autorizar sem acessar o banco.
- Manter a Application sem tipos do ASP.NET Core: ela recebe o id do vendedor pronto.

Fica mais difícil:
- Um vendedor desativado mantém o acesso até o token expirar.
- Um usuário comum precisa de uma conta nova para vender.
- Há duas fontes de verdade: a tabela de vendedores é a verdade, e o token é uma cópia.

## Gatilho de revisão
- Conversão de usuário comum em vendedor: o token precisa ser reemitido na conversão, ou o claim só aparece no próximo login.
- Desativação de vendedor com efeito imediato: consultar o banco, ou usar tokens curtos com renovação.
- Um usuário com mais de uma loja: um claim único deixa de bastar.
