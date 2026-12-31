# Tasks

## 1. Preparação da Branch

- [x] 1.1 Garantir que a branch `develop` esteja sincronizada com `main` e criar a branch de trabalho `feat/extrato-categorias-alternador-minimizador` a partir de `develop`, verificando com `git branch --show-current`.

## 2. Lógica do Resumo de Receitas/Despesas e Minimizador no ViewModel

- [x] 2.1 Atualizar `ExtratoViewModel.cs` (`ExtratoMesCache`, `CarregarMesAsync`, `AplicarCacheMes` e `AtualizarCacheMesAtual`) para acumular na mesma varredura mensal o ranking de receitas por categoria (considerando todas as receitas ativas do mês, recebidas e a receber, agrupando sem categoria em `"Sem categoria"`, ordenado do maior para o menor valor) sem executar novas consultas SQLite; verificar compilação sem warnings de nullability.
- [x] 2.2 Adicionar em `ExtratoViewModel.cs` o estado e o comando do alternador de tipo (`TipoResumoCategorias` com `"Despesa"`/`"Receita"`, `IsResumoDespesas`, `IsResumoReceitas`, `ResumoCategoriasAtual`, `HasResumoCategorias`, `MensagemResumoVazio`, `SelecionarTipoResumoCategoriasCommand`), alternando em memória a partir do cache mensal e atualizando a seleção visual (`AtualizarSelecaoResumoCategorias`) e o `CommandParameter` do gerenciamento; verificar que tocar em uma categoria seleciona/limpa o filtro corretamente nos dois modos.
- [x] 2.3 Adicionar em `ExtratoViewModel.cs` o estado e o comando do minimizador (`IsResumoCategoriasMinimizado`, `IsResumoCategoriasExpandido`, `AlternarMinimizarResumoCategoriasCommand`) com leitura e persistência na chave `extrato_resumo_categorias_minimizado` em `Preferences` (padrão `false`, expandido); verificar compilação com `dotnet build ManyControl/ManyControl.csproj -f net10.0-windows10.0.19041.0`.

## 3. Interface do Bloco de Categorias no Extrato (`ExtratoPage.xaml`)

- [x] 3.1 Atualizar o cabeçalho do bloco de resumo por categoria em `ManyControl/Views/ExtratoPage.xaml` usando `Grid ColumnDefinitions="*,Auto,Auto"`, substituindo o título estático pelo alternador compacto (`Despesas` / `Receitas`), vinculando `CommandParameter="{Binding TipoResumoCategorias}"` no botão `Gerenciar` e adicionando o botão minimizador (seta/chevron vetorial `Path` no padrão visual do botão `✕` da barra de pesquisa, com `AppThemeBinding` para temas Claro e Escuro) à direita de `Gerenciar`; verificar que não há sobreposição em largura estreita.
- [x] 3.2 Envolver o conteúdo interno do bloco (subtítulo, mensagem vazia dinâmica e lista `BindableLayout` ligada a `ResumoCategoriasAtual`) em um container controlado por `IsVisible="{Binding IsResumoCategoriasExpandido}"`, ajustando as cores do valor e da barra de progresso para diferenciar Despesas e Receitas nos temas Claro e Escuro usando apenas *Compiled Bindings* (`x:DataType`); verificar build limpo para Windows e Android (`dotnet build ManyControl/ManyControl.csproj`).

## 4. Verificação Integrada

- [x] 4.1 Validar o fluxo completo em modo `Debug` (alternância `Despesas`/`Receitas` com e sem lançamentos no mês, filtragem por toque na categoria nos dois modos, abertura do modal `Gerenciar` na aba correspondente, recolhimento/expansão pelo minimizador, persistência da preferência ao reiniciar o app e contraste nos temas Claro e Escuro) e confirmar que `openspec validate --strict` passa sem erros.

## Workflow follow-up

- Após validação em `Debug`, executar auditoria de specs contra o diff completo da branch e arquivar a change (`openspec-archive-change`) quando aprovado pelo usuário.
- Solicitar autorização explícita do usuário antes de qualquer `git commit`, `git merge` na `develop` ou `git push`.
