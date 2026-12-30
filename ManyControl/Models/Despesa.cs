using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ManyControl.Models;

public class Despesa
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Descricao { get; set; } = string.Empty;

    public decimal Valor { get; set; }

    public DateTime Data { get; set; }

    public DateTime? Vencimento { get; set; }

    public Guid? CategoriaId { get; set; }

    public Categoria? Categoria { get; set; }

    public bool Recorrente { get; set; }
 
    public bool Paga { get; set; }

    public DateTime? DataPagamento { get; set; }

    public Guid? GrupoId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? DeletedAt { get; set; }

    [NotMapped]
    [JsonIgnore]
    public bool IsAtrasada => !Paga && Vencimento.HasValue && Vencimento.Value.Date < DateTime.Today;

    [NotMapped]
    [JsonIgnore]
    public bool IsVencendoEmBreve
    {
        get
        {
            if (Paga || !Vencimento.HasValue)
            {
                return false;
            }

            var hoje = DateTime.Today;
            var venc = Vencimento.Value.Date;
            return venc >= hoje && venc <= hoje.AddDays(3);
        }
    }

    [NotMapped]
    [JsonIgnore]
    public bool HasAlertaVencimento => IsAtrasada || IsVencendoEmBreve;

    [NotMapped]
    [JsonIgnore]
    public string AlertaVencimentoTexto
    {
        get
        {
            if (IsAtrasada)
            {
                return "⚠ ATRASADA";
            }

            if (IsVencendoEmBreve && Vencimento.HasValue)
            {
                var dias = (Vencimento.Value.Date - DateTime.Today).Days;
                return dias switch
                {
                    0 => "⏰ VENCE HOJE",
                    1 => "⏰ VENCE AMANHÃ",
                    _ => $"⏰ VENCE EM {dias}D"
                };
            }

            return string.Empty;
        }
    }

    [NotMapped]
    [JsonIgnore]
    public string AlertaVencimentoCor => "#FFFFFF";

    [NotMapped]
    [JsonIgnore]
    public string AlertaVencimentoFundo => IsAtrasada ? "#DC2626" : "#D97706";
}
