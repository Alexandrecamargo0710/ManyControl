using ManyControl.Data;
using ManyControl.Models;
using Microsoft.EntityFrameworkCore;

namespace ManyControl.Services;

public class FinanceService
{
    private readonly IDbContextFactory<FinanceDbContext> _contextFactory;
    private long _dataVersion;

    public FinanceService(IDbContextFactory<FinanceDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public long DataVersion => Interlocked.Read(ref _dataVersion);

    private void NotificarAlteracaoDados() => Interlocked.Increment(ref _dataVersion);

    public async Task<List<Categoria>> GetCategoriasAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        return await context.Categorias
            .AsNoTracking()
            .Where(c => c.DeletedAt == null)
            .OrderBy(c => c.Nome)
            .ToListAsync();
    }

    public async Task<List<Receita>> GetReceitasAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        return await context.Receitas
            .AsNoTracking()
            .Where(r => r.DeletedAt == null)
            .Include(r => r.Categoria)
            .OrderByDescending(r => r.Data)
            .ThenByDescending(r => r.UpdatedAt)
            .ToListAsync();
    }

    public async Task<List<Despesa>> GetDespesasAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        return await context.Despesas
            .AsNoTracking()
            .Where(d => d.DeletedAt == null)
            .Include(d => d.Categoria)
            .OrderByDescending(d => d.Data)
            .ThenByDescending(d => d.UpdatedAt)
            .ToListAsync();
    }

    public async Task<List<Receita>> GetReceitasPorMesAsync(int ano, int mes)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var inicio = new DateTime(ano, mes, 1);
        var fim = inicio.AddMonths(1);

        return await context.Receitas
            .AsNoTracking()
            .Where(r => r.DeletedAt == null && r.Data >= inicio && r.Data < fim)
            .OrderByDescending(r => r.Data)
            .ThenByDescending(r => r.UpdatedAt)
            .ToListAsync();
    }

    public async Task<List<Despesa>> GetDespesasPorMesAsync(int ano, int mes)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var inicio = new DateTime(ano, mes, 1);
        var fim = inicio.AddMonths(1);

        return await context.Despesas
            .AsNoTracking()
            .Where(d => d.DeletedAt == null && d.Data >= inicio && d.Data < fim)
            .OrderByDescending(d => d.Data)
            .ThenByDescending(d => d.UpdatedAt)
            .ToListAsync();
    }

    public async Task<decimal> GetTotalReceitasPorMesAsync(int ano, int mes)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var inicio = new DateTime(ano, mes, 1);
        var fim = inicio.AddMonths(1);

        return await context.Receitas
            .Where(r => r.DeletedAt == null && r.Recebida && r.Data >= inicio && r.Data < fim)
            .SumAsync(r => (decimal?)r.Valor) ?? 0m;
    }

    public async Task<decimal> GetTotalReceitasPendentesPorMesAsync(int ano, int mes)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var inicio = new DateTime(ano, mes, 1);
        var fim = inicio.AddMonths(1);

        return await context.Receitas
            .Where(r => r.DeletedAt == null && !r.Recebida && r.Data >= inicio && r.Data < fim)
            .SumAsync(r => (decimal?)r.Valor) ?? 0m;
    }

    public async Task<decimal> GetTotalDespesasPorMesAsync(int ano, int mes)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var inicio = new DateTime(ano, mes, 1);
        var fim = inicio.AddMonths(1);

        return await context.Despesas
            .Where(d => d.DeletedAt == null && d.Data >= inicio && d.Data < fim)
            .SumAsync(d => (decimal?)d.Valor) ?? 0m;
    }

    public async Task<decimal> GetTotalReceitasAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        return await context.Receitas
            .Where(r => r.DeletedAt == null && r.Recebida)
            .SumAsync(r => (decimal?)r.Valor) ?? 0m;
    }

    public async Task<decimal> GetTotalReceitasPendentesAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        return await context.Receitas
            .Where(r => r.DeletedAt == null && !r.Recebida)
            .SumAsync(r => (decimal?)r.Valor) ?? 0m;
    }

    public async Task<decimal> GetTotalDespesasAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        return await context.Despesas
            .Where(d => d.DeletedAt == null)
            .SumAsync(d => (decimal?)d.Valor) ?? 0m;
    }

    public async Task<decimal> GetTotalDespesasPagasPorMesAsync(int ano, int mes)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var inicio = new DateTime(ano, mes, 1);
        var fim = inicio.AddMonths(1);

        return await context.Despesas
            .Where(d => d.DeletedAt == null && d.Data >= inicio && d.Data < fim && d.Paga)
            .SumAsync(d => (decimal?)d.Valor) ?? 0m;
    }

    public async Task<decimal> GetTotalDespesasPendentesPorMesAsync(int ano, int mes)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var inicio = new DateTime(ano, mes, 1);
        var fim = inicio.AddMonths(1);

        return await context.Despesas
            .Where(d => d.DeletedAt == null && d.Data >= inicio && d.Data < fim && !d.Paga)
            .SumAsync(d => (decimal?)d.Valor) ?? 0m;
    }

    public async Task<DateTime> GetLastChangedAtUtcAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var categorias = await context.Categorias
            .Select(c => (DateTime?)c.UpdatedAt)
            .MaxAsync() ?? DateTime.MinValue;

        var receitas = await context.Receitas
            .Select(r => (DateTime?)r.UpdatedAt)
            .MaxAsync() ?? DateTime.MinValue;

        var despesas = await context.Despesas
            .Select(d => (DateTime?)d.UpdatedAt)
            .MaxAsync() ?? DateTime.MinValue;

        return new[] { categorias, receitas, despesas }.Max();
    }

    public async Task<Categoria> EnsureCategoriaAsync(string nome, string tipo)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var categoria = await context.Categorias
            .FirstOrDefaultAsync(c => c.Nome == nome && c.Tipo == tipo && c.DeletedAt == null);

        if (categoria != null)
        {
            return categoria;
        }

        categoria = new Categoria
        {
            Nome = nome,
            Tipo = tipo,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.Categorias.Add(categoria);
        await context.SaveChangesAsync();
        NotificarAlteracaoDados();
        return categoria;
    }

    public async Task<CategoriaOperationResult> AddCategoriaAsync(string nome, string tipo)
    {
        var nomeLimpo = nome?.Trim() ?? string.Empty;
        var tipoLimpo = tipo?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(nomeLimpo))
        {
            return new CategoriaOperationResult(false, "Informe o nome da categoria.");
        }

        if (!string.Equals(tipoLimpo, "Receita", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(tipoLimpo, "Despesa", StringComparison.OrdinalIgnoreCase))
        {
            return new CategoriaOperationResult(false, "Tipo de categoria inválido.");
        }

        var tipoNormalizado = string.Equals(tipoLimpo, "Receita", StringComparison.OrdinalIgnoreCase)
            ? "Receita"
            : "Despesa";

        await using var context = await _contextFactory.CreateDbContextAsync();
        var ativas = await context.Categorias
            .AsNoTracking()
            .Where(c => c.DeletedAt == null)
            .ToListAsync();

        var duplicada = ativas.Any(c =>
            string.Equals(c.Nome.Trim(), nomeLimpo, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(c.Tipo.Trim(), tipoNormalizado, StringComparison.OrdinalIgnoreCase));

        if (duplicada)
        {
            return new CategoriaOperationResult(false, $"Já existe uma categoria de {tipoNormalizado.ToLowerInvariant()} chamada '{nomeLimpo}'.");
        }

        var nowUtc = DateTime.UtcNow;
        var categoria = new Categoria
        {
            Id = Guid.NewGuid(),
            Nome = nomeLimpo,
            Tipo = tipoNormalizado,
            CreatedAt = nowUtc,
            UpdatedAt = nowUtc
        };

        context.Categorias.Add(categoria);
        await context.SaveChangesAsync();
        NotificarAlteracaoDados();
        return new CategoriaOperationResult(true, null, categoria);
    }

    public async Task<CategoriaOperationResult> RenameCategoriaAsync(Guid id, string novoNome)
    {
        var nomeLimpo = novoNome?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(nomeLimpo))
        {
            return new CategoriaOperationResult(false, "Informe o novo nome da categoria.");
        }

        await using var context = await _contextFactory.CreateDbContextAsync();
        var categoria = await context.Categorias.FirstOrDefaultAsync(c => c.Id == id && c.DeletedAt == null);
        if (categoria is null)
        {
            return new CategoriaOperationResult(false, "Categoria não encontrada.");
        }

        if (string.Equals(categoria.Nome.Trim(), nomeLimpo, StringComparison.Ordinal))
        {
            return new CategoriaOperationResult(true, null, categoria);
        }

        var ativas = await context.Categorias
            .AsNoTracking()
            .Where(c => c.DeletedAt == null && c.Id != id)
            .ToListAsync();

        var duplicada = ativas.Any(c =>
            string.Equals(c.Nome.Trim(), nomeLimpo, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(c.Tipo.Trim(), categoria.Tipo.Trim(), StringComparison.OrdinalIgnoreCase));

        if (duplicada)
        {
            return new CategoriaOperationResult(false, $"Já existe uma categoria de {categoria.Tipo.ToLowerInvariant()} chamada '{nomeLimpo}'.");
        }

        categoria.Nome = nomeLimpo;
        categoria.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();
        NotificarAlteracaoDados();
        return new CategoriaOperationResult(true, null, categoria);
    }

    public async Task<CategoriaOperationResult> DeleteCategoriaAsync(Guid id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var categoria = await context.Categorias.FirstOrDefaultAsync(c => c.Id == id && c.DeletedAt == null);
        if (categoria is null)
        {
            return new CategoriaOperationResult(false, "Categoria não encontrada.");
        }

        var nowUtc = DateTime.UtcNow;
        categoria.DeletedAt = nowUtc;
        categoria.UpdatedAt = nowUtc;

        await context.SaveChangesAsync();
        NotificarAlteracaoDados();
        return new CategoriaOperationResult(true, null, categoria);
    }

    public async Task AddReceitaAsync(string descricao, decimal valor, DateTime data, Guid? categoriaId, bool recebida = true, int repetirMeses = 1)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var totalMeses = Math.Max(1, repetirMeses);
        Guid? grupoId = totalMeses > 1 ? Guid.NewGuid() : null;
        var nowUtc = DateTime.UtcNow;

        for (int i = 0; i < totalMeses; i++)
        {
            context.Receitas.Add(new Receita
            {
                Id = Guid.NewGuid(),
                Descricao = descricao,
                Valor = valor,
                Data = data.AddMonths(i),
                CategoriaId = categoriaId,
                Recebida = i == 0 && recebida,
                GrupoId = grupoId,
                CreatedAt = nowUtc,
                UpdatedAt = nowUtc
            });
        }

        await context.SaveChangesAsync();
        NotificarAlteracaoDados();
    }

    public async Task<Receita?> GetReceitaAsync(Guid id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Receitas
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id && r.DeletedAt == null);
    }

    public async Task UpdateReceitaAsync(Guid id, string descricao, decimal valor, DateTime data, Guid? categoriaId, bool recebida, bool atualizarFuturas = false)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var receita = await context.Receitas.FirstOrDefaultAsync(r => r.Id == id && r.DeletedAt == null);
        if (receita is null)
        {
            return;
        }

        var dataOriginal = receita.Data;
        var nowUtc = DateTime.UtcNow;

        receita.Descricao = descricao;
        receita.Valor = valor;
        receita.Data = data;
        receita.CategoriaId = categoriaId;
        receita.Recebida = recebida;
        receita.UpdatedAt = nowUtc;

        if (atualizarFuturas && receita.GrupoId.HasValue)
        {
            var futuras = await context.Receitas
                .Where(r => r.GrupoId == receita.GrupoId && r.Data > dataOriginal && r.Id != receita.Id && r.DeletedAt == null)
                .ToListAsync();

            foreach (var futura in futuras)
            {
                futura.Descricao = descricao;
                futura.Valor = valor;
                futura.CategoriaId = categoriaId;
                futura.UpdatedAt = nowUtc;
            }
        }

        await context.SaveChangesAsync();
        NotificarAlteracaoDados();
    }

    public async Task MarcarReceitaComoRecebidaAsync(Guid id, bool recebida)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var receita = await context.Receitas.FirstOrDefaultAsync(r => r.Id == id && r.DeletedAt == null);
        if (receita is null)
        {
            return;
        }

        receita.Recebida = recebida;
        receita.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();
        NotificarAlteracaoDados();
    }

    public async Task DeleteReceitaAsync(Guid id, bool excluirFuturas = false)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var receita = await context.Receitas.FirstOrDefaultAsync(r => r.Id == id);
        if (receita is null)
        {
            return;
        }

        var nowUtc = DateTime.UtcNow;
        receita.DeletedAt = nowUtc;
        receita.UpdatedAt = nowUtc;

        if (excluirFuturas && receita.GrupoId.HasValue)
        {
            var futuras = await context.Receitas
                .Where(r => r.GrupoId == receita.GrupoId && r.Data > receita.Data && r.Id != receita.Id && r.DeletedAt == null)
                .ToListAsync();

            foreach (var futura in futuras)
            {
                futura.DeletedAt = nowUtc;
                futura.UpdatedAt = nowUtc;
            }
        }

        await context.SaveChangesAsync();
        NotificarAlteracaoDados();
    }

    public async Task AddDespesaAsync(string descricao, decimal valor, DateTime data, Guid? categoriaId, DateTime? vencimento, int repetirMeses = 1, bool paga = false)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        Guid? grupoId = repetirMeses > 1 ? Guid.NewGuid() : null;

        for (int i = 0; i < Math.Max(1, repetirMeses); i++)
        {
            var dataIteracao = data.AddMonths(i);
            var vencimentoIteracao = vencimento?.AddMonths(i);

            context.Despesas.Add(new Despesa
            {
                Id = Guid.NewGuid(),
                Descricao = descricao,
                Valor = valor,
                Data = dataIteracao,
                CategoriaId = categoriaId,
                Vencimento = vencimentoIteracao,
                Recorrente = false, // Mantido apenas para compatibilidade, o conceito novo usa GrupoId
                GrupoId = grupoId,
                Paga = i == 0 ? paga : false, // Só marca como paga a primeira parcela, se solicitado
                DataPagamento = (i == 0 && paga) ? DateTime.Now : null,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
        }

        await context.SaveChangesAsync();
        NotificarAlteracaoDados();
    }

    public async Task<Despesa?> GetDespesaAsync(Guid id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Despesas.FirstOrDefaultAsync(d => d.Id == id && d.DeletedAt == null);
    }

    public async Task UpdateDespesaAsync(Guid id, string descricao, decimal valor, DateTime data, Guid? categoriaId, DateTime? vencimento, bool atualizarFuturas = false, bool? paga = null)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var despesa = await context.Despesas.FirstOrDefaultAsync(d => d.Id == id && d.DeletedAt == null);
        if (despesa is null)
        {
            return;
        }

        // Atualiza a despesa atual
        despesa.Descricao = descricao;
        despesa.Valor = valor;
        despesa.Data = data;
        despesa.CategoriaId = categoriaId;
        despesa.Vencimento = vencimento;
        
        if (paga.HasValue)
        {
            despesa.Paga = paga.Value;
            despesa.DataPagamento = paga.Value ? (despesa.DataPagamento ?? DateTime.Now) : null;
        }
        despesa.UpdatedAt = DateTime.UtcNow;

        // Se solicitado e houver GrupoId, atualiza as parcelas futuras
        if (atualizarFuturas && despesa.GrupoId.HasValue)
        {
            var futuras = await context.Despesas
                .Where(d => d.GrupoId == despesa.GrupoId && d.Data > despesa.Data && d.Id != despesa.Id && d.DeletedAt == null)
                .ToListAsync();

            foreach (var futura in futuras)
            {
                futura.Descricao = descricao;
                futura.Valor = valor;
                futura.CategoriaId = categoriaId;
                // Calculamos a diferença em meses entre a data editada e a original da parcela futura
                // Para manter a coerência de vencimento. Mas o jeito mais fácil é só não mexer no dia.
                // Vou deixar Data e Vencimento como estavam (as futuras mantêm seus próprios meses).
                futura.UpdatedAt = DateTime.UtcNow;
            }
        }

        await context.SaveChangesAsync();
        NotificarAlteracaoDados();
    }

    public async Task SetDespesaPagaAsync(Guid id, bool paga)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var despesa = await context.Despesas.FirstOrDefaultAsync(d => d.Id == id && d.DeletedAt == null);
        if (despesa is null)
        {
            return;
        }

        despesa.Paga = paga;
        despesa.DataPagamento = paga ? DateTime.Now : null;
        despesa.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();
        NotificarAlteracaoDados();
    }

    public async Task DeleteDespesaAsync(Guid id, bool excluirFuturas = false)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var despesa = await context.Despesas.FirstOrDefaultAsync(d => d.Id == id);
        if (despesa is null)
        {
            return;
        }

        despesa.DeletedAt = DateTime.UtcNow;
        despesa.UpdatedAt = despesa.DeletedAt.Value;

        if (excluirFuturas && despesa.GrupoId.HasValue)
        {
            var futuras = await context.Despesas
                .Where(d => d.GrupoId == despesa.GrupoId && d.Data > despesa.Data && d.Id != despesa.Id && d.DeletedAt == null)
                .ToListAsync();

            foreach (var futura in futuras)
            {
                futura.DeletedAt = DateTime.UtcNow;
                futura.UpdatedAt = futura.DeletedAt.Value;
            }
        }

        await context.SaveChangesAsync();
        NotificarAlteracaoDados();
    }

    public async Task<SyncPackage> CreateSyncPackageAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        return new SyncPackage
        {
            ExportedAtUtc = DateTime.UtcNow,
            LastChangedAtUtc = await GetLastChangedAtUtcAsync(),
            Categorias = await context.Categorias.AsNoTracking().ToListAsync(),
            Receitas = await context.Receitas.AsNoTracking().ToListAsync(),
            Despesas = await context.Despesas.AsNoTracking().ToListAsync()
        };
    }

    public async Task<bool> ApplySyncPackageAsync(SyncPackage package)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        bool hasChanges = false;
        bool hasCategoriaChanges = false;

        var categoriasPorId = await context.Categorias.ToDictionaryAsync(x => x.Id);
        var categoriasAtivasPorChave = new Dictionary<(string Nome, string Tipo), Categoria>();
        foreach (var cat in categoriasPorId.Values)
        {
            if (cat.DeletedAt == null)
            {
                categoriasAtivasPorChave.TryAdd((cat.Nome.ToLowerInvariant(), cat.Tipo.ToLowerInvariant()), cat);
            }
        }

        foreach (var categoria in package.Categorias)
        {
            if (categoria.DeletedAt != null)
            {
                if (categoriasPorId.TryGetValue(categoria.Id, out var existingDeleted) &&
                    categoria.UpdatedAt > existingDeleted.UpdatedAt)
                {
                    existingDeleted.DeletedAt = categoria.DeletedAt;
                    existingDeleted.UpdatedAt = categoria.UpdatedAt;
                    hasChanges = true;
                    hasCategoriaChanges = true;
                }
                continue;
            }

            if (!categoriasPorId.TryGetValue(categoria.Id, out var existing))
            {
                categoriasAtivasPorChave.TryGetValue(
                    (categoria.Nome.ToLowerInvariant(), categoria.Tipo.ToLowerInvariant()),
                    out existing);
            }

            if (existing is null)
            {
                context.Categorias.Add(categoria);
                categoriasPorId[categoria.Id] = categoria;
                categoriasAtivasPorChave.TryAdd((categoria.Nome.ToLowerInvariant(), categoria.Tipo.ToLowerInvariant()), categoria);
                hasChanges = true;
                hasCategoriaChanges = true;
                continue;
            }

            if (existing.Id != categoria.Id)
            {
                foreach (var r in package.Receitas.Where(r => r.CategoriaId == categoria.Id))
                {
                    r.CategoriaId = existing.Id;
                }
                foreach (var d in package.Despesas.Where(d => d.CategoriaId == categoria.Id))
                {
                    d.CategoriaId = existing.Id;
                }
            }

            if (categoria.UpdatedAt > existing.UpdatedAt)
            {
                existing.Nome = categoria.Nome;
                existing.Tipo = categoria.Tipo;
                existing.UpdatedAt = categoria.UpdatedAt;
                hasChanges = true;
                hasCategoriaChanges = true;
            }
        }

        if (hasCategoriaChanges)
        {
            await context.SaveChangesAsync();
        }

        var receitasPorId = await context.Receitas.ToDictionaryAsync(x => x.Id);
        bool hasLancamentoChanges = false;

        foreach (var receita in package.Receitas)
        {
            if (!receitasPorId.TryGetValue(receita.Id, out var existing))
            {
                context.Receitas.Add(receita);
                receitasPorId[receita.Id] = receita;
                hasChanges = true;
                hasLancamentoChanges = true;
                continue;
            }

            if (receita.UpdatedAt > existing.UpdatedAt)
            {
                context.Entry(existing).CurrentValues.SetValues(receita);
                hasChanges = true;
                hasLancamentoChanges = true;
            }
        }

        var despesasPorId = await context.Despesas.ToDictionaryAsync(x => x.Id);

        foreach (var despesa in package.Despesas)
        {
            if (!despesasPorId.TryGetValue(despesa.Id, out var existing))
            {
                context.Despesas.Add(despesa);
                despesasPorId[despesa.Id] = despesa;
                hasChanges = true;
                hasLancamentoChanges = true;
                continue;
            }

            if (despesa.UpdatedAt > existing.UpdatedAt)
            {
                context.Entry(existing).CurrentValues.SetValues(despesa);
                hasChanges = true;
                hasLancamentoChanges = true;
            }
        }

        if (hasLancamentoChanges)
        {
            await context.SaveChangesAsync();
        }

        if (hasChanges)
        {
            NotificarAlteracaoDados();
        }

        return hasChanges;
    }

    public async Task DeduplicateCategoriasAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var activeCategorias = await context.Categorias
            .Where(c => c.DeletedAt == null)
            .ToListAsync();

        var groups = activeCategorias
            .GroupBy(c => (c.Nome.Trim().ToLowerInvariant(), c.Tipo.Trim().ToLowerInvariant()))
            .Where(g => g.Count() > 1);

        bool changes = false;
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
                changes = true;
            }
        }

        if (changes)
        {
            await context.SaveChangesAsync();
            NotificarAlteracaoDados();
        }
    }

    public async Task ResetLocalDataAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        await context.Database.ExecuteSqlRawAsync("DELETE FROM Despesas; DELETE FROM Receitas; DELETE FROM Categorias;");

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
        NotificarAlteracaoDados();
    }
}

public record CategoriaOperationResult(bool Success, string? ErrorMessage, Categoria? Categoria = null);
