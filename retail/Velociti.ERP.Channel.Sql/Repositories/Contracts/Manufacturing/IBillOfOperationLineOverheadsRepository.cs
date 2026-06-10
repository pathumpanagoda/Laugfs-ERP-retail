using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing
{
    public interface IBillOfOperationLineOverheadsRepository    
    {  
        Task<IEnumerable<BillOfOperationLineOverhead>> GetByBillOfOperationLineIdAsync(int billOfOperationLineId);          
        Task SaveAsync(BillOfOperationLineOverhead billOfOperationLineOverhead);    
        Task<BillOfOperationLineOverhead> FindAsync(int billOfOperationLineId, int overheadId);  
        Task ToggleActivationAsync(int billOfOperationLineId, int overheadId, int modifiedUserId);      
    }
}
