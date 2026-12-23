# Design

## Context

Atualmente, a tela de Extrato (`ManyControl/Views/ExtratoPage.xaml` e `ManyControl/ViewModels/ExtratoViewModel.cs`) carrega receitas e despesas do mês selecionado via `FinanceService.GetReceitasPorMesAsync` e `GetDespesasPorMesAsync` toda vez que `CarregarMesAsync` ou `MudarFiltroAsync` é executado, montando a `ObservableCollection<TransacaoItemViewModel> Transacoes` exibida por `BindableLayout.ItemsSource`. Consulte `proposal.md` para a motivação desta mudança.

Restrições relevantes:
- A filtragem conforme o usuário digita precisa ser instantânea tanto no Windows quanto no Android, sem engasgos de interface nem consultas repetidas ao SQLite a cada caractere.
- O componente visual deve respeitar integralmente os temas Claro e Escuro do ManyControl (`AppThemeBinding`), seguindo os cantos arredondados, bordas sutis e paleta Slate/Tailwind utilizados nos cards e botões de `ExtratoPage.xaml`.
- Nenhuma alteração em banco de dados ou modelo de sincronização (`SyncPackage`).

## Goals / Non-Goals

**Goals:**
- Garantir filtragem em memória de custo `O(n)` sobre os lançamentos já carregados do mês, sem round-trips ao SQLite ao digitar ou trocar filtros rápidos.
- Oferecer comparação linguística natural em `pt-BR` insensível a caixa e acentuação (`"agua"` encontra `"Água"`, `"cartao"` encontra `"Cartão"`).
- Construir uma barra de pesquisa com visual consistente nos temas Claro e Escuro em Windows e Android, evitando inconsistências visuais nativas do controle `SearchBar` padrão.

**Non-Goals:**
- Busca global multi-meses no banco SQLite.
- Busca por valor numérico, data ou categoria (escopo restrito à descrição do lançamento).
- Alteração no cálculo dos cards de resumo financeiro mensal ou na barra de comprometimento de receitas.

## Decisions

### 1. Cache de cartões pré-montados + alternância de visibilidade (`IsVisivel`) e coalescência curta
- **Decisão**: Construir os objetos `TransacaoItemViewModel : ObservableObject` do mês **uma única vez** em `CarregarMesAsync` (populando `Transacoes` apenas no carregamento do mês) e, durante a digitação ou troca de filtros rápidos, apenas alternar `item.IsVisivel` nos itens existentes, combinando um debounce/coalescência leve de `50ms` em `OnTextoPesquisaChanged` (com execução imediata `0ms` ao clicar no botão `"✕"` ou nos botões de filtro rápido).
- **Racional**: Substituir `Transacoes = new ObservableCollection(...)` a cada caractere faz o `BindableLayout` destruir e recriar centenas de controles nativos XAML na thread de interface — o que causa gargalo perceptível especialmente ao apagar caracteres (`Backspace`), quando a lista volta a crescer de poucos itens para dezenas de cartões a cada tecla. Ao manter os cartões já inflados na árvore visual e apenas alternar `IsVisivel` (somado à coalescência de `50ms` para rajadas de `Backspace`), zero controles são recriados durante a busca.
- **Alternativas consideradas**:
  - *Consultar SQLite com `LIKE` a cada tecla (com debounce)*: Descartado — mesmo com debounce de 250ms introduz latência perceptível, leituras desnecessárias no SQLite e dificuldade para ignorar acentos no `LIKE` padrão do SQLite para caracteres Unicode em `pt-BR`.

### 2. Comparação sem acentos e sem distinção de maiúsculas via `CompareInfo`
- **Decisão**: Utilizar `PtBr.CompareInfo.IndexOf(descricao, termo, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0` com o termo previamente tratado com `.Trim()`.
- **Racional**: Nativo da BCL do .NET, não aloca novas strings normalizadas (`Normalize(NormalizationForm.FormD)`) para cada item a cada tecla digitada e respeita as regras culturais de `pt-BR`.
- **Alternativas consideradas**:
  - *`string.Contains(..., StringComparison.OrdinalIgnoreCase)`*: Descartado porque não encontra `"Cartão"` quando o usuário digita `"cartao"`.
  - *Normalização manual Unicode `FormD`*: Descartado por gerar alocações extras de strings a cada comparação sem ganho frente ao `CompareInfo.IndexOf` com `IgnoreNonSpace`.

### 3. Barra de pesquisa customizada com `Border` + `Grid` + `Entry` + botão limpar
- **Decisão**: Implementar a barra em `ExtratoPage.xaml` usando um `Border` arredondado (`CornerRadius="12"`, cores via `AppThemeBinding` alinhadas ao `CardBorderStyle`: fundo `#FFFFFF`/`#111827`, borda `#E2E8F0`/`#374151`) contendo ícone de lupa discreto, `Entry` com `BackgroundColor="Transparent"` e `Placeholder="Pesquisar por descrição..."`, e um botão/gatilho `"✕"` visível apenas quando `TemTextoPesquisa` for `true` (`LimparPesquisaCommand`). Posicionar a barra logo acima dos botões de filtro rápido da seção de movimentações, mantendo a hierarquia natural: *Mês → Resumo do Mês → Pesquisa + Filtros Rápidos → Lista de Movimentações*.
- **Racional**: No .NET MAUI, o controle `SearchBar` nativo exibe sublinhados, fundos internos ou ícones com contraste inconsistente entre WinUI 3 (Windows) e Material (Android) ao alternar dinamicamente entre temas Claro e Escuro. A composição `Border` + `Entry` segue exatamente a linguagem visual já usada no restante do ManyControl e dá controle total sobre espaçamento, cores e botão de limpar.
- **Alternativas consideradas**:
  - *Controle `<SearchBar>` padrão do MAUI*: Descartado devido às diferenças visuais de borda interna/sublinhado no Windows e Android que quebram a harmonia dos cards do ManyControl.

### 4. Feedback contextualizado de lista vazia
- **Decisão**: Exibir no `EmptyView` do `BindableLayout` uma mensagem dinâmica (`MensagemListaVazia` no `ExtratoViewModel`): `"Nenhum lançamento encontrado para a pesquisa neste mês."` quando houver filtro textual ativo, mantendo `"Nenhum lançamento encontrado neste mês."` quando a busca estiver vazia.
- **Racional**: Evita que o usuário pense que o mês inteiro está sem lançamentos caso tenha esquecido um termo digitado na barra.

## Risks / Trade-offs

- **[Custo de re-renderização ao apagar caracteres no `BindableLayout`]** → Mitigado evitando a recriação de `ObservableCollection` durante a busca: os cartões do mês permanecem instanciados e apenas alternam `IsVisivel`, com coalescência de `50ms` para agrupar repetições rápidas de teclado (`Backspace` segurado).
- **[Termo de pesquisa mantido ao trocar de mês]** → Manter o `TextoPesquisa` ao navegar entre meses com `<` e `>` é útil quando o usuário procura uma conta recorrente (ex.: `"Internet"`) ao longo dos meses, e o botão `"✕"` visível deixa claro que há um filtro ativo, com `MensagemListaVazia` explícita caso o mês vizinho não contenha o item.
