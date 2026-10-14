namespace ManyControl.Services;

public class DestaqueInfo
{
    public string Tipo { get; set; } = "Novidade"; // Novidade, Melhoria, Ajuste
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string Icone { get; set; } = "★";
    public string CorBadge => Tipo switch
    {
        "Novidade" => "#065F46", // Verde escuro
        "Melhoria" => "#4338CA", // Roxo / Índigo
        _ => "#0369A1"           // Azul / Ajuste
    };
    public string CorTextoBadge => Tipo switch
    {
        "Novidade" => "#A7F3D0",
        "Melhoria" => "#C7D2FE",
        _ => "#BAE6FD"
    };
}

public class VersaoInfo
{
    public string Numero { get; set; } = string.Empty;
    public string DataLancamento { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public bool IsAtual { get; set; }
    public List<DestaqueInfo> Destaques { get; set; } = [];
}

public class ChangelogService
{
    private readonly List<VersaoInfo> _historico =
    [
        new VersaoInfo
        {
            Numero = "v1.0.26",
            DataLancamento = "14/10/2026",
            Titulo = "Troca de Conta Dinâmica e Mais Fluidez",
            IsAtual = true,
            Destaques =
            [
                new DestaqueInfo
                {
                    Tipo = "Novidade",
                    Titulo = "Troca de conta dinâmica",
                    Descricao = "Agora é possível trocar a conta Google sem perder ou mesclar os dados com outra conta.",
                    Icone = "🔄"
                },
                new DestaqueInfo
                {
                    Tipo = "Melhoria",
                    Titulo = "App mais fluído",
                    Descricao = "Otimização do app para ele responder mais rápido.",
                    Icone = "⚡"
                }
            ]
        },
        new VersaoInfo
        {
            Numero = "v1.0.25",
            DataLancamento = "03/10/2026",
            Titulo = "Otimização Extrema de Performance",
            IsAtual = false,
            Destaques =
            [
                new DestaqueInfo
                {
                    Tipo = "Melhoria",
                    Titulo = "App Super Rápido",
                    Descricao = "Reescrevemos o motor visual das listas. O aplicativo agora carrega instantaneamente ao trocar de tela ou passar de mês.",
                    Icone = "⚡"
                },
                new DestaqueInfo
                {
                    Tipo = "Ajuste",
                    Titulo = "Balanço do Mês Ampliado",
                    Descricao = "O card do Balanço do Mês foi ampliado para dar total destaque. O card de Saldo Geral foi removido para focar no que importa.",
                    Icone = "⚖️"
                }
            ]
        },
        new VersaoInfo
        {
            Numero = "v1.0.24",
            DataLancamento = "03/10/2026",
            Titulo = "Novo Ícone e Despesas Inteligentes",
            IsAtual = false,
            Destaques =
            [
                new DestaqueInfo
                {
                    Tipo = "Novidade",
                    Titulo = "Despesas Recorrentes em Lote",
                    Descricao = "Agora você define a quantidade de repetições ao criar a conta e o sistema gera os meses futuros instantaneamente.",
                    Icone = "🔁"
                },
                new DestaqueInfo
                {
                    Tipo = "Melhoria",
                    Titulo = "Edição Inteligente de Assinaturas",
                    Descricao = "Altere valor, categoria ou nome de uma parcela e o sistema perguntará se deseja aplicar para os próximos meses.",
                    Icone = "🧠"
                },
                new DestaqueInfo
                {
                    Tipo = "Ajuste",
                    Titulo = "Novo Ícone do App",
                    Descricao = "O aplicativo agora conta com o novo ícone oficial sem fundo branco ao redor.",
                    Icone = "✨"
                }
            ]
        },
        new VersaoInfo
        {
            Numero = "v1.0.20",
            DataLancamento = "03/09/2026",
            Titulo = "Correções na Sincronização e Backups",
            IsAtual = false,
            Destaques =
            [
                new DestaqueInfo
                {
                    Tipo = "Ajuste",
                    Titulo = "Restauração de Backup",
                    Descricao = "Seletor de arquivo JSON corrigido para abrir instantaneamente no Windows.",
                    Icone = "📂"
                },
                new DestaqueInfo
                {
                    Tipo = "Melhoria",
                    Titulo = "Exportação de Backup Físico",
                    Descricao = "Salva uma cópia na pasta Downloads e abre o Windows Explorer com o arquivo em destaque.",
                    Icone = "💾"
                },
                new DestaqueInfo
                {
                    Tipo = "Ajuste",
                    Titulo = "Login e Sincronização Google",
                    Descricao = "Botão de login responsivo ao clique em qualquer ponto e sincronização estabilizada.",
                    Icone = "🔄"
                }
            ]
        },
        new VersaoInfo
        {
            Numero = "v1.0.18",
            DataLancamento = "02/09/2026",
            Titulo = "Desempenho e Fluidez Aprimorados",
            IsAtual = false,
            Destaques =
            [
                new DestaqueInfo
                {
                    Tipo = "Melhoria",
                    Titulo = "Navegação Instantânea",
                    Descricao = "Troca de abas ultra-rápida e fluida sem recarregamentos no celular e computador.",
                    Icone = "⚡"
                },
                new DestaqueInfo
                {
                    Tipo = "Melhoria",
                    Titulo = "Carregamento Otimizado",
                    Descricao = "Consultas e leitura de dados otimizadas no banco de dados para uma resposta imediata.",
                    Icone = "🚀"
                },
                new DestaqueInfo
                {
                    Tipo = "Ajuste",
                    Titulo = "Avisos de Atualização Diretos",
                    Descricao = "Notificação de novas versões mais limpa e simplificada.",
                    Icone = "✓"
                }
            ]
        },
        new VersaoInfo
        {
            Numero = "v1.0.17",
            DataLancamento = "02/09/2026",
            Titulo = "Tema Claro e Visual Aprimorado",
            IsAtual = false,
            Destaques =
            [
                new DestaqueInfo
                {
                    Tipo = "Novidade",
                    Titulo = "Tema Claro (Modo Dia)",
                    Descricao = "Novo visual claro com alto contraste e leitura suave, ideal para usar durante o dia ou em locais iluminados.",
                    Icone = "☀️"
                },
                new DestaqueInfo
                {
                    Tipo = "Melhoria",
                    Titulo = "Alternador Rápido de Tema",
                    Descricao = "Troque entre o modo claro e escuro a qualquer momento pelo botão no topo da tela ou na aba de Sincronização.",
                    Icone = "🌙"
                },
                new DestaqueInfo
                {
                    Tipo = "Novidade",
                    Titulo = "Controle de Receitas Recebidas",
                    Descricao = "Agora você pode marcar receitas como 'Já Recebida' ou 'A Receber', mantendo seu Saldo Real 100% preciso.",
                    Icone = "💰"
                }
            ]
        },
        new VersaoInfo
        {
            Numero = "v1.0.14",
            DataLancamento = "01/09/2026",
            Titulo = "Gestão de Receitas e Saldo Real",
            IsAtual = false,
            Destaques =
            [
                new DestaqueInfo
                {
                    Tipo = "Novidade",
                    Titulo = "Receitas Previstas vs. Efetivadas",
                    Descricao = "Valores futuros a receber agora não inflam o saldo atual da sua conta antes da data do recebimento.",
                    Icone = "✓"
                },
                new DestaqueInfo
                {
                    Tipo = "Melhoria",
                    Titulo = "Alternador Rápido de Status",
                    Descricao = "Marque uma receita como recebida com apenas um clique diretamente na tela inicial.",
                    Icone = "⚡"
                }
            ]
        },
        new VersaoInfo
        {
            Numero = "v1.0.13",
            DataLancamento = "31/08/2026",
            Titulo = "Atualizações Automáticas e Estabilidade",
            IsAtual = false,
            Destaques =
            [
                new DestaqueInfo
                {
                    Tipo = "Melhoria",
                    Titulo = "Atualização In-App Inteligente",
                    Descricao = "Tela de progresso com barra de download e reinício automático do app ao concluir a instalação.",
                    Icone = "🔄"
                },
                new DestaqueInfo
                {
                    Tipo = "Ajuste",
                    Titulo = "Seleção de Conta do Google",
                    Descricao = "Facilidade para escolher qual conta Google você deseja vincular para sincronização na nuvem.",
                    Icone = "🔒"
                }
            ]
        },
        new VersaoInfo
        {
            Numero = "v1.0.7",
            DataLancamento = "29/08/2026",
            Titulo = "Filtro de Meses e Despesas Pagas",
            IsAtual = false,
            Destaques =
            [
                new DestaqueInfo
                {
                    Tipo = "Novidade",
                    Titulo = "Navegação por Mês",
                    Descricao = "Veja seu extrato e histórico financeiro de qualquer mês passado ou futuro com facilidade.",
                    Icone = "📅"
                },
                new DestaqueInfo
                {
                    Tipo = "Novidade",
                    Titulo = "Status de Despesas (Paga vs Pendente)",
                    Descricao = "Acompanhe contas que já foram pagas e as que ainda vão vencer no mês.",
                    Icone = "⏳"
                }
            ]
        }
    ];

    public VersaoInfo GetVersaoAtual() => _historico.FirstOrDefault(v => v.IsAtual) ?? _historico[0];

    public List<VersaoInfo> GetHistorico() => _historico;
}



