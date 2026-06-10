using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Domain.Services.Common
{
    public interface IWorkFlowLineService
    {
        Task<IEnumerable<WorkFlowLine>> GetAsync(int workFlowId);
    }
}
