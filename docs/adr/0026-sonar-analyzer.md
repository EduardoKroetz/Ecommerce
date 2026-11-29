# 0026 - Sonar Analyzer

## Status
Aceito — 2026-11-29

Complementa a [0023](0023-analisadores-no-build-com-aviso-como-erro.md).

## Contexto
Os analisadores do .NET (CAxxxx, IDExxxx) cobrem sobretudo o uso correto da plataforma e o estilo. Ficam de fora desvios de lógica e de manutenção: ramos idênticos no `if`/`else`, `catch` vazio, `async void`, divisão inteira atribuída a `decimal`, argumentos trocados na chamada, código comentado, complexidade, e as regras de teste (teste sem assert, `Thread.Sleep` em teste). Esses desvios só aparecem na revisão.

## Opções consideradas
- **Só os analisadores do .NET:** a lacuna continua.
- **SonarQube ou SonarCloud no CI:** análise completa, com histórico e cobertura, mas fora do build e do ciclo da IA ([0023](0023-analisadores-no-build-com-aviso-como-erro.md)).
- **Pacote `SonarAnalyzer.CSharp` no build, com o preset Sonar way:** as regras do SonarQube, rodando no build como os demais analisadores.
- **Pacote no build, com todas as regras ligadas:** centenas de regras a mais, com muito ruído.

## Decisão
`SonarAnalyzer.CSharp` no `Directory.Build.props` da raiz, em todos os projetos (`src` e testes):

| Ponto | Escolha | Motivo |
|---|---|---|
| Preset | Sonar way, o padrão do pacote sem servidor | O conjunto curado pelo Sonar. Uma regra extra entra quando fizer falta. |
| Severidade | Aviso, o padrão das regras do Sonar way | Pela [0023](0023-analisadores-no-build-com-aviso-como-erro.md), quebra o build. |
| Escopo | `src` e testes | O Sonar way tem regras de teste, como teste sem assert e `Thread.Sleep` em teste. |
| Regras duplicadas | Desligada a do Sonar; fica a do .NET | O mesmo desvio é reportado uma vez só. O conjunto do .NET continua o padrão. |
| Regras extras | S3776 (complexidade cognitiva acima de 15) | Mede o que nenhum analisador do .NET mede. Fica desligada no Sonar way do pacote. |

As regras do Sonar desligadas estão na tabela da [0023](0023-analisadores-no-build-com-aviso-como-erro.md), com as dos demais analisadores.

### Complexidade cognitiva (S3776)
Mede o quanto um método é difícil de ler. Cada quebra do fluxo linear soma 1 (`if`, `else if`, `else`, `switch`, laço, `catch`, ternário, sequência de `&&`/`||` misturados), e cada nível de aninhamento soma mais 1 à estrutura aninhada. Um `if` dentro de um `for` dentro de outro `if` pesa mais do que três `if` seguidos. Acima de 15, o build quebra; a saída é extrair métodos ou achatar o aninhamento (retorno antecipado). O limite padrão do Sonar é mantido.

## Consequências
- ➕ Desvios de lógica, de manutenção e de teste aparecem no build, inclusive nas alterações feitas pela IA.
- ➕ As mesmas regras de um SonarQube, se o projeto adotar um depois.
- ➖ O pacote sem servidor não roda tudo: as regras de execução simbólica (condição sempre verdadeira, coleção sempre vazia) não disparam, e os security hotspots (segredo no código) não são reportados.
- ➖ Uma atualização do pacote pode trazer regras novas no Sonar way e quebrar o build, inclusive regras que duplicam uma do .NET.
- ➖ O build completo fica cerca de 20% mais lento (medido em 2,9s → 3,5s na adoção).

## Gatilho de revisão
- Regra fora do Sonar way que faça falta: ligar no `.editorconfig`, como a S3776.
- Regra nova do Sonar que duplique uma do .NET: desligar a do Sonar e registrar na tabela da [0023](0023-analisadores-no-build-com-aviso-como-erro.md).
- Regra que gere mais ruído do que proteção: desligar e registrar na tabela da [0023](0023-analisadores-no-build-com-aviso-como-erro.md).
- Adoção de SonarQube ou SonarCloud: o perfil de regras passa a vir do servidor.
