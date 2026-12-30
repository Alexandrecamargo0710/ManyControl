# Proposal

## Why

Hoje o ManyControl exibe o vencimento das despesas pendentes apenas como texto simples, dificultando identificar rapidamente contas já vencidas ou prestes a vencer no mês. Além disso, enquanto despesas já oferecem cadastro repetido por meses com `GrupoId` (com edição e exclusão inteligente de parcelas futuras), as receitas ainda precisam ser lançadas manualmente mês a mês, gerando retrabalho para entradas fixas como salário ou aluguel.

## What Changes

- **Alertas de despesas atrasadas e vencendo em breve:**
  - Classificar automaticamente em memória toda despesa ativa pendente (`Paga == false` e `Vencimento != null`) como **Atrasada** (`Vencimento.Date < hoje`) ou **Vencendo em breve** (`Vencimento.Date` entre hoje e os próximos 3 dias).
  - Exibir destaque visual claro nos cards de despesa das telas **Início** e **Extrato** (badge/indicador de atraso ou vencimento próximo).
  - Exibir um banner discreto de alerta na tela **Início** (visível apenas quando houver despesas atrasadas ou vencendo em breve no mês selecionado) mostrando contagem e valor total.
  - Adicionar o filtro rápido **Atrasadas** na tela de **Extrato**, integrado à pesquisa instantânea por descrição.
- **Receitas recorrentes por meses (`GrupoId`):**
  - Adicionar a coluna opcional `GrupoId` (`Guid?`) na entidade `Receita` (mantendo 100% de retrocompatibilidade no `SyncPackage` JSON e evoluindo o SQLite via `PRAGMA user_version = 2`).
  - Permitir cadastrar receitas repetidas por `N` meses (`2` a `120` meses) na tela **Início**, avançando `Data` mês a mês (`AddMonths(i)`), gerando um `GrupoId` compartilhado e marcando `Recebida = true` apenas na primeira parcela (`i = 0`) quando a opção "Já recebi esta receita" estiver ativada.
  - Adicionar edição inteligente ("Apenas a esta" / "Também às futuras") e exclusão lógica inteligente ("Apenas esta" / "Todas as futuras") para receitas com `GrupoId` nas telas **Início** e **Extrato**, espelhando exatamente o fluxo já consolidado das despesas.

## Capabilities

### New Capabilities

### Modified Capabilities
- `despesas-e-parcelas`: Adiciona classificação visual e resumo de alerta para despesas pendentes atrasadas ou vencendo em breve (até 3 dias) no mês selecionado.
- `receitas-e-balanco`: Adiciona cadastro de receitas repetidas por meses com `GrupoId`, edição e exclusão lógica inteligente de parcelas futuras, e o filtro rápido `Atrasadas` na tela de Extrato.

## Impact

- **`ManyControl/Models/Receita.cs` e `ManyControl/Data/FinanceDbContext.cs`**: nova propriedade `Guid? GrupoId` em `Receita` (serializada no `SyncPackage` de forma opcional e retrocompatível).
- **`ManyControl/Services/DatabaseService.cs`**: incremento de `CurrentSchemaVersion` de `1` para `2` executando `ALTER TABLE Receitas ADD COLUMN GrupoId TEXT NULL` apenas uma vez em bancos existentes.
- **`ManyControl/Services/FinanceService.cs`**: suporte a `repetirMeses` em `AddReceitaAsync`, `GetReceitaAsync`, `atualizarFuturas` em `UpdateReceitaAsync` e `excluirFuturas` em `DeleteReceitaAsync`, preservando `NotificarAlteracaoDados()` e o merge em lote de `ApplySyncPackageAsync`.
- **`ManyControl/ViewModels/MainViewModel.cs` e `ManyControl/MainPage.xaml`**: controles de repetição no formulário de nova receita, diálogos de edição/exclusão em grupo para receitas, banner condicional de alertas de vencimento e destaque visual de atraso/vencimento próximo nos cards de despesa (calculados em memória sem consultas extras ao SQLite).
- **`ManyControl/ViewModels/ExtratoViewModel.cs` e `ManyControl/Views/ExtratoPage.xaml`**: propriedades derivadas de vencimento em `TransacaoItemViewModel`, filtro rápido `Atrasadas` combinado com a busca por descrição, e diálogos de edição/exclusão em grupo para receitas.
- **Performance e Compatibilidade**: zero novas consultas SQLite na abertura/troca de abas, preservação do cache `DataVersion`, atualização incremental em memória no Extrato, manutenção do isolamento `#if DEBUG` e total compatibilidade do `SyncPackage` JSON com o ManyControl Web.
