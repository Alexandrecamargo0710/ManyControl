# Design

## Context

O ManyControl possui três telas principais registradas como *singletons* no `MauiProgram` (`MainPage`, `ExtratoPage` e `ConfiguracoesPage`), alimentadas pelo `FinanceService` (SQLite via EF Core), `SyncService` e `ChangelogService`. Consulte `proposal.md` para a motivação desta mudança.

Restrições obrigatórias:
- Preservar integralmente todas as regras documentadas em `openspec/specs/` (cálculo de balanço mensal, limite `Take(6)` no Início, exclusão lógica `DeletedAt`, índice composto `(Data, DeletedAt)`, merge *Last-Write-Wins*, isolamento `#if DEBUG` e contrato JSON do `SyncPackage`).
- Manter 100% de compatibilidade com Windows (`net10.0-windows10.0.19041.0`) e Android (`net10.0-android`), incluindo funcionamento totalmente offline do changelog.

## Goals / Non-Goals

**Goals:**
- Tornar a troca entre abas praticamente instantânea (~0ms) quando não houve alteração de dados no banco.
- Reduzir o tempo de inicialização do banco SQLite eliminando comandos redundantes e exceções em toda abertura do app.
- Evitar reconstrução desnecessária de controles XAML ao alternar status de pagamento/recebimento no Extrato e ao abrir a aba Sincronia.
- Acelerar sincronização e importação de backups eliminando consultas `N+1` no SQLite.
- Separar dados de histórico de versões do código C# movendo-os para `Resources/Raw/changelog.json`.
- Corrigir o ícone e a logo oficial do ManyControl no Android, no Windows (executável e instalador) e no cabeçalho interno das telas, eliminando os defeitos visuais dos arquivos atuais.

**Non-Goals:**
- Alterar layout visual, cores, regras de cálculo ou fluxos de usuário existentes.
- Alterar o esquema de tabelas do SQLite ou o formato JSON do `SyncPackage`.
- Substituir o `ChangelogService` por chamadas online à API do GitHub Releases.

## Decisions

### 1. Controle de versão de dados (`DataVersion`) no `FinanceService`
- **Decisão**: Expor uma propriedade `public long DataVersion => Interlocked.Read(ref _dataVersion);` em `FinanceService`, incrementada via `Interlocked.Increment(ref _dataVersion)` em toda operação que altera dados (`AddReceitaAsync`, `UpdateReceitaAsync`, `MarcarReceitaComoRecebidaAsync`, `DeleteReceitaAsync`, `AddDespesaAsync`, `UpdateDespesaAsync`, `SetDespesaPagaAsync`, `DeleteDespesaAsync`, `ApplySyncPackageAsync`, `DeduplicateCategoriasAsync`, `ResetLocalDataAsync`).
- **Racional**: Em `MainViewModel.CarregarDadosAsync` e `ExtratoViewModel.CarregarMesAsync`, guardamos `_ultimaVersaoCarregada` e `_ultimoMesCarregado`. No `OnAppearing` (troca de aba), se ambos coincidirem, o método retorna imediatamente sem consultar o SQLite nem recriar `ObservableCollection`. Ao mudar de mês ou quando qualquer tela alterar um dado, o `DataVersion` diverge e a recarga acontece uma única vez.
- **Alternativas consideradas**:
  - *Mensageria (`WeakReferenceMessenger`) por entidade*: mais complexo e propenso a dessincronizar em cenários de `ApplySyncPackageAsync` / `ResetLocalDataAsync` / parcelas futuras (`GrupoId`). Um contador monotônico central no `FinanceService` é simples, thread-safe e garante consistência total.

### 2. Inicialização rápida do SQLite com `PRAGMA user_version`
- **Decisão**: Em `DatabaseService.InitializeInternalAsync`, após `EnsureCreatedAsync` e `PRAGMA journal_mode = WAL; PRAGMA synchronous = NORMAL;`, consultar `PRAGMA user_version`. Quando `user_version < 1`, executar `EnsureDeletedAtColumnsAsync`, `EnsureDespesaPagamentoColumnsAsync`, criação dos índices compostos `(Data, DeletedAt)`, seed das categorias padrão (se vazio), `DeduplicateCategoriasAsync` e por fim gravar `PRAGMA user_version = 1`. Quando `user_version >= 1`, apenas garantir que haja categorias caso o banco tenha sido zerado externamente — pulando os 7 `ALTER TABLE` com exceção e a deduplicação desnecessária.
- **Racional**: Mantém 100% de compatibilidade com bancos antigos de usuários existentes (que começam com `user_version == 0` e passam pela verificação uma última vez) e torna todas as aberturas seguintes praticamente imediatas.

