using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class point_Rank
{
    public int Id { get; set; }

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

    public bool IsActive { get; set; }

    public string? Source { get; set; }

    public string? NameUnSign { get; set; }

    public virtual ICollection<point_MemberLoyaltyInfo> point_MemberLoyaltyInfoRanks { get; set; } = new List<point_MemberLoyaltyInfo>();

    public virtual ICollection<point_MemberLoyaltyInfo> point_MemberLoyaltyInfoTempRanks { get; set; } = new List<point_MemberLoyaltyInfo>();

    public virtual ICollection<point_RankSetting> point_RankSettings { get; set; } = new List<point_RankSetting>();
}
