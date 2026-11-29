# 0024 - Estilo de código e nomenclatura

## Status
Aceito — 2026-11-29

Complementa a [0023](0023-analisadores-no-build-com-aviso-como-erro.md).

## Contexto
O código é escrito por pessoas e pela IA, e a mesma coisa aparece em formas diferentes: `var` ou tipo explícito, chaves ou não, `=>` ou bloco, construtor clássico ou primário. A revisão gasta tempo com a forma em vez do conteúdo, e a IA tende a seguir o estilo do último arquivo que leu. As regras de estilo do .NET (IDExxxx) apontam o desvio, mas por padrão só na IDE e como sugestão.

## Opções consideradas
- **Estilo só no guia:** depende de leitura e memória, o mesmo problema da [0023](0023-analisadores-no-build-com-aviso-como-erro.md).
- **Ligar as regras IDE uma a uma:** só o que foi listado é verificado; uma regra nova do SDK fica de fora até alguém notar.
- **Todas as regras das categorias Style e CodeQuality como aviso, com a forma escolhida em cada opção:** pela [0023](0023-analisadores-no-build-com-aviso-como-erro.md), todas quebram o build; a que não serve é desligada e registrada.

## Decisão
Todas as regras das categorias Style e CodeQuality são aviso (`dotnet_analyzer_diagnostic.category-*.severity` no `.editorconfig`). Cada opção do `.editorconfig` escolhe a forma preferida; as regras sem opção seguem o padrão do .NET.

### Estilo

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

As regras de estilo desligadas (IDE0045, IDE0046, IDE0058 e o sufixo `Async` em `tests/`) estão na tabela da [0023](0023-analisadores-no-build-com-aviso-como-erro.md), com as dos demais analisadores.

## Consequências
- ➕ O código tem uma forma só, escrito por quem for; a revisão olha o conteúdo.
- ➕ A maior parte dos avisos é corrigida automaticamente: `dotnet format style --diagnostics IDExxxx`.
- ➖ Uma regra de estilo nova numa atualização do SDK entra como aviso automaticamente, pela severidade por categoria.
- ➖ O `=>` em uma linha não tem limite de comprimento: um corpo longo vira uma linha longa.

## Gatilho de revisão
- Regra de estilo que gere mais ruído do que proteção: desligar e registrar na tabela da [0023](0023-analisadores-no-build-com-aviso-como-erro.md).
