using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class cms_Video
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

    public string? Code { get; set; }

    public string? NameVN { get; set; }

    public string? NameEN { get; set; }

    public string? DescriptionVN { get; set; }

    public string? DescriptionEN { get; set; }

    public string? VideoLink { get; set; }

    public string? Avatar { get; set; }

    public string? LinkAvatar { get; set; }

    public string? Status { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }

    public string? Tags { get; set; }

    public bool IsOnApp { get; set; }

    public int? Ordinal { get; set; }
}
