using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class socialretailer_RequestAssign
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

    public int RequestId { get; set; }

    public int UserId { get; set; }

    public int Step { get; set; }

    public string RequestStatus { get; set; } = null!;

    public bool IsApproved { get; set; }
}
