using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StockpileManagement.Api.Stockpiles.Entities;

[Table("stockpile")]
public record Stockpile
{
    [Key]
    [Column("id")]
    public long ID { get; init; }
    [Required]
    [Column("name")]
    public required string Name { get; init; }
    [Column("gtin")]
    public string? GTIN { get; init; }
    [Column("expiry_date")]
    public DateTime ExpiryDate { get; init; }
    [Column("location")]
    public string? Location { get; init; }
    [Required]
    [Column("quantity")]
    public required int Quantity { get; init; }
    [Required]
    [Column("update_at")]
    public required DateTime UpdateAt { get; init; }
    [Required]
    [Column("local_revision")]
    public required int LocalRevision { get; init; }
}