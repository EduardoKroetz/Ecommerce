# 0025 - Estratégia de testes

## Status
Aceito — 2026-11-11

Complementado pela [0032](0032-testes-de-arquitetura.md) (testes de arquitetura).

## Contexto
O projeto não tinha testes automatizados no repositório. As refatorações para o domínio rico ([0017](0017-dominio-rico-em-entidades-com-invariantes.md), [0018](0018-ddd-tatico-leve-agregados-como-fronteira-de-consistencia.md)) foram validadas por scripts rodados à mão, fora do repositório e fora do CI.

O comportamento crítico está em três lugares:
- **No domínio:** a máquina de estados do pedido, as regras do carrinho, a criação da compra, o cálculo dos totais. São regras puras, sem dependências externas.
- **No banco e na coordenação:** a baixa atômica de estoque e a restrição de saldo ([0022](0022-concorrencia-na-atualizacao-de-estoque.md)), a concorrência otimista ([0023](0023-concorrencia-otimista-nas-transicoes-de-status.md)), as transações e a gravação controladas pelo service ([0024](0024-unit-of-work-como-ponto-unico-de-gravacao.md)). Esse comportamento só existe onde o SQL roda e onde a transação é controlada.
- **Na API:** a autorização, a tradução das exceptions em status HTTP e a validação dos DTOs.

A questão é em que nível testar cada comportamento.

## Decisão
Cada comportamento é testado no nível mais barato em que pode ser observado:
- **Domínio: testes unitários**, pela API pública das entidades, sem banco e sem mocks.
- **Services: testes de integração contra um PostgreSQL real**, num container, com o service montado pela injeção de dependência como em produção. O usuário atual e a data são substituídos por valores fixos de teste.
- **API: testes finos**, só da borda: autorização, tradução das exceptions e contrato dos DTOs. A regra de negócio não é retestada ali.

Os repositórios não têm testes próprios: são exercitados pelos testes dos services. Mocks, só para dependências que outros sistemas observam, como pagamento ou e-mail; hoje não há nenhuma. Os testes unitários e os de integração ficam em projetos separados, porque têm velocidades e dependências diferentes. O framework é o xUnit, e os projetos de teste não enxergam os `internal` da aplicação. As convenções de escrita ficam no `docs/testing.md`.

## Justificativa
**O risco mora onde o SQL roda.** A atomicidade, a concorrência e as restrições do banco só aparecem com o banco de verdade.

**Por que não mockar os repositórios.** O teste só verificaria chamadas ("a devolução de estoque foi chamada?"), não o resultado. Não enxergaria transação, concorrência nem restrição, e quebraria a cada refatoração do service.

**Por que não mocks mais testes dedicados de repositório.** Cobriria o SQL, mas nunca a atomicidade, porque a fronteira da transação está no service. E duplicaria o esforço.

**Por que não um banco em memória ou SQLite.** Não reproduzem a transação, a concorrência nem as restrições do PostgreSQL: passariam justamente nos cenários de maior risco.

**O banco é uma dependência gerenciada.** Só a aplicação o acessa, então a interação com ele é detalhe de implementação, e se usa a instância real.

**Precisar de um membro internal é sinal de problema.** Um teste que só funciona com acesso interno indica um problema no teste ou no design.

## Consequências
Fica mais fácil:
- Verificar atomicidade e concorrência: o teste observa o estado final no banco, inclusive o desfazer de uma transação em conflito.
- Refatorar os services: fundir ou renomear métodos de repositório não quebra os testes.
- Exercitar o mapeamento do EF e as migrations, sem custo extra.
- Ter testes de domínio rápidos e que falham de forma específica.

Fica mais difícil:
- Os testes de integração são mais lentos e exigem Docker, localmente e no CI, que precisa de um executor Linux para essa etapa.
- Uma falha de integração é menos específica: a causa pode estar na consulta, no mapeamento ou no service.
- Os testes de integração rodam em sequência, e a suíte fica mais lenta conforme cresce.
- O conflito de concorrência é provocado de forma controlada: o teste prova a reação ao conflito, mas não o tempo real de duas requisições.
- Cada ramo de decisão de um service pode virar um cenário de integração. A saída é manter a lógica de decisão no domínio e deixar ao service só a coordenação.

## Gatilho de revisão
- Suíte de integração lenta a ponto de não ser rodada a cada mudança: rever a proporção entre os níveis, o paralelismo ou o isolamento.
- Uma dependência que outros sistemas observam, como pagamento ou mensageria: definir onde ficam os mocks dessa fronteira.
- Services acumulando lógica de decisão que não cabe no domínio: rever os testes unitários de service.
