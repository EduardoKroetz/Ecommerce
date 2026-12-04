# Qualidade de código: sensores e regras

As listas de regras que os sensores do projeto verificam. Por que cada sensor existe fica nos ADRs; aqui fica o que cada um aplica.

## Camadas de verificação

![Pirâmide das camadas de verificação: de baixo para cima, Design, Compilador, Analisadores, Arquitetura, Unitários, Integração e Revisão, com os guias antes de todas](images/camadas-de-verificacao.svg)

De baixo para cima: **Design** (o erro nem compila), **Compilador**, **Analisadores** (estáticos, na IDE e no build), **Arquitetura** (estrutura, verificada em teste), **Unitários** e **Integração** (executam o código) e **Revisão** (julgamento).

- **Para baixo:** mais cedo, mais barato e mais amplo. A base vale para qualquer código, no instante em que ele é escrito.
- **Para cima:** mais lento, mais caro e mais específico. O topo exige rodar o código, ou alguém que o leia.
- **Cada camada pega o que a de baixo deixa passar:** o compilador aceita código fora do padrão, que os analisadores pegam; os analisadores não veem a estrutura entre projetos, que a arquitetura pega; e assim até a revisão, que julga o que nenhuma regra descreve.
- **Os guias ficam fora da pirâmide** (CLAUDE.md, Conventions, domain-model, ADRs, testing.md): não detectam nada. Atuam antes de todas as camadas, para o código acertar de primeira.

## Mapa dos sensores

| Sensor | O que verifica | Quando avisa | Onde se configura | ADR |
|---|---|---|---|---|
| Compilador | Tipos, nulabilidade, erros da linguagem (`CSxxxx`) | IDE e build | — | — |
| Analisadores do .NET | Uso da plataforma (`CAxxxx`), estilo e qualidade (`IDExxxx`) | IDE e build | `Directory.Build.props`, `.editorconfig` | [0027](adr/0027-analisadores-no-build-com-aviso-como-erro.md), [0029](adr/0029-estilo-de-codigo-e-nomenclatura.md) |
| APIs proibidas | Símbolos que o projeto não usa (`RS0030`) | IDE e build | `src/BannedSymbols.txt` | [0030](adr/0030-apis-proibidas.md) |
| Sonar | Lógica, manutenção, complexidade e testes (`Sxxxx`) | IDE e build | `.editorconfig` | [0031](adr/0031-sonar-analyzer.md) |
| Analisadores do projeto | Regras que dependem do contexto (`ECOMxxxx`) | IDE e build | `analyzers/Ecommerce.Analyzers` | [0033](adr/0033-analisadores-do-projeto.md) |
| Testes de arquitetura | Estrutura: camadas, agregados, nomes, assinaturas | `dotnet test` | `tests/Ecommerce.ArchitectureTests` | [0032](adr/0032-testes-de-arquitetura.md) |
| Testes unitários e de integração | Comportamento | `dotnet test` | `tests/` | [0025](adr/0025-estrategia-de-testes.md) |

## Build

`Directory.Build.props` na raiz, aplicado a todos os projetos ([0027](adr/0027-analisadores-no-build-com-aviso-como-erro.md)):

| Configuração | Efeito |
|---|---|
| `TreatWarningsAsErrors` | Qualquer aviso do compilador ou dos analisadores quebra o build. |
| `AnalysisLevel` `10.0-recommended` | Liga o conjunto recomendado dos analisadores do .NET 10 (`CAxxxx`), como aviso. |
| `EnforceCodeStyleInBuild` | As regras de estilo (`IDExxxx`) rodam no build, não só na IDE. |
| `GenerateDocumentationFile` | O compilador analisa os comentários `///`. Sem isso, a IDE0005 (`using` desnecessário) não aparece no build. Os comentários também alimentam o OpenAPI. |

## Formato dos arquivos

`.editorconfig`, seção `[*]`, para todos os arquivos ([0028](adr/0028-formato-dos-arquivos.md)):

| Item | Valor |
|---|---|
| Codificação | UTF-8 sem BOM |
| Fim de linha | LF. Também garantido pelo `.gitattributes`, independente do `core.autocrlf` de cada máquina. |
| Indentação | Espaços: 4 em `.cs`, 2 nos demais |
| Fim do arquivo | Termina com quebra de linha |
| Fim das linhas | Sem espaços sobrando |

