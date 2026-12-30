# Design

## Context

Veja `proposal.md` para a motivação. A tabela `Categorias` já existe no SQLite com 8 categorias padrão semeadas pelo `DatabaseService`, e o `SyncPackage` já serializa e deduplica categorias por `(Nome, Tipo)` com *Last-Write-Wins* e `DeletedAt`. O desafio técnico é expor categorias em todo o fluxo de cadastro, edição, gerenciamento, resumo mensal e filtragem preservando fluidez na UI (Windows e Android), zero alteração de schema (`PRAGMA user_version` permanece `2`) e total compatibilidade com o sync.

## Goals / Non-Goals

**Goals:**
- Reutilizar a tabela `Categorias` e o campo `CategoriaId` já existentes em `Receitas` e `Despesas` sem migrações de banco.
- Manter consultas mensais no SQLite sem `JOIN`/`.Include()`, usando cache em memória (`Dictionary<Guid, string>`) invalidado apenas quando `FinanceService.DataVersion` mudar.
- Calcular o resumo "Despesas por categoria" na mesma varredura em memória do mês no `ExtratoViewModel`, armazenando-o no `ExtratoMesCache`.
- Carregar o modal de gerenciamento de categorias sob demanda (*lazy load*) para evitar custo de instanciação na abertura das abas Início e Extrato.

**Non-Goals:**
- Ícones ou cores personalizadas por categoria (evita alterar schema SQLite / `SyncPackage`).
- Orçamento/limite mensal por categoria ou gráficos externos pesados.
- Reatribuição em massa de `CategoriaId` em registros históricos ao excluir uma categoria.

## Decisions

1. **Dicionário em memória (`Id → Nome`) invalidado por `DataVersion`**
   - *Escolha*: Carregar `GetCategoriasAsync()` (`.AsNoTracking()`, tabela pequena) em paralelo com receitas/despesas somente quando `_versaoCategoriasCarregadas != _financeService.DataVersion`.
   - *Alternativa considerada*: Usar `.Include(d => d.Categoria)` nas consultas mensais. Descartada para evitar `JOIN` desnecessário e alocação extra de objetos em cada troca de mês.

2. **Exclusão lógica de categoria sem mutar lançamentos históricos**
   - *Escolha*: `DeleteCategoriaAsync` apenas preenche `DeletedAt` e `UpdatedAt` em UTC na linha da categoria. Como o dicionário em memória contém apenas categorias ativas, qualquer lançamento com `CategoriaId` excluído resolve automaticamente para `"Sem categoria"`.
   - *Alternativa considerada*: Atualizar `CategoriaId = null` em todas as `Receitas` e `Despesas` afetadas. Descartada porque alteraria `UpdatedAt` de dezenas/centenas de lançamentos antigos e geraria tráfego desnecessário no sync.

3. **Modal reutilizável com *lazy load* real via `ContentView` vazio**
   - *Escolha*: `CategoriasModalView` + `CategoriasModalViewModel` instanciados somente na primeira vez que `IsCategoriasModalVisible` passa para `true` (tanto em `MainPage` quanto em `ExtratoPage`), usando *Compiled Bindings* (`x:DataType`) e `x:Reference`.
   - *Alternativa considerada*: Declarar o modal diretamente no XAML das duas páginas com `IsVisible="False"`. Descartada porque instancia toda a árvore visual na abertura da página e duplica XAML.

4. **Modelos leves `CategoriaOption` e `CategoriaFiltroOption` com `ToString()`**
   - *Escolha*: Encapsular `Sem categoria` (`Id = null`) e `Todas as categorias` / `Sem categoria` em tipos imutáveis sobrescrevendo `ToString() => Nome` para compatibilidade confiável com `Picker` no Windows e Android sem depender de reflexão em `ItemDisplayBinding`.

## Risks / Trade-offs

- **[Categoria excluída em outro dispositivo durante sync]** → Como o dicionário em memória filtra `DeletedAt == null` e é recarregado quando `DataVersion` muda, lançamentos que referenciem a categoria excluída degradam com segurança para `"Sem categoria"` sem erros de UI.
- **[Sincronia entre clique no resumo e `Picker` de filtro no Extrato]** → Um flag interno (`_atualizandoFiltroCategoria`) evita chamadas duplicadas a `AplicarFiltros()` quando a lista de opções é reconstruída após criação/renomeação/exclusão de categorias.
