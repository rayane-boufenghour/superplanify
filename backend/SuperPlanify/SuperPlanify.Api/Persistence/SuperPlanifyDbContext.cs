using Microsoft.EntityFrameworkCore;

namespace SuperPlanify.Api.Persistence;

public class SuperPlanifyDbContext : DbContext
{
    public SuperPlanifyDbContext(DbContextOptions<SuperPlanifyDbContext> options) : base(options)
    {
        
    }
}
