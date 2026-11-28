@docs/Conventions.md

# Ecommerce

API de e-commerce (marketplace) em .NET 10, com PostgreSQL e EF Core.

## Mapa

Dependências apontam para dentro: `Api → Application, Infra`, `Infra → Application, Domain`, `Application → Domain`.

| Projeto | Responsabilidade |
|---|---|
| `src/Ecommerce.Domain` | Entidades, enums e exceptions. Não depende de nada. `InternalsVisibleTo` só para a Infra (ADR 0016). |
| `src/Ecommerce.Application` | Services (casos de uso), DTOs, policies e as interfaces que a Infra implementa (repositórios, UoW, usuário atual). |
| `src/Ecommerce.Infra` | EF Core (`AppDbContext`, migrations, UoW), repositórios, projeções de leitura, Identity e JWT. |
| `src/Ecommerce.Api` | Controllers, policies de autorização, `GlobalExceptionHandler` e `Program.cs`. |
| `tests/Ecommerce.UnitTests` | Domínio, sem banco e sem mocks. |
| `tests/Ecommerce.IntegrationTests` | Services e borda HTTP contra Postgres real (Testcontainers; exige Docker). |

## Comandos

| Ação | Comando |
|---|---|
| Ferramentas locais (`dotnet-ef`) | `dotnet tool restore` |
| Build | `dotnet build` |
| Testes unitários | `dotnet test tests/Ecommerce.UnitTests` |
| Testes de integração (Docker ativo) | `dotnet test tests/Ecommerce.IntegrationTests` |
| Um teste ou uma classe | `dotnet test tests/Ecommerce.IntegrationTests --filter "FullyQualifiedName~OrderServiceTests"` |
| Banco local | `docker-compose up -d` |
| API local | `dotnet run --project src/Ecommerce.Api` (referência em `http://localhost:8000/scalar/v1`) |
| Nova migration | `dotnet ef migrations add {Ação}_{Alvo} --project src/Ecommerce.Infra --startup-project src/Ecommerce.Api --output-dir Data/Migrations` |

- As migrations são aplicadas no startup da API; não existe `dotnet ef database update` no fluxo.
- Nome de migration: `{Ação}_{Alvo}` em PascalCase, como as existentes (`AddTable_Customers`, `AddConcurrencyToken_OrdersAndPurchases`).

## Antes de começar

- Antes de criar ou alterar entidade, agregado ou regra de negócio, leia `docs/domain-model.md`.
- Antes de escrever ou alterar teste, leia `docs/testing.md`.
- Antes de mudar uma decisão de arquitetura, ou um ponto de código listado nas áreas afetadas, leia `docs/adr/README.md`
  e o ADR correspondente.

## Definição de pronto

- Mexeu em services ou repositórios: rode os testes de integração.
- Mexeu no Domain: rode os testes unitários.
- Mudou um ponto de escrita de valor desnormalizado, o mapa de agregados ou as exceções conhecidas: atualize
  `docs/domain-model.md`.
- Uma decisão mudou: crie ou atualize o ADR e o índice em `docs/adr/README.md`.
- Um projeto ou camada mudou: atualize o mapa acima.
