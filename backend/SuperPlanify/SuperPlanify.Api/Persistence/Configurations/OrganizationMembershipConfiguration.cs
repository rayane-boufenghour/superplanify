using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SuperPlanify.Api.Persistence.Entities;
using SuperPlanify.Api.Persistence.Enums;

namespace SuperPlanify.Api.Persistence.Configurations;

public class OrganizationMembershipConfiguration
    : IEntityTypeConfiguration<OrganizationMembership>
{
    public void Configure(
        EntityTypeBuilder<OrganizationMembership> builder)
    {
        builder.ToTable("organization_memberships");

        builder.HasKey(m => new
            {
                m.OrganizationId,
                m.UserId
            })
            .HasName("organization_memberships_pkey");

        builder.Property(m => m.OrganizationId)
            .HasColumnName("organization_id");

        builder.Property(m => m.UserId)
            .HasColumnName("user_id");

        builder.Property(m => m.Role)
            .HasColumnName("role")
            .HasColumnType("organization_membership_role")
            .HasDefaultValue(OrganizationMembershipRole.Member)
            .IsRequired();

        builder.Property(m => m.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.Property(m => m.InvitedByUserId)
            .HasColumnName("invited_by_user_id");

        builder.HasOne(m => m.Organization)
            .WithMany(o => o.Memberships)
            .HasForeignKey(m => m.OrganizationId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName(
                "organization_memberships_organization_id_fkey");

        builder.HasOne(m => m.User)
            .WithMany()
            .HasForeignKey(m => m.UserId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName(
                "organization_memberships_user_id_fkey");

        builder.HasOne(m => m.InvitedByUser)
            .WithMany()
            .HasForeignKey(m => m.InvitedByUserId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName(
                "organization_memberships_invited_by_user_id_fkey");

        builder.HasIndex(m => m.UserId)
            .HasDatabaseName(
                "ix_organization_memberships_user_id");
    }
}