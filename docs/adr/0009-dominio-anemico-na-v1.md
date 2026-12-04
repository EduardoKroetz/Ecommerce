# 0009 - Domínio anêmico na v1

## Status
Substituído — 2026-10-24

Substituído pela [0017](0017-dominio-rico-em-entidades-com-invariantes.md).

## Contexto
O cálculo do total do pedido e a baixa de estoque são regras de negócio. Elas podem viver em métodos das entidades (domínio rico) ou no controller, com entidades só de dados (domínio anêmico). A preferência de design é o domínio rico, mas a v1 é o ponto de partida de uma refatoração planejada para a v2.

A questão é por onde o projeto começa.

## Decisão
Na v1, as entidades são anêmicas e a lógica fica no controller. É uma escolha deliberada, contra a preferência pelo domínio rico.

## Justificativa
**Começar anêmico faz parte do aprendizado.** A refatoração da v2, com camadas e um domínio de verdade para pedido e estoque, ganha um "antes" concreto para comparar. O objetivo é sentir a diferença na prática, em vez de começar no destino.

**A v1 fica mais simples e rápida de entregar.**

## Consequências
Fica mais fácil:
- Entregar a v1.
- Comparar o antes e o depois da refatoração.

Fica mais difícil:
- Testar as regras: no controller, elas só são testáveis por integração, não por testes unitários.
- Manter as regras num lugar só: se a v2 demorar, a lógica tende a se espalhar entre os controllers.

## Gatilho de revisão
- O início da v2. Atenção: hoje a baixa de estoque é um `UPDATE` condicional no banco, que impede vender a mesma unidade duas vezes. Levar essa regra para a entidade sem um controle de concorrência traz a venda duplicada de volta.
