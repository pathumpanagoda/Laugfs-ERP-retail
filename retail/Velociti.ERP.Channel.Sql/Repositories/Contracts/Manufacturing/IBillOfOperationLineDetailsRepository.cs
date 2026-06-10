using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing
{
    public interface IBillOfOperationLineDetailsRepository  
    {
        Task<IEnumerable<Domain.Entities.Manufacturing.BillOfOperationLineDetail>> GetAsync(int billOfOperationLineId);
        Task SaveAsync(BillOfOperationLineDetail billOfOperationLineDetail);  
        Task DeleteAsync(int id);
        Task<IEnumerable<BillOfOperationLineDetail>> GetByIdsAsync(IEnumerable<int> billOfOperationLineDetailIds);
    }
}
