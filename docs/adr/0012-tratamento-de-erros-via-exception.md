# 0012 - Tratamento de erros por exception

## Status
Aceito — 2026-10-12

## Contexto
Os métodos da aplicação precisam sinalizar falhas: um recurso que não existe ou uma decisão de negócio, como estoque insuficiente. Há duas formas. No Result Pattern, o método devolve um `Result<T>` (sucesso ou erro), e quem chama verifica; o erro fica visível na assinatura. Com exceptions, o método lança, e o erro sobe até um ponto central que monta a resposta em `ProblemDetails` ([0007](0007-problemdetails-para-erros.md)).

A questão é como os métodos sinalizam uma falha.

## Decisão
As falhas são exceptions, sem Result Pattern, e nenhum método mistura os dois. A variação do erro fica nos dados, não em subclasses: uma única `DomainException` serve a todas as regras de negócio, que se distinguem por um código.

```csharp
throw new DomainException(EDomainExceptionCode.InsufficientStock, "...", new { items });   // o código distingue a regra
```

Fora das regras de negócio, poucas exceptions cobrem o resto, cada uma com o seu status HTTP: recurso inexistente (404), entrada inválida (400), conflito com o estado atual (409) e credencial inválida (401). A regra de negócio recusada responde 422.

## Justificativa
**O caminho principal fica limpo.** O fluxo não carrega uma verificação de erro a cada chamada: o que dá errado sobe sozinho.

**Segue o ecossistema do C#.** A própria biblioteca padrão é construída sobre exceptions (`int.Parse` lança). O Result não tem apoio da linguagem: nada obriga a verificá-lo.

**Poucas classes.** A granularidade da regra fica no código do erro, não numa hierarquia de tipos.

**Entrada inválida e regra recusada são erros diferentes.** A validação responde "você mandou errado" (400); o domínio responde "você mandou certo, mas o negócio não permite" (422).

**A preferência de leitura pesou.** A escolha não é um argumento de que exception seja conceitualmente superior ao Result.

## Consequências
Fica mais fácil:
- Ler o fluxo principal dos services.
- Montar as respostas de erro num ponto só.

Fica mais difícil:
- Decisões de negócio, como "sem estoque", trafegam por um canal feito para o excepcional. É uma imprecisão assumida.
- Tratar uma regra específica exige ler o código do erro, não capturar um tipo. Aceitável porque as regras sobem até o ponto central e não são capturadas no meio do fluxo.
- Uma exception tem custo de desempenho. É irrelevante com um erro por requisição, mas proíbe lançar dentro de um laço de validação: nesses casos, acumular os erros e lançar uma vez.
- Os erros do ASP.NET Core Identity são agrupados como entrada inválida (400), inclusive os que seriam conflito (e-mail já cadastrado, 409). O agrupamento foi aceito por simplicidade.

## Gatilho de revisão
- Um service que precise reagir a um erro de negócio, em vez de deixá-lo subir: ali, a exception vira controle de fluxo disfarçado, e um retorno explícito passa a ser melhor.
