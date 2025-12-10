using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Warranty.Service.DTOs
{
    public class MemberChannelInfoDto
    {
        public string ChannelCode { get; set; }
        public string MemberChannelId { get; set; }
        public Dictionary<string, string> ExtraParams { get; set; }

        public MemberChannelInfoDto() { }
        public MemberChannelInfoDto(string channelCode, string memberChannelId, Dictionary<string, string> extraParams)
        {
            this.ChannelCode = channelCode;
            this.MemberChannelId = memberChannelId;
            this.ExtraParams = extraParams;
        }
    }
}
