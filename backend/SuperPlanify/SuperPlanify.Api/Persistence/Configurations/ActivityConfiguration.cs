using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SuperPlanify.Api.Persistence.Entities;

namespace SuperPlanify.Api.Persistence.Configurations;

public class ActivityConfiguration
    : IEntityTypeConfiguration<Activity>
{
    public void Configure(EntityTypeBuilder<Activity> builder)
    {
        builder.ToTable("activities");

        builder.HasKey(a => a.Id)
            .HasName("activities_pkey");

        builder.Property(a => a.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(a => a.OrganizationId)
            .HasColumnName("organization_id")
            .IsRequired();

        builder.Property(a => a.Title)
            .HasColumnName("title")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(a => a.Description)
            .HasColumnName("description");

        builder.Property(a => a.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.Property(a => a.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.HasOne(a => a.Organization)
            .WithMany(o => o.Activities)
            .HasForeignKey(a => a.OrganizationId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName(
                "activities_organization_id_fkey");

        builder.HasIndex(a => a.OrganizationId)
            .HasDatabaseName(
                "ix_activities_organization_id");
    }
}