## Estilo de código

Todas as regras das categorias Style e CodeQuality são aviso ([0029](adr/0029-estilo-de-codigo-e-nomenclatura.md)). As opções configuradas no `.editorconfig`:

| Regra | Escolha | Exemplo |
|---|---|---|
| IDE0007 | `var` em todo lugar, inclusive em tipos primitivos | `var total = 0m;` |
| IDE0011 | Chaves só em bloco multilinha | `if (quantity <= 0) throw new DomainException(...);` |
| IDE0022, IDE0023, IDE0024, IDE0061 | `=>` em método, operador e função local quando o corpo cabe em uma linha | `public void Clear() => _items.Clear();` |
| IDE0021 | Construtor sempre em bloco | `public Order(...) { ... }` |
| IDE0025, IDE0026, IDE0027, IDE0053 | `=>` em propriedade, indexador, acessor e lambda | `public bool IsEmpty => _items.Count == 0;` |
| IDE0290 | Construtor primário quando o construtor só guarda os parâmetros | `public class UnitOfWork(AppDbContext dbContext)` |
| IDE0200 | Method group em vez de lambda que só repassa a chamada | `Assert.Throws<DomainException>(order.Cancel)` |
| IDE0028, IDE0300 a IDE0305 | Collection expression | `List<OrderItem> items = [first, second];` |
| IDE0090 | `new()` quando o tipo é aparente | `public static Cart Create(...) => new(...);` |
| IDE0040 | Modificador de acesso obrigatório, exceto em membro de interface | `public class`, mas `Task SaveChangesAsync();` na interface |
| IDE0161 | Namespace file-scoped | `namespace Ecommerce.Infra.Data;` |
| IDE0065 | `using` fora do namespace | `using` no topo do arquivo |
| IDE0130 | Namespace igual à pasta | `Infra/Data/` → `Ecommerce.Infra.Data` |
| IDE0003, IDE0009 | Sem `this.` | `_items.Add(item);` |
| IDE0049 | Palavra-chave em vez do nome do tipo | `string`, não `String` |

### Nomenclatura (IDE1006)

| Símbolo | Padrão | Exemplo |
|---|---|---|
| Interface | `I` + PascalCase | `IOrderRepository` |
| Namespace, tipo, método, propriedade, evento | PascalCase | `OrderService`, `Cancel` |
| Constante (campo ou local) | PascalCase | `MaxQuantity` |
| Campo privado | `_camelCase` | `_items` |
| Parâmetro e variável local | camelCase | `customerId` |
| Método `async`, inclusive action de controller | Sufixo `Async` | `GetByIdAsync`, `CreateProductAsync` |

O ASP.NET remove o `Async` do nome da action por padrão, e o `CreatedAtAction(nameof(...Async))` deixaria de achar a rota. Por isso `SuppressAsyncSuffixInActionNames = false` no `AddControllers` (`Program.cs`): o nome da action é o nome do método. Nenhuma rota usa `[action]`, então as URLs não mudam.

## Regras desligadas

Toda regra desligada do projeto, de qualquer analisador, entra aqui com o motivo ([0027](adr/0027-analisadores-no-build-com-aviso-como-erro.md)):

