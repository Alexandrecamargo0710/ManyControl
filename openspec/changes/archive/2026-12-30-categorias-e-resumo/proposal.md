# Proposal

## Why

A tabela `Categorias` já existe no SQLite (com 8 categorias padrão semeadas e suporte completo no `SyncPackage`), mas os formulários de lançamento, os cards do Extrato e os resumos mensais ainda não expunham categorias ao usuário. Ativar categorias com gestão personalizada, tags no Extrato, ranking mensal de despesas e filtro combinado entrega organização real das finanças sem alterar o schema do banco nem quebrar a sincronização.

## What Changes

- **Seletor opcional de categoria nos lançamentos (Início e Extrato)**: permitir escolher uma categoria de receita ou despesa ao cadastrar e editar lançamentos, mantendo `"Sem categoria"` como padrão opcional e preservando a replicação de `CategoriaId` em edições de grupos recorrentes.
- **Gerenciamento de categorias personalizadas**: modal reutilizável com *lazy load* para criar, renomear e excluir logicamente (`DeletedAt`) categorias de `Receita` ou `Despesa`, validando duplicidade por `(Nome, Tipo)`.
- **Tags de categoria no Extrato**: exibir a tag da categoria nos cards do Extrato resolvendo `CategoriaId → Nome` via dicionário em memória, sem `JOIN`/`.Include()` no SQLite.
- **Resumo "Despesas por categoria" + filtro por categoria no Extrato**: exibir ranking mensal de despesas por categoria (nome, valor, percentual e barra de progresso) calculado em memória na mesma varredura do mês, permitindo filtrar movimentações clicando no resumo ou pelo seletor de filtro em conjunto com filtros rápidos e busca por descrição, sem alterar os totais do mês.

## Capabilities

### New Capabilities
- `categorias-personalizadas`: Gestão de categorias personalizadas (`Receita` e `Despesa`) com criação, renomeação, exclusão lógica (`DeletedAt`), validação de duplicidade por `(Nome, Tipo)` e seleção opcional em receitas e despesas.

### Modified Capabilities
- `receitas-e-balanco`: Exibição de tag de categoria nos cards do Extrato via dicionário em memória, bloco de resumo mensal "Despesas por categoria" e filtro por categoria combinado com filtros rápidos e pesquisa textual sem alterar os totais do mês.

## Impact

- **Serviços e Modelos**: `ManyControl/Services/FinanceService.cs` (CRUD de categorias com `NotificarAlteracaoDados()`) e `ManyControl/Models/CategoriaOption.cs`.
- **UI e ViewModels**: `ManyControl/ViewModels/CategoriasModalViewModel.cs`, `ManyControl/Views/CategoriasModalView.xaml(.cs)`, `ManyControl/ViewModels/MainViewModel.cs`, `ManyControl/MainPage.xaml(.cs)`, `ManyControl/ViewModels/ExtratoViewModel.cs`, `ManyControl/Views/ExtratoPage.xaml(.cs)`.
- **Banco e Sync**: Nenhuma alteração de schema SQLite (`PRAGMA user_version` permanece `2`) e total compatibilidade com `SyncPackage` e isolamento `#if DEBUG`.
