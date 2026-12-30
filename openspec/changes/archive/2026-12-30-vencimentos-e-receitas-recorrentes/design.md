# Design

## Context

Consulte `proposal.md` para a motivação desta mudança. Atualmente, `Despesa` já possui `Guid? GrupoId`, `Vencimento` e fluxo completo de repetição/edição/exclusão em grupo em `FinanceService`, `MainViewModel` e `ExtratoViewModel`, enquanto `Receita` não possui `GrupoId`. As telas `MainPage` e `ExtratoPage` utilizam cache mensal em memória indexado por `(Ano, Mes)` com invalidação via `FinanceService.DataVersion`, `PRAGMA user_version = 1` em `DatabaseService`, *Compiled Bindings* (`x:DataType`) e `x:Reference` em `DataTemplate`.

Restrições obrigatórias:
- Manter 100% de compatibilidade do `SyncPackage` JSON (`Categorias`, `Receitas`, `Despesas`, `DeletedAt`, `UpdatedAt`, `GrupoId`) com o ManyControl Web e backups antigos.
- Preservar integralmente o isolamento `#if DEBUG` (`manycontrol-teste.db`, `manycontrol-teste.json`, `ManyControl-Teste`, `google-drive-token-teste`).
- Cumprir a diretriz de performance: zero consultas extras ao SQLite para calcular alertas de vencimento, `PRAGMA user_version` para migração única, `NotificarAlteracaoDados()` em todas as mutações e atualização incremental em memória no Extrato.

## Goals / Non-Goals

**Goals:**
- Evoluir `Receita` com `Guid? GrupoId` e migração controlada via `PRAGMA user_version = 2` sem impactar o tempo de inicialização do app.
- Replicar integralmente em receitas o fluxo de repetição mensal (2 a 120 meses), edição inteligente e exclusão lógica inteligente já validado em despesas.
- Classificar e destacar visualmente despesas atrasadas e vencendo em breve (até 3 dias) em `MainPage` e `ExtratoPage` com custo computacional desprezível (O(N) em memória sobre as despesas do mês já carregadas).
- Adicionar o filtro rápido `Atrasadas` no Extrato integrado à pesquisa instantânea e à atualização incremental in-place.

**Non-Goals:**
- Notificações push/locais em segundo plano do sistema operacional (Android/Windows) para vencimentos — fica fora desta entrega para manter zero overhead de serviços de background.
- Alterar o limite `Take(6)` das listas recentes na tela inicial ou os cálculos do Balanço do Mês.
- Criar tela separada de gestão de séries/grupos recorrentes.

## Decisions

### 1. Evolução de esquema de `Receita` com `PRAGMA user_version = 2`
- **Decisão**: Adicionar `public Guid? GrupoId { get; set; }` em `ManyControl/Models/Receita.cs` e subir `CurrentSchemaVersion` de `1` para `2` em `DatabaseService.cs`. Quando `userVersion < 2`, executar `ALTER TABLE Receitas ADD COLUMN GrupoId TEXT NULL` (via `TryExecuteAsync` idempotente) e atualizar `PRAGMA user_version = 2`.
- **Racional**: Bancos existentes (em `user_version = 1`) migram uma única vez na próxima abertura; bancos novos já nascem com a coluna via `EnsureCreatedAsync`. Em todas as aberturas seguintes (`user_version == 2`), zero comandos `ALTER TABLE` são executados.
- **Compatibilidade SyncPackage**: Como `GrupoId` é `Guid?` (nulo por padrão), backups JSON antigos e o ManyControl Web continuam desserializando sem erro, e `context.Entry(existing).CurrentValues.SetValues(receita)` em `ApplySyncPackageAsync` já sincroniza automaticamente a nova propriedade sem consultas extras.
- **Alternativas consideradas**: Criar tabela separada de `Recorrencias` → descartada por quebrar a simetria com `Despesa.GrupoId`, aumentar complexidade do `SyncPackage` e introduzir `JOIN`s desnecessários.

### 2. Operações em grupo de `Receita` no `FinanceService`
- **Decisão**:
  - Estender `AddReceitaAsync(..., int repetirMeses = 1)` para gerar `Guid? grupoId = repetirMeses > 1 ? Guid.NewGuid() : null`, iterar `i = 0..repetirMeses-1` avançando `data.AddMonths(i)`, marcando `Recebida = i == 0 && recebida` (ou `false` para `i > 0`), e salvar tudo em um único `SaveChangesAsync()` + `NotificarAlteracaoDados()`.
  - Adicionar `GetReceitaAsync(Guid id)` com `.AsNoTracking()` para checar `GrupoId` antes da edição/exclusão.
  - Estender `UpdateReceitaAsync(..., bool atualizarFuturas = false)` e `DeleteReceitaAsync(Guid id, bool excluirFuturas = false)` espelhando exatamente `UpdateDespesaAsync` e `DeleteDespesaAsync` (`r.GrupoId == receita.GrupoId && r.Data > receita.Data && r.Id != receita.Id && r.DeletedAt == null`), com um único `SaveChangesAsync()` + `NotificarAlteracaoDados()`.
