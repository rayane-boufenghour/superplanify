using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SuperPlanify.Api.Persistence.Entities;
using SuperPlanify.Api.Persistence.Enums;

namespace SuperPlanify.Api.Persistence.Configurations;

public class InvitationConfiguration
    : IEntityTypeConfiguration<Invitation>
{
    public void Configure(EntityTypeBuilder<Invitation> builder)
    {
        builder.ToTable("invitations");

        builder.HasKey(i => i.Id)
            .HasName("invitations_pkey");

        builder.Property(i => i.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(i => i.InviterId)
            .HasColumnName("inviter_id")
            .IsRequired();

        builder.Property(i => i.InvitedEmail)
            .HasColumnName("invited_email")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(i => i.OrganizationId)
            .HasColumnName("organization_id")
            .IsRequired();

        builder.Property(i => i.Status)
            .HasColumnName("status")
            .HasColumnType("invitation_status")
            .HasDefaultValue(InvitationStatus.Pending)
            .IsRequired();

        builder.Property(i => i.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.Property(i => i.DeclinedAt)
            .HasColumnName("declined_at")
            .HasColumnType("timestamptz");

        builder.HasOne(i => i.Inviter)
            .WithMany()
            .HasForeignKey(i => i.InviterId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("invitations_inviter_id_fkey");

        builder.HasOne(i => i.Organization)
            .WithMany(o => o.Invitations)
            .HasForeignKey(i => i.OrganizationId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("invitations_organization_id_fkey");

        builder.HasIndex(i => new
            {
                i.OrganizationId,
                i.InvitedEmail
            })
            .IsUnique()
            .HasDatabaseName(
                "uq_invitations_organization_email");
    }
}