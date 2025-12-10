using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Warranty.Job.Interfaces
{
    public interface ISyncDeletedMembers
    {
        Task SyncDeletedMember(string memberCode);
    }
}
