# 0028 - Analisadores do projeto

## Status
Aceito — 2026-11-29

Complementa a [0023](0023-analisadores-no-build-com-aviso-como-erro.md).

## Contexto
Algumas regras dependem do contexto em que o código aparece. O `AsNoTracking` é certo numa leitura para exibição e errado num método que carrega a entidade para alterar: ali, a alteração não é gravada e a versão de concorrência não é checada ([0019](0019-concorrencia-otimista-nas-transicoes-de-status.md)), sem erro nenhum. A lista de APIs proibidas ([0025](0025-apis-proibidas.md)) vê o símbolo, mas não o método em volta. Os testes de arquitetura ([0027](0027-testes-de-arquitetura.md)) veem assinaturas, mas não o corpo dos métodos.

## Opções consideradas
- **Só o guia:** o erro é silencioso, e a revisão é o único sensor.
- **Teste de integração por método de repositório:** prova o caso testado, mas não um método novo.
- **Analisador Roslyn próprio:** vê o corpo do método com os tipos resolvidos, roda no build e na IDE e aponta a linha exata.

## Decisão
Analisadores Roslyn do projeto, com o prefixo `ECOM`, ligados em todos os projetos de `src` pelo `src/Directory.Build.props`.

| Ponto | Escolha | Motivo |
|---|---|---|
| Local | `analyzers/Ecommerce.Analyzers`, fora do `src` | O `src` é a aplicação; o analisador é ferramenta de build. |
| Alvo | `netstandard2.0`, com o Roslyn 4.14 | O compilador só carrega analisadores `netstandard2.0`. Um Roslyn mais antigo que o do SDK (5.9) carrega no SDK e em IDEs mais antigas. |
| Ligação | `ProjectReference` com `OutputItemType="Analyzer"` e `ReferenceOutputAssembly="false"` | O analisador roda no build e não vira dependência em tempo de execução. |
| Severidade | Aviso | Pela [0023](0023-analisadores-no-build-com-aviso-como-erro.md), quebra o build. |
| Mensagem | O que está errado, a correção e a fonte | O sensor também é guia, como nos testes de arquitetura. |
| Correção automática | Nenhuma | A mensagem já diz o que fazer. Um projeto a mais, com o Workspaces e testes próprios, não se paga para correções desse tamanho. |
| Controle de versão das regras | `AnalyzerReleases.Shipped.md` e `AnalyzerReleases.Unshipped.md` | Exigido pelas regras do Roslyn para analisadores (RS2008): cada id com a categoria e a severidade. |
| Testes | `tests/Ecommerce.Analyzers.Tests`, com o `Microsoft.CodeAnalysis.Testing` | O teste passa o código como texto e marca onde o diagnóstico aparece. |

### Regras

| Id | Regra | Fonte |
|---|---|---|
| ECOM0001 | `GetBy*`/`GetFor*` que retorna entidade não usa `AsNoTracking` nem `AsNoTrackingWithIdentityResolution` | Conventions, "Gravação e tracking"; [0019](0019-concorrencia-otimista-nas-transicoes-de-status.md) |

## Consequências
- ➕ O desvio aparece no build e na IDE, na linha exata, com a correção na mensagem.
- ➕ Regras de contexto passam a ter sensor, onde antes só havia o guia.
- ➖ Mais código para manter, com uma API (Roslyn) própria e testes próprios.
- ➖ A regra depende dos nomes da convenção: um método de carga fora de `GetBy*`/`GetFor*` escapa.
- ➖ A IDE guarda o analisador em cache: depois de mudar uma regra, às vezes é preciso reiniciar a IDE.
- ➖ O pacote de testes do Roslyn traz uma versão vulnerável do `System.Security.Cryptography.Pkcs`, fixada numa versão corrigida no projeto de testes.

## Gatilho de revisão
- Regra de contexto nos guias com desvios recorrentes: candidata a uma regra `ECOM` nova.
- Correção mecânica que se repita muito ou que a mensagem não descreva bem: avaliar uma correção automática.
- Atualização do Roslyn usado pelo SDK ou pela IDE: reavaliar a versão de referência.
