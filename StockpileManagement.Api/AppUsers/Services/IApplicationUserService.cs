using StockpileManagement.Api.AppUsers.Entities;

namespace StockpileManagement.Api.AppUsers.Services;

public interface IApplicationUserService
{
    Task<ApplicationUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<ApplicationUser?> ValidateUserCredentialsAsync(string email, string password, CancellationToken cancellationToken);
    Task<ApplicationUser> CreateAsync(ApplicationUser user, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(ApplicationUser user, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(long id, CancellationToken cancellationToken = default);
}