namespace ManyControl.Models;

public sealed class CategoriaOption
{
    public static readonly CategoriaOption SemCategoria = new(null, "Sem categoria");

    public Guid? Id { get; }
    public string Nome { get; }

    public CategoriaOption(Guid? id, string nome)
    {
        Id = id;
        Nome = nome;
    }

    public override string ToString() => Nome;
}

public sealed class CategoriaFiltroOption
{
    public static readonly CategoriaFiltroOption Todas = new(null, false, "Todas as categorias");
    public static readonly CategoriaFiltroOption SemCategoria = new(null, true, "Sem categoria");

    public Guid? CategoriaId { get; }
    public bool ApenasSemCategoria { get; }
    public string Nome { get; }

    public bool IsTodas => !CategoriaId.HasValue && !ApenasSemCategoria;

    public CategoriaFiltroOption(Guid? categoriaId, bool apenasSemCategoria, string nome)
    {
        CategoriaId = categoriaId;
        ApenasSemCategoria = apenasSemCategoria;
        Nome = nome;
    }

    public override string ToString() => Nome;
}
