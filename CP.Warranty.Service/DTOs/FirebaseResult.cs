using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Warranty.Service.DTOs
{
    public class FirebaseResult
    {
        public int SuccessCount { get; set; }
        public int FailureCount { get; set; }
        public List<FirebaseError> Errors { get; set; } = new();
    }
}
