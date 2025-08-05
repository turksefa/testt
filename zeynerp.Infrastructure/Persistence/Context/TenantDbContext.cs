using Microsoft.EntityFrameworkCore;

namespace zeynerp.Infrastructure.Persistence.Context
{
    public class TenantDbContext : DbContext
    {
        public TenantDbContext(DbContextOptions<TenantDbContext> options) : base(options)
        {
            
        }
    }
}