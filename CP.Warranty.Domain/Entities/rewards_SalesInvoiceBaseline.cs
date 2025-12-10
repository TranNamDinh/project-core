using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class rewards_SalesInvoiceBaseline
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

    public string? VoucherGroupCode { get; set; }

    public string? MemberCode { get; set; }

    public DateTime? PostingDate { get; set; }

    public string? SalesInvoiceCode { get; set; }

    public decimal? TotalAmount { get; set; }

    public decimal? Incremental { get; set; }
}
