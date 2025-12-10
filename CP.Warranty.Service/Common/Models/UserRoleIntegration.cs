using CP.Warranty.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Warranty.Service.Common.Models
{
    public class UserRoleIntegration
    {
        public Guid UserId { get; set; }

        public string? RoleName { get; set; }

    }
}
