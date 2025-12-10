using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class RW_ComboHeader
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

    public string? ComboHeaderCode { get; set; }

    public string? ComboHeaderName { get; set; }

    public bool IsActive { get; set; }

    public bool IsMappingFormula { get; set; }

    public string? FormulaHeaderCode { get; set; }
}
