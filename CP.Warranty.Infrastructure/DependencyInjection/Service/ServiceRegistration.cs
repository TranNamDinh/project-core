using CP.Warranty.Service.Services;
using CP.Warranty.Domain.Shared.General;
using CP.Warranty.Job.Interfaces;
using CP.Warranty.Job.Service;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CP.Warranty.Infrastructure.DependencyInjection.Service
{
    public static class ServiceRegistration
    {
        public static void AddServices(this IServiceCollection services)
        {
            //services.AddScoped<IMasterDetailService, MasterDetailService>();
            //services.AddScoped<IRequestService, RequestService>();
            //services.AddSingleton<IAppFolders, AppFolders>();
            //services.AddScoped<IFileStorageService, FileStorageService>();
            //services.AddScoped<IUserService, UserService>();
            //services.AddScoped<ISyncDeletedMembers, SyncDeletedMembers>();
        }
    }
}
