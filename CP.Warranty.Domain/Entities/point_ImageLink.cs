using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class point_ImageLink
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

    public string? Type { get; set; }

    public string? Link { get; set; }

    public string? FullLink { get; set; }

    public bool isActive { get; set; }

    public int? Ordinal { get; set; }

    public string? Source { get; set; }
}
