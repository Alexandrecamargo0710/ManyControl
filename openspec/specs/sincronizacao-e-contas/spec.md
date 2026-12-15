# Sincronizacao e Contas Specification

## Purpose
Define a inicialização do banco SQLite local, a sincronização bidirecional via Google Drive e backup JSON manual, a autenticação OAuth com seleção de conta, a troca segura de conta Google e o isolamento entre ambientes de Debug e Produção.

## Requirements

### Requirement: Inicialização do SQLite em Modo WAL e Categorias Padrão
Na inicialização do banco local, o sistema SHALL ativar `PRAGMA journal_mode = WAL` e `PRAGMA synchronous = NORMAL`, garantir os índices compostos `(Data, DeletedAt)` em `Receitas` e `Despesas`, e semear as 8 categorias padrão (`Salário`, `Freelance`, `Investimentos`, `Alimentação`, `Transporte`, `Moradia`, `Saúde`, `Assinaturas`) quando a tabela `Categorias` estiver vazia.

#### Scenario: Criação inicial ou reset do banco local
- **WHEN** o banco SQLite é inicializado vazio ou limpo após desconexão de conta
- **THEN** o sistema cria as 8 categorias padrão com IDs determinísticos e mantém o modo `WAL` e os índices compostos ativos

### Requirement: Autenticação OAuth Google com Escolha Obrigatória de Conta
Ao iniciar o login com o Google Drive, o sistema MUST forçar `prompt=select_account consent` na URL de autorização tanto no Windows (via receptor HTTP local em `127.0.0.1` com porta dinâmica) quanto no Android (via `WebAuthenticator`), garantindo que o navegador sempre permita selecionar qual conta Google vincular.

#### Scenario: Novo login após desconectar conta anterior
- **WHEN** o usuário aciona a conexão com o Google Drive
- **THEN** o navegador abre a tela de seleção de contas do Google em vez de reutilizar silenciosamente a sessão anterior, e logo após autenticar executa a primeira sincronização

### Requirement: Mesclagem Bidirecional Last-Write-Wins e Auto-Sync na Abertura
Antes de aplicar qualquer pacote externo, o sistema MUST salvar um backup local automático em `sync/backups/`. A mesclagem SHALL resolver conflitos por ID pelo maior `UpdatedAt` (incluindo exclusões lógicas `DeletedAt`) e MUST deduplicar categorias ativas com mesmo `(Nome, Tipo)`. Ao abrir o app com o Google Drive conectado, o sistema SHALL disparar uma sincronização silenciosa em segundo plano.

#### Scenario: Sincronização automática silenciosa ao abrir o app
- **WHEN** o aplicativo é aberto com uma conta Google conectada
- **THEN** o sistema executa uma sincronização automática em segundo plano após o carregamento inicial e atualiza os dados na tela em caso de sucesso, sem exibir alertas de erro caso o dispositivo esteja offline

#### Scenario: Mesclagem entre dispositivos com alterações concorrentes
- **WHEN** o usuário executa a sincronização com o Google Drive conectado e há arquivo remoto disponível
- **THEN** o sistema salva um backup local prévio, mescla os registros remotos com o SQLite local preservando o maior `UpdatedAt`, deduplica categorias equivalentes e reenvia o pacote consolidado ao Drive somente se houver diferença de contagem ou versão

#### Scenario: Exportação de cópia oculta e visível no Google Drive
- **WHEN** um pacote consolidado é enviado ao Google Drive
- **THEN** o sistema atualiza o arquivo no `appDataFolder` e também mantém uma cópia visível na pasta do aplicativo no Drive do usuário

### Requirement: Exportação e Importação Manual de Backup Físico JSON
O sistema SHALL permitir exportar manualmente um pacote `.json` completo dos dados locais (copiando um arquivo datado `manycontrol-backup-yyyy-MM-dd-HHmm.json` para a pasta `Downloads` quando disponível) e importar manualmente um arquivo `.json` selecionado pelo usuário.

#### Scenario: Exportação manual de backup local
- **WHEN** o usuário aciona a exportação manual de backup nas configurações
- **THEN** o sistema gera o pacote JSON atualizado, salva uma cópia datada na pasta `Downloads` (destacando-a no Explorer no Windows quando aplicável) e exibe confirmação com o caminho salvo

#### Scenario: Restauração manual via arquivo JSON
- **WHEN** o usuário seleciona um arquivo `.json` válido na importação manual
- **THEN** o sistema gera um backup automático do banco atual antes da importação e mescla os registros do arquivo selecionado no SQLite local

### Requirement: Troca Dinâmica e Segura de Conta Google
Ao solicitar a desconexão da conta Google, o sistema MUST executar primeiro uma sincronização final com o Google Drive. O sistema SHALL limpar os dados locais e remover o vínculo da conta somente se essa sincronização prévia concluir com sucesso.

#### Scenario: Desconexão bloqueada por falha de sincronização
- **WHEN** o usuário confirma "Salvar e Desconectar", mas a sincronização final falha (ex: falta de conexão ou erro de rede)
- **THEN** o sistema aborta a desconexão, mantém o token da conta Google conectado e preserva integralmente os dados locais no SQLite

#### Scenario: Desconexão concluída com limpeza local
- **WHEN** o usuário confirma "Salvar e Desconectar" e a sincronização final com o Google Drive tem sucesso
- **THEN** o sistema remove a pasta de token OAuth local, reseta os metadados de sincronização, limpa as tabelas locais do SQLite e recria apenas as categorias padrão para receber outra conta sem mesclar dados

### Requirement: Isolamento Estrito entre Debug e Release
Em compilações `#if DEBUG`, o sistema MUST isolar banco de dados, pasta de token OAuth, arquivo JSON local e pasta do Google Drive dos artefatos de produção (`Release`).

#### Scenario: Execução em modo Debug
- **WHEN** o aplicativo é compilado e executado em configuração `Debug`
- **THEN** o sistema utiliza `manycontrol-teste.db`, `google-drive-token-teste`, `manycontrol-teste.json` e a pasta `ManyControl-Teste` no Drive, sem tocar em `manycontrol-sync.db`, `google-drive-token`, `manycontrol-sync.json` ou na pasta `ManyControl` de produção
