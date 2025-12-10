using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Warranty.Job.BackgroundJobs.Args
{
    public class SegmentationAgrs : BaseArg
    {
        // Multiple target audiences (batch processing)
        public List<int> TargetAudienceHeaderIds { get; set; }
        
        // public string TargetAudienceHeaderName { get; set; } // Not needed yet
        public string MemberCode { get; set; }
    }
}
