using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobsService.Domain.Entities;

[Table("jobs")]
public class JobEntity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Required, MaxLength(20)]
    [Column("symbol")]
    public string Symbol { get; set; } = default!;

    [Required, MaxLength(50)]
    [Column("buy_exchange")]
    public string BuyExchange { get; set; } = default!;

    [Required, MaxLength(10)]
    [Column("buy_contract")]
    public string BuyContract { get; set; } = default!;

    [Required, MaxLength(50)]
    [Column("sell_exchange")]
    public string SellExchange { get; set; } = default!;

    [Required, MaxLength(10)]
    [Column("sell_contract")]
    public string SellContract { get; set; } = default!;

    [Required, MaxLength(10)]
    [Column("type")]
    public string Type { get; set; } = default!;

    [Required, MaxLength(10)]
    [Column("state")]
    public string State { get; set; } = default!;

    [Column("spread_perc")]
    public decimal SpreadPerc { get; set; }

    [Column("size")]
    public decimal Size { get; set; }

    [Column("chunk_size")]
    public decimal ChunkSize { get; set; }

    [Required, MaxLength(10)]
    [Column("margin_type")]
    public string MarginType { get; set; } = default!;

    [Column("leverage")]
    public short Leverage { get; set; }

    [Column("created_at")]
    public DateTimeOffset CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTimeOffset UpdatedAt { get; set; }
}
