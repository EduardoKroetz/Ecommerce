# 0027 - Analisadores no build, com aviso como erro

## Status
Aceito — 2026-11-28

Complementado pela [0029](0029-estilo-de-codigo-e-nomenclatura.md) (estilo), pela [0030](0030-apis-proibidas.md) (APIs proibidas), pela [0031](0031-sonar-analyzer.md) (Sonar) e pela [0033](0033-analisadores-do-projeto.md) (analisadores do projeto).

## Contexto
As regras do projeto estão nos guias (`CLAUDE.md`, `docs/`), mas só são seguidas se forem lidas e lembradas, por quem programa ou pela IA. Faltam verificações automáticas que apontem o desvio na hora, sem depender de revisão. O build é a verificação mais barata: roda na máquina de quem programa, no CI e a cada alteração feita pela IA.

A questão é como fazer o build barrar os desvios.

## Decisão
Qualquer aviso do compilador ou de um analisador quebra o build, em todos os projetos. As regras de estilo rodam no build, não só na IDE, e o conjunto recomendado dos analisadores do .NET fica ligado.

Quando uma regra não se aplica, há duas saídas, ambas com o motivo registrado:
- **Desligar a regra** no `.editorconfig`, no projeto todo ou numa pasta, e registrá-la na tabela de regras desligadas do [`docs/quality.md`](../quality.md#regras-desligadas).
- **Suprimir no ponto**, no próprio código, com o motivo escrito na supressão.

A configuração do build está no [`docs/quality.md`](../quality.md#build).

## Justificativa
**Um aviso que não quebra o build é ignorado.** Os avisos se acumulam, e ninguém mais olha para eles.

**O build avisa cedo e em todo lugar.** Na máquina de quem programa, no CI e no ciclo da IA, sem passo extra.

**Toda exceção tem um motivo escrito.** Uma regra desligada sem motivo vira uma dúvida para quem vem depois: foi descuido ou decisão?

**Por que não uma ferramenta externa de análise, como o SonarQube.** O retorno só chegaria depois do push, fora do ciclo de quem programa e da IA.

## Consequências
Fica mais fácil:
- Ver os desvios no build, inclusive nas alterações feitas pela IA.
- Entender por que uma regra está desligada: o motivo está registrado.

Fica mais difícil:
- Uma atualização do SDK, do conjunto de regras do .NET ou de um analisador pode trazer regras novas e quebrar o build.

## Gatilho de revisão
- Uma regra que gere mais ruído do que proteção: desligar e registrar.
- Uma regra desligada que passe a fazer sentido, como as de cultura, quando o projeto definir uma cultura global.
