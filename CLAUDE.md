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

## Antes de começar

- Antes de criar ou alterar entidade, agregado ou regra de negócio, leia `docs/domain-model.md`.
- Antes de escrever ou alterar teste, leia `docs/testing.md`.
- Antes de mudar uma decisão de arquitetura, ou um ponto de código listado nas áreas afetadas, leia `docs/adr/README.md`
  e o ADR correspondente.

## Definição de pronto

- Mexeu em services ou repositórios: rode os testes de integração (`dotnet test tests/Ecommerce.IntegrationTests`).
- Mexeu no Domain: rode os testes unitários (`dotnet test tests/Ecommerce.UnitTests`).
- Mudou um ponto de escrita de valor desnormalizado, o mapa de agregados ou as exceções conhecidas: atualize
  `docs/domain-model.md`.
- Uma decisão mudou: crie ou atualize o ADR e o índice em `docs/adr/README.md`.
- Um projeto ou camada mudou: atualize o mapa acima.
