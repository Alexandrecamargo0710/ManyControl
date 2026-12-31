# Categorias Personalizadas Specification

## Purpose
Define a gestão de categorias personalizadas (`Receita` e `Despesa`) no ManyControl, incluindo seleção opcional em lançamentos, criação, renomeação e exclusão lógica com validação de duplicidade compatível com a sincronização.

## Requirements

### Requirement: Seleção Opcional de Categoria nos Lançamentos
O sistema SHALL permitir escolher opcionalmente uma categoria ao cadastrar ou editar receitas (listando categorias ativas do tipo `Receita`) e despesas (listando categorias ativas do tipo `Despesa`), usando `"Sem categoria"` (`CategoriaId = null`) como padrão quando nenhuma categoria for selecionada.

#### Scenario: Cadastro de lançamento sem escolher categoria
- **WHEN** o usuário salva uma nova receita ou despesa mantendo a opção padrão `"Sem categoria"`
- **THEN** o sistema persiste o lançamento com `CategoriaId = null`

#### Scenario: Cadastro de despesa com categoria selecionada
- **WHEN** o usuário seleciona uma categoria de despesa (ex.: `Alimentação`) e salva o lançamento
- **THEN** o sistema persiste a despesa vinculada ao `CategoriaId` escolhido (inclusive em todas as parcelas quando houver repetição por meses)

#### Scenario: Edição de categoria em lançamento recorrente
- **WHEN** o usuário altera a categoria de uma receita ou despesa pertencente a um `GrupoId` e escolhe aplicar "Também às futuras"
- **THEN** o sistema atualiza o `CategoriaId` no lançamento editado e replica o novo `CategoriaId` para todas as parcelas futuras ativas do mesmo grupo

### Requirement: Gerenciamento de Categorias Personalizadas
O sistema SHALL disponibilizar um modal com carregamento sob demanda (*lazy load*) para criar, renomear e excluir logicamente (`DeletedAt`) categorias de `Receita` e `Despesa`, validando duplicidade por `(Nome, Tipo)` sem diferenciar maiúsculas, minúsculas ou espaços nas extremidades.

#### Scenario: Criação de categoria personalizada válida
- **WHEN** o usuário informa um nome ainda não existente para o tipo selecionado (`Receita` ou `Despesa`) e confirma a criação
- **THEN** o sistema cria a nova categoria ativa com `UpdatedAt` em UTC e a disponibiliza imediatamente nos seletores e filtros

#### Scenario: Bloqueio de categoria duplicada por nome e tipo
- **WHEN** o usuário tenta criar ou renomear uma categoria para um nome já existente em outra categoria ativa do mesmo tipo (ignorando caixa e espaços extras)
- **THEN** o sistema impede a gravação e exibe um aviso informando a duplicidade

#### Scenario: Exclusão lógica de categoria em uso
- **WHEN** o usuário confirma a exclusão de uma categoria ativa
- **THEN** o sistema preenche `DeletedAt` e `UpdatedAt` em UTC na categoria sem remover fisicamente o registro nem alterar os lançamentos históricos
- **AND** os lançamentos anteriormente vinculados à categoria excluída passam a ser exibidos como `"Sem categoria"`
