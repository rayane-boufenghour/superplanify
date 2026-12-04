using Microsoft.EntityFrameworkCore;
using SuperPlanify.Api.Persistence.Entities;

namespace SuperPlanify.Api.Persistence;

public class SuperPlanifyDbContext : DbContext
{
    public SuperPlanifyDbContext(DbContextOptions<SuperPlanifyDbContext> options) : base(options)
    {
        
    }

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SuperPlanifyDbContext).Assembly);
    }
}
