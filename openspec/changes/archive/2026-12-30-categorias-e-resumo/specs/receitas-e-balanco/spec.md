## ADDED Requirements

### Requirement: Exibição de Tag de Categoria nos Cards do Extrato
Na tela de Extrato, o sistema SHALL exibir uma tag visual com o nome da categoria nos cards dos lançamentos que possuam categoria ativa associada, resolvendo `CategoriaId` para nome por meio de um dicionário em memória sem executar `JOIN` ou `.Include()` nas consultas mensais do SQLite.

#### Scenario: Card de lançamento com categoria ativa
- **WHEN** o usuário visualiza na tela de Extrato uma receita ou despesa vinculada a uma categoria ativa
- **THEN** o card exibe a tag com o nome da categoria correspondente

#### Scenario: Card de lançamento sem categoria ou com categoria excluída
- **WHEN** o lançamento possui `CategoriaId = null` ou referencia uma categoria já excluída logicamente
- **THEN** o card não exibe tag de categoria ativa e o lançamento é tratado como `"Sem categoria"` nos filtros e resumos

### Requirement: Resumo Mensal de Despesas por Categoria no Extrato
Na tela de Extrato, o sistema SHALL exibir o bloco "Despesas por categoria" com o ranking das despesas ativas do mês selecionado (nome da categoria, valor total, percentual sobre as despesas do mês e barra de progresso), calculado em memória na mesma varredura do carregamento mensal e agrupando despesas sem categoria ativa em `"Sem categoria"`.

#### Scenario: Ranking de despesas por categoria no mês
- **WHEN** o mês selecionado possui despesas ativas distribuídas entre diferentes categorias (incluindo ou não despesas sem categoria)
- **THEN** o bloco "Despesas por categoria" lista as categorias ordenadas do maior para o menor valor gasto no mês, exibindo valor formatado, percentual e barra proporcional

#### Scenario: Mês sem despesas registradas
- **WHEN** o mês selecionado não possui nenhuma despesa ativa
- **THEN** o bloco "Despesas por categoria" informa que não há despesas registradas no mês sem exibir barras vazias

### Requirement: Filtro por Categoria Combinado no Extrato
Na tela de Extrato, o sistema SHALL permitir filtrar as movimentações do mês por categoria — clicando em uma categoria no bloco "Despesas por categoria" ou selecionando no filtro de categoria (`Todas as categorias`, `Sem categoria` ou qualquer categoria ativa) — operando em conjunto com os filtros rápidos e a busca por descrição, sem alterar os totais mensais nem o resumo por categoria.

#### Scenario: Filtragem clicando em uma categoria no resumo
- **WHEN** o usuário toca em uma categoria no bloco "Despesas por categoria"
- **THEN** a lista de movimentações exibe apenas os lançamentos do mês compatíveis com aquela categoria, o filtro rápido ativo e a pesquisa textual
- **AND** os cards de totais do mês, a barra de comprometimento e o bloco "Despesas por categoria" mantêm os valores completos do mês

#### Scenario: Alternância e limpeza do filtro por categoria
- **WHEN** há uma categoria selecionada no filtro e o usuário toca novamente na mesma categoria no resumo ou aciona o botão "Limpar"
- **THEN** o filtro de categoria retorna para `"Todas as categorias"` e a listagem restaura os lançamentos compatíveis com o filtro rápido e a busca ativos
