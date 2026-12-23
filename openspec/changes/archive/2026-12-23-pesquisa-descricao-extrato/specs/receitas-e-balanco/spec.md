# Spec Delta

## ADDED Requirements

### Requirement: Pesquisa Instantânea por Descrição no Extrato
Na tela de Extrato, o sistema SHALL disponibilizar uma barra de pesquisa textual que filtre em tempo real os lançamentos ativos do mês selecionado pela descrição, ignorando diferenças de maiúsculas/minúsculas e acentuação. A busca MUST operar em conjunto com o filtro rápido selecionado ("Todos", "Receitas", "Despesas", "Pendentes" ou "Pagas") sem alterar os totais exibidos nos cards de resumo do mês nem a barra de comprometimento.

#### Scenario: Filtragem progressiva conforme digitação ignorando acentos e caixa
- **WHEN** o mês selecionado possui lançamentos como "Cartão de Crédito" e "Supermercado" e o usuário digita "cartao" na barra de pesquisa
- **THEN** a lista de movimentações passa a exibir imediatamente apenas "Cartão de Crédito" e atualiza a contagem de lançamentos exibidos
- **AND** os cards de resumo financeiro do mês e a barra de comprometimento permanecem com os totais completos do mês selecionado

#### Scenario: Combinação da pesquisa textual com filtro rápido
- **WHEN** o filtro rápido "Pendentes" está ativo e o usuário digita um termo na barra de pesquisa
- **THEN** a listagem exibe apenas as despesas pendentes do mês selecionado cuja descrição contenha o termo pesquisado

#### Scenario: Limpeza rápida do termo pesquisado
- **WHEN** há texto preenchido na barra de pesquisa e o usuário aciona a ação de limpar a busca
- **THEN** o campo de pesquisa é esvaziado e a listagem restaura todos os lançamentos do mês compatíveis com o filtro rápido ativo

#### Scenario: Pesquisa sem resultados encontrados
- **WHEN** o usuário digita um termo que não corresponde à descrição de nenhum lançamento dentro do mês e filtro rápido ativos
- **THEN** a lista de movimentações exibe zero lançamentos e apresenta uma mensagem informando que nenhum lançamento foi encontrado
