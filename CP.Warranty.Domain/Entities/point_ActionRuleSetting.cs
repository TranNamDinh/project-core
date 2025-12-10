using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class point_ActionRuleSetting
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

    public DateTime? EffectiveFrom { get; set; }

    public DateTime? EffectiveTo { get; set; }

    public string? Cron { get; set; }

    public DateTime? StartDateTime { get; set; }

    public DateTime? EndDateTime { get; set; }

    public string? StartTime { get; set; }

    public string? EndTime { get; set; }

    public string? ActionFilter { get; set; }

    public int? Value { get; set; }

    public decimal? PointValue { get; set; }

    public decimal? CoinValue { get; set; }

    public int? MaxSet { get; set; }

    public int Type { get; set; }

    public int? MaxSetPerAction { get; set; }

    public string? TimeZone { get; set; }

    public bool IsActive { get; set; }

    public int? ActionId { get; set; }

    public int? TargetAudienceId { get; set; }

    public int? CampaignId { get; set; }

    public string? TargetAudienceCode { get; set; }

    public string? Source { get; set; }

    public virtual point_Action? Action { get; set; }

    public virtual point_Campaign? Campaign { get; set; }

    public virtual point_TargetAudience? TargetAudience { get; set; }
}
