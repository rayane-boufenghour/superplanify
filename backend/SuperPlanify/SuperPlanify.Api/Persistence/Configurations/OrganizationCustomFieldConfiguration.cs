using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SuperPlanify.Api.Persistence.Entities;

namespace SuperPlanify.Api.Persistence.Configurations;

public class OrganizationCustomFieldConfiguration
    : IEntityTypeConfiguration<OrganizationCustomField>
{
    public void Configure(
        EntityTypeBuilder<OrganizationCustomField> builder)
    {
        builder.ToTable("organization_custom_fields");

        builder.HasKey(f => f.Id)
            .HasName("organization_custom_fields_pkey");

        builder.Property(f => f.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(f => f.OrganizationId)
            .HasColumnName("organization_id")
            .IsRequired();

        builder.Property(f => f.Name)
            .HasColumnName("name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(f => f.Definition)
            .HasColumnName("definition")
            .HasColumnType("jsonb")
            .IsRequired();

        builder.HasOne(f => f.Organization)
            .WithMany(o => o.CustomFields)
            .HasForeignKey(f => f.OrganizationId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName(
                "organization_custom_fields_organization_id_fkey");

        builder.HasIndex(f => new
            {
                f.OrganizationId,
                f.Name
            })
            .IsUnique()
            .HasDatabaseName(
                "uq_organization_custom_fields_organization_name");
    }
}