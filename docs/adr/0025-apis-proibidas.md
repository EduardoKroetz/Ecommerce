# 0025 - APIs proibidas

## Status
Aceito — 2026-11-29

Complementa a [0023](0023-analisadores-no-build-com-aviso-como-erro.md).

## Contexto
Algumas regras dos guias proíbem uma API específica: `DateTime.UtcNow` em vez do `TimeProvider`, `SaveChanges` fora do unit of work ([0020](0020-unit-of-work-como-ponto-unico-de-gravacao.md)), `Update` em entidade com tracking. Os analisadores do .NET não conhecem essas regras do projeto, então o desvio só aparece na revisão.

## Opções consideradas
- **Só no guia:** depende de leitura e memória.
- **BannedApiAnalyzers:** analisador da Microsoft que reporta o uso de qualquer símbolo de uma lista em texto, com a alternativa na mensagem do erro.
- **Analisador próprio (Roslyn):** entende o contexto da chamada, mas é código a escrever e manter.
- **Testes de arquitetura (NetArchTest e similares):** verificam a dependência entre tipos, não o membro chamado, e falham no teste, não no build.

## Decisão
`Microsoft.CodeAnalysis.BannedApiAnalyzers` (RS0030), só em `src`:

- `src/Directory.Build.props` importa o props da raiz e liga o pacote e a lista `src/BannedSymbols.txt`.
- Cada linha da lista é um símbolo e a alternativa, que aparece na mensagem do erro.
- Os testes ficam fora: precisam do relógio real (JWT) e da reflexão do `WithId`.

| API proibida | Use no lugar | Motivo |
|---|---|---|
| `DateTime.UtcNow`, `Now`, `Today`; `DateTimeOffset.UtcNow`, `Now` | `TimeProvider` injetado | A data atual é controlada nos testes (Conventions). |
| `Update`, `UpdateRange` do `DbSet` e do `DbContext` | Nada: a entidade com tracking é gravada pelo `SaveChanges` | Grava só as colunas alteradas (Conventions). |
| `SaveChanges`, `SaveChangesAsync` do `DbContext` | `IUnitOfWork.SaveChangesAsync`, chamado pelo service | Ponto único de gravação ([0020](0020-unit-of-work-como-ponto-unico-de-gravacao.md)). |
| `ExecuteSqlRaw`, `ExecuteSqlRawAsync`, `FromSqlRaw`, `SqlQueryRaw` | `ExecuteSql`, `FromSql`, `SqlQuery` com string interpolada | Os valores viram parâmetros: sem SQL injection. |
| `Task.Wait`, `Task<T>.Result`, `GetAwaiter().GetResult()` | `await` | O bloqueio prende a thread da requisição. |
| `Console` | `ILogger` | A saída vai para os logs, com nível e categoria. |
| `Type.GetProperty`, `GetField`, `GetMethod`; `Activator` | Os métodos da entidade; `new` | A mudança de estado passa pelas invariantes da entidade. |

### Como a lista é escrita
- Cada sobrecarga é uma linha: um ID sem parâmetros (`M:System.Threading.Tasks.Task.Wait`) só cobre a sobrecarga sem parâmetros.
- Um tipo inteiro (`T:System.Console`) cobre todos os membros dele.

### Exceções

| Onde | Símbolo | Motivo |
|---|---|---|
| `UnitOfWork.SaveChangesAsync` | `DbContext.SaveChangesAsync` | É o ponto único de gravação: a única chamada permitida, suprimida no método com `[SuppressMessage]`. |

## Consequências
- ➕ As regras dos guias que proíbem uma API viram erro de build, com a alternativa na mensagem.
- ➖ A lista vê o símbolo, não o contexto: regras como "`AsNoTracking` só em leitura" ficam para um analisador do projeto ([0028](0028-analisadores-do-projeto.md)).
- ➖ Uma sobrecarga nova de uma API proibida, numa atualização, passa sem aviso até entrar na lista.

## Gatilho de revisão
- Regra nova nos guias que proíba uma API: entra na lista.
- Regra que dependa do contexto e gere desvios recorrentes: avaliar um analisador próprio.
