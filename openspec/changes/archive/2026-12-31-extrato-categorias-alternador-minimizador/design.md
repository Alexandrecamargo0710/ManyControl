# Design

## Context

Veja `proposal.md` para a motivação da mudança.

Atualmente, na tela de Extrato (`ManyControl/Views/ExtratoPage.xaml` e `ManyControl/ViewModels/ExtratoViewModel.cs`):
- O bloco "Despesas por categoria" fica no `CollectionView.Header`, sempre expandido, exibindo apenas o ranking de despesas (`ResumoCategoriasDespesas`).
- O botão `Gerenciar` passa `CommandParameter="Despesa"` fixo.
- O carregamento mensal (`CarregarMesAsync`) já percorre todas as `receitas` e `despesas` do mês em memória e armazena os dados em `ExtratoMesCache` indexado por `(Ano, Mes)`, controlado por `FinanceService.DataVersion`.
- O botão de limpar pesquisa (`✕`) na barra de busca usa um `Border` compacto com cantos arredondados (`CornerRadius="8"`), fundo discreto (`#F1F5F9` no Light / `#1F2937` no Dark) e ícone neutro (`#64748B` no Light / `#9CA3AF` no Dark).

## Goals / Non-Goals

**Goals:**
- Permitir alternar o resumo por categoria entre `Despesas` e `Receitas` instantaneamente em memória, sem novas consultas ao SQLite.
- Calcular o resumo de receitas por categoria na mesma varredura mensal de `CarregarMesAsync`, somando todas as receitas ativas do mês (recebidas + a receber) e armazenando ambos os resumos no `ExtratoMesCache`.
- Manter o layout do cabeçalho do bloco responsivo e sem sobreposição tanto no Windows quanto em telas estreitas de Android (~360dp).
- Oferecer um minimizador discreto com ícone de seta (chevron vetorial `Path`) à direita de `Gerenciar`, respeitando os temas Claro/Escuro e persistindo o estado em `Preferences` (`extrato_resumo_categorias_minimizado`).

**Non-Goals:**
- Alterar a lógica de cálculo de `Entradas do Mês` ou `Balanço do Mês` (que continuam considerando apenas receitas com `Recebida == true`).
- Alterar banco de dados SQLite, modelos (`Receita`, `Despesa`, `Categoria`), `FinanceService` ou `SyncPackage`.
- Persistir qual aba (`Despesas` ou `Receitas`) estava selecionada no alternador entre sessões (inicia sempre em `Despesas` ao criar o ViewModel, mantendo o comportamento atual como padrão).

## Decisions

### 1. Cálculo em memória na mesma varredura e cache duplo no `ExtratoMesCache`
- **Decisão**: Durante o `foreach (var r in receitas)` já existente em `CarregarMesAsync`, acumular `receitasPorCategoria[chaveResumo] += r.Valor` e `totalReceitasAtivas += r.Valor`. Construir `List<ResumoCategoriaItemViewModel>` para receitas e armazená-lo junto com o de despesas em `ExtratoMesCache`.
- **Alternativa considerada**: Calcular sob demanda ao clicar em `Receitas` percorrendo `_todasTransacoesMes`.
- **Justificativa**: O custo adicional na varredura já existente é `O(N)` mínimo (dicionário de poucos itens) e evita qualquer alocação ou ordenação ao alternar entre `Despesas` e `Receitas` na UI, além de manter `ExtratoMesCache` consistente ao trocar de mês e voltar. Em `AtualizarCacheMesAtual()` (chamado ao alternar status de pagamento/recebimento), ambas as listas em cache são preservadas porque status pago/recebido não altera a composição do ranking (que considera todos os lançamentos ativos do mês).

### 2. Coleção única exibida no XAML + alternância em memória
- **Decisão**: Manter listas internas `_resumoCategoriasDespesas` e `_resumoCategoriasReceitas` (preenchidas a partir do `ExtratoMesCache`) e expor uma propriedade observável `ResumoCategoriasAtual` (além de `TipoResumoCategorias` com `"Despesa"` ou `"Receita"`, `IsResumoDespesas`, `IsResumoReceitas`, `HasResumoCategorias`, `MensagemResumoVazio`).
- **Alternativa considerada**: Ter dois `VerticalStackLayout` com `BindableLayout` no XAML e alternar `IsVisible`.
- **Justificativa**: Manter um único `BindableLayout` evita duplicar o `DataTemplate` no XAML e reduz elementos na árvore visual do `CollectionView.Header`. Como o resumo por categoria tem poucos itens (tipicamente 3 a 10 categorias), trocar a coleção exibida é instantâneo.

