using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using SuperPlanify.Api.Persistence.Entities;

namespace SuperPlanify.Api.Persistence;

public class SuperPlanifyDbContext : DbContext
{
    public SuperPlanifyDbContext(
        DbContextOptions<SuperPlanifyDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<Organization> Organizations
        => Set<Organization>();

    public DbSet<OrganizationMembership> OrganizationMemberships
        => Set<OrganizationMembership>();
    
    public DbSet<Schedule> Schedules => Set<Schedule>();
    
    public DbSet<Activity> Activities => Set<Activity>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<EventException> EventExceptions
        => Set<EventException>();
    public DbSet<OrganizationCustomField> OrganizationCustomFields
        => Set<OrganizationCustomField>();
    public DbSet<ActivityCustomFieldValue> ActivityCustomFieldValues
        => Set<ActivityCustomFieldValue>();

    public DbSet<EventCustomFieldValue> EventCustomFieldValues
        => Set<EventCustomFieldValue>();
    public DbSet<EventExceptionCustomFieldOverride> EventExceptionCustomFieldOverrides
        => Set<EventExceptionCustomFieldOverride>();
    public DbSet<Invitation> Invitations
        => Set<Invitation>();

    protected override void ConfigureConventions(
        ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);

        configurationBuilder.Conventions.Remove(
            typeof(ForeignKeyIndexConvention));
    }

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(SuperPlanifyDbContext).Assembly);
    }
}