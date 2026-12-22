using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StockpileManagement.Api.AppUsers.Entities;
using StockpileManagement.Api.Data;

namespace StockpileManagement.Api.AppUsers.Services;

public class ApplicationUserService(StockpileManagementContext DBContext,
    IPasswordHasher<ApplicationUser> PasswordHasher) : IApplicationUserService
{
    public async Task<ApplicationUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await DBContext.ApplicationUsers.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }
    public async 
    Task<ApplicationUser?> ValidateUserCredentialsAsync(string email, string password, CancellationToken cancellationToken)
    {
        var user = await GetByEmailAsync(email, cancellationToken);
        if (user == null)
        {
            return null;
        }
        PasswordVerificationResult verificationResult = PasswordHasher.VerifyHashedPassword(user, user.PasswordHash, password);

        return verificationResult == PasswordVerificationResult.Success ? user : null;
    }

    public async Task<ApplicationUser> CreateAsync(ApplicationUser user, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> UpdateAsync(ApplicationUser user, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var user = await DBContext.ApplicationUsers.FindAsync([id], cancellationToken);
        if (user == null)
        {
             return false;
        }

        DBContext.ApplicationUsers.Remove(user);
        await DBContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}