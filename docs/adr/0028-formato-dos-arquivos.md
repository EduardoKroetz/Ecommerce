# 0028 - Formato dos arquivos

## Status
Aceito — 2026-11-28

## Contexto
Os arquivos do projeto tinham formatos misturados: com e sem marcador de codificação (BOM), quebras de linha do Windows (CRLF) e do Linux (LF), tabs e espaços, espaços sobrando no fim das linhas. São diferenças invisíveis no editor, mas que entram no diff e afetam ferramentas de terminal.

A questão é qual formato padronizar, e como garantir que ele se mantenha em qualquer máquina.

## Decisão
Todos os arquivos usam codificação UTF-8 sem BOM, quebra de linha LF, indentação com espaços (4 em `.cs`, 2 nos demais), uma quebra de linha no fim do arquivo e nenhum espaço no fim das linhas. O `.editorconfig` define o formato, e o `.gitattributes` garante o LF no repositório. O detalhe está no [`docs/quality.md`](../quality.md#formato-dos-arquivos).

## Justificativa
**O diff mostra só mudanças de verdade.** Um espaço sobrando ou a falta da quebra final aparecem no diff sem mudar nada.

**LF é o padrão das ferramentas de terminal e do Git.** Um script com CRLF pode falhar fora do Windows.

**O repositório garante o LF, não cada máquina.** A conversão automática de quebras de linha do Git (`core.autocrlf`) é configurada por máquina; o `.gitattributes` vale para todos.

**Sem BOM.** É um marcador invisível que algumas ferramentas tratam como texto.

**Espaços em vez de tabs.** O código aparece igual em qualquer editor. Quatro espaços no C# seguem o padrão do .NET; dois nos arquivos de configuração (JSON, YAML, projetos), como eles já estavam.

## Consequências
Fica mais fácil:
- Revisar diffs: só aparecem mudanças reais.
- Trabalhar em qualquer máquina, com qualquer configuração do Git.

Fica mais difícil:
- A adoção exigiu normalizar todos os arquivos de uma vez, num commit separado.
