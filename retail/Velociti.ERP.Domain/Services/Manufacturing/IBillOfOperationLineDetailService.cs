using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Manufacturing;

namespace Retail.ERP.Domain.Services.Manufacturing
{
    public interface IBillOfOperationLineDetailService
    {
        Task<IEnumerable<BillOfOperationLineDetail>> GetAsync(int billOfOperationLineId);
        Task<BillOfOperationLineDetail> AddBillOfOperationLineDetailAsync(BillOfOperationLineDetail billOfOperationLineDetail);
        Task SaveAsync(BillOfOperationLineDetail billOfOperationLineDetail);  
        Task DeleteAsync(int id);

    }
}
