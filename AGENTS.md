# Diretrizes Obrigatórias do Projeto — ManyControl

Estas regras estão sempre ativas em todas as conversas deste repositório, inclusive em pedidos rápidos fora do fluxo explícito do OpenSpec.

## 1. Guardião Automático das Especificações (`openspec/specs/`)

Antes de editar qualquer lógica C# ou comportamento XAML que envolva regras de negócio, cálculos, banco SQLite, autenticação, sincronização ou atualizações, **leia obrigatoriamente** a especificação oficial correspondente em `openspec/specs/` (considere sempre todos os arquivos presentes nessa pasta, mesmo que novas specs sejam adicionadas):

- `openspec/specs/despesas-e-parcelas/spec.md` — Cadastro avulso/repetido (`GrupoId`), status de pagamento, alertas de vencimento, edição inteligente e exclusão lógica (*tombstone*).
- `openspec/specs/receitas-e-balanco/spec.md` — Receitas avulsas/repetidas, recebidas vs. a receber, cálculo do Balanço do Mês, consultas por intervalo indexado, limite `Take(6)` no Início, pesquisa, resumo por categoria e filtros do Extrato.
- `openspec/specs/categorias-personalizadas/spec.md` — Seleção opcional de categoria nos lançamentos e gerenciamento (criação, renomeação e exclusão lógica com validação de duplicidade).
- `openspec/specs/sincronizacao-e-contas/spec.md` — SQLite `WAL` + categorias padrão, OAuth Google (`prompt=select_account consent`), merge *Last-Write-Wins*, backups locais, desconexão segura e isolamento `Debug`/`Release`.
- `openspec/specs/atualizacao-e-configuracoes/spec.md` — Auto-update via GitHub Releases (`.exe` / `.apk`), persistência de tema Claro/Escuro e histórico de versões (`changelog.json`).

## 2. Protocolo quando uma "Correção Pequena" Afetar uma Regra

Se o usuário pedir uma alteração rápida direto no chat (sem acionar o OpenSpec) e ela **conflitar, alterar ou invalidar** qualquer `Requirement` ou `Scenario` de `openspec/specs/`:

1. **PARE antes de editar o código.**
2. Explique de forma objetiva qual regra e arquivo de `openspec/specs/` seriam impactados.
3. Pergunte ao usuário como prefere seguir:
   - **(a)** Resolver o ajuste sem quebrar a regra atual;
   - **(b)** Aplicar a mudança e já atualizar a spec correspondente (rodando `openspec validate --specs --strict`); ou
   - **(c)** Abrir uma proposta estruturada pelo OpenSpec (`openspec-propose`).

## 2.1. Blindagem Contra Spec Drift (Regras Mortas ou Desatualizadas)

Para evitar que `openspec/specs/` ou o próprio `AGENTS.md` fiquem desatualizados em relação ao código real:

- **Conferência na Leitura (Dívida Pré-Existente):** Sempre que ler uma spec e o código correspondente para trabalhar em uma área, verifique se existe qualquer regra morta, nome obsoleto ou divergência já presente entre o código atual e a spec. Se encontrar, avise o usuário imediatamente antes de prosseguir.
- **Auditoria Obrigatória no Fechamento (Diff da Branch):** Antes de solicitar autorização para `git commit` ou `git merge`, compare o diff completo da branch (contra `develop` ou `main`, não apenas alterações não versionadas) com as specs de `openspec/specs/` relacionadas aos domínios alterados (e confira se alguma spec foi criada/removida para manter a Seção 1 atualizada), declarando explicitamente na resposta:
  - *"Auditoria de Specs: nenhum impacto encontrado"*, ou
  - A lista exata de arquivos/trechos de `openspec/specs/` (ou `AGENTS.md`) que precisam ser atualizados.
- **Specs Focadas em Comportamento:** Ao criar ou editar specs, priorize regras de negócio e contratos observáveis (chaves de `Preferences`, caminhos de isolamento `Debug`/`Release`, formatos de arquivo/sync), evitando citar nomes internos de classes ou métodos que possam mudar em refatorações.

