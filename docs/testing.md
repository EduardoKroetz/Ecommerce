# Padrões de teste

Como escrever os testes. O que testar em cada nível e por quê: [ADR 0025](adr/0025-estrategia-de-testes.md).
As peças da infraestrutura dos testes de integração e as armadilhas conhecidas: [README do IntegrationTests](../tests/Ecommerce.IntegrationTests/README.md).

- Cada comportamento é testado no nível mais barato em que pode ser observado. Ex.: a idempotência de
  `Product.AddCategory` é unitária; a integração só prova que o vínculo é gravado e removido.

## Organização
- `Ecommerce.UnitTests` testa o domínio; `Ecommerce.IntegrationTests` testa services e API.
- Uma classe `{Entidade}Tests` por agregado. Itens do agregado são testados na classe da raiz
  (`OrderItem` em `OrderTests`), com o prefixo do item no nome do teste (`CreateOrderItem_...`).
- Pastas espelham o que é testado (`Entities/`). As classes de dados de teste ficam em `TestData/`.

## Nomes
- Padrão `{Método}_{Condição}_{Resultado}`. O método vai sem o sufixo `Async`, que é assinatura e não comportamento: `Create_...`, nunca `CreateAsync_...`.
- Condição: `With...` para a entrada (`Create_WithoutItems`), `When...` para o estado (`MarkAsPaid_WhenAwaitingPayment`).
  Omitida quando o cenário é o caso válido padrão (`Create_StartsAwaitingPayment`).
- Resultado: `IsRejected` para rejeição do domínio, `MovesTo{Status}` para transição de status.
  Exceções da aplicação: `IsNotFound`, `IsUnauthorized`, `IsForbidden`, `IsConflict`, `IsInvalid` (`ValidationException`),
  `IsConcurrencyConflict` (`DbUpdateConcurrencyException`).
  Nos demais casos, descreve o que é verificado (`Create_TotalIsSumOfItemPriceTimesQuantity`).

## Estrutura
- Preparação, ação e verificação separadas por linha em branco, sem comentários `// Arrange`.
- Um comportamento por teste. Variações da mesma entrada usam `[Theory]` com `[InlineData]`.

## TestData
- Uma classe `{Entidade}TestData` com `Create(...)`: todos os parâmetros opcionais, com valores padrão válidos.
- O teste informa por nome só o parâmetro relevante ao cenário (`OrderTestData.Create(items: [])`).
- Ids explícitos quando a regra depende deles. O `Id` de entidade, gerado pelo banco, é definido com `WithId(...)`,
  extensão de teste sobre `BaseEntity` (`Extensions/`). Fora isso, nunca reflection para alterar estado.

## Asserções
- Rejeição do domínio: `Assert.Throws<DomainException>` e conferir o `Code`, nunca a mensagem.
- Erro de programação (`InvalidOperationException`, `ArgumentOutOfRangeException`) é verificado pelo tipo.

## Integração
- O service é obtido por `Services.Get<T>(...)`, do container de DI, com `ICurrentUserProvider` e `TimeProvider`
  substituídos por stubs.
- Cada teste tem um customer e um seller padrão (`Customer`, `Seller`), pessoas diferentes. Sem usuário,
  `Services.Get<T>()` e o `TestData` usam os padrão; anônimo é `Services.Get<T>(null)`, explícito. O usuário é
  informado quando o papel é o que o teste verifica (`Cancel_AsSeller`, `Ship_WithoutSeller`), e outros usuários são
  criados explicitamente (`TestData.CustomerAsync()`).
- Cenários são montados por `TestData` (`TestData.SellerAsync()`, `TestData.ProductAsync(...)`), com parâmetros opcionais
  e valores padrão válidos, também no Act. Nada de métodos privados de montagem dentro da classe de teste.
- Verificação: por padrão, pela operação pública de leitura correspondente (`GetByIdAsync` do service). `QueryAsync`
  (sem tracking, em escopo novo) só para efeitos que nenhuma operação de leitura expõe: versão de concorrência e
  estado interno (ex.: `SellerId` do produto).
- Os dados são limpos com Respawn antes de cada teste.
- Conflito de concorrência é provocado por `BeforeNextWrite`, que roda a requisição concorrente no primeiro ponto de
  escrita do service testado (interceptor do EF), nunca por chamadas paralelas.
- Testes de API (`Api/`, herdam `ApiTestBase`) cobrem só a borda: autenticação, autorização, validação dos DTOs,
  mapeamento de exceções e serialização. Um caso por tipo de exceção; as regras ficam nos testes de service.
  Organizados por assunto da borda (`AuthenticationTests`, `ValidationTests`), não por controller.

## Arquitetura
- `Ecommerce.ArchitectureTests` verifica as regras de estrutura dos guias em todos os projetos, `src` e testes. A lista
  das regras está no [quality.md](quality.md#testes-de-arquitetura); o porquê, no [ADR 0032](adr/0032-testes-de-arquitetura.md).
- Uma classe por assunto (`LayerTests`, `AggregateTests`, `RepositoryTests`), com o comentário apontando o guia da regra.
  Os tipos inspecionados vêm de `Assemblies`.
- Nome `{Alvo}_{Regra}`: o que é verificado e a regra que cumpre (`Repositories_ExistOnlyForAggregateRoots`).
- O teste coleta os pontos que violam a regra e verifica com `ArchitectureAssert.NoViolations(violations, rule, fix)`.
  A falha traz a regra com a fonte, a correção e todos os pontos de uma vez: quem quebra a regra lê ali como corrigir.
  `rule` diz a regra e termina com o guia ou o ADR entre parênteses; `fix` diz o que fazer, com um exemplo do código.
- A classificação vem do código, nunca de uma lista no teste: raiz é quem implementa `IAggregateRoot`; entidade rica
  é a que tem todos os setters privados.
- Exceção a uma regra fica no teste, com o comentário apontando o guia que a registra (`Product.Categories`, no
  `domain-model.md`).
- Regra nova: o teste falha antes num caso que viola a regra. Um teste que nunca falhou pode estar verificando nada.

## Analisadores
- `Ecommerce.Analyzers.Tests` testa os analisadores do projeto ([ADR 0033](adr/0033-analisadores-do-projeto.md)) com o
  `Microsoft.CodeAnalysis.Testing`: o código analisado é um texto, e `{|#0:...|}` marca onde o diagnóstico aparece.
- Os tipos que o analisador procura (EF Core, `BaseEntity`) são declarados no próprio código de teste, sem o pacote real.
- Por regra: um teste para cada forma que dispara e um para cada caso parecido que não dispara (a leitura que pode usar
  `AsNoTracking`).
