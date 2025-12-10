using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class point_ProductUOMMapping
{
    public int Id { get; set; }

    public DateTime CreationTime { get; set; }

    public long? CreatorUserId { get; set; }

    public int TenantId { get; set; }

    public string? PRD_CD { get; set; }

    public string? UOM_CD { get; set; }

    public string? BASEUOM_CD { get; set; }

    public int? UOM_LEVEL { get; set; }

    public int? CONV_FACTOR { get; set; }

    public int? CONV_FACTOR_SML { get; set; }

    public int? PACK_LENGTH { get; set; }

    public int? PACK_WIDTH { get; set; }

    public int? PACK_HEIGHT { get; set; }

    public string? DIMENSION_UNIT { get; set; }

    public int? NET_WEIGHT { get; set; }

    public int? GROSS_WEIGHT { get; set; }

    public string? WEIGHT_UNIT { get; set; }
}
