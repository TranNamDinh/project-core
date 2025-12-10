using CP.Warranty.Job.Interfaces;
using CP.Warranty.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Warranty.Job.Service
{
    public class SyncDeletedMembers : ISyncDeletedMembers
    {
        private readonly SysDbWriteContext _dbContextWrite;
        public SyncDeletedMembers(
            SysDbWriteContext dbContextWrite)
        {
            _dbContextWrite = dbContextWrite;
        }
        public async Task SyncDeletedMember(string memberCode)
        {
            var point_member = await _dbContextWrite.point_Members.FirstOrDefaultAsync(x => x.MemberCode == memberCode);
            if (point_member != null)
            {
                _dbContextWrite.point_Members.Remove(point_member);
            }

            var loyalty_member = await _dbContextWrite.point_Members.FirstOrDefaultAsync(x => x.MemberCode == memberCode);
            if (loyalty_member != null)
            {
                _dbContextWrite.point_Members.Remove(loyalty_member);
            }
        }
    }
}
