# Proposal

## Why

Na aba **Extrato**, os lançamentos do mês são sempre exibidos em ordem cronológica decrescente (mais recentes primeiro). Quando o usuário quer identificar rapidamente os maiores gastos ou as contas menores dentro do mês (ou dentro de uma categoria/status filtrado), precisa percorrer toda a lista manualmente. Adicionar um segundo controle de ordenação por valor ("Menor valor" ou "Maior valor") oferece uma visualização mais simples e personalizada sem alterar os cálculos ou o comportamento padrão do ManyControl.

## What Changes

- Adicionar na aba **Extrato** um controle secundário de ordenação por valor, complementar aos filtros rápidos, permitindo alternar entre:
  - **Desativado (Padrão)**: mantém a ordenação cronológica padrão (data decrescente, depois descrição).
  - **Menor valor**: ordena os lançamentos visíveis do menor valor (`Valor`) em diante (crescente).
  - **Maior valor**: ordena os lançamentos visíveis do maior valor (`Valor`) em diante (decrescente).
- Permitir desativar a ordenação por valor tocando novamente na opção ativa (ou voltando ao modo padrão), restaurando imediatamente a ordenação original.
- Garantir que a ordenação por valor opere **em memória** e **em combinação** com todos os demais filtros do Extrato (filtros rápidos `Todos`/`Receitas`/`Despesas`/`Pendentes`/`Atrasadas`/`Pagas`, pesquisa por descrição e filtro por categoria), sem comprometer nenhum deles.
- Garantir que a ordenação por valor **não altere** os cards principais de resumo do mês, a barra de comprometimento, o bloco "Despesas por categoria" nem qualquer comportamento fora da listagem de movimentações do Extrato.
- Manter o estado da ordenação por valor persistido em memória ao sair da aba **Extrato** e retornar, enquanto o usuário não o desativar (seguindo exatamente o mesmo ciclo de vida dos demais filtros da aba).

## Capabilities

### New Capabilities
<!-- Nenhuma nova capability necessária; o comportamento pertence ao domínio de listagem e filtragem do Extrato. -->

### Modified Capabilities
- `receitas-e-balanco`: Adicionar requisito para ordenação opcional por valor (menor para maior / maior para menor) na listagem de movimentações da tela de Extrato, combinada com os filtros existentes, sem impacto nos cards de resumo e com persistência de estado ao alternar entre abas.

## Impact

- **UI (`ManyControl/Views/ExtratoPage.xaml`)**: Inclusão de uma linha compacta e responsiva com controles de alternância de ordenação por valor (compatível com tema Claro/Escuro, Android e Windows, usando *Compiled Bindings*).
- **ViewModel (`ManyControl/ViewModels/ExtratoViewModel.cs`)**: Adição de estado observável da ordenação por valor, comando de alternância/desativação e aplicação da ordenação em memória dentro de `AplicarFiltros()` (sem novas consultas ao SQLite e sem alteração de cache/totais).
- **Banco de dados / Sync / Outras abas**: Nenhum impacto. Não há alteração de esquema SQLite, `SyncPackage`, `Preferences`, nem na aba Início ou Sincronia.
- **Performance**: Ordenação realizada apenas sobre a lista já filtrada em memória do mês selecionado, preservando o `DataVersion` cache, o `SincronizarTransacoesInPlace` e o zero bloqueio da UI thread.
