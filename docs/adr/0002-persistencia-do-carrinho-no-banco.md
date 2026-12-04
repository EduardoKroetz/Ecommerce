# 0002 - Persistência do carrinho no banco

## Status
Aceito — 2026-10-06

## Contexto
O carrinho precisa guardar os itens entre uma requisição e outra. Eles podem ficar na memória do servidor (por exemplo, num `IMemoryCache`) ou no banco de dados. O projeto caminha para rodar em mais de uma instância.

A questão é onde o carrinho fica guardado.

## Decisão
O carrinho é gravado no banco de dados.

## Justificativa
**A memória é incompatível com várias instâncias.** Cada instância teria o próprio estado: o cliente veria um carrinho diferente conforme a instância que atendesse a requisição. A memória não é uma opção pior; ela não funciona na arquitetura para onde o projeto caminha.

**Os itens sobrevivem a um reinício.** Na memória, um deploy ou um reinício do servidor apagaria todos os carrinhos.

## Consequências
Fica mais fácil:
- Escalar a aplicação em várias instâncias.
- Reiniciar ou publicar sem perder os carrinhos.

Fica mais difícil:
- Cada operação do carrinho acessa o banco.
