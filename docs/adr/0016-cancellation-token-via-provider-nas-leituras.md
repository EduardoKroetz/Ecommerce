# 0016 - CancellationToken por um provider, só nas leituras

## Status
Aceito — 2026-10-20

## Contexto
Os repositórios recebiam um `CancellationToken` por parâmetro, mas nenhum controller ou service o repassava: tudo rodava com o token vazio, e nada era cancelado. Repassar o token por todas as camadas é uma cerimônia que, na prática, não aconteceu.

A questão é como cancelar as consultas quando o cliente desiste da requisição, sem essa cerimônia.

## Decisão
Um provider na Infra entrega aos repositórios o token da requisição atual, que é cancelado quando o cliente desiste. Só as leituras usam esse token: as escritas nunca são canceladas. O `CancellationToken` sai das assinaturas de repositórios, services e controllers. Fora de uma requisição HTTP, o provider devolve um token que nunca cancela.

## Justificativa
**A leitura é cancelada sem repasse.** O token chega ao repositório sem passar por nenhuma assinatura.

**A escrita nunca para no meio.** Cancelar um comando no meio pode deixar um estado inconsistente, principalmente quando houver efeitos fora do banco, como um gateway de pagamento.

**Por que não o token explícito, repassado de verdade.** É o padrão do .NET, mas mantém a cerimônia em todas as camadas, e na prática ela não foi feita.

## Consequências
Fica mais fácil:
- Cancelar as leituras quando o cliente desiste.
- Ler as assinaturas, sem um parâmetro repetido em todas as camadas.

Fica mais difícil:
- A dependência fica escondida: a assinatura não mostra que o método pode ser cancelado.
- O projeto se desvia, de propósito, do padrão do .NET de token explícito.

## Gatilho de revisão
- Tarefas em segundo plano, com um token próprio de parada: o provider precisará aceitar um token definido por escopo.