| Regra | Onde | Motivo |
|---|---|---|
| CA1305, CA1304, CA1311 (cultura em formatação e em `ToLower`/`ToUpper`) | Todo o código | A cultura é a atual, definida num ponto só quando o projeto definir uma. Exigir a cultura em cada chamada é cerimônia. |
| CA1862 (`StringComparison` em vez de `ToLower` para comparar) | `Infra/Repositories/` | As consultas são traduzidas para SQL pelo EF, e as sobrecargas com `StringComparison` não são traduzíveis. |
| CS1591 (membro público sem comentário XML) | Todo o código | A documentação XML é opcional. Os comentários que existem continuam verificados (CS1570 a CS1574). |
| IDE0045, IDE0046 (`if`/`else` de atribuição ou `return` vira ternário) | Todo o código | Com condição ou ramo longo, o ternário forçado piora a leitura. |
| IDE0058 (`_ =` no retorno descartado) | Todo o código | Ruído nas chamadas encadeadas do EF e do DI, que retornam o próprio builder. |
| CA1707 (sublinhado em identificadores) | `tests/` | Os nomes de teste seguem `{Método}_{Condição}_{Resultado}` (`docs/testing.md`). |
| Sufixo `Async` (IDE1006) | `tests/` | Os testes nomeiam o comportamento, sem o sufixo (`docs/testing.md`). |
| S1144 (membro privado não usado) | `Domain/Entities/` | As entidades ricas têm `private set` que só o EF chama, como as FKs (`CartItem.CartId`). A IDE0051 e a IDE0052 continuam cobrindo método e campo privado sem uso. |
| S2325, S1764, S1125, S1854, S2971, S1848, S3984, S1656, S3415 | Todo o código | Repetem uma regra do .NET (CA1822, CS1718, IDE0100, IDE0059, IDE0120, CA1806, CS1717, xUnit2000): fica a do .NET, e o desvio é reportado uma vez só. A correspondência está no `.editorconfig`. |
| Todas (`generated_code = true`) | `Infra/Data/Migrations/` | Código gerado pelo EF. |

## APIs proibidas

Lista em `src/BannedSymbols.txt`, só para `src` ([0030](adr/0030-apis-proibidas.md)):

| API proibida | Use no lugar | Motivo |
|---|---|---|
| `DateTime.UtcNow`, `Now`, `Today`; `DateTimeOffset.UtcNow`, `Now` | `TimeProvider` injetado | A data atual é controlada nos testes (Conventions). |
| `Update`, `UpdateRange` do `DbSet` e do `DbContext` | Nada: a entidade acompanhada pelo EF é gravada pelo `SaveChanges` | Grava só as colunas alteradas (Conventions). |
| `SaveChanges`, `SaveChangesAsync` do `DbContext` | `IUnitOfWork.SaveChangesAsync`, chamado pelo service | Ponto único de gravação ([0024](adr/0024-unit-of-work-como-ponto-unico-de-gravacao.md)). |
| `ExecuteSqlRaw`, `ExecuteSqlRawAsync`, `FromSqlRaw`, `SqlQueryRaw` | `ExecuteSql`, `FromSql`, `SqlQuery` com string interpolada | Os valores viram parâmetros: sem SQL injection. |
| `Task.Wait`, `Task<T>.Result`, `GetAwaiter().GetResult()` | `await` | O bloqueio prende a thread da requisição. |
| `Console` | `ILogger` | A saída vai para os logs, com nível e categoria. |
| `Type.GetProperty`, `GetField`, `GetMethod`; `Activator` | Os métodos da entidade; `new` | A mudança de estado passa pelas invariantes da entidade. |

- Cada sobrecarga é uma linha: um ID sem parâmetros (`M:System.Threading.Tasks.Task.Wait`) só cobre a sobrecarga sem parâmetros.
- Um tipo inteiro (`T:System.Console`) cobre todos os membros dele.
- Exceção: `UnitOfWork.SaveChangesAsync`, o ponto único de gravação, suprime o RS0030 no método com `[SuppressMessage]`.

## Sonar

