using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class consumerdb_ConsumerLogin
{
    public int Id { get; set; }

    public DateTime CreationTime { get; set; }

    public long? CreatorUserId { get; set; }

    public DateTime? LastModificationTime { get; set; }

    public long? LastModifierUserId { get; set; }

    public int TenantId { get; set; }

    public string? MemberCode { get; set; }

    public string? Name { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? FacebookID { get; set; }

    public string? GoogleID { get; set; }

    public bool IsLogOut { get; set; }

    public string? DeviceID { get; set; }

    public DateTime? LastLogin { get; set; }
}
