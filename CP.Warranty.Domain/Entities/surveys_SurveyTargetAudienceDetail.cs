using System;
using System.Collections.Generic;

namespace CP.Warranty.Persistence;

public partial class surveys_SurveyTargetAudienceDetail
{
    public int Id { get; set; }

    public int TenantId { get; set; }

    public int? SurveyTargetAudienceID { get; set; }

    public string? Name { get; set; }

    public string? Phone { get; set; }

    public string? ZaloChatID { get; set; }

    public string? Email { get; set; }

    public string? FacebookID { get; set; }

    public string? MemberCode { get; set; }

    public string? CommunicationLanguage { get; set; }

    public string? CommunicationChannel { get; set; }

    public string? OutletCode { get; set; }
}
