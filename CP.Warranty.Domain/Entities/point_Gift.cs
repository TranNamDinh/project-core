using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class point_Gift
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

    public string? Code { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public string? Introduce { get; set; }

    public string? FullGiftCategoryCode { get; set; }

    public string? Producer { get; set; }

    public string? Vendor { get; set; }

    public DateTime EffectiveFrom { get; set; }

    public DateTime EffectiveTo { get; set; }

    public decimal RequiredCoin { get; set; }

    public string? Status { get; set; }

    public decimal TotalQuantity { get; set; }

    public decimal UsedQuantity { get; set; }

    public decimal RemainingQuantity { get; set; }

    public bool IsEGift { get; set; }

    public string? Tag { get; set; }

    public string? ReferenceCode { get; set; }

    public int? TargetAudienceId { get; set; }

    public int? GiftGroupId { get; set; }

    public decimal? Amount { get; set; }

    public string? GiftType { get; set; }

    public string? TargetAudienceType { get; set; }

    public int? GiftTargetAudienceID { get; set; }

    public virtual point_GiftGroup? GiftGroup { get; set; }

    public virtual point_TargetAudience? TargetAudience { get; set; }

    public virtual ICollection<point_EGift> point_EGifts { get; set; } = new List<point_EGift>();

    public virtual ICollection<point_GiftGroupDetail> point_GiftGroupDetails { get; set; } = new List<point_GiftGroupDetail>();

    public virtual ICollection<point_GiftRedeemTransaction> point_GiftRedeemTransactions { get; set; } = new List<point_GiftRedeemTransaction>();
}
