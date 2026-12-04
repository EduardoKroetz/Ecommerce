# 0001 - PostgreSQL como banco de dados

## Status
Aceito — 2026-10-06

## Contexto
O SQL Server é o banco mais comum em projetos .NET. Este é um projeto pessoal, que precisa ficar publicado o mês inteiro com custo zero.

A questão é qual banco permite manter a aplicação no ar o mês todo sem custo.

## Decisão
O banco de dados é o PostgreSQL, hospedado num provedor com plano gratuito sem prazo de expiração (Neon).

## Justificativa
**O plano gratuito do SQL Server não aguenta o mês.** A oferta gratuita do Azure SQL Database é limitada a 100.000 vCore-segundos por mês, cerca de 28 horas de processamento. Com uso contínuo, a cota acaba no meio do mês, e o banco pausa até o mês seguinte ou passa a ser cobrado.

**O Neon não tem cota que derrube o banco.** O plano gratuito não expira e não tem um limite mensal de processamento que tire o banco do ar.

**É um banco muito usado no mercado.** A experiência com o PostgreSQL tem valor por si.

## Consequências
Fica mais fácil:
- Manter a aplicação publicada continuamente, sem custo.
- Ganhar experiência com um banco amplamente usado.

Fica mais difícil:
- Achar soluções prontas: a maior parte do material de .NET assume o SQL Server.
- Lidar com diferenças de comportamento que o SQL Server não tinha: maiúsculas e minúsculas nas comparações, fuso horário nos campos de data e hora, ordenação de texto (collation).

## Gatilho de revisão
- O projeto deixar de exigir custo zero.
