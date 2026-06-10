using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Manufacturing;

namespace Retail.ERP.Domain.Services.Manufacturing
{
    public interface IMaterialRequisitionPlanService
    {
        Task<IEnumerable<MaterialRequisitionPlan>> GetAllAsync(DateTime startDate, DateTime endDate, int companyId);
    }
}
