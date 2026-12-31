using ManyControl.Data;
using ManyControl.Models;
using Microsoft.EntityFrameworkCore;

namespace ManyControl.Services;

public class DatabaseService
{
    private const int CurrentSchemaVersion = 2;

    private readonly IDbContextFactory<FinanceDbContext> _contextFactory;
    private readonly object _initLock = new();
    private Task? _initializeTask;
    private volatile bool _isInitialized;

    public DatabaseService(IDbContextFactory<FinanceDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public bool IsInitialized => _isInitialized;

    public Task InitializeAsync()
    {
        if (_isInitialized)
        {
            return Task.CompletedTask;
        }

        lock (_initLock)
        {
            if (_isInitialized)
            {
                return Task.CompletedTask;
            }

            _initializeTask ??= InitializeInternalAsync();
            return _initializeTask;
        }
    }

    private async Task InitializeInternalAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        await context.Database.EnsureCreatedAsync();
        try
        {
            await context.Database.ExecuteSqlRawAsync("PRAGMA journal_mode = WAL; PRAGMA synchronous = NORMAL;");
        }
        catch
        {
            // Pragma opcional caso SQLite não suporte em certos ambientes
        }

        var userVersion = await GetUserVersionAsync(context);
        if (userVersion < CurrentSchemaVersion)
        {
            if (userVersion < 1)
            {
                await EnsureDeletedAtColumnsAsync(context);
                await EnsureDespesaPagamentoColumnsAsync(context);

                try
                {
                    await context.Database.ExecuteSqlRawAsync(@"
                        CREATE INDEX IF NOT EXISTS idx_despesas_data_deleted ON Despesas(Data, DeletedAt);
                        CREATE INDEX IF NOT EXISTS idx_receitas_data_deleted ON Receitas(Data, DeletedAt);
                    ");
                }
                catch
                {
                    // Índices opcionais se a tabela estiver sendo criada
                }

                await SeedDefaultCategoriesIfEmptyAsync(context);
                await DeduplicateCategoriasAsync(context);
            }

            if (userVersion < 2)
            {
                await EnsureReceitaGrupoIdColumnAsync(context);
            }

            await TryExecuteAsync(context, $"PRAGMA user_version = {CurrentSchemaVersion};");
        }

        _isInitialized = true;
    }

    private static async Task<int> GetUserVersionAsync(FinanceDbContext context)
    {
        try
        {
            var conn = context.Database.GetDbConnection();
            if (conn.State != System.Data.ConnectionState.Open)
            {
                await conn.OpenAsync();
            }

            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "PRAGMA user_version;";
            var result = await cmd.ExecuteScalarAsync();
            return result is null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }
        catch
        {
            return 0;
        }
    }

    private static async Task SeedDefaultCategoriesIfEmptyAsync(FinanceDbContext context)
    {
        if (await context.Categorias.AnyAsync())
        {
            return;
        }

        context.Categorias.AddRange(
            new Categoria { Id = Guid.Parse("10000000-0000-0000-0000-000000000001"), Nome = "Salário", Tipo = "Receita" },
            new Categoria { Id = Guid.Parse("10000000-0000-0000-0000-000000000002"), Nome = "Freelance", Tipo = "Receita" },
            new Categoria { Id = Guid.Parse("10000000-0000-0000-0000-000000000003"), Nome = "Investimentos", Tipo = "Receita" },
            new Categoria { Id = Guid.Parse("20000000-0000-0000-0000-000000000001"), Nome = "Alimentação", Tipo = "Despesa" },
            new Categoria { Id = Guid.Parse("20000000-0000-0000-0000-000000000002"), Nome = "Transporte", Tipo = "Despesa" },
            new Categoria { Id = Guid.Parse("20000000-0000-0000-0000-000000000003"), Nome = "Moradia", Tipo = "Despesa" },
            new Categoria { Id = Guid.Parse("20000000-0000-0000-0000-000000000004"), Nome = "Saúde", Tipo = "Despesa" },
            new Categoria { Id = Guid.Parse("20000000-0000-0000-0000-000000000005"), Nome = "Assinaturas", Tipo = "Despesa" }
        );

        await context.SaveChangesAsync();
    }

    private static async Task DeduplicateCategoriasAsync(FinanceDbContext context)
    {
        var activeCategorias = await context.Categorias
            .Where(c => c.DeletedAt == null)
            .ToListAsync();

        var groups = activeCategorias
            .GroupBy(c => (c.Nome.Trim().ToLowerInvariant(), c.Tipo.Trim().ToLowerInvariant()))
            .Where(g => g.Count() > 1)
            .ToList();

        if (groups.Count == 0)
        {
            return;
        }

        foreach (var group in groups)
        {
            var keep = group.OrderBy(c => c.CreatedAt).First();
            var duplicates = group.Skip(1).ToList();

            foreach (var duplicate in duplicates)
            {
                var despesas = await context.Despesas.Where(d => d.CategoriaId == duplicate.Id).ToListAsync();
                foreach (var d in despesas)
                {
                    d.CategoriaId = keep.Id;
                }

                var receitas = await context.Receitas.Where(r => r.CategoriaId == duplicate.Id).ToListAsync();
                foreach (var r in receitas)
                {
                    r.CategoriaId = keep.Id;
                }

                context.Categorias.Remove(duplicate);
            }
        }

        await context.SaveChangesAsync();
    }

    private static async Task EnsureDeletedAtColumnsAsync(FinanceDbContext context)
    {
        await TryExecuteAsync(context, "ALTER TABLE Categorias ADD COLUMN DeletedAt TEXT NULL");
        await TryExecuteAsync(context, "ALTER TABLE Receitas ADD COLUMN DeletedAt TEXT NULL");
        await TryExecuteAsync(context, "ALTER TABLE Despesas ADD COLUMN DeletedAt TEXT NULL");
        await TryExecuteAsync(context, "ALTER TABLE Receitas ADD COLUMN Recebida INTEGER NOT NULL DEFAULT 1");
    }

    private static async Task EnsureDespesaPagamentoColumnsAsync(FinanceDbContext context)
    {
        await TryExecuteAsync(context, "ALTER TABLE Despesas ADD COLUMN Paga INTEGER NOT NULL DEFAULT 0");
        await TryExecuteAsync(context, "ALTER TABLE Despesas ADD COLUMN DataPagamento TEXT NULL");
        await TryExecuteAsync(context, "ALTER TABLE Despesas ADD COLUMN GrupoId TEXT NULL");
    }

    private static async Task EnsureReceitaGrupoIdColumnAsync(FinanceDbContext context)
    {
        await TryExecuteAsync(context, "ALTER TABLE Receitas ADD COLUMN GrupoId TEXT NULL");
    }

    private static async Task TryExecuteAsync(FinanceDbContext context, string sql)
    {
        try
        {
            await context.Database.ExecuteSqlRawAsync(sql);
        }
        catch
        {
            // Coluna já existe. Quando migrarmos para migrations reais, removemos este atalho.
        }
    }
}
