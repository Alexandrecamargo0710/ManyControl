# Despesas e Parcelas Specification

## Purpose
Define o gerenciamento de despesas financeiras no ManyControl, incluindo cadastro avulso ou parcelado por limite de meses (`GrupoId`), controle de pagamento, edição inteligente e exclusão lógica em grupo.

## Requirements

### Requirement: Cadastro de Despesa Avulsa e Repetida por Meses
O sistema SHALL permitir o registro de despesas únicas (`repetirMeses = 1`) ou repetidas por um número definido de meses (`repetirMeses > 1`, de 2 a 120 meses). Quando `repetirMeses > 1`, o sistema MUST gerar um `GrupoId` único compartilhado entre todas as parcelas geradas, avançando `Data` e `Vencimento` mês a mês (`AddMonths(i)`).

#### Scenario: Criação de despesa avulsa
- **WHEN** o usuário salva uma nova despesa com a opção de repetição desativada
- **THEN** o sistema cria apenas 1 registro com `GrupoId` nulo e `Paga` conforme selecionado no formulário

#### Scenario: Criação de despesa repetida marcada como paga
- **WHEN** o usuário salva uma despesa repetida por `N` meses (`N > 1`) com a opção "Despesa já paga" ativada
- **THEN** o sistema cria `N` registros vinculados pelo mesmo `GrupoId`, marcando `Paga = true` (com `DataPagamento` preenchida) apenas na primeira parcela (`i = 0`) e `Paga = false` nas parcelas subsequentes

### Requirement: Alternância de Status de Pagamento
O sistema SHALL permitir alternar o status de uma despesa entre paga (`Paga = true`) e pendente (`Paga = false`) mediante confirmação do usuário, atualizando `DataPagamento` e `UpdatedAt`.

#### Scenario: Quitar despesa pendente
- **WHEN** o usuário confirma a marcação de uma despesa pendente como paga
- **THEN** o sistema define `Paga = true`, registra `DataPagamento` com a data/hora atual e atualiza `UpdatedAt` em UTC

#### Scenario: Reabrir despesa paga
- **WHEN** o usuário confirma a reabertura de uma despesa já paga
- **THEN** o sistema define `Paga = false`, limpa `DataPagamento` para nulo e atualiza `UpdatedAt` em UTC

### Requirement: Edição Inteligente de Grupo de Despesas
Ao editar uma despesa que possua `GrupoId` preenchido, o sistema SHALL perguntar ao usuário se deseja aplicar as alterações apenas à parcela atual ou também às parcelas futuras do mesmo grupo (`Data > despesa.Data` e `DeletedAt == null`).

#### Scenario: Edição aplicada apenas à parcela atual
- **WHEN** o usuário edita uma despesa com `GrupoId` e escolhe "Apenas a esta"
- **THEN** o sistema atualiza `Descricao`, `Valor`, `Data`, `CategoriaId`, `Vencimento`, `Paga` e `UpdatedAt` somente da despesa selecionada

#### Scenario: Edição replicada para parcelas futuras
- **WHEN** o usuário edita uma despesa com `GrupoId` e escolhe "Também às futuras"
- **THEN** o sistema atualiza a despesa selecionada e replica `Descricao`, `Valor`, `CategoriaId` e `UpdatedAt` em todas as parcelas ativas do mesmo `GrupoId` com `Data` posterior

### Requirement: Exclusão Lógica e Inteligente de Despesas
O sistema MUST realizar exclusão lógica (*soft delete* / *tombstone*) preenchendo `DeletedAt` e `UpdatedAt` em UTC, sem remover fisicamente a linha do SQLite, garantindo propagação na sincronização. Se a despesa possuir `GrupoId`, o sistema SHALL oferecer a opção de excluir também todas as parcelas futuras do grupo.

#### Scenario: Exclusão de parcela única de um grupo
- **WHEN** o usuário confirma a exclusão de uma despesa com `GrupoId` e escolhe "Apenas esta"
- **THEN** apenas a despesa selecionada recebe `DeletedAt` e `UpdatedAt` com o horário UTC atual

#### Scenario: Exclusão de todas as parcelas futuras do grupo
- **WHEN** o usuário confirma a exclusão de uma despesa com `GrupoId` e escolhe "Todas as futuras"
- **THEN** a despesa selecionada e todas as parcelas ativas com o mesmo `GrupoId` e `Data` posterior recebem `DeletedAt` e `UpdatedAt` em UTC

### Requirement: Classificação e Alerta de Despesas Atrasadas e Vencendo em Breve
O sistema SHALL classificar toda despesa ativa pendente (`Paga == false` e `Vencimento != null`) como **Atrasada** (`Vencimento.Date < hoje`) ou **Vencendo em breve** (`Vencimento.Date` entre hoje e os próximos 3 dias), destacando-a visualmente nos cards das telas Início e Extrato e exibindo um banner resumido na tela Início apenas quando houver despesas nessa condição no mês selecionado.

#### Scenario: Despesa pendente com vencimento anterior à data atual
- **WHEN** o usuário visualiza uma despesa ativa com `Paga = false` e `Vencimento.Date < hoje` nas telas Início ou Extrato
- **THEN** o card da despesa exibe destaque visual de atraso (`ATRASADA`) diferenciando-a das despesas pendentes em dia

#### Scenario: Despesa pendente com vencimento hoje ou nos próximos três dias
- **WHEN** o usuário visualiza uma despesa ativa com `Paga = false` e `Vencimento.Date` igual a hoje ou até 3 dias à frente
- **THEN** o card da despesa exibe destaque visual de vencimento próximo (`VENCE HOJE` ou indicação dos dias restantes)

#### Scenario: Quitação de despesa remove o estado de atraso ou alerta
- **WHEN** o usuário marca como paga (`Paga = true`) uma despesa que estava classificada como atrasada ou vencendo em breve
- **THEN** o destaque de atraso/vencimento próximo é removido imediatamente do card
- **AND** o banner de alerta da tela Início recalcula a contagem e o valor, ocultando-se caso não restem despesas nessa condição no mês selecionado

#### Scenario: Banner de alerta condicional na tela inicial
- **WHEN** o mês selecionado na tela Início não possui despesas pendentes atrasadas nem vencendo nos próximos 3 dias
- **THEN** o banner de alerta de vencimentos permanece oculto sem ocupar espaço visual
