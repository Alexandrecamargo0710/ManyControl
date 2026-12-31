## ADDED Requirements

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
