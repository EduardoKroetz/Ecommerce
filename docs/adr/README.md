# Decisões de arquitetura (ADRs)

Cada ADR registra uma decisão: o contexto, as opções consideradas, o que foi decidido e as consequências.
Os ADRs explicam **por que**. Como modelar o domínio fica no [domain-model.md](../domain-model.md), e como
escrever o código, no [Conventions.md](../Conventions.md).

## Índice

As áreas afetadas levam do código ao ADR: antes de mudar um desses pontos, leia o ADR correspondente.

| ADR | Status | Decisão | Áreas afetadas |
|---|---|---|---|
| [0001](0001-uso-de-postgres.md) | Aceito — 2026-10-06 | PostgreSQL (Neon) em vez de SQL Server, pelo tier gratuito sem prazo | `UseNpgsql` (`Infra/Extensions/ServiceCollectionExtensions.cs`), `docker-compose.yml`, Testcontainers |
| [0002](0002-persistencia-e-modelagem-do-carrinho.md) | Aceito — 2026-10-06 | Carrinho persistido no banco, como entidade própria `Cart` com itens 1:N | `Cart`, `CartItem`, `CartRepository`, `CartService` |
| [0003](0003-preco-vivo-carrinho-vs-congelado-pedido.md) | Aceito — 2026-10-06 | Carrinho com preço vivo; pedido congela preço e nome na compra | `OrderItem` (`UnitPrice`, `ProductName`), `OrderItemData`, `CartProjections`, `DeleteBehavior.Restrict` de `OrderItem` para `Product` (`AppDbContext`) |
| [0004](0004-checkout-apenas-via-carrinho-v1.md) | Parcialmente substituído — 2026-10-24 | Checkout só a partir do carrinho, sem compra avulsa. A lógica no controller, sem `OrderService`, foi substituída pela [0014](0014-dominio-rico-em-entidades-com-invariantes.md) | `PurchaseService.CreateAsync`, `PurchasesController` |
| [0005](0005-problemdetails-para-erros.md) | Aceito — 2026-10-06 | `ProblemDetails` (RFC 9457) como formato único de erro | `GlobalExceptionHandler`, `AddProblemDetails` e `UseExceptionHandler` (`Program.cs`) |
| [0006](0006-mapeamento-dto-via-expression.md) | Aceito — 2026-10-06 | Projeções em `Expression`, traduzidas para SQL pelo EF | `Infra/Projections/` |
| [0007](0007-dominio-anemico-na-v1.md) | Substituído — 2026-10-24 | Domínio anêmico na v1, com a lógica no controller. Substituído pela [0014](0014-dominio-rico-em-entidades-com-invariantes.md) | — |
| [0008](0008-repository-para-acesso-a-dados.md) | Aceito — 2026-10-08 | Repository com interfaces na Application e implementação na Infra | `Application/Interfaces/Repositories/`, `Infra/Repositories/` |
| [0009](0009-separacao-leitura-e-escrita-no-acesso-a-dados.md) | Aceito — 2026-10-08 | CQRS leve: escrita pela entidade, leitura por DTO projetado | Assinaturas dos repositórios (`GetByIdAsync` x `GetDetailByIdAsync`), `Infra/Projections/` |
| [0010](0010-tratamento-de-erros-via-exception.md) | Aceito — 2026-10-12 | Erros por exception, sem Result Pattern; a regra é distinguida pelo `Code` | `Domain/Exceptions/`, `GlobalExceptionHandler` |
| [0011](0011-identificacao-do-vendedor-via-claim-seller-id.md) | Parcialmente substituído — 2026-10-19 | Vendedor identificado pelo claim `seller_id` e pela policy `RequireSeller`; propriedade checada no `WHERE` (404). Parcialmente substituído pela [0012](0012-perfis-de-papel-customer-e-seller-sobre-user.md) | `JwtTokenService`, `AppClaimTypes.SellerId`, `Policies.RequireSeller` (`Program.cs`), `CurrentUserProvider`, métodos `ForSeller` dos repositórios |
| [0012](0012-perfis-de-papel-customer-e-seller-sobre-user.md) | Aceito — 2026-10-19 | `User` é só a identidade; `Customer` (obrigatório) e `Seller` (opcional) são papéis | `Customer`, `Seller`, `AuthService` (cadastro), `CustomerService`, `SellerService`, claim `customer_id` (`JwtTokenService`, `CurrentUserProvider`) |
| [0013](0013-cancellation-token-via-provider-nas-leituras.md) | Aceito — 2026-10-20 | `CancellationToken` da requisição via provider, só nas leituras | `ICancellationTokenProvider`, `CancellationTokenProvider`, leituras dos repositórios |
| [0014](0014-dominio-rico-em-entidades-com-invariantes.md) | Aceito — 2026-10-24 | Entidades ricas onde há invariante; CRUD puro continua anêmico | `Order`, `OrderItem`, `Purchase`, `Cart`, `CartItem`, `Product` |
| [0015](0015-ddd-tatico-leve-agregados-como-fronteira-de-consistencia.md) | Aceito — 2026-10-24 | DDD tático leve: agregados como fronteira de consistência, referência por id | `docs/domain-model.md`, `IAggregateRoot`, um repositório por raiz, construtores das entidades internas (`CartItem`, `OrderItem`), `Purchase.RecalculateTotal(orders)`, coordenação nos services |
| [0016](0016-navegacoes-entre-agregados-internal-e-projecoes-na-infra.md) | Parcialmente substituído — 2026-11-28 | Navegações entre agregados `internal`, usadas só nas consultas da Infra. As projeções injetadas foram substituídas pela [0022](0022-projecoes-como-classes-estaticas.md) | Navegações `internal` das entidades, `InternalsVisibleTo` (`Ecommerce.Domain.csproj`), `Infra/Projections/`, DTOs com `required` |
| [0017](0017-relacao-entre-purchase-e-order.md) | Aceito — 2026-10-24 | Orders criados primeiro; a Purchase é construída a partir deles e guarda o total desnormalizado | Construtor e `RecalculateTotal` da `Purchase`, `Order.AssignToPurchase`, `PurchaseService.CreateAsync`, `OrderService.CancelAsync` |
| [0018](0018-concorrencia-na-atualizacao-de-estoque.md) | Aceito — 2026-11-01 | Estoque só muda por comandos atômicos relativos, em ordem crescente de `ProductId` | `ProductRepository` (`TryDecrementStockAsync`, `IncrementStockAsync`, `TryAdjustStockAsync`), `CHECK` do estoque (`AppDbContext`), checkout e cancelamentos (`PurchaseService`, `OrderService`), `ProductService.AdjustStockAsync` |
| [0019](0019-concorrencia-otimista-nas-transicoes-de-status.md) | Aceito — 2026-11-01 | Concorrência otimista com `xmin` em `Order` e `Purchase`; conflito vira 409 | Shadow property `Version` (`AppDbContext`), `ECOM0001` (`AsNoTracking` nos métodos de carga), `DbUpdateConcurrencyException` no `GlobalExceptionHandler`, transições de status em `OrderService` e `PurchaseService` |
| [0020](0020-unit-of-work-como-ponto-unico-de-gravacao.md) | Aceito — 2026-11-01 | O service grava por `IUnitOfWork.SaveChangesAsync`; repositórios não salvam | `IUnitOfWork`, `UnitOfWork`, `SaveChangesAsync` e `BeginTransactionAsync` nos services, exceção do cadastro (`AuthService`, `IdentityService`) |
| [0021](0021-estrategia-de-testes.md) | Aceito — 2026-11-11 | Unitários no domínio, integração nos services contra Postgres real, testes finos na API | `tests/`, `docs/testing.md`, job `test` do CI (`.github/workflows/`) |
| [0022](0022-projecoes-como-classes-estaticas.md) | Aceito — 2026-11-28 | Projeções como `static class`, referenciadas diretamente, sem DI | `Infra/Projections/`, uso das projeções nos repositórios |
| [0023](0023-analisadores-no-build-com-aviso-como-erro.md) | Aceito — 2026-11-28 | Analisadores no build, com aviso como erro; formato dos arquivos; exceções registradas com o motivo | `Directory.Build.props`, `.editorconfig` (`[*]` e regras desligadas), `.gitattributes`, `[SuppressMessage]` e `#pragma warning` no código |
| [0024](0024-estilo-de-codigo-e-nomenclatura.md) | Aceito — 2026-11-29 | Todas as regras de estilo (IDExxxx) como aviso, com a forma preferida e a nomenclatura escolhidas | `.editorconfig` (`[*.cs]`), `tests/.editorconfig`, `SuppressAsyncSuffixInActionNames` (`Program.cs`) |
| [0025](0025-apis-proibidas.md) | Aceito — 2026-11-29 | APIs proibidas pelo BannedApiAnalyzers, só em `src`, cada uma com a alternativa | `src/Directory.Build.props`, `src/BannedSymbols.txt`, supressão no `UnitOfWork` |
| [0026](0026-sonar-analyzer.md) | Aceito — 2026-11-29 | Sonar Analyzer no build, com o preset Sonar way, em `src` e nos testes | `SonarAnalyzer.CSharp` (`Directory.Build.props`), regras Sxxxx no `.editorconfig` |
| [0027](0027-testes-de-arquitetura.md) | Aceito — 2026-11-29 | Testes de arquitetura com NetArchTest e reflexão, num projeto próprio, com a classificação derivada do código | `tests/Ecommerce.ArchitectureTests`, `IAggregateRoot` |
| [0028](0028-analisadores-do-projeto.md) | Aceito — 2026-11-29 | Analisadores Roslyn do projeto (`ECOMxxxx`) para regras de contexto, fora do `src` | `analyzers/Ecommerce.Analyzers`, `tests/Ecommerce.Analyzers.Tests`, `src/Directory.Build.props` |

