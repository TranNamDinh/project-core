using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class gamification_Quest
{
    public long Id { get; set; }

    public DateTime CreationTime { get; set; }

    public long? CreatorUserId { get; set; }

    public DateTime? LastModificationTime { get; set; }

    public long? LastModifierUserId { get; set; }

    public bool IsDeleted { get; set; }

    public long? DeleterUserId { get; set; }

    public DateTime? DeletionTime { get; set; }

    public int? TenantId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string? Avatar { get; set; }

    public string? LinkAvatar { get; set; }

    public string Status { get; set; } = null!;

    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    public string? Rewarding { get; set; }

    public string? Tag { get; set; }

    public virtual ICollection<gamification_Mission> gamification_Missions { get; set; } = new List<gamification_Mission>();

    public virtual ICollection<gamification_QuestGroupDetail> gamification_QuestGroupDetails { get; set; } = new List<gamification_QuestGroupDetail>();
}