## 3. Padrão de Branches e Fluxo Git (Modelo em 2 Trilhas)

Nenhum código novo deve ser desenvolvido diretamente em `main` ou `develop`. Antes de iniciar qualquer implementação, verifique a branch atual (`git branch --show-current`) e utilize uma branch de trabalho padronizada em minúsculas (`kebab-case`):

- **Prefixos obrigatórios:** `feat/<nome>`, `fix/<nome>` (ou `hotfix/<nome>`), `perf/<nome>`, `refactor/<nome>`, `docs/<nome>`, `chore/<nome>`.
- **Trilha Completa — Implementações Maiores e Features (`feat/*`, `perf/*`, `refactor/*`):**
  1. Garantir que a `develop` esteja atualizada com a `main`;
  2. Criar a branch de trabalho a partir da `develop`;
  3. Implementar e validar em modo `Debug`;
  4. Fazer merge na `develop` (branch de testes) para validar tudo funcionando junto;
  5. Quando aprovado para lançamento, fazer merge de `develop` → `main` e remover a branch temporária.
- **Trilha Rápida — Correções Urgentes Isoladas e Manutenção (`hotfix/*`, `fix/*`, `docs/*`, `chore/*`):**
  1. Criar a branch a partir da `main`;
  2. Validar e fazer merge na `main` (quando autorizado);
  3. **Sincronização obrigatória pós-merge (`main` → `develop`):** atualizar imediatamente a `develop` com a `main` para que a branch de testes nunca fique defasada, e remover a branch temporária.

## 4. Travas de Segurança e Versionamento

- **Commits, Merges e Releases:** Nunca execute `git commit`, `git merge`, `git tag`, `git push` ou exclusão de branches sem autorização explícita do usuário.
- **Isolamento `#if DEBUG`:** Nunca remova ou enfraqueça o isolamento entre `Debug` (`manycontrol-teste.db`, `google-drive-token-teste`, `manycontrol-teste.json`, `ManyControl-Teste`) e `Release`.
- **Repositório Público (Zero Dados Sensíveis):** Nunca inclua chaves de API, OAuth Client IDs/Secrets, tokens, arquivos `.keystore`/`.jks`, senhas de assinatura, e-mails pessoais, caminhos locais da máquina do usuário ou registros financeiros reais em arquivos versionados ou documentos de `openspec/`.

## 5. Protocolo de Publicação e Releases no GitHub

- **Tags Exclusivas na `main`:** Nunca crie tags de versão (`v*`) na `develop` ou em branches temporárias. A `develop` pode acumular várias alterações e features antes de um lançamento oficial.
- **Revisão Obrigatória Antes de Publicar (`develop` → `main`):** Quando o usuário pedir para mergear na `main` e publicar uma nova versão no GitHub Actions (`.github/workflows/release.yml`), **PARE antes de versionar, mergear ou criar tag** e apresente ao usuário para aprovação:
  1. **A tag/versão sugerida** (`vX.Y.Z`), calculada a partir da versão atual (`ManyControl/ManyControl.csproj` e última tag na `main`) e do conjunto de commits acumulados desde a última release;
  2. **Uma sugestão pronta de checklist das notas da atualização** (`Titulo` + lista de `Destaques` classificados em `Novidade`, `Melhoria` ou `Ajuste`) para inclusão em `ManyControl/Resources/Raw/changelog.json` (exibido na aba **Sincronia** do app).
- **Execução Pós-Aprovação:** Somente após o usuário aprovar a versão e as notas:
  1. Atualizar `<ApplicationDisplayVersion>` e `<ApplicationVersion>` em `ManyControl/ManyControl.csproj`;
  2. Atualizar `#define MyAppVersion` em `installer.iss`;
  3. Adicionar a nova entrada no topo de `ManyControl/Resources/Raw/changelog.json` marcando a versão nova como `"IsAtual": true` (e a anterior como `"IsAtual": false`);
  4. Fazer o merge na `main` (e manter `develop` sincronizada), criar a tag `vX.Y.Z` exclusivamente na `main` e executar `git push` (branch + tag) quando autorizado.

