using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class rewards_VoucherTransactionLog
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

    public string? VoucherCode { get; set; }

    public string? VoucherUser { get; set; }

    public string? VoucherGroupCode { get; set; }

    public string? PatternCode { get; set; }

    public string? PublisherCode { get; set; }

    public int? TerminalID { get; set; }

    public DateTime? TerminalTime { get; set; }

    public DateTime? RedemptionTime { get; set; }

    public DateTime? IssuedTime { get; set; }

    public DateTime? RedemptionStartTime { get; set; }

    public DateTime? RedemptionEndTime { get; set; }

    public string? Notes { get; set; }

    public string? Status { get; set; }

    public string? ReferenceCode { get; set; }

    public int? MaxPaperPrint { get; set; }

    public int? MaxSlipPrint { get; set; }

    public int? CurrentPaperPrint { get; set; }

    public int? CurrentSlipPrint { get; set; }

    public string? TriggerEvent { get; set; }

    public string? EventFilter { get; set; }

    public string? TransactionStatus { get; set; }

    public string? TransactionType { get; set; }

    public string? Message { get; set; }
}
