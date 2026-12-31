using System.Text.Json;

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
    private const string ChangelogAssetName = "changelog.json";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly SemaphoreSlim _loadLock = new(1, 1);
    private List<VersaoInfo>? _historicoCache;

    public async Task<VersaoInfo> GetVersaoAtualAsync()
    {
        var historico = await GetHistoricoAsync();
        return historico.FirstOrDefault(v => v.IsAtual) ?? historico[0];
    }

    public async Task<List<VersaoInfo>> GetHistoricoAsync()
    {
        if (_historicoCache is not null)
        {
            return _historicoCache;
        }

        await _loadLock.WaitAsync();
        try
        {
            if (_historicoCache is not null)
            {
                return _historicoCache;
            }

            _historicoCache = await CarregarDoPacoteAsync();
            return _historicoCache;
        }
        finally
        {
            _loadLock.Release();
        }
    }

    private static async Task<List<VersaoInfo>> CarregarDoPacoteAsync()
    {
        try
        {
            await using var stream = await FileSystem.OpenAppPackageFileAsync(ChangelogAssetName);
            var versoes = await JsonSerializer.DeserializeAsync<List<VersaoInfo>>(stream, JsonOptions);
            if (versoes is { Count: > 0 })
            {
                return versoes;
            }
        }
        catch
        {
            // Fallback seguro caso o asset não esteja disponível
        }

        return
        [
            new VersaoInfo
            {
                Numero = $"v{AppInfo.Current.VersionString}",
                DataLancamento = string.Empty,
                Titulo = "Versão Atual",
                IsAtual = true,
                Destaques =
                [
                    new DestaqueInfo
                    {
                        Tipo = "Melhoria",
                        Titulo = "ManyControl atualizado",
                        Descricao = "Melhorias contínuas de estabilidade e desempenho.",
                        Icone = "⚡"
                    }
                ]
            }
        ];
    }
}
