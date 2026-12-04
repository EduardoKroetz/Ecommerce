# 0010 - Repository para acesso a dados

## Status
Aceito — 2026-10-08

## Contexto
A Application precisa ler e gravar dados. O `DbContext` do EF fica na Infra, e a Application não pode depender da Infra: as dependências apontam para dentro.

Usar o EF direto na Application exigiria expor uma interface com os tipos do EF (um `IApplicationDbContext` com `DbSet<T>`) ou mover o `DbContext` para a Application. Nos dois casos, a Application ficaria presa ao EF.

A questão é como a Application acessa os dados sem depender do EF.

## Decisão
A Application acessa os dados por repositórios: interfaces definidas na Application (`IProductRepository`) e implementadas na Infra, com o EF.

## Justificativa
**A Application fica livre do EF.** A orquestração dos services pode ser testada sem infraestrutura.

**A inversão de dependência na prática.** A interface na Application, implementada pela Infra, é o exercício que o projeto busca. Ela evita o ciclo que surgiria se a Application referenciasse a Infra.

**Não é superioridade técnica.** Para leituras muito variadas, como as do catálogo, o repositório é até pior do que consultar o EF direto. A escolha é pelo desacoplamento e pelo aprendizado.

**Por que não um IApplicationDbContext.** Ele só parece desacoplar: a interface continua expondo `DbSet<T>`, um tipo do EF, dentro da Application.

## Consequências
Fica mais fácil:
- Ler os services: um método nomeado (`GetActiveByCategory`) diz mais do que uma consulta solta.
- Testar a orquestração sem banco.

Fica mais difícil:
- Cada variação de busca tende a virar um método no repositório. Nas entidades de consulta variada, como o catálogo, isso enrijece.
- Evitar essa proliferação expondo consultas abertas (`IQueryable`) pela interface anularia o desacoplamento: a consulta voltaria a ser montada no service.
- Um teste com o repositório simulado cobre só a orquestração, não a consulta real.
- Uma busca que seria uma linha de EF ganha uma camada a mais.

## Gatilho de revisão
- Repositórios de catálogo, como o de produtos, acumulando muitos métodos de filtro específicos: manter o repositório só para os agregados e usar o EF direto, ou objetos de consulta, para as leituras do catálogo.
