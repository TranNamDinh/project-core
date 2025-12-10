using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class promo_RewardUsedTransaction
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

    public int RedemptionItemId { get; set; }

    public string? MemberCode { get; set; }

    public int Quantity { get; set; }

    public DateTime? UsedDate { get; set; }

    public string? Note { get; set; }
}
