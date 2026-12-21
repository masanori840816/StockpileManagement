using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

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

    public static ApplicationUser Create(string userName, string email, string password)
    {
        var result = new ApplicationUser
        {
            UserName = userName,
            Email = email,
            PasswordHash = "",
            LastUpdateDate = DateTime.UtcNow,
        };
        result.PasswordHash = new PasswordHasher<ApplicationUser>()
            .HashPassword(result, password);
        return result;
    }
     public void Update(string userName, string email, string password)
    {
        this.UserName = userName;
        this.Email = email;
        this.PasswordHash = new PasswordHasher<ApplicationUser>()
            .HashPassword(this, password);
        this.LastUpdateDate = DateTime.Now.ToUniversalTime();
    }
}