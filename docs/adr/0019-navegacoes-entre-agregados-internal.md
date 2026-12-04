# 0019 - Navegações entre agregados como `internal`

## Status
Aceito — 2026-10-24

## Contexto
A [0018](0018-ddd-tatico-leve-agregados-como-fronteira-de-consistencia.md) decidiu que um agregado referencia outro só pelo id, e que comandos não navegam de um agregado para outro. Mas as leituras precisam cruzar agregados: a lista de pedidos do comprador filtra pelo cliente da compra, e a tela da compra mostra os pedidos dela. Sem as navegações, cada uma dessas consultas teria que montar os joins à mão.

Deixar as navegações públicas e confiar na regra também não funciona. O EF preenche uma navegação sozinho quando as duas entidades já estão carregadas no mesmo contexto. Então um comando que use a navegação funciona em alguns fluxos e falha em outros:

```csharp
// Um comando, na Application:
var customerId = order.Purchase.CustomerId;   // às vezes preenchido, às vezes nulo
```

É um erro que só aparece em produção. E o código gerado por IA usa qualquer navegação que estiver disponível.

A questão é como permitir que as consultas cruzem agregados sem permitir que os comandos façam o mesmo.

## Decisão
As navegações entre agregados existem, mas são `internal`, e o Domain só expõe os seus `internal` para a Infra. Assim, só as consultas da Infra podem usá-las ([0020](0020-projecoes-de-leitura-na-infra.md)); a Application e os métodos das entidades não as enxergam. As navegações dentro de um agregado continuam públicas:

```csharp
public class Order
{
    public IReadOnlyCollection<OrderItem> Items => ...;   // dentro do agregado: pública
    internal Purchase Purchase { get; private set; }      // outro agregado: internal
}
```

## Justificativa
**O compilador garante a fronteira.** Uma regra que existe só no guia falha em silêncio. Com `internal`, o comando do Contexto, que usa `order.Purchase`, simplesmente não compila na Application: o erro nem chega a existir.

**As consultas continuam usando o EF do jeito natural.** Dentro da Infra, a consulta escreve `o.Purchase.CustomerId`, e o EF traduz isso para um join. A navegação existe para o que ela faz bem, que é ler, e só onde a leitura acontece.

**Por que não gravar a compra e os pedidos de uma vez, pela navegação.** Seria o jeito mais simples de gravar o checkout, mas o construtor do pedido passaria a receber a compra. Isso acoplaria dois agregados que a [0018](0018-ddd-tatico-leve-agregados-como-fronteira-de-consistencia.md) separou de propósito.

## Consequências
Fica mais fácil:
- A Application não consegue cruzar a fronteira entre agregados, nem por engano.
- As consultas de leitura usam os joins do EF sem código extra.

Fica mais difícil:
- O `internal` não protege o Domain dele mesmo: um método de entidade ainda consegue usar uma navegação entre agregados, e essa regra continua no guia.
- O checkout grava a compra antes dos pedidos, em duas gravações na mesma transação, porque os pedidos só conhecem a compra pelo id.

## Quando não se aplica
- Às navegações dentro de um agregado, que são públicas e usadas pelos comandos.
- A `Product.Categories`, uma navegação pública entre agregados aceita como exceção. Ela está listada no `domain-model.md`.