### 3. Estilização do valor e da barra por tipo (Despesa vs Receita)
- **Decisão**: No `DataTemplate` do `ResumoCategoriaItemViewModel`, estilizar a cor do valor conforme o tipo ativo no bloco (via `DataTrigger` em `IsResumoReceitas` ou propriedade `IsReceita` no item): vermelho (`#DC2626` Light / `#F87171` Dark) para despesas e verde (`#059669` Light / `#34D399` Dark) para receitas. A barra de progresso usa `#0284C7` (ou `#059669` para receitas e `#0284C7` para despesas) — usaremos `DataTrigger` no `ProgressBar` (`#059669` para receitas e `#0284C7` para despesas) para reforço visual imediato do modo ativo.
- **Justificativa**: Uso exclusivo de *Compiled Bindings* (`x:DataType`) com `DataTrigger`, respeitando automaticamente `AppThemeBinding` nos temas Claro e Escuro.

### 4. Layout do cabeçalho: Alternador + Gerenciar + Minimizador
- **Decisão**: Usar um `Grid ColumnDefinitions="*,Auto,Auto" ColumnSpacing="6" VerticalOptions="Center"`:
  - **Coluna 0 (`*`)**: *Segmented control* compacto alinhado à esquerda (`HorizontalOptions="Start"`) dentro de um `Border` arredondado (`CornerRadius="10"`, `Padding="2"`, fundo `{AppThemeBinding Light=#F1F5F9, Dark=#1F2937}`), contendo dois botões compactos (`Despesas` e `Receitas`, `HeightRequest="28"`, `Padding="10,0"`, `FontSize="11"`, `CornerRadius="8"`). O botão ativo recebe destaque colorido (`#DC2626` para Despesas, `#059669` para Receitas, texto branco); o inativo fica transparente com texto neutro (`#475569` Light / `#D1D5DB` Dark).
  - **Coluna 1 (`Auto`)**: Botão `Gerenciar` (`HeightRequest="32"`, `Padding="10,0"`, `FontSize="11"`, `CornerRadius="8"`), com `CommandParameter="{Binding TipoResumoCategorias}"`.
  - **Coluna 2 (`Auto`)**: Botão minimizador em `Border` (`WidthRequest="32"`, `HeightRequest="32"`, `StrokeThickness="0"`, `CornerRadius="8"`, `BackgroundColor="{AppThemeBinding Light=#F1F5F9, Dark=#1F2937}"`) — seguindo o mesmo visual discreto do botão `✕` da barra de pesquisa — contendo um ícone vetorial `Path` de chevron (`Fill` ou `Stroke` `{AppThemeBinding Light=#64748B, Dark=#9CA3AF}`), cuja orientação indica expandir (`▾` / seta para baixo quando minimizado) ou recolher (`▴` / seta para cima quando expandido) via `DataTrigger` em `IsResumoCategoriasMinimizado`.
- **Justificativa**: `Path` vetorial garante renderização nítida e idêntica entre Windows e Android (sem depender de glifos de fonte que variam por SO), respeita `AppThemeBinding` automaticamente e a soma das larguras (~334dp com paddings) cabe confortavelmente numa única linha mesmo em telas Android de 360dp sem sobreposição.

### 5. Persistência do minimizador via `Preferences`
- **Decisão**: Carregar `IsResumoCategoriasMinimizado = Preferences.Get("extrato_resumo_categorias_minimizado", false);` no construtor do `ExtratoViewModel`, expor `IsResumoCategoriasExpandido => !IsResumoCategoriasMinimizado`, e no comando `AlternarMinimizarResumoCategorias` inverter o valor e gravar em `Preferences.Set("extrato_resumo_categorias_minimizado", IsResumoCategoriasMinimizado)`.
- **Justificativa**: Segue exatamente o mesmo padrão de persistência local já usado para `app_theme` no `ExtratoViewModel`, sem tocar no SQLite nem no sync.

## Risks / Trade-offs

- **[Largura horizontal em telas Android muito estreitas (< 360dp)]** → Manter paddings compactos no segmented control (`Padding="10,0"`, `FontSize="11"`) e no botão `Gerenciar` (`Padding="10,0"`), e validar visualmente em janela estreita no Windows/Android.
- **[Interação de "Sem categoria" no resumo quando o filtro rápido está em "Todos"]** → Ao tocar em `"Sem categoria"` no resumo (seja em Despesas ou Receitas), o `CategoriaFiltroOption.SemCategoria` continua filtrando todos os lançamentos sem categoria compatíveis com o filtro rápido ativo (mesmo comportamento já existente hoje). Isso é consistente com o requisito `Filtro por Categoria Combinado no Extrato`.
- **[Atualização da seleção visual ao alternar Despesas/Receitas]** → Ao trocar o modo do alternador, `AtualizarSelecaoResumoCategorias()` deve ser chamado imediatamente para refletir se a categoria atualmente filtrada no `Picker` pertence ao tipo recém-selecionado.
