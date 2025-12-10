using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class point_RankSetting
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

    public int? RankId { get; set; }

    public decimal PointValue { get; set; }

    public decimal CoinValue { get; set; }

    public DateTime EffectiveFrom { get; set; }

    public DateTime EffectiveTo { get; set; }

    public bool IsActive { get; set; }

    public string? Description { get; set; }

    public int CampaignId { get; set; }

    public string? Source { get; set; }

    public virtual point_Campaign Campaign { get; set; } = null!;

    public virtual point_Rank? Rank { get; set; }
}
