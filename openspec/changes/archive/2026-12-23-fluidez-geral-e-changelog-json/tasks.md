# Tasks

## 1. Preparação da Branch de Trabalho

- [x] 1.1 Verificar o estado de `develop` e `main` e criar a branch `perf/fluidez-e-changelog-json` a partir de `develop`, confirmando com `git branch --show-current` que o trabalho não está em `main` ou `develop`

## 2. Banco SQLite e Camada de Dados (`DatabaseService` e `FinanceService`)

- [x] 2.1 Otimizar `ManyControl/Services/DatabaseService.cs` com `PRAGMA user_version` para executar `ALTER TABLE`, criação de índices e deduplicação inicial apenas quando `user_version < 1`, verificando que bancos novos e existentes preservam WAL, índices `(Data, DeletedAt)` e categorias padrão
- [x] 2.2 Adicionar controle `DataVersion` thread-safe em `ManyControl/Services/FinanceService.cs` (incrementado em todas as operações de escrita), remover `.Include(Categoria)` de `GetReceitasPorMesAsync` e `GetDespesasPorMesAsync` e otimizar `ApplySyncPackageAsync` com carregamento em lote (`ToDictionaryAsync`), verificando que todas as regras de *Last-Write-Wins* e remapeamento de categorias continuam preservadas

## 3. Fluidez das Telas Início e Extrato (`MainPage` e `ExtratoPage`)

- [x] 3.1 Otimizar `ManyControl/ViewModels/MainViewModel.cs` e `ManyControl/MainPage.xaml` com cache de recarga por `DataVersion` + mês em `CarregarDadosAsync`, sincronização leve de tema no `OnAppearing`, remoção de propriedades não utilizadas (`Saldo`, `TotalReceitas`, `TotalDespesas`, `TotalCategorias`) e substituição de `RelativeSource AncestorType` por `x:Reference`, verificando que o limite `Take(6)` e o cálculo do balanço permanecem intactos
- [x] 3.2 Otimizar `ManyControl/ViewModels/ExtratoViewModel.cs` e `ManyControl/Views/ExtratoPage.xaml` com cache de recarga por `DataVersion` + mês em `CarregarMesAsync`, atualização incremental em memória ao alternar pagamento/recebimento (sem recriar todos os cartões do mês), sincronização leve de tema no `OnAppearing` e substituição de `RelativeSource AncestorType` por `x:Reference` nos cartões

## 4. Refatoração do Changelog para JSON e Otimização da Aba Sincronia

- [x] 4.1 Criar `ManyControl/Resources/Raw/changelog.json` com o histórico atual de versões e refatorar `ManyControl/Services/ChangelogService.cs` para ler e cachear o JSON embutido offline com fallback seguro, verificando que o JSON é válido (`ConvertFrom-Json`) e contém todas as versões atuais
- [x] 4.2 Otimizar `ManyControl/ViewModels/ConfiguracoesViewModel.cs` e `ManyControl/Views/ConfiguracoesPage.xaml.cs` com carregamento preguiçoso (`lazy load`) de `HistoricoVersoes` apenas ao abrir o modal, busca assíncrona não-bloqueante de `ConnectedEmail`, sincronização de tema no `OnAppearing` e remoção do método duplicado `FormatarNotasAtualizacao`, verificando a abertura da aba Sincronia sem pré-renderizar o modal fechado

## 5. Atualização dos Ícones e Logo Oficial (Android e Windows)

- [x] 5.1 Gerar a partir da arte oficial limpa os arquivos `ManyControl/Resources/AppIcon/appicon.png` (`512x512`), `ManyControl/appicon.ico` (multi-resolução `16` a `256px`) e `ManyControl/Resources/Images/app_logo.png` (`512x512`), ajustar `<MauiIcon>` em `ManyControl/ManyControl.csproj` para o ícone adaptativo Android/Windows e validar visualmente os arquivos gerados e a compilação completa em `Debug` com `dotnet build ManyControl/ManyControl.csproj -c Debug -f net10.0-windows10.0.19041.0` sem erros ou avisos

## Workflow follow-up

- Testar em modo `Debug` a abertura do app, o novo ícone/logo no PC e no celular, a troca instantânea entre as 3 abas, o pagamento/edição no Extrato, a importação de backup e o modal de Histórico de Versões.
- Arquivar a mudança com `/openspec-archive-change` após aprovação do usuário.
- Solicitar autorização explícita do usuário antes de qualquer `git commit`, `git merge` ou `git push`.
