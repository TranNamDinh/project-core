
using CP.Warranty.Job.BackgroundJobs.BackgroundJobQueues;
using CP.Warranty.Job.BackgroundJobs.BackgroundWorkers;
using CP.Warranty.Job.BackgroundJobs.Services;
using CP.Warranty.Job.Interfaces;
using CP.Warranty.Job.Service;

namespace CP.Warranty.Presentation.Job
{
    public static class RegisterJobExtention
    {
        public static IServiceCollection AddJobServices(this IServiceCollection services)
        {
            services.AddSingleton<IBackgroundJobQueue, BackgroundJobQueue>();
            services.AddHostedService<BackgroundJobWorker>();
            services.AddScoped<ISyncDeletedMembers, SyncDeletedMembers>();
            // Register your jobs here

            services.AddScoped<DeleteUserJob>();
            return services;
        }
    }
}
