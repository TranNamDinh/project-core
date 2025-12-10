using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Warranty.Domain.Shared.General
{
    public interface ITakashimayaSMSConfiguration
    {
        string ApiUrl { get; }
        string AlternativeApiUrl { get; }
        string AccountName { get; }
        string AccountPassword { get; }
        string ServiceID { get; }
        string CommandCode { get; }
        string RequestID { get; }
        string MessageType { get; }
        string TotalMessage { get; }
        string MessageIndex { get; }
        string IsMore { get; }
        string ContentType { get; }
        string TemplatePath { get; }
    }

    public class TakashimayaSMSConfiguration : ITakashimayaSMSConfiguration
    {
        public string ApiUrl { get; set; }

        public string AlternativeApiUrl { get; set; }

        public string AccountName { get; set; }

        public string AccountPassword { get; set; }

        public string ServiceID { get; set; }

        public string CommandCode { get; set; }

        public string RequestID { get; set; }

        public string MessageType { get; set; }

        public string TotalMessage { get; set; }

        public string MessageIndex { get; set; }

        public string IsMore { get; set; }

        public string ContentType { get; set; }

        public string TemplatePath { get; set; }
    }
}