## Status

A seção Status de cada ADR segue o mesmo formato, e o índice repete a primeira linha:

```markdown
## Status
Aceito — 2026-10-24

Substitui a [0007](0007-dominio-anemico-na-v1.md).
```

- Primeira linha: `Aceito`, `Substituído` ou `Parcialmente substituído`, seguido da data em que o ADR entrou nesse status.
- Depois de uma linha em branco, quando houver, a relação com outros ADRs, sempre com link: `Substitui a [N]`,
  `Substituído por [N]`, `Substitui parcialmente a [N]`, `Parcialmente substituído por [N]` ou `Complementa a [N]`.
  Substituições parciais dizem qual ponto foi substituído.
- A relação é registrada nos dois ADRs: quem substitui e quem é substituído.

## Criar ou alterar um ADR

- Decisão nova: novo arquivo `NNNN-titulo-em-kebab-case.md`, com o próximo número, e uma linha neste índice.
- Decisão revista: um ADR novo que substitui o anterior. O anterior não é reescrito: só muda o Status, aqui e no arquivo.
- Mudou um ponto de código governado por um ADR (renomeado, movido, nova área): atualize a coluna "Áreas afetadas".

## Referências a ADRs no código

O código cita o ADR com um comentário curto, que diz o porquê e termina com `(ADR NNNN)`:

