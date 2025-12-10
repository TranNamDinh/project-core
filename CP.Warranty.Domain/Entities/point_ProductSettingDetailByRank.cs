using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class point_ProductSettingDetailByRank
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

    public int ProductSettingDetailId { get; set; }

    public int RankId { get; set; }

    public decimal PointValue { get; set; }

    public decimal CoinValue { get; set; }

    public bool IsActive { get; set; }

    public string? Source { get; set; }

    public decimal FromQuantity { get; set; }

    public decimal ToQuantity { get; set; }

    public virtual point_ProductSettingDetail ProductSettingDetail { get; set; } = null!;
}
