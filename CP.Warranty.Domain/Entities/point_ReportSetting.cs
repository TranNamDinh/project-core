using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class point_ReportSetting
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

    public decimal TotalEstimateCost { get; set; }

    public decimal CoinValue { get; set; }

    public int ActiveDayRequired { get; set; }
}
