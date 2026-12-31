# Proposal

## Why

Após a inclusão de categorias personalizadas também nas receitas, as tags de receitas não possuem visibilidade agregada na tela de Extrato — hoje o resumo mensal exibe apenas "Despesas por categoria". Além disso, o bloco de resumo por categoria ocupa espaço fixo no topo do Extrato; oferecer um minimizador permite que cada usuário reduza a poluição visual da tela conforme sua preferência.

## What Changes

- Adicionar um alternador (`Despesas` / `Receitas`) no bloco de resumo por categoria da tela de Extrato para alternar entre o ranking mensal de despesas por categoria e o ranking mensal de receitas por categoria.
- Calcular o ranking de receitas por categoria em memória na mesma varredura do carregamento mensal do Extrato, considerando todas as receitas ativas do mês (recebidas e a receber), agrupando lançamentos sem categoria ativa em `"Sem categoria"`, com valor formatado, percentual e barra proporcional.
- Manter o comportamento de filtragem ao tocar em uma categoria do resumo (selecionar e limpar ao tocar novamente) funcionando tanto para despesas quanto para receitas.
- Ajustar o botão "Gerenciar" do bloco para abrir o modal de gerenciamento de categorias já na aba correspondente ao modo selecionado no alternador (`Despesa` ou `Receita`).
- Adicionar um botão minimizador (seta/chevron) ao lado direito do botão "Gerenciar", respeitando os temas Claro e Escuro do ManyControl e seguindo o estilo visual discreto do botão `✕` da barra de pesquisa, para recolher ou expandir o corpo do bloco de resumo por categoria.
- Persistir o estado minimizado/expandido como preferência local do usuário via `Preferences` (`extrato_resumo_categorias_minimizado`).

## Capabilities

### New Capabilities

<!-- Nenhuma nova capability necessária; a evolução pertence diretamente ao domínio de Extrato e resumo mensal. -->

### Modified Capabilities

- `receitas-e-balanco`: Evoluir os requisitos do resumo mensal por categoria no Extrato para suportar alternância entre Despesas e Receitas (com todas as receitas ativas do mês), persistência do estado minimizado/expandido em `Preferences` e filtragem ao tocar em categorias de ambos os tipos no resumo.

## Impact

- `ManyControl/ViewModels/ExtratoViewModel.cs`: cálculo em memória do resumo de receitas por categoria na mesma varredura mensal, inclusão no cache mensal (`ExtratoMesCache`), estado do alternador (`Despesa`/`Receita`), estado minimizado persistido em `Preferences` e sincronização da seleção visual no resumo.
- `ManyControl/Views/ExtratoPage.xaml`: alternador `Despesas` / `Receitas` no cabeçalho do bloco de categorias, estilização adequada para receitas e despesas nos temas Claro e Escuro, e botão minimizador à direita do botão "Gerenciar" controlando a visibilidade do corpo do bloco.
- Sem impacto em esquema SQLite, `FinanceService`, sincronização (`SyncPackage`) ou isolamento `#if DEBUG`.
