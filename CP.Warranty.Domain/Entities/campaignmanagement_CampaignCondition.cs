using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class campaignmanagement_CampaignCondition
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

    public int? CampaignID { get; set; }

    public int? ProductID { get; set; }

    public decimal? RequireQty { get; set; }

    public decimal? RequireAmo { get; set; }
}
