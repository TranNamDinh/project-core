using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class rewards_VoucherUser
{
    public int Id { get; set; }

    public DateTime CreationTime { get; set; }

    public long? CreatorUserId { get; set; }

    public DateTime? LastModificationTime { get; set; }

    public long? LastModifierUserId { get; set; }

    public int TenantId { get; set; }

    public string? Name { get; set; }

    public string? Phone { get; set; }

    public string? ZaloChatID { get; set; }

    public string? Email { get; set; }

    public string? FacebookID { get; set; }

    public string? MemberCode { get; set; }

    public string? CommunicationLanguage { get; set; }

    public string? CommunicationChannels { get; set; }

    public int? TargetAudienceLinkID { get; set; }

    public int? RewardTargetAudienceID { get; set; }

    public virtual rewards_RewardTargetAudience? RewardTargetAudience { get; set; }
}
