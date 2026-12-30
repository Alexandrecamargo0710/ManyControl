# Atualizacao e Configuracoes Specification

## Purpose
Define a verificação automática e manual de atualizações via GitHub Releases para Windows e Android, a instalação assistida, a personalização de tema Claro/Escuro e a exibição do histórico de versões.

## Requirements

### Requirement: Verificação e Instalação de Atualizações In-App
O sistema SHALL consultar o endpoint `releases/latest` do repositório oficial no GitHub (tanto manualmente nas configurações quanto automaticamente de forma silenciosa na abertura do aplicativo), comparar a tag remota com `AppInfo.Current.Version` e selecionar o instalador compatível com a plataforma atual (`.exe` no Windows e `.apk` no Android).

#### Scenario: Verificação automática silenciosa ao iniciar o app
- **WHEN** o aplicativo inicia
- **THEN** o sistema verifica em segundo plano se existe uma versão mais recente no GitHub Releases, exibe confirmação de download apenas se houver atualização disponível com instalador compatível e ignora falhas de rede silenciosamente caso esteja offline

#### Scenario: Atualização aceita no Windows
- **WHEN** uma versão superior com asset `.exe` é detectada e o usuário confirma a atualização no Windows
- **THEN** o sistema baixa o instalador reportando progresso, inicia o processo com `/VERYSILENT /NORESTART /CLOSEAPPLICATIONS` e encerra a instância atual do aplicativo

#### Scenario: Atualização aceita no Android
- **WHEN** uma versão superior com asset `.apk` é detectada e o usuário confirma a atualização no Android
- **THEN** o sistema baixa o pacote `.apk`, solicita permissão de fontes desconhecidas (`ActionManageUnknownAppSources`) caso ainda não concedida, ou abre o instalador do sistema via `FileProvider` com permissão de leitura do URI

### Requirement: Persistência de Tema Visual e Histórico de Versões
O sistema SHALL permitir alternar entre Tema Escuro (padrão) e Tema Claro salvando a preferência em `app_theme`, além de exibir as notas da versão atual e o histórico completo de lançamentos do aplicativo (com fallback seguro caso o histórico esteja indisponível).

#### Scenario: Troca e restauração de tema
- **WHEN** o usuário alterna o tema para Claro ou Escuro e reinicia o aplicativo
- **THEN** `UserAppTheme` é aplicado imediatamente e restaurado a partir de `Preferences` na inicialização seguinte
