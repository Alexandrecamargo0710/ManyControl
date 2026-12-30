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
O sistema MUST consultar receitas e despesas mensais por intervalo de datas (`Data >= inicio && Data < fim`) aproveitando o índice composto `(Data, DeletedAt)` no SQLite, e SHALL permitir filtrar os lançamentos do mês na tela de Extrato pelos botões rápidos `Todos`, `Receitas`, `Despesas`, `Pendentes`, `Atrasadas` e `Pagas`.

#### Scenario: Filtragem rápida por status no Extrato
- **WHEN** o usuário seleciona o filtro `Pendentes` ou `Pagas` na tela de Extrato
- **THEN** a listagem exibe apenas as despesas ativas do mês de referência com `Paga = false` (para `Pendentes`) ou `Paga = true` (para `Pagas`)

#### Scenario: Filtragem rápida por despesas atrasadas no Extrato
- **WHEN** o usuário seleciona o filtro `Atrasadas` na tela de Extrato
- **THEN** a listagem exibe apenas as despesas ativas do mês de referência com `Paga = false`, `Vencimento != null` e `Vencimento.Date < hoje`

### Requirement: Pesquisa Instantânea por Descrição no Extrato
Na tela de Extrato, o sistema SHALL disponibilizar uma barra de pesquisa textual que filtre em tempo real os lançamentos ativos do mês selecionado pela descrição, ignorando diferenças de maiúsculas/minúsculas e acentuação. A busca MUST operar em conjunto com o filtro rápido selecionado ("Todos", "Receitas", "Despesas", "Pendentes", "Atrasadas" ou "Pagas") sem alterar os totais exibidos nos cards de resumo do mês nem a barra de comprometimento.

#### Scenario: Filtragem progressiva conforme digitação ignorando acentos e caixa
- **WHEN** o mês selecionado possui lançamentos como "Cartão de Crédito" e "Supermercado" e o usuário digita "cartao" na barra de pesquisa
- **THEN** a lista de movimentações passa a exibir imediatamente apenas "Cartão de Crédito" e atualiza a contagem de lançamentos exibidos
- **AND** os cards de resumo financeiro do mês e a barra de comprometimento permanecem com os totais completos do mês selecionado

#### Scenario: Combinação da pesquisa textual com filtro rápido
- **WHEN** o filtro rápido "Pendentes" ou "Atrasadas" está ativo e o usuário digita um termo na barra de pesquisa
- **THEN** a listagem exibe apenas as despesas compatíveis com o filtro rápido ativo no mês selecionado cuja descrição contenha o termo pesquisado

#### Scenario: Limpeza rápida do termo pesquisado
- **WHEN** há texto preenchido na barra de pesquisa e o usuário aciona a ação de limpar a busca
- **THEN** o campo de pesquisa é esvaziado e a listagem restaura todos os lançamentos do mês compatíveis com o filtro rápido ativo

#### Scenario: Pesquisa sem resultados encontrados
- **WHEN** o usuário digita um termo que não corresponde à descrição de nenhum lançamento dentro do mês e filtro rápido ativos
- **THEN** a lista de movimentações exibe zero lançamentos e apresenta uma mensagem informando que nenhum lançamento foi encontrado

### Requirement: Cadastro de Receita Avulsa e Repetida por Meses
O sistema SHALL permitir o registro de receitas únicas (`repetirMeses = 1`) ou repetidas por um número definido de meses (`repetirMeses > 1`, de 2 a 120 meses). Quando `repetirMeses > 1`, o sistema MUST gerar um `GrupoId` único compartilhado entre todas as parcelas geradas, avançando `Data` mês a mês (`AddMonths(i)`).

#### Scenario: Criação de receita avulsa
- **WHEN** o usuário salva uma nova receita com a opção de repetição desativada
- **THEN** o sistema cria apenas 1 registro com `GrupoId` nulo e `Recebida` conforme selecionado no formulário

#### Scenario: Criação de receita repetida marcada como já recebida
- **WHEN** o usuário salva uma receita repetida por `N` meses (`N > 1`) com a opção "Já recebi esta receita" ativada
- **THEN** o sistema cria `N` registros vinculados pelo mesmo `GrupoId`, marcando `Recebida = true` apenas na primeira parcela (`i = 0`) e `Recebida = false` nas parcelas subsequentes

#### Scenario: Criação de receita repetida marcada como a receber
- **WHEN** o usuário salva uma receita repetida por `N` meses (`N > 1`) com a opção "Já recebi esta receita" desativada
- **THEN** o sistema cria `N` registros vinculados pelo mesmo `GrupoId`, todos com `Recebida = false`

### Requirement: Edição e Exclusão Inteligente de Grupo de Receitas
Ao editar ou excluir uma receita que possua `GrupoId` preenchido, o sistema SHALL perguntar ao usuário se deseja aplicar a operação apenas à parcela atual ou também às parcelas futuras ativas do mesmo grupo (`Data > receita.Data` e `DeletedAt == null`), realizando sempre exclusão lógica (*tombstone*) com `DeletedAt` e `UpdatedAt` em UTC.

#### Scenario: Edição aplicada apenas à parcela atual da receita
- **WHEN** o usuário edita uma receita com `GrupoId` e escolhe "Apenas a esta"
- **THEN** o sistema atualiza `Descricao`, `Valor`, `Data`, `Recebida` e `UpdatedAt` somente da receita selecionada

#### Scenario: Edição replicada para parcelas futuras da receita
- **WHEN** o usuário edita uma receita com `GrupoId` e escolhe "Também às futuras"
- **THEN** o sistema atualiza a receita selecionada e replica `Descricao`, `Valor`, `CategoriaId` e `UpdatedAt` em todas as parcelas ativas do mesmo `GrupoId` com `Data` posterior

#### Scenario: Exclusão de parcela única de um grupo de receitas
- **WHEN** o usuário confirma a exclusão de uma receita com `GrupoId` e escolhe "Apenas esta"
- **THEN** apenas a receita selecionada recebe `DeletedAt` e `UpdatedAt` com o horário UTC atual

#### Scenario: Exclusão de todas as parcelas futuras de um grupo de receitas
- **WHEN** o usuário confirma a exclusão de uma receita com `GrupoId` e escolhe "Todas as futuras"
- **THEN** a receita selecionada e todas as parcelas ativas com o mesmo `GrupoId` e `Data` posterior recebem `DeletedAt` e `UpdatedAt` em UTC
