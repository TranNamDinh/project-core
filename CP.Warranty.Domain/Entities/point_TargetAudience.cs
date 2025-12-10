using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class point_TargetAudience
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

    public bool IsActive { get; set; }

    public string? Type { get; set; }

    public string? Description { get; set; }

    public int Count { get; set; }

    public bool IsFilterProfile { get; set; }

    public string? Source { get; set; }

    public virtual ICollection<point_ActionRuleSetting> point_ActionRuleSettings { get; set; } = new List<point_ActionRuleSetting>();

    public virtual ICollection<point_BaseSetting> point_BaseSettings { get; set; } = new List<point_BaseSetting>();

    public virtual ICollection<point_EventSetting> point_EventSettings { get; set; } = new List<point_EventSetting>();

    public virtual ICollection<point_EventSubscriptionHeader> point_EventSubscriptionHeaders { get; set; } = new List<point_EventSubscriptionHeader>();

    public virtual ICollection<point_Gift> point_Gifts { get; set; } = new List<point_Gift>();

    public virtual ICollection<point_NonPurchaseSetting> point_NonPurchaseSettings { get; set; } = new List<point_NonPurchaseSetting>();

    public virtual ICollection<point_ProductCategorySetting> point_ProductCategorySettings { get; set; } = new List<point_ProductCategorySetting>();

    public virtual ICollection<point_ProductSetting> point_ProductSettings { get; set; } = new List<point_ProductSetting>();

    public virtual ICollection<point_ReferralSetting> point_ReferralSettingRefereeTargetAudiences { get; set; } = new List<point_ReferralSetting>();

    public virtual ICollection<point_ReferralSetting> point_ReferralSettingReferrerTargetAudiences { get; set; } = new List<point_ReferralSetting>();

    public virtual ICollection<point_SenioritySetting> point_SenioritySettings { get; set; } = new List<point_SenioritySetting>();

    public virtual ICollection<point_TargetAudienceDetail> point_TargetAudienceDetails { get; set; } = new List<point_TargetAudienceDetail>();
}
