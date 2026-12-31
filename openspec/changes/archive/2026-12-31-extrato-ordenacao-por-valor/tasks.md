# Tasks

## 1. Estado e Lógica de Ordenação no ViewModel

- [x] 1.1 Adicionar em `ManyControl/ViewModels/ExtratoViewModel.cs` as propriedades observáveis de ordenação por valor (`OrdenacaoValor`, `IsOrdenacaoMenorValor`, `IsOrdenacaoMaiorValor`) e o comando `AlternarOrdenacaoValor(string direcao)` com comportamento de alternância/desativação (tocar na opção ativa retorna para `"Padrao"`), verificando a compilação do projeto Windows (`dotnet build ManyControl/ManyControl.csproj -f net10.0-windows10.0.19041.0`).
- [x] 1.2 Atualizar `AplicarFiltros()` em `ManyControl/ViewModels/ExtratoViewModel.cs` para ordenar em memória a lista `filtrados` por `Valor` crescente (`"MenorValor"`) ou decrescente (`"MaiorValor"`) mantendo a ordem cronológica padrão como desempate, preservando `SincronizarTransacoesInPlace()`, `_todasTransacoesMes`, `_cacheMeses` e todos os totais dos cards/resumo sem alteração; verificar a compilação limpa em modo `Debug`.

## 2. Interface de Ordenação na Aba Extrato

- [x] 2.1 Adicionar em `ManyControl/Views/ExtratoPage.xaml`, logo abaixo dos filtros rápidos, o controle responsivo de ordenação por valor (`↑ Menor valor` e `↓ Maior valor`) usando `FlexLayout Wrap="Wrap"`, *Compiled Bindings* (`x:DataType`), `DataTrigger` para destaque visual da opção ativa e `AppThemeBinding` para temas Claro e Escuro, verificando compilação XAML sem avisos/erros nos alvos Windows e Android.

## 3. Validação Integrada e Verificação Manual

- [ ] 3.1 Executar o build completo em `Debug` para Windows e Android (`dotnet build ManyControl/ManyControl.csproj -f net10.0-windows10.0.19041.0` e `dotnet build ManyControl/ManyControl.csproj -f net10.0-android`) e confirmar zero erros de compilação ou XAML.
- [ ] 3.2 Validar manualmente no app em modo `Debug`: (a) ativar "Menor valor", "Maior valor" e desativar retornando à ordem padrão; (b) combinar com filtros rápidos, pesquisa por descrição e filtro por categoria; (c) confirmar que cards principais, barra de comprometimento e "Despesas por categoria" não sofrem alteração; (d) sair da aba Extrato para outra aba e voltar confirmando que a ordenação permanece ativa até ser desativada; (e) navegar entre meses mantendo a ordenação ativa.

## Workflow follow-up

- Criar a branch `feat/extrato-ordenacao-por-valor` a partir de `develop` antes de iniciar a implementação.
- Após aprovação nos testes, arquivar a mudança no OpenSpec e solicitar autorização para commit/merge conforme as regras do projeto.
