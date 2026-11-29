# 0023 - Analisadores no build, com aviso como erro

## Status
Aceito — 2026-11-28

## Contexto
As regras do projeto estão nos guias (`CLAUDE.md`, `docs/`), mas só são seguidas se forem lidas e lembradas, por quem programa ou pela IA. Faltam sensores: verificações automáticas que apontam o desvio na hora, sem depender de revisão. O build é o sensor mais barato: roda localmente, no CI e a cada alteração feita pela IA.

## Opções consideradas
- **Analisadores como aviso:** os avisos se acumulam e passam a ser ignorados.
- **Analisadores com aviso como erro, em todos os projetos:** o build só passa sem desvios.
- **Ferramenta externa de análise (Sonar e similares):** feedback só depois do push, fora do ciclo da IA.

## Decisão
- `Directory.Build.props` na raiz, aplicado a todos os projetos:
  - `TreatWarningsAsErrors`: qualquer aviso do compilador ou dos analisadores quebra o build.
  - `EnforceCodeStyleInBuild`: as regras de estilo (IDExxxx) rodam no build, não só na IDE.
  - `AnalysisLevel` `10.0-recommended`: o conjunto recomendado dos analisadores do .NET 10 (CAxxxx), como aviso.
  - `GenerateDocumentationFile`: o compilador analisa os comentários `///`. Sem isso, a IDE0005 (`using` desnecessário) não é reportada no build. Os comentários também alimentam o OpenAPI.
- Formato dos arquivos no `.editorconfig` (`[*]`): UTF-8 sem BOM, fim de linha LF, indentação com espaços (4 em `.cs`, 2 nos demais), quebra de linha no fim do arquivo e sem espaços no fim das linhas. O LF também é garantido pelo Git (`.gitattributes`), independente do `core.autocrlf` de cada máquina.
- Estilo de código (IDExxxx): todas as regras das categorias Style e CodeQuality como aviso, no `.editorconfig`. Cada opção escolhe a forma preferida; as escolhas que mudaram o código ou não são o padrão do .NET:
  - `var` em todo lugar (IDE0007).
  - Chaves só em bloco multilinha: `if (x) throw ...` de uma linha fica sem chaves (IDE0011).
  - `=>` em método, operador e função local quando o corpo cabe em uma linha; bloco em construtor (IDE0021 a IDE0027).
  - Construtor primário quando o construtor só guarda os parâmetros (IDE0290).
  - Modificador de acesso obrigatório, exceto em membros de interface (IDE0040).
  - Nomenclatura (IDE1006): `I` em interface; PascalCase em tipos, membros e constantes; `_camelCase` em campo privado; camelCase em parâmetro e variável local; sufixo `Async` em método `async`.
- O aviso é corrigido. Exceções:
  - **Regra desligada**, no `.editorconfig`, quando não se aplica ao projeto ou a uma pasta. Cada uma está na tabela abaixo.
  - **Supressão pontual**, no próprio código, com o motivo: `[SuppressMessage]` com `Justification` para analisadores, `#pragma warning` com comentário para avisos do compilador.

### Regras desligadas

| Regra | Onde | Motivo |
|---|---|---|
| CA1305, CA1304, CA1311 (cultura em formatação e em `ToLower`/`ToUpper`) | Todo o código | A cultura é a atual, definida num ponto só quando o projeto definir uma. Exigir a cultura em cada chamada é cerimônia. |
| CA1862 (`StringComparison` em vez de `ToLower` para comparar) | `Infra/Repositories/` | As consultas são traduzidas para SQL pelo EF, e as sobrecargas com `StringComparison` não são traduzíveis. |
| CS1591 (membro público sem comentário XML) | Todo o código | A documentação XML é opcional. Os comentários que existem continuam verificados (CS1570 a CS1574). |
| IDE0045, IDE0046 (`if`/`else` de atribuição ou `return` vira ternário) | Todo o código | Com condição ou ramo longo, o ternário forçado piora a leitura. |
| IDE0058 (`_ =` no retorno descartado) | Todo o código | Ruído nas chamadas encadeadas do EF e do DI, que retornam o próprio builder. |
| CA1707 (sublinhado em identificadores) | `tests/` | Os nomes de teste seguem `{Método}_{Condição}_{Resultado}` (`docs/testing.md`). |
| Sufixo `Async` (IDE1006) | `tests/`, `Api/Controllers/` | Os testes nomeiam o comportamento, sem o sufixo (`docs/testing.md`). As actions são nomeadas pela operação HTTP. |
| Todas (`generated_code = true`) | `Infra/Data/Migrations/` | Código gerado pelo EF. |

## Consequências
- ➕ Desvios aparecem no build, localmente e no CI, inclusive nas alterações feitas pela IA.
- ➕ Cada exceção fica registrada com o motivo: na tabela acima ou no ponto suprimido.
- ➖ Uma atualização do SDK ou do `AnalysisLevel` pode trazer regras novas e quebrar o build.
- ➖ Uma regra de estilo nova numa atualização do SDK entra como aviso automaticamente, pela severidade por categoria.
- ➖ O `=>` em uma linha não tem limite de comprimento: um corpo longo vira uma linha longa.

## Gatilho de revisão
- Regra de estilo que gere mais ruído do que proteção: desligar e registrar na tabela.
- Regra desligada que passe a fazer sentido (ex.: cultura definida no startup).
