using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class point_EventSettingAmount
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

    public int? EventSettingId { get; set; }

    public decimal Amount { get; set; }

    public decimal CoinValue { get; set; }

    public decimal PointValue { get; set; }

    public bool IsActive { get; set; }

    public string? Source { get; set; }

    public virtual point_EventSetting? EventSetting { get; set; }
}
