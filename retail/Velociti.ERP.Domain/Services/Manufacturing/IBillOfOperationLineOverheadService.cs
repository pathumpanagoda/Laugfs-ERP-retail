using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Manufacturing;

namespace Retail.ERP.Domain.Services.Manufacturing
{
    public interface IBillOfOperationLineOverheadService
    {
        Task<IEnumerable<BillOfOperationLineOverhead>> GetByBillOfOperationLineIdAsync(int billOfOperationLineId);          
        Task SaveAsync(BillOfOperationLineOverhead billOfOperationLineOverhead);      
        Task ToggleActivationAsync(int billOfOperationLineId, int overheadId, int userId);      
    }  
}
