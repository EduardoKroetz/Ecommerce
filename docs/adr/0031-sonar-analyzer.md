# 0031 - Sonar Analyzer

## Status
Aceito — 2026-11-29

Complementa a [0027](0027-analisadores-no-build-com-aviso-como-erro.md).

## Contexto
Os analisadores do .NET cobrem sobretudo o uso correto da plataforma e o estilo. Ficam de fora desvios de lógica e de manutenção: ramos idênticos num `if`/`else`, `catch` vazio, `async void`, divisão inteira atribuída a um `decimal`, argumentos trocados numa chamada, código comentado, complexidade, e as regras de teste, como teste sem verificação ou `Thread.Sleep` dentro de um teste. Esses desvios só aparecem na revisão.

A questão é como cobrir esses desvios no build.

## Decisão
O pacote `SonarAnalyzer.CSharp` roda em todos os projetos, `src` e testes, com o conjunto padrão do Sonar (Sonar way), como aviso. Quando uma regra do Sonar repete uma do .NET, a do Sonar é desligada. Uma regra fora do conjunto padrão foi ligada: a complexidade cognitiva acima de 15 por método. As regras ajustadas estão no [`docs/quality.md`](../quality.md#sonar).

## Justificativa
**Cobre a lacuna dos analisadores do .NET.** Os desvios de lógica, de manutenção e de teste passam a aparecer no build.

**O conjunto padrão é curado.** É o mesmo do SonarQube, escolhido para pouco ruído. Uma regra extra entra quando fizer falta.

**Também nos testes.** O conjunto padrão tem regras próprias de teste.

**Um desvio, um aviso.** Com a regra repetida desligada no Sonar, cada desvio aparece uma vez só, e o conjunto do .NET continua o padrão.

**A complexidade cognitiva mede o que nenhum analisador do .NET mede**: o esforço para ler um método.

**Por que não o SonarQube ou o SonarCloud no CI.** A análise seria completa, com histórico e cobertura, mas fora do build e do ciclo da IA ([0027](0027-analisadores-no-build-com-aviso-como-erro.md)).

**Por que não ligar todas as regras.** São centenas a mais, com muito ruído.

## Consequências
Fica mais fácil:
- Pegar no build desvios de lógica, de manutenção e de teste, inclusive nas alterações feitas pela IA.
- Adotar um SonarQube depois: as regras são as mesmas.

Fica mais difícil:
- O pacote sem servidor não roda tudo: as regras que simulam a execução (condição sempre verdadeira, coleção sempre vazia) não disparam, e as de segurança do tipo "hotspot", como segredo no código, não são reportadas.
- Uma atualização do pacote pode trazer regras novas e quebrar o build, inclusive regras que repetem uma do .NET.
- O build completo fica cerca de 20% mais lento (de 2,9 s para 3,5 s, medido na adoção).

## Gatilho de revisão
- Uma regra fora do conjunto padrão que faça falta: ligar no `.editorconfig`.
- Uma regra nova do Sonar que repita uma do .NET: desligar a do Sonar e registrar.
- Uma regra que gere mais ruído do que proteção: desligar e registrar.
- A adoção de um SonarQube ou SonarCloud: o conjunto de regras passa a vir do servidor.