```csharp
// Ascending ProductId: concurrent transactions never lock the same products in opposite orders (ADR 0018)
```

O comentário vai só nos trechos principais: os pontos em que o código parece arbitrário ou errado sem a decisão, e
em que alguém poderia "corrigi-lo" e quebrar a decisão. São eles:

- **A implementação do mecanismo:** o lugar onde a decisão é aplicada, não cada uso dela. Ex.: o `UPDATE` condicional do
  `TryDecrementStockAsync`, a configuração do `xmin`, o `CHECK` do estoque.
- **Restrições que parecem arbitrárias:** ordem, sequência ou forma que não se justifica pelo próprio código. Ex.: a ordem
  crescente de `ProductId`, a compra gravada antes dos pedidos.
- **Exceções deliberadas a uma regra:** Ex.: o `UserManager` salvando fora do unit of work.
- **Invariantes que os tipos não garantem:** Ex.: todo usuário tem um customer, então a falta do claim é erro (500), não 403.

Não levam comentário:

- Cada uso de um padrão já estabelecido: cada repositório, cada projeção, cada entidade rica, cada `SaveChangesAsync`.
- Quem chama o mecanismo: o comentário fica na implementação, não em cada chamada.
- DTOs, controllers e testes em geral (exceto as peças da infraestrutura de teste que implementam a [0021](0021-estrategia-de-testes.md)).

Um trecho comentado é, em geral, também uma área afetada no índice acima.
