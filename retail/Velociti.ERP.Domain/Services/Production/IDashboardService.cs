using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Production;

namespace Retail.ERP.Domain.Services.Production
{
    public interface IDashboardService
    {
        IEnumerable<Job> GetDailyScheduleAsync(int day, int month, int year);

        Job UpdateJobAsync(Job job);
    }
}
