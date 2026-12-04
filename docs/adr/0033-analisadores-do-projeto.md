# 0033 - Analisadores do projeto

## Status
Aceito — 2026-11-29

Complementa a [0027](0027-analisadores-no-build-com-aviso-como-erro.md).

## Contexto
Algumas regras dependem do contexto em que o código aparece. O `AsNoTracking` é certo numa leitura para exibição e errado num método que carrega a entidade para alterá-la: ali, a alteração não é gravada e a versão de concorrência não é conferida ([0023](0023-concorrencia-otimista-nas-transicoes-de-status.md)), sem nenhum erro. A lista de APIs proibidas ([0030](0030-apis-proibidas.md)) vê o símbolo, mas não o método em volta dele. Os testes de arquitetura ([0032](0032-testes-de-arquitetura.md)) veem as assinaturas, mas não o corpo dos métodos.

A questão é como verificar uma regra que depende do contexto.

## Decisão
O projeto tem analisadores Roslyn próprios, com o prefixo `ECOM`, num projeto fora do `src` (`analyzers/Ecommerce.Analyzers`), ligados como analisadores em todos os projetos de `src`. Eles rodam no build e na IDE, sem virar dependência da aplicação em execução. A mensagem de cada regra diz o que está errado, como corrigir e de onde vem a regra. Não há correção automática. As regras estão no [`docs/quality.md`](../quality.md#analisadores-do-projeto).

## Justificativa
**Só um analisador vê o contexto.** Ele lê o corpo do método com os tipos resolvidos, e aponta a linha exata, no build e na IDE.

**Fora do `src`.** O `src` é a aplicação; o analisador é uma ferramenta de build.

**Sem correção automática.** As correções desse tamanho, como remover uma chamada, a mensagem já descreve. Uma correção automática exigiria outro projeto, com dependências e testes próprios, sem ganho que pague o custo.

**Por que não um teste de integração por método.** Provaria o caso testado, mas não um método novo.

## Consequências
Fica mais fácil:
- Pegar no build e na IDE os desvios que dependem do contexto, na linha exata e com a correção na mensagem.

Fica mais difícil:
- Manter mais código, com uma API própria, a do Roslyn, e testes próprios.
- A regra depende dos nomes da convenção: um método fora deles escapa.
- A IDE guarda o analisador em cache: depois de mudar uma regra, às vezes é preciso reiniciar a IDE.
- O analisador é compilado para a plataforma que o compilador carrega (`netstandard2.0`), contra uma versão do Roslyn mais antiga que a do SDK, e essa versão precisa ser revista quando o SDK ou a IDE mudam.

## Gatilho de revisão
- Uma regra de contexto nos guias com desvios recorrentes: candidata a uma regra `ECOM` nova.
- Uma correção que se repita muito, ou que a mensagem não descreva bem: avaliar uma correção automática.
- Uma atualização do Roslyn usado pelo SDK ou pela IDE: rever a versão de referência.
