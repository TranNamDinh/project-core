using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class rewards_RewardTargetAudience
{
    public int Id { get; set; }

    public DateTime CreationTime { get; set; }

    public long? CreatorUserId { get; set; }

    public DateTime? LastModificationTime { get; set; }

    public long? LastModifierUserId { get; set; }

    public bool IsDeleted { get; set; }

    public long? DeleterUserId { get; set; }

    public DateTime? DeletionTime { get; set; }

    public int TenantId { get; set; }

    public string? TargetAudienceName { get; set; }

    public string? Description { get; set; }

    public string? Status { get; set; }

    public int? TargetAudienceLinkID { get; set; }

    public virtual ICollection<rewards_VoucherUser> rewards_VoucherUsers { get; set; } = new List<rewards_VoucherUser>();
}
