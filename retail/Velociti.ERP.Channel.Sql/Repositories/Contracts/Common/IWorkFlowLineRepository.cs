using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Common
{
    public interface IWorkFlowLineRepository
    {
        Task<IEnumerable<WorkFlowLine>> GetAsync(int workFlowId);
    }
}