- **Racional**: Consistência total de UX e código entre receitas e despesas, com apenas 1 transação SQLite por operação e zero `N+1`.

### 3. Classificação de Vencimentos 100% em Memória (Zero Consultas Extras)
- **Decisão**:
  - Centralizar a regra pura de urgência (sem estado nem acesso a banco):
    - Se `Paga` ou `!Vencimento.HasValue` → Normal.
    - Se `Vencimento.Value.Date < hoje` → **Atrasada**.
    - Se `Vencimento.Value.Date == hoje` → **Vence hoje** (Vencendo em breve).
    - Se `Vencimento.Value.Date <= hoje.AddDays(3)` → **Vence em Xd** (Vencendo em breve).
  - Em `Despesa` (ou propriedades `[NotMapped]` / `DespesaItem` leve) e em `TransacaoItemViewModel`:
    - Na `MainPage`, como `DespesasRecentes` faz binding direto em `models:Despesa` (`x:DataType="models:Despesa"`), expor propriedades `[NotMapped]` somente leitura calculadas a partir de `Paga` e `Vencimento` (`IsAtrasada`, `IsVencendoEmBreve`, `HasAlertaVencimento`, `AlertaVencimentoTexto`, `AlertaVencimentoCor`, `AlertaVencimentoFundo`). Como `[NotMapped]` não entra no SQLite nem precisa ser serializado (usar `[JsonIgnore]`), mantém `SyncPackage` limpo e evita criar um wrapper extra na `MainPage`!
    - Em `MainViewModel.MainMesCache`, armazenar também `QuantidadeAtrasadasMes`, `ValorAtrasadasMes`, `QuantidadeVencendoEmBreveMes`, `ValorVencendoEmBreveMes` e `AlertaVencimentosTexto` (calculados na mesma varredura única de `despesasDoMes`), exibindo o banner condicional no Início somente quando `HasAlertaVencimentos == true`.
    - Em `TransacaoItemViewModel` (`ExtratoViewModel`), expor `IsAtrasada`, `IsVencendoEmBreve`, `HasAlertaVencimento`, `AlertaVencimentoTexto`, `AlertaVencimentoCor` e `AlertaVencimentoFundo` com `[NotifyPropertyChangedFor(...)]` no campo `Paga`. Assim, ao marcar como paga ou reabrir no Extrato, o badge de atraso desaparece/reaparece instantaneamente na memória sem recarregar o banco.
- **Alternativas consideradas**:
  - Nova consulta SQLite dedicada para despesas atrasadas de todos os meses → descartada por adicionar uma consulta extra sem índice específico em `Vencimento` a cada carga da tela e por divergir do escopo mensal já exibido em todos os cards do Início e Extrato.

### 4. Filtro Rápido `Atrasadas` no Extrato
- **Decisão**: Adicionar `IsFiltroAtrasadas` em `ExtratoViewModel`, incluir `"Atrasadas" => item.IsDespesa && item.IsAtrasada` em `EstaVisivelNoFiltro`, atualizar `AlternarStatusPagamentoAsync` para reaplicar filtros também quando `FiltroTipo == "Atrasadas"` (além de `"Pendentes"` e `"Pagas"`), e adicionar o botão `Atrasadas` no `FlexLayout` de filtros rápidos da `ExtratoPage.xaml`.
- **Racional**: Reaproveita integralmente `SincronizarTransacoesInPlace` e o debounce de 50ms da pesquisa por descrição, mantendo zero reconstruções desnecessárias da `CollectionView`.

### 5. Invalidação de Cache na Virada do Dia
- **Decisão**: Armazenar `DateTime _ultimaDataReferenciaHoje` no cache de `MainViewModel` e `ExtratoViewModel`. Se o app ficar aberto de um dia para o outro (`DateTime.Today != _ultimaDataReferenciaHoje`), invalidar `_cacheMeses` para recalcular os status de atraso/vencimento com a nova data atual.
- **Racional**: Evita que uma despesa que venceu à meia-noite fique exibida como "Vence hoje" em apps mantidos abertos por mais de um dia no Windows/Android.

## Risks / Trade-offs

- **[Mudança visual no Início e no Extrato]** → Mitigado pela revisão desta proposta/design antes de qualquer edição de código (Regra 6 do `AGENTS.md`). O banner de alertas no Início só aparece quando há contas atrasadas/vencendo em breve, mantendo o layout limpo nos demais casos.
- **[Propriedades `[NotMapped]` em `Despesa` serializadas no `SyncPackage` JSON]** → Mitigado anotando todas as propriedades calculadas de vencimento em `Despesa` com `[NotMapped]` (EF Core) e `[JsonIgnore]` (`System.Text.Json`), garantindo que o JSON exportado permaneça 100% idêntico ao contrato atual.
- **[Migração em bancos muito antigos com `user_version == 0`]** → Mitigado estruturando `DatabaseService` com blocos cumulativos (`if (userVersion < 1) { ... }` seguido de `if (userVersion < 2) { ... }`), garantindo que bancos em versão 0 ou 1 migrem com segurança para a versão 2.
