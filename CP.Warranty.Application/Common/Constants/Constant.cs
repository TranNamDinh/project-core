using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Warranty.Application.Common.Constants
{
    public class Constant
    {
        public class StatusConsts
        {
            public const string Active = "Active";

            public const string Inactive = "Inactive";
        }

        public class StatusAIConst
        {
            public const string Active = "A";
            public const string InActive = "I";
        }

        public class DeleteProfileRequestStatus
        {
            public const string Deleted = "Deleted";
            public const string Inactive = "Inactive";
            public const string Active = "Active";
            public const string Reject = "Reject";
            public const string Reactivate = "Reactivate";
        }
        public class SMSStatus
        {
            public const string Failed = "F";
            public const string Success = "S";
        }

    }
}
