using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class notification_Channel
{
    public int Id { get; set; }

    public int TenantId { get; set; }

    public string ChannelCode { get; set; } = null!;

    public string? ChannelDescription { get; set; }

    public string? ChannelType { get; set; }

    public string? Status { get; set; }

    public virtual ICollection<notification_ChannelConfig> notification_ChannelConfigs { get; set; } = new List<notification_ChannelConfig>();
}
