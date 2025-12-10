using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class surveys_SurveyInfo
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

    public string Code { get; set; } = null!;

    public string? Name { get; set; }

    public string? Status { get; set; }

    public int? TargetAudienceID { get; set; }

    public string? DescriptionVN { get; set; }

    public string? ImageLink { get; set; }

    public bool IsImmediately { get; set; }

    public DateTime? EffectiveFrom { get; set; }

    public DateTime? EffectiveTo { get; set; }

    public string? OccurType { get; set; }

    public string? Cron { get; set; }

    public DateTime? PublishTime { get; set; }

    public string? Channel { get; set; }

    public string? DescriptionEN { get; set; }

    public string? TargetAudienceType { get; set; }
}
