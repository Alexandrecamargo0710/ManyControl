# Receitas e Balanco Specification

## Purpose
Define o gerenciamento de receitas (recebidas e a receber), o cálculo dos indicadores financeiros mensais na tela inicial e a listagem e filtragem na tela de extrato.

## Requirements

### Requirement: Gestão de Receitas com Status de Recebimento
O sistema SHALL permitir criar, editar, alternar status (`Recebida`) e excluir logicamente (`DeletedAt`) receitas financeiras com validação de descrição obrigatória e valor maior que zero.

#### Scenario: Cadastro de receita a receber
- **WHEN** o usuário cadastra uma receita desmarcando a opção "Já recebi esta receita"
- **THEN** o sistema persiste a receita com `Recebida = false` e `DeletedAt = null`

#### Scenario: Alternância rápida de recebimento
- **WHEN** o usuário aciona a alternância de recebimento de uma receita na listagem
- **THEN** o sistema inverte o valor booleano de `Recebida` e atualiza `UpdatedAt` em UTC

### Requirement: Cálculo do Resumo Financeiro do Mês
O sistema SHALL calcular os indicadores mensais considerando apenas lançamentos ativos (`DeletedAt == null`) pertencentes ao intervalo `[início do mês, início do próximo mês)`. Apenas receitas com `Recebida == true` MUST compor o total de `Receitas do Mês` e o `Balanço do Mês`.

#### Scenario: Cálculo do balanço mensal com receitas pendentes
- **WHEN** o mês selecionado possui receitas recebidas, receitas pendentes (`Recebida = false`) e despesas (pagas e pendentes)
- **THEN** `Receitas do Mês` exibe apenas a soma das receitas com `Recebida = true`
- **AND** `Despesas do Mês` exibe a soma total das despesas ativas do mês (pagas + pendentes)
- **AND** `Balanço do Mês` exibe `Receitas do Mês − Despesas do Mês`
- **AND** `Já Pago` e `A Pagar (Pendente)` exibem separadamente as somas das despesas com `Paga = true` e `Paga = false`

### Requirement: Exibição Resumida no Início versus Completa no Extrato
Na tela inicial, o sistema SHALL limitar as listas de `Despesas do mês` e `Receitas do mês` aos 6 lançamentos ativos mais recentes de cada tipo (`Take(6)`), mantendo a soma completa do mês nos cards. Na tela de Extrato, o sistema SHALL listar todos os lançamentos do mês, exibir a barra de comprometimento das receitas e mostrar o botão "Ir para o mês atual" quando o mês navegado divergir do mês corrente.

#### Scenario: Mês com mais de seis despesas cadastradas
- **WHEN** o mês selecionado possui mais de 6 despesas ativas
- **THEN** a lista da tela inicial exibe apenas as 6 despesas mais recentes, os cards somam todas as despesas do mês e a tela de Extrato exibe a lista completa

#### Scenario: Cálculo da barra de comprometimento no Extrato
- **WHEN** o mês selecionado possui receitas recebidas maiores que zero
- **THEN** o Extrato calcula a proporção `TotalDespesasMes / TotalReceitasMes` (limitada visualmente na barra entre `0` e `1`) e exibe o percentual comprometido

### Requirement: Consulta Mensal Indexada e Filtros Rápidos do Extrato
O sistema MUST consultar receitas e despesas mensais por intervalo de datas (`Data >= inicio && Data < fim`) aproveitando o índice composto `(Data, DeletedAt)` no SQLite, e SHALL permitir filtrar os lançamentos do mês na tela de Extrato pelos botões rápidos `Todos`, `Receitas`, `Despesas`, `Pendentes` e `Pagas`.

#### Scenario: Filtragem rápida por status no Extrato
- **WHEN** o usuário seleciona o filtro `Pendentes` ou `Pagas` na tela de Extrato
- **THEN** a listagem exibe apenas as despesas ativas do mês de referência com `Paga = false` (para `Pendentes`) ou `Paga = true` (para `Pagas`)
