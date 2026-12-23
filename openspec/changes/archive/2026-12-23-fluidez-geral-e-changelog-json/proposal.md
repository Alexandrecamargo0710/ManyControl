# Proposal

## Why

O ManyControl apresenta gargalos de fluidez na abertura do aplicativo, na troca entre as três abas (`Início`, `Extrato` e `Sincronia`), ao marcar despesas/receitas no Extrato e ao sincronizar ou importar backups maiores. Além disso, o histórico de versões está embutido em quase 300 linhas de código C# (`ChangelogService.cs`), pré-renderiza o modal completo de histórico mesmo quando fechado, e os arquivos atuais do ícone/logo do aplicativo apresentam artefatos visuais que cortam a palavra "ManyControl" no PC e no celular. Esta mudança resolve esses pontos sem alterar nenhuma regra de negócio nem o comportamento funcional atual do aplicativo.

## What Changes

- **Troca de abas instantânea com controle de versão de dados (`DataVersion`)**: evitar recargas no SQLite e reconstrução dos cartões nas telas `Início` e `Extrato` quando nenhum lançamento mudou desde a última visita à aba, além de não bloquear a aba `Sincronia` aguardando consulta de e-mail na rede.
- **Inicialização rápida do SQLite (`PRAGMA user_version`)**: executar verificações de colunas, criação de índices e deduplicação inicial apenas quando o banco for criado ou precisar evoluir de versão, eliminando dezenas de comandos e exceções repetidas a cada abertura do app.
- **Consultas mensais e interações mais leves**: remover `JOIN`s desnecessários com `Categoria` nas listagens mensais de `FinanceService`, atualizar o status de pagamento/recebimento no Extrato em memória (sem reconstruir todos os cartões do mês) e substituir buscas `RelativeSource AncestorType` por referência direta (`x:Reference`) nos templates de `ExtratoPage.xaml` e `MainPage.xaml`.
- **Histórico de versões sob demanda + `changelog.json`**: mover os dados estáticos das versões de `ChangelogService.cs` para `ManyControl/Resources/Raw/changelog.json` (100% offline) e carregar `HistoricoVersoes` apenas quando o usuário abrir o modal de histórico.
- **Sincronização e importação em lote**: eliminar consultas `N+1` em `FinanceService.ApplySyncPackageAsync` carregando os registros existentes em dicionários por lote antes do merge *Last-Write-Wins*.
- **Limpeza e harmonia entre abas**: sincronizar o ícone do tema Claro/Escuro ao entrar em cada aba e remover código morto/duplicado em `MainViewModel` e `ConfiguracoesViewModel`.
- **Correção do ícone e logo oficial (Android e Windows)**: substituir os arquivos corrompidos (`appicon.png`, `appicon.ico` e `app_logo.png`) pela arte oficial limpa do ManyControl, ajustando o `<MauiIcon>` em `ManyControl.csproj` para exibição fiel tanto no celular (ícone adaptativo Android) quanto no PC (executável, barra de tarefas, instalador e cabeçalho interno das telas).

## Capabilities

### New Capabilities

### Modified Capabilities

## Impact

- **`ManyControl/Services/DatabaseService.cs`**: controle de versão de esquema com `PRAGMA user_version` para acelerar a inicialização do banco.
- **`ManyControl/Services/FinanceService.cs`**: contador `DataVersion` incrementado a cada mutação, remoção de `.Include(Categoria)` não exibido nas consultas mensais e carregamento em lote (`ToDictionaryAsync`) em `ApplySyncPackageAsync`.
- **`ManyControl/ViewModels/MainViewModel.cs` e `ManyControl/MainPage.xaml`**: cache por `DataVersion` + mês em `CarregarDadosAsync`, sincronização de tema no `OnAppearing`, remoção de propriedades/código morto e otimização de bindings dos cards.
- **`ManyControl/ViewModels/ExtratoViewModel.cs` e `ManyControl/Views/ExtratoPage.xaml`**: cache por `DataVersion` + mês em `CarregarMesAsync`, atualização incremental em memória ao alternar pagamento/recebimento, sincronização de tema e substituição de `RelativeSource` por `x:Reference`.
- **`ManyControl/Services/ChangelogService.cs`, `ManyControl/Resources/Raw/changelog.json`, `ManyControl/ViewModels/ConfiguracoesViewModel.cs` e `ManyControl/Views/ConfiguracoesPage.xaml`**: dados do histórico em JSON embutido, carregamento preguiçoso (`lazy load`) do modal de histórico, busca de e-mail Google sem travar `OnAppearing` e limpeza de código duplicado.
- **`ManyControl/Resources/AppIcon/appicon.png`, `ManyControl/appicon.ico`, `ManyControl/Resources/Images/app_logo.png` e `ManyControl/ManyControl.csproj`**: regeneração limpa dos ícones e logo oficial para Android, Windows e instalador (`installer.iss`).
- **Regras de Negócio e Sincronização**: nenhuma alteração no contrato JSON de `SyncPackage`, no isolamento `#if DEBUG` ou nas regras documentadas em `openspec/specs/` (`skip_specs: true`).