Conjunto padrão (Sonar way), em `src` e nos testes ([0031](adr/0031-sonar-analyzer.md)). Os ajustes:
- **Regras repetidas:** desligadas em favor da regra do .NET, na tabela de [regras desligadas](#regras-desligadas).
- **Regra extra:** S3776, complexidade cognitiva acima de 15 por método.

**Complexidade cognitiva (S3776).** Mede o quanto um método é difícil de ler. Cada quebra do fluxo linear soma 1 (`if`, `else if`, `else`, `switch`, laço, `catch`, ternário, sequência de `&&`/`||` misturados), e cada nível de aninhamento soma mais 1 à estrutura aninhada. Um `if` dentro de um `for` dentro de outro `if` pesa mais do que três `if` seguidos. Acima de 15, o build quebra; a saída é extrair métodos ou achatar o aninhamento com retorno antecipado.

## Testes de arquitetura

Projeto `tests/Ecommerce.ArchitectureTests` ([0032](adr/0032-testes-de-arquitetura.md)).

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
| | Application não depende de Infra, Api, EF Core nem ASP.NET Core | [0010](adr/0010-repository-para-acesso-a-dados.md) |
| | Controllers não dependem de Infra, das interfaces da Application, das entidades nem de EF Core | `CLAUDE.md` |
| | `InternalsVisibleTo` do Domain só para a Infra | [0019](adr/0019-navegacoes-entre-agregados-internal.md) |
| | `IXRepository` implementado por `Infra.Repositories.XRepository` | [0010](adr/0010-repository-para-acesso-a-dados.md) |
| | Projeções são `static class` com o nome `{Raiz}Projections` | [0026](adr/0026-projecoes-como-classes-estaticas.md) |
| Agregados | Só raiz tem repositório | `domain-model.md` |
| | Navegação para outra raiz não é pública, salvo as exceções do `domain-model.md` | [0019](adr/0019-navegacoes-entre-agregados-internal.md) |
| | Entidade de um agregado não tem construtor público: nasce pela raiz | `domain-model.md` |
| Entidades | Todas herdam de `BaseEntity` | Conventions |
| | Rica ou anêmica por inteiro | [0017](adr/0017-dominio-rico-em-entidades-com-invariantes.md) |
| | Rica: construtor privado sem parâmetros (EF) e coleção `IReadOnlyCollection<T>` sobre `private readonly List<T> _nome` | Conventions |
| Repositórios | `Try*` retorna `bool` ou `Task<bool>` | Conventions |
| | O nome do método não repete o da entidade | Conventions |
| | `Add`, `AddRange` e `Delete` são síncronos; não existe `Update*` | Conventions, [0024](adr/0024-unit-of-work-como-ponto-unico-de-gravacao.md) |
| | `GetBy*`/`GetFor*` retornam a entidade; `GetDetail*` e `Search*`, um DTO | [0011](adr/0011-separacao-leitura-e-escrita-no-acesso-a-dados.md) |
| | `For{Papel}` tem o parâmetro do papel, sem valor padrão; nenhum `By...And{Papel}Id` | Conventions |
| Services e entradas | Método público de service com no máximo 3 parâmetros | Conventions |
| | Repositórios, services e controllers não recebem `CancellationToken` | [0016](adr/0016-cancellation-token-via-provider-nas-leituras.md) |
| DTOs | Terminam em `Request`, `Response` ou `Query` (exceto `PagedResult<T>`); sem `Dto`, `Detail` nem prefixo `Get`/`Post`/`Put`/`Patch`/`Upsert` | Conventions |
| | Pasta no plural de uma raiz, ou `Auth`; na raiz de `DTOs/`, só `PagedResult` e `PaginationQuery` | Conventions |
| | `Response` só com propriedades `required` e sem métodos | [0020](adr/0020-projecoes-de-leitura-na-infra.md) |
| Linguagem | Nenhum nome com "Buyer" | `domain-model.md` |
| | `UserId` só em `Customer` e `Seller`, entre as entidades | [0015](adr/0015-perfis-de-papel-customer-e-seller-sobre-user.md) |
| Testes | Nome `{Método}_{Condição}_{Resultado}`, sem `Async` no método | `docs/testing.md` |
| | `{Entidade}TestData` estática, com `Create(...)` de parâmetros opcionais | `docs/testing.md` |
| | Teste de API em `Api/`, herdando `ApiTestBase` | `docs/testing.md` |

As exceções de uma regra (a navegação pública `Product.Categories`, a pasta `Auth`) ficam no teste, com o comentário apontando o guia que as registra.

## Analisadores do projeto

Projeto `analyzers/Ecommerce.Analyzers` ([0033](adr/0033-analisadores-do-projeto.md)). Cada regra nova também entra no `AnalyzerReleases.Unshipped.md`.

| Id | Regra | Fonte |
|---|---|---|
| ECOM0001 | `GetBy*`/`GetFor*` que retorna entidade não usa `AsNoTracking` nem `AsNoTrackingWithIdentityResolution` | Conventions, "Gravação e tracking"; [0023](adr/0023-concorrencia-otimista-nas-transicoes-de-status.md) |
