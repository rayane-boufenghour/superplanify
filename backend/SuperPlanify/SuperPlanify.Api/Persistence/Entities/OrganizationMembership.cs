using SuperPlanify.Api.Persistence.Enums;

namespace SuperPlanify.Api.Persistence.Entities;

public class OrganizationMembership
{
    public long OrganizationId { get; set; }
    public Organization Organization { get; set; } = null!;

    public long UserId { get; set; }
    public User User { get; set; } = null!;

    public OrganizationMembershipRole Role { get; set; }
        = OrganizationMembershipRole.Member;

    public required DateTime CreatedAt { get; set; }

    public long InvitedByUserId { get; set; }
    public User InvitedByUser { get; set; } = null!;
}