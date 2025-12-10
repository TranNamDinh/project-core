using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class point_ProductSettingDetail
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

    public int ProductSettingId { get; set; }

    public int? ProductId { get; set; }

    public int Value { get; set; }

    public decimal PointValue { get; set; }

    public decimal CoinValue { get; set; }

    public decimal MaxSet { get; set; }

    public bool IsActive { get; set; }

    public DateTime EffectiveFrom { get; set; }

    public DateTime EffectiveTo { get; set; }

    public string? Source { get; set; }

    public string? DepartmentCode { get; set; }

    public string? DetailType { get; set; }

    public virtual point_Product? Product { get; set; }

    public virtual point_ProductSetting ProductSetting { get; set; } = null!;

    public virtual ICollection<point_ProductSettingDetailByRank> point_ProductSettingDetailByRanks { get; set; } = new List<point_ProductSettingDetailByRank>();
}
