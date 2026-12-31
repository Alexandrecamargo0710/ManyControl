## ADDED Requirements

### Requirement: Ordenação Opcional por Valor no Extrato
Na tela de Extrato, o sistema SHALL oferecer um controle secundário para ordenar as movimentações por **menor valor** (crescente) ou **maior valor** (decrescente), podendo desativá-lo para voltar à ordem cronológica padrão. A ordenação MUST combinar com os filtros rápidos, busca e filtro por categoria, sem alterar cards de resumo nem outras telas, e MUST persistir ao sair e voltar à aba Extrato até ser desativada.

#### Scenario: Ordenação do menor valor em diante
- **WHEN** o usuário ativa a ordenação "Menor valor" na tela de Extrato
- **THEN** a listagem de movimentações exibe os lançamentos filtrados do mês ordenados do menor para o maior valor (`Valor` crescente), mantendo o critério cronológico padrão como desempate
- **AND** os cards de resumo do mês, a barra de comprometimento e o bloco "Despesas por categoria" permanecem inalterados

#### Scenario: Ordenação do maior valor em diante
- **WHEN** o usuário ativa a ordenação "Maior valor" na tela de Extrato
- **THEN** a listagem de movimentações exibe os lançamentos filtrados do mês ordenados do maior para o menor valor (`Valor` decrescente), mantendo o critério cronológico padrão como desempate
- **AND** os cards de resumo do mês, a barra de comprometimento e o bloco "Despesas por categoria" permanecem inalterados

#### Scenario: Desativação da ordenação por valor
- **WHEN** a ordenação "Menor valor" ou "Maior valor" está ativa e o usuário toca novamente na opção ativa para desativá-la
- **THEN** a ordenação por valor é desativada e a listagem retorna imediatamente à ordenação cronológica padrão (data decrescente, seguida de descrição)

#### Scenario: Combinação da ordenação por valor com os demais filtros do Extrato
- **WHEN** o usuário combina a ordenação por valor ("Menor valor" ou "Maior valor") com qualquer filtro rápido, pesquisa textual por descrição e/ou filtro por categoria
- **THEN** a listagem exibe exclusivamente os lançamentos compatíveis com todos os filtros ativos, ordenados conforme a direção de valor selecionada

#### Scenario: Persistência da ordenação ao sair e voltar à aba Extrato
- **WHEN** o usuário ativa "Menor valor" ou "Maior valor", navega para outra aba do aplicativo (como Início ou Sincronia) e retorna à aba Extrato
- **THEN** a ordenação por valor permanece ativa e aplicada à listagem de movimentações até que o usuário a desative

#### Scenario: Preservação da ordenação ao navegar entre meses
- **WHEN** a ordenação por valor está ativa e o usuário navega para o mês anterior ou próximo mês no Extrato
- **THEN** a listagem do novo mês carregado é exibida já ordenada conforme a opção de valor ativa, sem alterar os totais do mês
