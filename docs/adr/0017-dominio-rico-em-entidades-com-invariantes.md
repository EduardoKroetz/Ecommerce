# 0017 - Domínio rico nas entidades com invariantes

## Status
Aceito — 2026-10-24

Substitui a [0009](0009-dominio-anemico-na-v1.md) e a [0006](0006-logica-do-pedido-no-controller-sem-orderservice.md).

## Contexto
A [0009](0009-dominio-anemico-na-v1.md) manteve o domínio anêmico na v1, de propósito. Na v2, o domínio ganhou regras que dependem do estado e de quem age: a máquina de estados do pedido, a compra que agrupa pedidos por vendedor, o carrinho com limites de quantidade. Com a lógica nos services, nada impede que uma atribuição direta contorne essas regras, e elas só podem ser testadas por integração.

A questão é onde moram as regras que dependem do estado de uma entidade.

## Decisão
As entidades com invariantes são ricas: o estado delas muda só pelo construtor e por métodos, que validam a mudança. Hoje são o pedido (com os itens), a compra, o carrinho (com os itens) e o produto. As entidades de CRUD puro continuam anêmicas.

```csharp
public class Order                         // rica: o estado muda só por métodos
{
    public EOrderStatus Status { get; private set; }
    public void Cancel() { ... }           // valida a transição
}

public class ProductCategory               // anêmica: CRUD puro
{
    public required string Name { get; set; }
}
```

Nem toda regra vai para a entidade: a do estoque continua no banco ([0022](0022-concorrencia-na-atualizacao-de-estoque.md)), e as que dependem de outros agregados ou de consultas, como a unicidade, ficam na Application.

## Justificativa
**A entidade garante a regra, não a disciplina de quem chama.** Uma atribuição direta ao estado não compila, e uma transição inválida lança uma exception, em qualquer caminho.

**As regras ficam testáveis por testes unitários**, sem banco.

**Rica só onde há invariante.** Numa entidade de CRUD puro, um método para cada propriedade seria cerimônia sem ganho.

**Por que o estoque não foi para a entidade.** Um `product.DecreaseStock(qty)` validaria em memória um saldo lido antes. Sem um controle de concorrência, isso traria de volta a venda duplicada, apontada na [0009](0009-dominio-anemico-na-v1.md).

## Consequências
Fica mais fácil:
- Confiar nas regras: elas valem em qualquer caminho.
- Testar o domínio isoladamente.
- Achar a lógica de um agregado: ela fica num lugar só.

Fica mais difícil:
- Montar um teste exige levar a entidade ao estado desejado pelos próprios métodos.
- O mapeamento do EF exige mais cuidado, com construtores privados e coleções sobre campos privados.
- Não há um lugar único para procurar uma regra: a do estoque fica no banco, e as que envolvem vários agregados, na Application.
- O modelo misto exige decidir, entidade por entidade, se ela é rica ou anêmica.

## Gatilho de revisão
- Uma entidade anêmica ganhar uma invariante: ela passa a ser rica.
- A regra de estoque ser revista: ver a [0022](0022-concorrencia-na-atualizacao-de-estoque.md).
