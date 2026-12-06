using SuperPlanify.Api.Persistence.Enums;

namespace SuperPlanify.Api.Persistence.Entities;

public class Invitation
{
    public long Id { get; set; }

    public long InviterId { get; set; }
    public User Inviter { get; set; } = null!;

    public required string InvitedEmail { get; set; }

    public long OrganizationId { get; set; }
    public Organization Organization { get; set; } = null!;

    public InvitationStatus Status { get; set; }
        = InvitationStatus.Pending;

    public required DateTime CreatedAt { get; set; }

    public DateTime? AcceptedAt { get; set; }
    public DateTime? DeclinedAt { get; set; }
}