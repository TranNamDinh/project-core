using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class point_TempMappingGEO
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

    public string? POS_ID { get; set; }

    public string? NODE_ID { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string? Note1 { get; set; }

    public string? Note2 { get; set; }
}
