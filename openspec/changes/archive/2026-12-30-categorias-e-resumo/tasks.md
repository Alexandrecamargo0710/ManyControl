# Tasks

## 1. Serviço e Modelos de Categorias

- [x] 1.1 Criar `CategoriaOption` e `CategoriaFiltroOption` em `ManyControl/Models/CategoriaOption.cs` para suportar `"Sem categoria"` e `"Todas as categorias"` nos seletores e filtros (verificado via build `Debug`).
- [x] 1.2 Implementar `AddCategoriaAsync`, `RenameCategoriaAsync` e `DeleteCategoriaAsync` (exclusão lógica via `DeletedAt` + validação de duplicidade por `(Nome, Tipo)` + `NotificarAlteracaoDados()`) em `ManyControl/Services/FinanceService.cs` (verificado via build `Debug`).

## 2. Modal Lazy-Load de Gerenciar Categorias

- [x] 2.1 Criar `CategoriasModalViewModel` e `CategoriasModalView` (`xaml` + `xaml.cs`) com *Compiled Bindings* (`x:DataType`), `x:Reference`, alternância entre `Despesa`/`Receita`, criação, renomeação e exclusão lógica (verificado via build `Debug`).

## 3. Seletor de Categoria na Tela Início

- [x] 3.1 Adicionar carregamento em memória de categorias por `DataVersion`, `Picker` opcional de categoria nos formulários de Receita, Despesa e modal de edição, e host *lazy-load* do modal de categorias em `MainViewModel.cs`, `MainPage.xaml` e `MainPage.xaml.cs` (verificado via build `Debug`).

## 4. Resumo, Filtro e Tags no Extrato

- [x] 4.1 Adicionar dicionário em memória `Id → Nome` sem `JOIN`/`.Include()`, tags de categoria nos cards, bloco "Despesas por categoria" calculado na mesma varredura do mês, filtro combinado (resumo + `Picker` + filtros rápidos + busca sem alterar totais do mês), seletor de categoria no modal de edição e host *lazy-load* do modal de categorias em `ExtratoViewModel.cs`, `ExtratoPage.xaml` e `ExtratoPage.xaml.cs` (verificado via build `Debug`).

## 5. Validação

- [x] 5.1 Compilar `ManyControl/ManyControl.csproj` para `net10.0-windows10.0.19041.0` em modo `Debug` com 0 erros e validar as especificações com `openspec validate --strict`.

## Workflow follow-up

- Sincronizar delta specs para `openspec/specs/` e arquivar a change `categorias-e-resumo`.
- Validar no app em modo `Debug` e aguardar autorização explícita do usuário antes de commit/merge na `develop`.
