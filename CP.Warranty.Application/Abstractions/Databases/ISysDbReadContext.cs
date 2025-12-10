using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Warranty.Application.Abstractions.Databases
{
    public interface ISysDbReadContext
    {
        DbSet<TEntity> Set<TEntity>() where TEntity : class;
    }
}
