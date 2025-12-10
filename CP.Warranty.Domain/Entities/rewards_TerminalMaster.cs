using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class rewards_TerminalMaster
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

    public string? UserName { get; set; }

    public string? Password { get; set; }

    public string? Status { get; set; }

    public string? ReferenceCode { get; set; }

    public string? TerminalCode { get; set; }

    public string? TerminalName { get; set; }

    public string? TerminalNameUnsign { get; set; }

    public string? FullSalesRegion { get; set; }

    public string? ProductHierarchyLV1 { get; set; }

    public string? ProductHierarchyLV2 { get; set; }

    public string? ProductHierarchyLV3 { get; set; }

    public string? ProductHierarchyLV4 { get; set; }

    public string? ProductHierarchyLV5 { get; set; }
}
