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
- **THEN** o sistema atualiza `Descricao`, `Valor`, `Data`, `CategoriaId`, `Recebida` e `UpdatedAt` somente da receita selecionada

#### Scenario: Edição replicada para parcelas futuras da receita
- **WHEN** o usuário edita uma receita com `GrupoId` e escolhe "Também às futuras"
- **THEN** o sistema atualiza a receita selecionada e replica `Descricao`, `Valor`, `CategoriaId` e `UpdatedAt` em todas as parcelas ativas do mesmo `GrupoId` com `Data` posterior

#### Scenario: Exclusão de parcela única de um grupo de receitas
- **WHEN** o usuário confirma a exclusão de uma receita com `GrupoId` e escolhe "Apenas esta"
- **THEN** apenas a receita selecionada recebe `DeletedAt` e `UpdatedAt` com o horário UTC atual

#### Scenario: Exclusão de todas as parcelas futuras de um grupo de receitas
- **WHEN** o usuário confirma a exclusão de uma receita com `GrupoId` e escolhe "Todas as futuras"
- **THEN** a receita selecionada e todas as parcelas ativas com o mesmo `GrupoId` e `Data` posterior recebem `DeletedAt` e `UpdatedAt` em UTC

### Requirement: Exibição de Tag de Categoria nos Cards do Extrato
Na tela de Extrato, o sistema SHALL exibir uma tag visual com o nome da categoria nos cards dos lançamentos que possuam categoria ativa associada, resolvendo `CategoriaId` para nome por meio de um dicionário em memória sem executar `JOIN` ou `.Include()` nas consultas mensais do SQLite.

#### Scenario: Card de lançamento com categoria ativa
- **WHEN** o usuário visualiza na tela de Extrato uma receita ou despesa vinculada a uma categoria ativa
- **THEN** o card exibe a tag com o nome da categoria correspondente

#### Scenario: Card de lançamento sem categoria ou com categoria excluída
- **WHEN** o lançamento possui `CategoriaId = null` ou referencia uma categoria já excluída logicamente
- **THEN** o card não exibe tag de categoria ativa e o lançamento é tratado como `"Sem categoria"` nos filtros e resumos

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

### Requirement: Ordenação Opcional por Valor no Extrato
Na tela de Extrato, o sistema SHALL oferecer um controle secundário para ordenar as movimentações por **menor valor** (crescente) ou **maior valor** (decrescente), podendo desativá-lo para voltar à ordem cronológica padrão. A ordenação MUST combinar com os filtros rápidos, busca e filtro por categoria, sem alterar cards de resumo nem outras telas, e MUST persistir ao sair e voltar à aba Extrato até ser desativada.

#### Scenario: Ordenação do menor valor em diante
- **WHEN** o usuário ativa a ordenação "Menor valor" na tela de Extrato
- **THEN** a listagem de movimentações exibe os lançamentos filtrados do mês ordenados do menor para o maior valor (`Valor` crescente), mantendo o critério cronológico padrão como desempate
- **AND** os cards de resumo do mês, a barra de comprometimento e o bloco de resumo por categoria permanecem inalterados

#### Scenario: Ordenação do maior valor em diante
- **WHEN** o usuário ativa a ordenação "Maior valor" na tela de Extrato
- **THEN** a listagem de movimentações exibe os lançamentos filtrados do mês ordenados do maior para o menor valor (`Valor` decrescente), mantendo o critério cronológico padrão como desempate
- **AND** os cards de resumo do mês, a barra de comprometimento e o bloco de resumo por categoria permanecem inalterados

#### Scenario: Desativação da ordenação por valor
- **WHEN** a ordenação "Menor valor" ou "Maior valor" está ativa e o usuário toca novamente na opção ativa para desativá-la
- **THEN** a ordenação por valor é desativada e a listagem retorna imediatamente à ordenação cronológica padrão (data decrescente, seguida de descrição)

#### Scenario: Combinação da ordenação por valor com os demais filtros do Extrato
- **WHEN** o usuário combina a ordenação por valor ("Menor valor" ou "Maior valor") com qualquer filtro rápido, pesquisa textual por descrição e/ou filtro por categoria
- **THEN** a listagem exibe exclusivamente os lançamentos compatíveis com todos os filtros ativos, ordenados conforme a direção de valor selecionada

#### Scenario: Persistência da ordenação ao sair e voltar à aba Extrato
- **WHEN** o usuário ativa "Menor valor" ou "Maior valor", navega para outra aba do aplicativo (como Início ou Sincronia) e retorna à aba Extrato
- **THEN** a ordenação por valor permanece ativa e aplicada à listagem de movimentações até que o usuário a desative

#### Scenario: Preservação da ordenação ao navegar entre meses
- **WHEN** a ordenação por valor está ativa e o usuário navega para o mês anterior ou próximo mês no Extrato
- **THEN** a listagem do novo mês carregado é exibida já ordenada conforme a opção de valor ativa, sem alterar os totais do mês
