# 0023 - Analisadores no build, com aviso como erro

## Status
Aceito — 2026-11-28

Complementado pela [0024](0024-estilo-de-codigo-e-nomenclatura.md) (estilo de código), pela [0025](0025-apis-proibidas.md) (APIs proibidas), pela [0026](0026-sonar-analyzer.md) (Sonar Analyzer) e pela [0028](0028-analisadores-do-projeto.md) (analisadores do projeto).

## Contexto
As regras do projeto estão nos guias (`CLAUDE.md`, `docs/`), mas só são seguidas se forem lidas e lembradas, por quem programa ou pela IA. Faltam sensores: verificações automáticas que apontam o desvio na hora, sem depender de revisão. O build é o sensor mais barato: roda localmente, no CI e a cada alteração feita pela IA.

## Opções consideradas
- **Analisadores como aviso:** os avisos se acumulam e passam a ser ignorados.
- **Analisadores com aviso como erro, em todos os projetos:** o build só passa sem desvios.
- **Ferramenta externa de análise (Sonar e similares):** feedback só depois do push, fora do ciclo da IA.

## Decisão
Qualquer aviso do compilador ou de um analisador quebra o build. Este ADR define o mecanismo e as exceções; o que cada analisador verifica fica no próprio ADR: estilo na [0024](0024-estilo-de-codigo-e-nomenclatura.md), APIs proibidas na [0025](0025-apis-proibidas.md), Sonar na [0026](0026-sonar-analyzer.md), analisadores do projeto na [0028](0028-analisadores-do-projeto.md).

### Build
`Directory.Build.props` na raiz, aplicado a todos os projetos:

| Configuração | Efeito |
|---|---|
| `TreatWarningsAsErrors` | Qualquer aviso do compilador ou dos analisadores quebra o build. |
| `AnalysisLevel` `10.0-recommended` | Liga o conjunto recomendado dos analisadores do .NET 10 (CAxxxx), como aviso. |
| `EnforceCodeStyleInBuild` | As regras de estilo (IDExxxx) rodam no build, não só na IDE. |
| `GenerateDocumentationFile` | O compilador analisa os comentários `///`. Sem isso, a IDE0005 (`using` desnecessário) não aparece no build. Os comentários também alimentam o OpenAPI. |

### Formato dos arquivos
`.editorconfig`, seção `[*]`, para todos os arquivos:

| Item | Valor |
|---|---|
| Codificação | UTF-8 sem BOM |
| Fim de linha | LF. Também garantido pelo Git (`.gitattributes`), independente do `core.autocrlf` de cada máquina. |
| Indentação | Espaços: 4 em `.cs`, 2 nos demais |
| Fim do arquivo | Termina com quebra de linha |
| Fim das linhas | Sem espaços sobrando |

### Exceções
O aviso é corrigido. Quando a regra não se aplica:

| Exceção | Onde | Como |
|---|---|---|
| Regra desligada | `.editorconfig`, no projeto todo ou numa pasta | Entra na tabela abaixo, com o motivo. |
| Supressão pontual de analisador | No código | `[SuppressMessage]` com `Justification` |
| Supressão pontual de aviso do compilador | No código | `#pragma warning` com comentário |

### Regras desligadas
Todas as regras desligadas do projeto, de qualquer analisador:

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
| S2325, S1764, S1125, S1854, S2971, S1848, S3984, S1656, S3415 | Todo o código | Duplicam uma regra do .NET (CA1822, CS1718, IDE0100, IDE0059, IDE0120, CA1806, CS1717, xUnit2000): fica a do .NET, e o desvio é reportado uma vez só. A correspondência está no `.editorconfig`. |
| Todas (`generated_code = true`) | `Infra/Data/Migrations/` | Código gerado pelo EF. |

## Consequências
- ➕ Desvios aparecem no build, localmente e no CI, inclusive nas alterações feitas pela IA.
- ➕ Cada exceção fica registrada com o motivo: na tabela acima ou no ponto suprimido.
- ➖ Uma atualização do SDK, do `AnalysisLevel` ou de um analisador pode trazer regras novas e quebrar o build.

## Gatilho de revisão
- Regra que gere mais ruído do que proteção: desligar e registrar na tabela.
- Regra desligada que passe a fazer sentido (ex.: cultura definida no startup).
