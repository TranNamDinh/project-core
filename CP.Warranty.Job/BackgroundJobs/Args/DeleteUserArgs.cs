using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Warranty.Job.BackgroundJobs.Args
{
    public class DeleteUserArgs : BaseArg
    {
        public int RequestId { get; set; }
        public string MemberCode { get; set; }
        public string ApproveBy { get; set; }
        public DateTime ApproveDate { get; set; }
    }
}
