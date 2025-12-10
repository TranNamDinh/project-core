using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class point_EventSubscriptionDetail
{
    public int Id { get; set; }

    public int? TenantId { get; set; }

    public string? EventTemplateID { get; set; }

    public string? EventTemplateGroup { get; set; }
}
