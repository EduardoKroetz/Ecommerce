# 0029 - Estilo de código e nomenclatura

## Status
Aceito — 2026-11-29

Complementa a [0027](0027-analisadores-no-build-com-aviso-como-erro.md).

## Contexto
O código é escrito por pessoas e pela IA, e a mesma coisa aparece em formas diferentes: `var` ou tipo explícito, chaves ou não, corpo com `=>` ou em bloco, construtor clássico ou primário. A revisão gasta tempo com a forma em vez do conteúdo, e a IA tende a seguir o estilo do último arquivo que leu. As regras de estilo do .NET apontam esses desvios, mas por padrão só na IDE, e como sugestão.

A questão é como manter uma forma única de escrever o código.

## Decisão
Todas as regras de estilo e de qualidade de código do .NET (as regras IDE) são aviso e, pela [0027](0027-analisadores-no-build-com-aviso-como-erro.md), quebram o build. Cada opção do `.editorconfig` escolhe a forma preferida do projeto, inclusive a nomenclatura; as regras sem opção seguem o padrão do .NET. As escolhas estão no [`docs/quality.md`](../quality.md#estilo-de-código).

## Justificativa
**Uma forma só, escrita por quem for.** A revisão olha o conteúdo, e a IA não herda o estilo do arquivo vizinho.

**Ligar as regras por categoria, não uma a uma.** Uma regra nova do SDK entra sozinha. Listar uma a uma deixaria a nova de fora até alguém notar.

**A maior parte se corrige sozinha.** O `dotnet format style` aplica as correções automáticas das regras de estilo.

**Por que não só no guia.** Depende de leitura e memória, o mesmo problema que a [0027](0027-analisadores-no-build-com-aviso-como-erro.md) resolve.

## Consequências
Fica mais fácil:
- Ler qualquer arquivo: a forma é a mesma.
- Corrigir desvios de estilo, quase sempre de forma automática.

Fica mais difícil:
- Uma regra de estilo nova numa atualização do SDK entra como aviso automaticamente e pode quebrar o build.
- O corpo com `=>` numa linha não tem limite de comprimento: um corpo longo vira uma linha longa.

## Gatilho de revisão
- Uma regra de estilo que gere mais ruído do que proteção: desligar e registrar no `docs/quality.md`.