## 6. Proibição de Mudanças Visuais ou Comportamentais Sem Autorização Prévia

- **Nunca altere posição, layout ou comportamento por conta própria:** Mesmo ao corrigir um bug ou otimizar desempenho, **NUNCA** mova elementos de lugar na interface, não altere a hierarquia visual (ex.: tornar fixo algo que rolava com a tela) e não mude o comportamento esperado do aplicativo sem autorização explícita prévia do usuário.
- **Protocolo Obrigatório Antes de Editar:** Se uma solução exigir ou puder causar qualquer mudança visual, de posição ou de comportamento:
  1. **PARE antes de editar o código.**
  2. Explique de forma objetiva **o que muda** e **o porquê** de cada alteração proposta.
  3. Pergunte explicitamente ao usuário se ele autoriza aquela mudança e **aguarde a confirmação** antes de tocar nos arquivos.

## 7. Performance e Fluidez como Prioridade Obrigatória

Em **toda** feature, correção ou refatoração no ManyControl, a IA deve priorizar desempenho, baixo uso de memória/CPU, abertura rápida, troca instantânea entre abas e zero travamentos na UI (Windows e Android):

- **SQLite e EF Core:**
  - Consulte sempre por intervalos indexados (ex.: `Data >= inicio && Data < fim` aproveitando índices compostos como `(Data, DeletedAt)`), evitando carregar tabelas inteiras em memória quando um filtro SQL resolve.
  - Nunca introduza consultas `N+1` em loops, sincronização ou importação — carregue em lote (`ToDictionaryAsync`/dicionários) quando houver operações repetidas.
  - Não use `.Include(...)` ou `JOIN` desnecessários quando a tela não exibe a entidade relacionada, e prefira `.AsNoTracking()` em consultas somente leitura.
  - Toda evolução de esquema em `DatabaseService` deve incrementar `PRAGMA user_version` para evitar rodar `ALTER TABLE` ou verificações redundantes a cada abertura do app.
- **Cache entre Abas (`DataVersion`):**
  - Preserve o controle por `DataVersion` em `FinanceService`: toda operação de escrita/mutação deve chamar `NotificarAlteracaoDados()`, e as telas devem pular recargas no SQLite e reconstrução de coleções quando não houve mudança relevante.
- **UI (MAUI / XAML) e Thread Principal:**
  - Nunca bloqueie a UI thread com rede, I/O de disco ou consultas pesadas; tarefas secundárias (sync, leitura de conta, checagem de update) devem rodar em segundo plano sem travar `OnAppearing`.
  - Prefira atualizações incrementais em memória ao alterar o status de um item, evitando reconstruir toda a lista de cards quando desnecessário.
  - Use *Compiled Bindings* (`x:DataType`) e `x:Reference` dentro de `DataTemplate` (evitando `RelativeSource AncestorType`) e aplique *lazy load* em modais ou conteúdos pesados que iniciam ocultos.
  - **Responsividade e Zero Sobreposição (Android/Windows):** Nunca coloque `Label` de texto dinâmico (descrição, título) dentro de `HorizontalStackLayout` em coluna `*` — use `Grid` (`Auto,*,Auto`) com `LineBreakMode="TailTruncation"` ou `WordWrap`. Em cards com metadados/tags + botões de ação, mantenha tags em `FlexLayout Wrap="Wrap"` e botões em linha dedicada para não colidirem em telas estreitas.
  - **Teclado Virtual (Android):** Preserve `AdjustResize` para que telas com busca ou formulários continuem roláveis com o teclado aberto.
- **Revisão Obrigatória:** Ao propor designs e ao concluir implementações, avalie explicitamente o impacto em performance (consultas SQLite, alocações em loops/digitação e reconstruções de UI) e evite qualquer regressão de fluidez.
