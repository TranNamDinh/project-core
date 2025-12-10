using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class point_CampaignOverview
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

    public int Month { get; set; }

    public int Year { get; set; }

    public string? CampaignCode { get; set; }

    public string? CampaignName { get; set; }

    public string? SettingCode { get; set; }

    public decimal Revenue { get; set; }

    public decimal TotalMember { get; set; }

    public DateTime CalculateDate { get; set; }
}
