using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class cms_CategoryDetail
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

    public string CategoryCode { get; set; } = null!;

    public string ArticleCode { get; set; } = null!;

    public int? Ordinal { get; set; }
}
