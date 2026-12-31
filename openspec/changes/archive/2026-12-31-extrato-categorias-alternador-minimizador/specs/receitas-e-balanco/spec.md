# Spec Delta

## RENAMED Requirements

- FROM: `### Requirement: Resumo Mensal de Despesas por Categoria no Extrato`
- TO: `### Requirement: Resumo Mensal por Categoria no Extrato`

## MODIFIED Requirements

### Requirement: Resumo Mensal por Categoria no Extrato
Na tela de Extrato, o sistema SHALL exibir um bloco de resumo mensal por categoria com alternador entre `Despesas` e `Receitas`, apresentando o ranking da categoria selecionada no mês (nome, valor total, percentual e barra proporcional) calculado em memória na mesma varredura do carregamento mensal, agrupando lançamentos sem categoria ativa em `"Sem categoria"`. O botão `Gerenciar` no cabeçalho MUST abrir o gerenciamento de categorias já no tipo ativo do alternador.

#### Scenario: Ranking de despesas por categoria no mês
- **WHEN** o alternador do bloco de resumo por categoria está em `Despesas` e o mês selecionado possui despesas ativas distribuídas entre diferentes categorias (incluindo ou não despesas sem categoria)
- **THEN** o bloco lista as categorias de despesa ordenadas do maior para o menor valor no mês, exibindo valor formatado, percentual sobre o total de despesas ativas e barra proporcional

#### Scenario: Alternância para ranking de receitas por categoria no mês
- **WHEN** o usuário aciona `Receitas` no alternador do bloco de resumo por categoria em um mês com receitas ativas (recebidas e/ou a receber)
- **THEN** o bloco passa a listar as categorias de receita ordenadas do maior para o menor valor considerando todas as receitas ativas do mês, agrupando receitas sem categoria ativa em `"Sem categoria"`, com valor formatado, percentual sobre o total de receitas ativas e barra proporcional
- **AND** nenhuma nova consulta ao SQLite é executada para realizar a alternância

#### Scenario: Mês sem despesas registradas
- **WHEN** o alternador está em `Despesas` e o mês selecionado não possui nenhuma despesa ativa
- **THEN** o bloco informa que não há despesas registradas neste mês sem exibir barras vazias

#### Scenario: Mês sem receitas registradas
- **WHEN** o alternador está em `Receitas` e o mês selecionado não possui nenhuma receita ativa
- **THEN** o bloco informa que não há receitas registradas neste mês sem exibir barras vazias

#### Scenario: Abertura do gerenciamento de categorias conforme o tipo ativo no alternador
- **WHEN** o usuário aciona o botão `Gerenciar` no cabeçalho do bloco de resumo por categoria
- **THEN** o modal de gerenciamento de categorias é aberto diretamente na aba correspondente ao tipo ativo no alternador (`Despesa` ou `Receita`)

### Requirement: Filtro por Categoria Combinado no Extrato
Na tela de Extrato, o sistema SHALL permitir filtrar as movimentações do mês por categoria — clicando em uma categoria no bloco de resumo mensal por categoria (seja no modo `Despesas` ou `Receitas`) ou selecionando no filtro de categoria (`Todas as categorias`, `Sem categoria` ou qualquer categoria ativa) — operando em conjunto com os filtros rápidos e a busca por descrição, sem alterar os totais mensais nem o resumo por categoria.

#### Scenario: Filtragem clicando em uma categoria no resumo
- **WHEN** o usuário toca em uma categoria no bloco de resumo por categoria (no modo `Despesas` ou `Receitas`)
- **THEN** a lista de movimentações exibe apenas os lançamentos do mês compatíveis com aquela categoria, o filtro rápido ativo e a pesquisa textual
- **AND** os cards de totais do mês, a barra de comprometimento e o bloco de resumo por categoria mantêm os valores completos do mês

#### Scenario: Alternância e limpeza do filtro por categoria
- **WHEN** há uma categoria selecionada no filtro e o usuário toca novamente na mesma categoria no resumo ou aciona o botão "Limpar"
- **THEN** o filtro de categoria retorna para `"Todas as categorias"` e a listagem restaura os lançamentos compatíveis com o filtro rápido e a busca ativos

## ADDED Requirements

### Requirement: Minimização Persistente do Bloco de Resumo por Categoria no Extrato
Na tela de Extrato, o sistema SHALL disponibilizar um botão minimizador em formato de seta ao lado direito do botão `Gerenciar`, respeitando os temas Claro e Escuro, que recolhe e expande o conteúdo do bloco de resumo por categoria e persiste a preferência do usuário em `Preferences` na chave `extrato_resumo_categorias_minimizado`.

#### Scenario: Recolhimento do bloco de resumo por categoria
- **WHEN** o bloco de resumo por categoria está expandido e o usuário aciona o botão minimizador
- **THEN** o conteúdo interno do bloco (subtítulo, mensagem vazia e lista de barras por categoria) é ocultado mantendo visível apenas o cabeçalho
- **AND** o estado minimizado (`true`) é salvo em `Preferences` na chave `extrato_resumo_categorias_minimizado`
- **AND** os filtros ativos no Extrato permanecem inalterados

#### Scenario: Expansão e restauração da preferência entre sessões
- **WHEN** o usuário aciona o botão minimizador com o bloco recolhido ou reabre o aplicativo posteriormente
- **THEN** o bloco respeita o último estado salvo em `extrato_resumo_categorias_minimizado` (iniciando expandido por padrão quando a chave ainda não existir) e atualiza a orientação visual da seta conforme o estado atual
