# 0030 - APIs proibidas

## Status
Aceito — 2026-11-29

Complementa a [0027](0027-analisadores-no-build-com-aviso-como-erro.md).

## Contexto
Algumas regras dos guias proíbem uma API específica: `DateTime.UtcNow` no lugar do `TimeProvider`, a gravação do EF fora do unit of work ([0024](0024-unit-of-work-como-ponto-unico-de-gravacao.md)), o método de atualizar numa entidade já acompanhada pelo EF. Os analisadores do .NET não conhecem essas regras do projeto, então o desvio só aparece na revisão.

A questão é como transformar a proibição de uma API num erro de build.

## Decisão
O analisador de APIs proibidas da Microsoft (`BannedApiAnalyzers`) roda nos projetos de `src`, com uma lista de símbolos proibidos em que cada um traz a alternativa, mostrada na mensagem do erro. Os testes ficam fora da lista: precisam do relógio real, para os tokens JWT, e da reflexão que define o id das entidades nos dados de teste. As APIs proibidas estão no [`docs/quality.md`](../quality.md#apis-proibidas).

## Justificativa
**A proibição vira erro com a alternativa na mensagem.** Quem usa a API proibida recebe, no mesmo instante, o que usar no lugar.

**Por que não um analisador próprio.** Entenderia o contexto da chamada, mas seria código a escrever e manter para cada regra. Uma lista em texto basta quando a API é proibida em qualquer contexto.

**Por que não testes de arquitetura.** Verificam a dependência entre tipos, não o membro chamado, e só falham ao rodar os testes, não no build.

## Consequências
Fica mais fácil:
- Barrar uma API proibida no build, com a alternativa na mensagem.

Fica mais difícil:
- A lista vê o símbolo, não o contexto: uma regra como "`AsNoTracking` só nas leituras" precisa de um analisador próprio ([0033](0033-analisadores-do-projeto.md)).
- Cada sobrecarga de um método é uma linha da lista. Uma sobrecarga nova, numa atualização, passa sem aviso até entrar na lista.

## Quando não se aplica
- Ao próprio unit of work, que é o ponto único de gravação: lá, a chamada à gravação do EF é suprimida no código, com o motivo.

## Gatilho de revisão
- Uma regra nova nos guias que proíba uma API: entra na lista.
- Uma regra que dependa do contexto e gere desvios recorrentes: avaliar um analisador próprio.
