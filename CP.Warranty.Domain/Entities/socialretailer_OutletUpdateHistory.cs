using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class socialretailer_OutletUpdateHistory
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

    public string? OutletCode { get; set; }

    public string? ReasonPhone { get; set; }

    public string? PhoneUpdated { get; set; }

    public DateTime? PhoneUpdatedDate { get; set; }

    public string? PhoneUpdateStatus { get; set; }

    public string? OTP { get; set; }

    public int? GAPDistance { get; set; }

    public string? LATUpdated { get; set; }

    public string? LNGUpdated { get; set; }

    public DateTime? AuthenOTPDate { get; set; }

    public bool IsDelete { get; set; }

    public string? SalesmanCode { get; set; }

    public DateTime? TimeSendOTP { get; set; }

    public string? HomePhone { get; set; }

    public string? UpdateType { get; set; }
}
