# 0024 - Unit of Work como ponto único de gravação

## Status
Aceito — 2026-11-01

## Contexto
Cada método de escrita dos repositórios gravava por conta própria, e o método de atualização marcava todas as colunas como alteradas. Um comando que usava vários repositórios gravava várias vezes, e a concorrência otimista ([0023](0023-concorrencia-otimista-nas-transicoes-de-status.md)) acusaria conflitos falsos em colunas que não mudaram.

A questão é quem decide o momento de gravar.

## Decisão
O service grava, chamando `IUnitOfWork.SaveChangesAsync()`. Os repositórios só registram as alterações (adicionar, remover) e nunca gravam. Não existe um método de atualizar: uma entidade carregada pelo repositório é acompanhada pelo EF e gravada pelo service, só nas colunas que mudaram.

Os comandos atômicos direto no banco ([0022](0022-concorrencia-na-atualizacao-de-estoque.md)) executam na hora, fora do unit of work; quando se combinam com uma gravação, rodam numa transação. Um comando que precisa do id gerado no meio do caminho, como o checkout, grava mais de uma vez dentro de uma transação.

## Justificativa
**O ponto de gravação fica visível no service.** Quem lê o comando vê onde ele grava.

**Uma gravação já é atômica.** Um comando que grava uma vez dispensa transação explícita, como o pagamento.

**Gravar só o que mudou evita conflitos falsos** na concorrência otimista.

**Por que o repositório não grava.** Esconderia onde o comando grava, e dividiria uma alteração em várias gravações.

**Por que não gravar automaticamente no fim da requisição.** Dispensaria a chamada manual, mas também esconderia o ponto de gravação, e não atenderia um comando que precisa do id gerado no meio do caminho.

## Consequências
Fica mais fácil:
- Ver onde cada comando grava.
- Garantir que uma alteração seja gravada inteira ou não seja gravada.

Fica mais difícil:
- Esquecer a gravação não gera erro de compilação: o método responde sucesso sem gravar nada.
- O id de uma entidade nova só existe depois da gravação.

## Quando não se aplica
- Ao cadastro de usuário: o gerenciador de usuários do ASP.NET Core Identity grava por conta própria, então o cadastro roda numa transação. Trocar isso exigiria uma implementação própria de armazenamento, sem ganho real.

## Gatilho de revisão
- Esquecimentos recorrentes da gravação, ou a adoção de eventos de domínio: avaliar a gravação automática no fim da requisição.
