using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Manufacturing;

namespace Retail.ERP.Domain.Services.Manufacturing
{
    public interface IBillOfOperationService
    {
        Task<IEnumerable<ShortList>> GetShortListAsync(int companyId);
        Task<IEnumerable<ShortList>> GetBillOfOperationsShortListAsync(int companyId);  
        Task<BillOfOperation> FindByIdAsync(int id);
        Task<IEnumerable<BillOfOperation>> GetActiveAllAsync(int companyId);
        Task<IEnumerable<BillOfOperation>> GetAllAsync(int companyId, int userId);  
        Task SaveAsync(BillOfOperation billOfOperation);
        Task SubmitAsync(int billOfOperationId, int modifiedUserId);  
        Task ToggleActivationAsync(int billOfOperationId, int modifiedUserId, int companyId);  

    }
}
