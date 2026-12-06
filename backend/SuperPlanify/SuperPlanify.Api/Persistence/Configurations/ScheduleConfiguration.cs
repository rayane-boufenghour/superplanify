using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SuperPlanify.Api.Persistence.Entities;

namespace SuperPlanify.Api.Persistence.Configurations;

public class ScheduleConfiguration
    : IEntityTypeConfiguration<Schedule>
{
    public void Configure(EntityTypeBuilder<Schedule> builder)
    {
        builder.ToTable("schedules");

        builder.HasKey(s => s.Id)
            .HasName("schedules_pkey");

        builder.Property(s => s.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(s => s.OrganizationId)
            .HasColumnName("organization_id")
            .IsRequired();

        builder.Property(s => s.Name)
            .HasColumnName("name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(s => s.Description)
            .HasColumnName("description");

        builder.Property(s => s.Settings)
            .HasColumnName("settings")
            .HasColumnType("jsonb")
            .HasDefaultValueSql("'{}'::jsonb")
            .IsRequired();

        builder.Property(s => s.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.Property(s => s.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.HasOne(s => s.Organization)
            .WithMany(o => o.Schedules)
            .HasForeignKey(s => s.OrganizationId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName(
                "schedules_organization_id_fkey");

        builder.HasIndex(s => s.OrganizationId)
            .HasDatabaseName(
                "ix_schedules_organization_id");
    }
}