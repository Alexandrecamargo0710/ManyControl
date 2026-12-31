# Design

## Context

Veja `proposal.md` para a motivação da mudança. Na aba **Extrato**, `ExtratoPage` e `ExtratoViewModel` são registrados como `Singleton` em `MauiProgram.cs`. O carregamento mensal já mantém os lançamentos ativos do mês em cache (`_cacheMeses` / `_todasTransacoesMes`), pré-ordenados no critério padrão (`Data` decrescente, depois `Descricao` decrescente), e a filtragem (filtros rápidos, pesquisa com debounce de 50 ms e filtro por categoria) é executada integralmente em memória via `AplicarFiltros()` + `SincronizarTransacoesInPlace()`.

## Goals / Non-Goals

**Goals:**
- Permitir alternar entre ordenação por menor valor, maior valor ou desativada (padrão) diretamente na aba Extrato.
- Manter 100% da ordenação em memória, sem novas consultas SQLite e sem quebrar o cache mensal (`_cacheMeses`) nem o controle de versão (`DataVersion`).
- Preservar a fluidez de UI em Windows e Android, usando *Compiled Bindings* (`x:DataType`) e atualização incremental via `SincronizarTransacoesInPlace()`.
- Manter o estado da ordenação persistido ao trocar de aba, seguindo o mesmo comportamento dos filtros rápidos, pesquisa e categoria.

**Non-Goals:**
- Persistir a ordenação entre reinicializações completas do app (ex.: `Preferences`), pois os demais filtros do Extrato (`FiltroTipo`, `TextoPesquisa`, `CategoriaFiltroSelecionada`) também vivem na instância `Singleton` de `ExtratoViewModel` durante a sessão.
- Alterar ordenação na aba **Início**, nos cards de resumo, no bloco "Despesas por categoria" ou no esquema do banco/sync.

## Decisions

### 1. Modelo de estado de ordenação no ViewModel
- **Decisão:** Adicionar uma propriedade observável `OrdenacaoValor` (valores: `"Padrao"`, `"MenorValor"`, `"MaiorValor"` — ou enum equivalente com propriedades booleanas `IsOrdenacaoMenorValor` e `IsOrdenacaoMaiorValor` para *Compiled Bindings* simples com `DataTrigger`, seguindo o mesmo padrão de `FiltroTipo` / `IsFiltro*`).
- **Comportamento de alternância (toggle):** O comando `AlternarOrdenacaoValor(string direcao)` ativa a direção clicada (`"MenorValor"` ou `"MaiorValor"`); se o usuário clicar novamente na direção já ativa, retorna para `"Padrao"` (desativado).
- **Alternativas consideradas:**
  - *Picker dropdown:* exigiria mais toques (abrir dropdown + selecionar) e ocupa mais espaço vertical; menos ágil que dois botões compactos de alternância direta.
  - *Botão único cíclico (Padrão → Menor → Maior → Padrão):* menos transparente para o usuário ir direto para "Maior valor" com um único toque.

### 2. Posicionamento e layout responsivo na UI (`ExtratoPage.xaml`)
- **Decisão:** Adicionar uma linha compacta logo abaixo dos filtros rápidos (e acima/junto do filtro de categoria), utilizando `FlexLayout Wrap="Wrap"` ou `Grid` com um rótulo discreto (`Ordenar:`) e dois botões compactos (`↑ Menor valor` e `↓ Maior valor`) com estilo visual idêntico aos botões de filtros rápidos (`HeightRequest="34"`, `CornerRadius="8"`, `AppThemeBinding` para Claro/Escuro e cor de destaque `#0284C7` quando ativo).
- **Rationale:** Mantém consistência visual com os filtros rápidos existentes, evita sobreposição em telas estreitas (Android) e deixa evidente qual ordenação está ativa e como desativá-la (toque no botão destacado).

### 3. Aplicação em memória e critério de desempate
- **Decisão:** Manter `_todasTransacoesMes` e `_cacheMeses` sempre na ordem padrão (`Data` decrescente, `Descricao` decrescente). Dentro de `AplicarFiltros()`, após filtrar os itens em `filtrados`:
  - Se `OrdenacaoValor == "MenorValor"`: ordenar `filtrados` **in-place** via `filtrados.Sort(CompararPorMenorValor)` (`Valor` crescente, desempate por `Data` decrescente e `Descricao` decrescente) — zero alocações extras.
  - Se `OrdenacaoValor == "MaiorValor"`: ordenar `filtrados` **in-place** via `filtrados.Sort(CompararPorMaiorValor)` (`Valor` decrescente, desempate por `Data` decrescente e `Descricao` decrescente) — zero alocações extras.
  - Se `OrdenacaoValor == "Padrao"`: nenhuma reordenação necessária (`filtrados` já está na ordem padrão).
- **Performance:** Além de evitar alocações do LINQ na ordenação, `Transacoes` utiliza `BatchObservableCollection<TransacaoItemViewModel>` com `ReplaceAll(desejados)` (após checagem rápida de igualdade por referência para pular atualizações idênticas). Isso reduz a atualização da lista de $O(N^2)$ + até $N$ eventos `Move` para $O(N)$ com **1 única notificação `Reset`**, sem recriar a referência do `ItemsSource`.
- **Comparação por valor absoluto (`Valor`):** Em `TransacaoItemViewModel`, tanto receitas quanto despesas armazenam `Valor` como decimal positivo (`> 0`), portanto a comparação por `Valor` funciona de forma uniforme tanto com `Todos` quanto com `Receitas`, `Despesas`, `Pendentes`, `Atrasadas` ou `Pagas`.

### 4. Persistência ao trocar de aba
- **Decisão:** Nenhuma lógica extra de armazenamento em disco é necessária. Como `ExtratoViewModel` é `Singleton` e `CarregarMesAsync()` apenas retorna cedo quando `DataVersion`/ano/mês não mudaram (ou reaplica `AplicarFiltros()` ao carregar dados novos), `OrdenacaoValor` permanece intacto ao sair da aba Extrato e voltar, e também ao editar/excluir itens ou navegar entre meses.

## Risks / Trade-offs

- **[Mudança visual no cabeçalho do Extrato] →** Adiciona uma linha compacta de ~40px no cabeçalho da `CollectionView`. Mitigado mantendo altura compacta e layout responsivo (`FlexLayout` com `Wrap="Wrap"`), sem mover os elementos já existentes.
- **[Item editado altera o valor com ordenação ativa] →** Ao salvar edição de valor no modal, `CarregarMesAsync()` recarrega o mês e chama `AplicarFiltros()`, reposicionando automaticamente o lançamento na ordem correta.
- **[SincronizarTransacoesInPlace com muitas movimentações ao inverter ordem] →** Para listas mensais típicas (10–200 itens), `Move` na `ObservableCollection` é rápido e suave. Caso o mês tenha muitos itens, mantém-se sem recriação do `ItemsSource`, preservando o scroll/estado da página.
