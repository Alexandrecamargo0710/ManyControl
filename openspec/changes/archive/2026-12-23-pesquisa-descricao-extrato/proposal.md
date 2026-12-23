# Proposal

## Why

Quando o mês possui muitos lançamentos financeiros na aba de Extrato, localizar uma receita ou despesa específica exige rolagem manual pela lista inteira, mesmo utilizando os filtros rápidos por tipo ou status. Adicionar uma barra de pesquisa por descrição com filtragem em tempo real permite encontrar lançamentos instantaneamente conforme o usuário digita, mantendo a fluidez e a identidade visual do ManyControl.

## What Changes

- Adicionar uma barra de pesquisa visualmente integrada aos temas Claro e Escuro na tela de **Extrato Mensal**, com ícone de busca, campo de texto reativo e botão rápido para limpar o termo pesquisado.
- Filtrar os lançamentos do mês selecionado em tempo real conforme o usuário digita, comparando pela descrição de forma insensível a maiúsculas/minúsculas e acentuação (diacríticos).
- Combinar a busca textual com os filtros rápidos existentes (`Todos`, `Receitas`, `Despesas`, `Pendentes` e `Pagas`), realizando a filtragem sobre a coleção mensal já carregada em memória para evitar novas consultas ao SQLite a cada tecla digitada.
- Manter os cards de resumo financeiro do mês (`Entradas do Mês`, `Saídas do Mês`, `A Pagar`, `Já Pago`, `Balanço do Mês`) e a barra de comprometimento das receitas inalterados com os totais reais do período, atualizando apenas a listagem `Movimentações`, seu contador de itens exibidos e a mensagem de estado vazio quando nenhum item corresponder à busca.

## Capabilities

### New Capabilities

### Modified Capabilities
- `receitas-e-balanco`: Estender os requisitos de filtragem da tela de Extrato para incluir busca textual em tempo real pela descrição dos lançamentos do mês selecionado, operando em conjunto com os filtros rápidos e preservando os indicadores financeiros mensais.

## Impact

- **`ManyControl/ViewModels/ExtratoViewModel.cs`**: Cache em memória dos lançamentos carregados do mês atual, propriedade observável de texto de pesquisa, comando para limpar a busca e método de filtragem rápida em memória (`CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace`) sem consultas adicionais ao banco durante a digitação.
- **`ManyControl/Views/ExtratoPage.xaml`**: Novo componente de barra de pesquisa estilizado com `Border`, `Entry` e ação de limpeza rápida, posicionado de forma harmônica junto aos filtros rápidos e com mensagem contextualizada quando a pesquisa não retornar resultados.
- **Banco de Dados e Sincronização**: Nenhum impacto no esquema SQLite nem no contrato JSON de `SyncPackage`.
