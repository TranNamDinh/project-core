using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class cms_FAQTranslation
{
    public int Id { get; set; }

    public int? TenantId { get; set; }

    public string? Question { get; set; }

    public string? Answer { get; set; }

    public int CoreId { get; set; }

    public string? Language { get; set; }

    public virtual cms_FAQ Core { get; set; } = null!;
}
