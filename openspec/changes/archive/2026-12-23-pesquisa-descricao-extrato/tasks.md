# Tasks

## 1. Preparação da Branch de Trabalho

- [x] 1.1 Verificar o estado das branches `main` e `develop` e criar a branch de feature `feat/pesquisa-descricao-extrato` a partir de `develop`, confirmando com `git branch --show-current` que o desenvolvimento não está em `main` ou `develop`

## 2. Filtragem Instantânea em Memória no ViewModel

- [x] 2.1 Refatorar `ManyControl/ViewModels/ExtratoViewModel.cs` para manter em memória as receitas e despesas carregadas do mês atual em `CarregarMesAsync`, separando a consulta ao SQLite do método de filtragem em memória `AplicarFiltros()` e verificando que `MudarFiltroCommand` aplica o filtro sem nova consulta ao banco
- [x] 2.2 Adicionar em `ManyControl/ViewModels/ExtratoViewModel.cs` as propriedades observáveis `TextoPesquisa`, `TemTextoPesquisa` e `MensagemListaVazia`, o comando `LimparPesquisaCommand` e a filtragem em tempo real em `OnTextoPesquisaChanged` utilizando `CompareInfo.IndexOf(..., CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace)`, verificando que os totais dos cards mensais e a barra de comprometimento permanecem inalterados durante a busca

## 3. Interface da Barra de Pesquisa no Extrato e Validação de Build

- [x] 3.1 Adicionar a barra de pesquisa em `ManyControl/Views/ExtratoPage.xaml` (com `Border` arredondado, ícone de busca, `Entry` transparente vinculado a `TextoPesquisa` e botão `"✕"` vinculado a `LimparPesquisaCommand` visível apenas quando `TemTextoPesquisa` for verdadeiro) respeitando a paleta Claro/Escuro (`AppThemeBinding`) do ManyControl
- [x] 3.2 Vincular o texto de `BindableLayout.EmptyView` em `ManyControl/Views/ExtratoPage.xaml` à propriedade `MensagemListaVazia` e validar a compilação sem erros ou avisos novos executando `dotnet build ManyControl/ManyControl.csproj -c Debug -f net10.0-windows10.0.19041.0`

## Workflow follow-up

- Validar visualmente a filtragem em tempo real e a alternância de tema Claro/Escuro em modo `Debug`.
- Arquivar a mudança no OpenSpec (`openspec archive`) após aprovação do usuário para incorporar a especificação delta em `openspec/specs/receitas-e-balanco/spec.md`.
- Solicitar autorização explícita do usuário antes de qualquer `git commit` ou `git merge` na `develop`.
