using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class point_Campaign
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

    public string? Name { get; set; }

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public DateTime EffectiveFrom { get; set; }

    public DateTime EffectiveTo { get; set; }

    public decimal EstimatedMembers { get; set; }

    public decimal EstimatedBudget { get; set; }

    public decimal EstimatedRevenue { get; set; }

    public string? Approver { get; set; }

    public DateTime? ApproveDate { get; set; }

    public int? ApproveUserId { get; set; }

    public string? Source { get; set; }

    public string? CampaignType { get; set; }

    public virtual ICollection<point_ActionRuleSetting> point_ActionRuleSettings { get; set; } = new List<point_ActionRuleSetting>();

    public virtual ICollection<point_BaseSetting> point_BaseSettings { get; set; } = new List<point_BaseSetting>();

    public virtual ICollection<point_EventSetting> point_EventSettings { get; set; } = new List<point_EventSetting>();

    public virtual ICollection<point_NonPurchaseSetting> point_NonPurchaseSettings { get; set; } = new List<point_NonPurchaseSetting>();

    public virtual ICollection<point_ProductCategorySetting> point_ProductCategorySettings { get; set; } = new List<point_ProductCategorySetting>();

    public virtual ICollection<point_ProductSetting> point_ProductSettings { get; set; } = new List<point_ProductSetting>();

    public virtual ICollection<point_RankSetting> point_RankSettings { get; set; } = new List<point_RankSetting>();

    public virtual ICollection<point_ReferralSetting> point_ReferralSettings { get; set; } = new List<point_ReferralSetting>();

    public virtual ICollection<point_ReferralTransaction> point_ReferralTransactions { get; set; } = new List<point_ReferralTransaction>();

    public virtual ICollection<point_SenioritySetting> point_SenioritySettings { get; set; } = new List<point_SenioritySetting>();
}
