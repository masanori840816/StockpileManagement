using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StockpileManagement.Api.AppUsers.Entities;

[Table("application_user")]
public class ApplicationUser
{
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long ID { get; set; }
    [Required]
    [Column("user_name")]
    public required string UserName { get; set; }
    [Required]
    [Column("email")]
    public required string Email { get; set; }
    [Required]
    [Column("password")]
    public required string PasswordHash { get; set; }
    [Required]
    [Column("last_update_date")]
    public required DateTime LastUpdateDate { get; set; }
}