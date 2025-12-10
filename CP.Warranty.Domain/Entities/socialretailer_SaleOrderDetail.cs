using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class socialretailer_SaleOrderDetail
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

    public Guid OrderDetailGuid { get; set; }

    public string? ProductCode { get; set; }

    public int Quantity { get; set; }

    public float Discount { get; set; }

    public float Price { get; set; }

    public float VAT { get; set; }

    public float LineTotal { get; set; }

    public string? Discount_Desc { get; set; }

    public string? Desc { get; set; }

    public Guid OrderGuid { get; set; }
}
