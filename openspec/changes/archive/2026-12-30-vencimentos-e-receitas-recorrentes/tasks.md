# Tasks

## 1. Modelo, Banco SQLite (`user_version = 2`) e Serviço Financeiro

- [x] 1.1 Adicionar `public Guid? GrupoId { get; set; }` em `ManyControl/Models/Receita.cs` e adicionar propriedades calculadas de urgência de vencimento (`IsAtrasada`, `IsVencendoEmBreve`, `HasAlertaVencimento`, `AlertaVencimentoTexto`, `AlertaVencimentoCor`, `AlertaVencimentoFundo`) em `ManyControl/Models/Despesa.cs` anotadas com `[NotMapped]` e `[JsonIgnore]`, verificando que o JSON de `SyncPackage` não inclui propriedades calculadas extras.
- [x] 1.2 Evoluir `ManyControl/Services/DatabaseService.cs` subindo `CurrentSchemaVersion` de `1` para `2` com migração cumulativa (`userVersion < 1` e `userVersion < 2` executando `ALTER TABLE Receitas ADD COLUMN GrupoId TEXT NULL` via `TryExecuteAsync`), verificando compilação limpa e que bancos existentes migram apenas uma vez.
- [x] 1.3 Estender `ManyControl/Services/FinanceService.cs` com `repetirMeses` em `AddReceitaAsync`, `GetReceitaAsync(Guid id)` com `.AsNoTracking()`, `atualizarFuturas` em `UpdateReceitaAsync` e `excluirFuturas` em `DeleteReceitaAsync` (todas chamando `NotificarAlteracaoDados()` em transação única sem `N+1`), verificando compilação sem warnings.

## 2. Tela Inicial (`MainViewModel` e `MainPage.xaml`)

- [x] 2.1 Adicionar em `ManyControl/ViewModels/MainViewModel.cs` as propriedades de repetição de receita (`ReceitaRecorrente`, `ReceitaRepetirMeses`), a atualização de `SalvarReceitaAsync` e `LimparFormularioReceita`, e os diálogos de edição/exclusão em grupo ("Apenas a esta" / "Também às futuras" e "Apenas esta" / "Todas as futuras") para receitas com `GrupoId`, verificando o fluxo completo na tela Início.
- [x] 2.2 Calcular em `MainViewModel.CarregarDadosAsync` (na mesma varredura única de `despesasDoMes`, sem consultas extras ao SQLite) o resumo de despesas atrasadas e vencendo em breve do mês selecionado, armazenando no `MainMesCache` e invalidando o cache na virada do dia (`DateTime.Today`), verificando que a troca de abas continua sem consultas redundantes.
- [x] 2.3 Atualizar `ManyControl/MainPage.xaml` mantendo *Compiled Bindings* (`x:DataType`) e `x:Reference`: incluir o switch/stepper de repetição no formulário "Adicionar receita", o banner condicional de alertas de vencimento logo abaixo dos cards de resumo financeiro e o badge de atraso/vencimento próximo nos cards de `DespesasRecentes`, verificando layout limpo em Tema Claro e Tema Escuro.

## 3. Tela de Extrato (`ExtratoViewModel` e `ExtratoPage.xaml`)

- [x] 3.1 Estender `TransacaoItemViewModel` em `ManyControl/ViewModels/ExtratoViewModel.cs` com propriedades derivadas de atraso e vencimento próximo vinculadas a `[NotifyPropertyChangedFor]` em `Paga`, e adicionar o filtro rápido `Atrasadas` (`IsFiltroAtrasadas`) em `MudarFiltro`, `EstaVisivelNoFiltro` e `AlternarStatusPagamentoAsync` (com invalidação de cache na virada do dia), verificando atualização incremental em memória sem recarregar o banco.
- [x] 3.2 Adicionar em `ExtratoViewModel` os diálogos de edição/exclusão inteligente em grupo para receitas com `GrupoId` em `SalvarEdicaoModalAsync` e `ExcluirTransacaoAsync`, verificando comportamento idêntico ao de despesas.
- [x] 3.3 Atualizar `ManyControl/Views/ExtratoPage.xaml` adicionando o botão de filtro rápido `Atrasadas` no `FlexLayout` e o badge visual de atraso/vencimento próximo nos cards de despesa usando *Compiled Bindings* e `x:Reference`, verificando combinação com a pesquisa instantânea por descrição em Tema Claro e Tema Escuro.

## 4. Validação Integrada e Performance

- [x] 4.1 Compilar o projeto em `Debug` para Windows (`dotnet build ManyControl/ManyControl.csproj -f net10.0-windows10.0.19041.0`) e validar que termina com `0 Error(s)` e `0 Warning(s)` de XAML/C#.
- [x] 4.2 Executar `openspec validate vencimentos-e-receitas-recorrentes --strict` e revisar a lista de performance (`PRAGMA user_version = 2`, `DataVersion`, ausência de `N+1` e `.Include()` desnecessários, preservação do isolamento `#if DEBUG` e compatibilidade do `SyncPackage` JSON).
