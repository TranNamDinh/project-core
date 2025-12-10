using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class point_SenioritySettingHistory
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

    public string? MemberCode { get; set; }

    public string? SenioritySettingCode { get; set; }

    public decimal? SeniorityFrom { get; set; }
}
