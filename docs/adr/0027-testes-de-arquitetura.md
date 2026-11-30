# 0027 - Testes de arquitetura

## Status
Aceito — 2026-11-29

Complementa a [0021](0021-estrategia-de-testes.md).

## Contexto
As regras de estrutura estão nos guias: dependência entre camadas, fronteira de agregado, nomes e assinaturas de repositório, forma dos DTOs, estilo das entidades e convenções de teste. Os analisadores ([0023](0023-analisadores-no-build-com-aviso-como-erro.md)) olham um trecho de código por vez: não enxergam que uma navegação aponta para outra raiz, que um repositório foi criado para uma entidade que não é raiz ou que um DTO está na pasta errada. Hoje a revisão é o único sensor dessas regras.

## Opções consideradas
- **Só os guias:** dependem de leitura e memória.
- **Analisador Roslyn próprio:** roda no build, mas é código a escrever e manter para cada regra.
- **NetArchTest.Rules:** API simples para dependências entre camadas, mas sem versão desde 2021.
- **NetArchTest.eNhancedEdition:** fork do NetArchTest, com a mesma API e mantido.
- **ArchUnitNET:** mais expressivo e ativo, com uma API maior.

## Decisão
Projeto `tests/Ecommerce.ArchitectureTests` (xUnit). O NetArchTest.eNhancedEdition verifica as dependências entre camadas; as demais regras usam reflexão. O projeto inspeciona todos os projetos de `src` e de testes.

| Ponto | Escolha | Motivo |
|---|---|---|
| Projeto | Separado | Referencia todos os projetos. No `UnitTests`, quebraria "domínio, sem banco" ([0021](0021-estrategia-de-testes.md)). |
| Biblioteca | NetArchTest.eNhancedEdition | A API do NetArchTest, mantida. |
| Classificação | Derivada do código, sem lista no teste | Uma entidade nova é verificada sem atualizar nada, e o teste não duplica o `domain-model.md`. |
| Mensagem de falha | A regra com a fonte, a correção e todas as violações (`ArchitectureAssert`) | O sensor também é guia: quem quebra a regra recebe a correção na hora, sem procurar o guia. |

### Como o teste classifica

| Conceito | Como é reconhecido |
|---|---|
| Raiz de agregado | Implementa `IAggregateRoot` (Domain). |
| Entidade de um agregado | Entidade que não é raiz. Pertence à raiz que tem uma coleção dela (`Cart.Items`). |
| Entidade rica | Todos os setters privados. |
| Entidade anêmica | Todos os setters públicos. Uma entidade com os dois é rejeitada. |

### Regras

| Assunto | Regra | Fonte |
|---|---|---|
| Camadas | Domain não depende das outras camadas, de EF Core nem de ASP.NET Core | `CLAUDE.md` |
| | Application não depende de Infra, Api, EF Core nem ASP.NET Core | [0008](0008-repository-para-acesso-a-dados.md) |
| | Controllers não dependem de Infra, das interfaces da Application, das entidades nem de EF Core | `CLAUDE.md` |
| | `InternalsVisibleTo` do Domain só para a Infra | [0016](0016-navegacoes-entre-agregados-internal-e-projecoes-na-infra.md) |
| | `IXRepository` implementado por `Infra.Repositories.XRepository` | [0008](0008-repository-para-acesso-a-dados.md) |
| | Projeções são `static class` com o nome `{Raiz}Projections` | [0022](0022-projecoes-como-classes-estaticas.md) |
| Agregados | Só raiz tem repositório | `domain-model.md` |
| | Navegação para outra raiz não é pública, salvo as exceções do `domain-model.md` | [0016](0016-navegacoes-entre-agregados-internal-e-projecoes-na-infra.md) |
| | Entidade de um agregado não tem construtor público: nasce pela raiz | `domain-model.md` |
| Entidades | Todas herdam de `BaseEntity` | Conventions |
| | Rica ou anêmica por inteiro | [0014](0014-dominio-rico-em-entidades-com-invariantes.md) |
| | Rica: construtor privado sem parâmetros (EF) e coleção `IReadOnlyCollection<T>` sobre `private readonly List<T> _nome` | Conventions |
| Repositórios | `Try*` retorna `bool` ou `Task<bool>` | Conventions |
| | O nome do método não repete o da entidade | Conventions |
| | `Add`, `AddRange` e `Delete` são síncronos; não existe `Update*` | Conventions, [0020](0020-unit-of-work-como-ponto-unico-de-gravacao.md) |
| | `GetBy*`/`GetFor*` retornam a entidade; `GetDetail*` e `Search*`, um DTO | [0009](0009-separacao-leitura-e-escrita-no-acesso-a-dados.md) |
| | `For{Papel}` tem o parâmetro do papel, sem valor padrão; nenhum `By...And{Papel}Id` | Conventions |
| Services e entradas | Método público de service com no máximo 3 parâmetros | Conventions |
| | Repositórios, services e controllers não recebem `CancellationToken` | [0013](0013-cancellation-token-via-provider-nas-leituras.md) |
| DTOs | Terminam em `Request`, `Response` ou `Query` (exceto `PagedResult<T>`); sem `Dto`, `Detail` nem prefixo `Get`/`Post`/`Put`/`Patch`/`Upsert` | Conventions |
| | Pasta no plural de uma raiz, ou `Auth`; na raiz de `DTOs/`, só `PagedResult` e `PaginationQuery` | Conventions |
| | `Response` só com propriedades `required` e sem métodos | [0016](0016-navegacoes-entre-agregados-internal-e-projecoes-na-infra.md) |
| Linguagem | Nenhum nome com "Buyer" | `domain-model.md` |
| | `UserId` só em `Customer` e `Seller`, entre as entidades | [0012](0012-perfis-de-papel-customer-e-seller-sobre-user.md) |
| Testes | Nome `{Método}_{Condição}_{Resultado}`, sem `Async` no método | `docs/testing.md` |
| | `{Entidade}TestData` estática, com `Create(...)` de parâmetros opcionais | `docs/testing.md` |
| | Teste de API em `Api/`, herdando `ApiTestBase` | `docs/testing.md` |

As exceções de uma regra (a navegação pública `Product.Categories`, a pasta `Auth`) ficam no teste, com o comentário apontando o guia que as registra.

## Consequências
- ➕ As regras de estrutura falham no `dotnet test`, localmente e no CI, inclusive nas alterações feitas pela IA. A falha diz a regra, a correção e o que violou.
- ➕ A classificação derivada verifica entidades, repositórios e DTOs novos sem atualizar o teste.
- ➖ É teste, não build: o desvio só aparece quando os testes rodam.
- ➖ A reflexão vê assinaturas, não comportamento: leituras antes da transação e ordem crescente de `ProductId` continuam nos guias e nos testes de integração. O `AsNoTracking` nos métodos de carga é verificado pelo analisador do projeto ([0028](0028-analisadores-do-projeto.md)).
- ➖ Algumas regras dependem do prefixo do nome: `GetList*` não é verificado, porque retorna entidade (`GetListByIdsAsync`) ou DTO conforme o caso.
- ➖ Uma exceção fica em dois lugares, no guia e no teste.

## Gatilho de revisão
- Regra nova de estrutura nos guias: entra como teste.
- Exceção nova num guia: entra também no teste.
- Regra que dependa de contexto que a reflexão não vê, e que gere desvios recorrentes: avaliar um analisador próprio.
