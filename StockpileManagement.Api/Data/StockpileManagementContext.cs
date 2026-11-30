using Microsoft.EntityFrameworkCore;

namespace StockpileManagement.Api.Data;

public class StockpileManagementContext : DbContext
{
    public StockpileManagementContext(DbContextOptions<StockpileManagementContext> options)
        : base(options)
    {
    }

}