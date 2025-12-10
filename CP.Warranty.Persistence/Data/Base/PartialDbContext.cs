using CP.Warranty.Persistence.Configurations;
using CP.Warranty.Persistence.Interceptors;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace CP.Warranty.Persistence.Data
{
    public partial class BaseDbContext : DbContext
    {
        public BaseDbContext(DbContextOptions options) : base(options)
        {
        }


    }

    public class SysDbReadContext : BaseDbContext
    {
        public SysDbReadContext(DbContextOptions<SysDbReadContext> options)
            : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            GlobalFilters.ApplyGlobalFilters(builder);
        }
    }

    public class SysDbWriteContext : BaseDbContext
    {
        private UpdateAuditableEntitiesInterceptor _auditableInterceptor;
        public SysDbWriteContext(DbContextOptions<SysDbWriteContext> options, UpdateAuditableEntitiesInterceptor auditableInterceptor)
            : base(options)
        {
            _auditableInterceptor = auditableInterceptor;
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            GlobalFilters.ApplyGlobalFilters(builder);
            OnModelCreatingPartial(builder);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.AddInterceptors(_auditableInterceptor);
        }
        public void OnModelCreatingPartial(ModelBuilder builder)
        {
        }
    }
}