### 3. Remoção de `.Include(Categoria)` nas consultas mensais + atualização incremental no Extrato
- **Decisão**:
  - Remover `.Include(r => r.Categoria)` e `.Include(d => d.Categoria)` de `GetReceitasPorMesAsync` e `GetDespesasPorMesAsync` (nenhuma das duas telas exibe `Categoria`).
  - Em `ExtratoViewModel`, ao alternar `Paga` (despesa) ou `Recebida` (receita), atualizar o próprio `TransacaoItemViewModel` (`Paga`/`Recebida` + propriedades derivadas de badge/cor), recalcular os totais dos cards a partir de `_todasTransacoesMes`, reaplicar `AplicarFiltros()` e atualizar `_ultimaVersaoCarregada = _financeService.DataVersion` — sem recarregar o mês inteiro nem reconstruir os 36+ cartões da lista.
  - Em `ExtratoPage.xaml` e `MainPage.xaml`, dar `x:Name` à `ContentPage` (`ExtratoPageRoot` / `MainPageRoot`) e trocar os bindings `Source={RelativeSource AncestorType=...}` dentro dos `DataTemplate` por `Source={x:Reference ...}, Path=BindingContext.<Command>`.
- **Racional**: Menos trabalho no SQLite, zero reconstrução da lista ao dar baixa em contas no Extrato e remoção de dezenas/centenas de varreduras na árvore visual ao montar os cartões.

### 4. `ChangelogService` lendo `Resources/Raw/changelog.json` + Lazy Load do modal de Histórico
- **Decisão**:
  - Mover a lista de versões para `ManyControl/Resources/Raw/changelog.json` (já incluído automaticamente como `MauiAsset` no `ManyControl.csproj`).
  - Em `ChangelogService`, carregar e desserializar o JSON uma única vez em cache (com fallback seguro caso o asset falhe), fornecendo `GetVersaoAtual()` e `GetHistorico()`.
  - Em `ConfiguracoesViewModel`, iniciar `HistoricoVersoes` vazio (`[]`) e populá-lo sob demanda apenas na primeira vez que `AbrirHistorico()` for acionado. Em `AtualizarStatusAsync`, disparar a busca de `ConnectedEmail` em segundo plano sem travar o `OnAppearing`.
- **Racional**: Elimina ~150+ elementos XAML pré-montados do modal fechado na abertura da aba Sincronia e tira ~250 linhas de texto estático de dentro do C#, mantendo funcionamento 100% offline.

### 5. Merge em lote em `FinanceService.ApplySyncPackageAsync`
- **Decisão**: Carregar `Categorias`, `Receitas` e `Despesas` existentes no banco em dicionários em memória (`ToDictionaryAsync`) antes dos laços `foreach`, preservando exatamente a regra *Last-Write-Wins* (`UpdatedAt > existing.UpdatedAt`), deduplicação por `(Nome, Tipo)` para categorias e remapeamento de `CategoriaId`.
- **Racional**: Reduz `O(N)` consultas individuais ao SQLite para 3 consultas fixas, acelerando drasticamente restauração de backups e sincronização com o Google Drive.

### 6. Sincronização do ícone de tema entre abas e limpeza de código morto
- **Decisão**: Expor `SincronizarTema()` leve (lê `Application.Current?.UserAppTheme`) chamado no `OnAppearing` de cada página para manter o ícone Sol/Lua sempre coerente ao trocar de aba. Remover `FormatarNotasAtualizacao` duplicado em `ConfiguracoesViewModel` e propriedades não utilizadas em `MainViewModel` (`Saldo`, `TotalReceitas`, `TotalDespesas`, `TotalCategorias`).

### 7. Regeneração limpa dos ícones e logo oficial (Android e Windows)
- **Decisão**: Recortar com precisão a arte oficial do ícone (removendo o fundo cinza de apresentação e a sombra externa, preservando os cantos arredondados com transparência alfa) para gerar:
  - `ManyControl/Resources/AppIcon/appicon.png` (`512x512` PNG limpo) com configuração adequada de `<MauiIcon>` em `ManyControl.csproj` (fundo coerente com a paleta azul-esverdeada em vez de `#111827`, garantindo que a máscara adaptativa do Android não corte a palavra "ManyControl" nem exiba borda escura);
  - `ManyControl/appicon.ico` multi-resolução (`16x16`, `32x32`, `48x48`, `64x64`, `128x128`, `256x256`) consumido por `<ApplicationIcon>` no Windows e por `installer.iss`;
  - `ManyControl/Resources/Images/app_logo.png` (`512x512` PNG transparente) exibido no cabeçalho das 3 abas do app.
- **Racional**: Os arquivos atuais `appicon.png` e `app_logo.png` possuem faixas que cortam a tipografia "ManyControl". Gerar todos os alvos a partir da mesma arte oficial limpa garante consistência visual entre celular, PC, instalador e interface interna.

## Risks / Trade-offs

- **[Cache por `DataVersion` desatualizado caso alguma mutação esqueça de incrementar `_dataVersion`]** → Mitigado centralizando o incremento em um único método `NotificarAlteracaoDados()` chamado antes do retorno de todo método de escrita em `FinanceService`.
- **[Leitura de `changelog.json` no construtor de `ConfiguracoesViewModel` em ambiente MAUI]** → Mitigado lendo o `MauiAsset` de forma segura com cache interno e fallback mínimo em caso de erro de leitura, evitando qualquer exceção na inicialização da tela.
- **[`x:Reference` com Compiled Bindings (`x:DataType`)]** → Mitigado validando explicitamente a compilação XAML (`dotnet build`) com `0 Warning(s)` e `0 Error(s)` em Windows `Debug`.
