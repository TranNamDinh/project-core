using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class point_ButtonInteractionOverview
{
    public int Id { get; set; }

    public int TenantId { get; set; }

    public int? Year { get; set; }

    public string? ButtonEvent { get; set; }

    public decimal? TotalCountInteraction { get; set; }

    public DateTime? CalculateDate { get; set; }

    public int? Month { get; set; }
}
