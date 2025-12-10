using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class OneTimePassword
{
    public int Id { get; set; }

    public int? TenantId { get; set; }

    public DateTime CreationTime { get; set; }

    public DateTime? LastModificationTime { get; set; }

    public string? OTP { get; set; }

    public string? PhoneNumer { get; set; }

    public string? Type { get; set; }

    public DateTime UTCExpiredTime { get; set; }

    public DateTime? AuthenOTPDateTime { get; set; }

    public string? SMSContent { get; set; }
}
