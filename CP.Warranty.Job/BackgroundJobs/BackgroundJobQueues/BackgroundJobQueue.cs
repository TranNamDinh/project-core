using CP.Warranty.Job.BackgroundJobs.BackgroundJobWrappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace CP.Warranty.Job.BackgroundJobs.BackgroundJobQueues
{
    public class BackgroundJobQueue : IBackgroundJobQueue
    {
        private readonly Channel<BackgroundJobWrapper> _queue = Channel.CreateUnbounded<BackgroundJobWrapper>();

        public async Task EnqueueAsync<TJob, TArgs>(TArgs args)
            where TJob : IBackgroundJob<TArgs>
        {
            var wrapper = new BackgroundJobWrapper
            {
                JobType = typeof(TJob),
                Args = args!
            };

            await _queue.Writer.WriteAsync(wrapper);
        }

        public bool TryDequeue(out BackgroundJobWrapper? job)
        {
            if (_queue.Reader.TryRead(out var item))
            {
                job = item;
                return true;
            }

            job = null;
            return false;
        }
    }
}
