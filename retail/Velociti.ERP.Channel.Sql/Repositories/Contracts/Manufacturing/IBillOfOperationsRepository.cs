using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing
{
    public interface IBillOfOperationsRepository
    {
        Task<BillOfOperation> FindByIdAsync(int id);
        Task<Domain.Entities.Manufacturing.BillOfOperation> FindByBOMAsync(int id, int productId);    
        Task<IEnumerable<BillOfOperation>> GetActiveAllAsync(int companyId);
        Task<IEnumerable<BillOfOperation>> GetActiveBillOfOperationsAsync(int companyId);      
        Task<IEnumerable<Domain.Entities.Manufacturing.BillOfOperation>> GetAllAsync(int companyId, int userId);
        Task<int> SaveAsync(BillOfOperation billOfOperation);
        Task SubmitAsync(int billOfOperationId, int modifiedUserId);  
        Task ToggleActivationAsync(int billOfOperationId, int modifiedUserId, int companyId);
        Task<BillOfOperation> GetByBillOfMaterialIdAsync(int billOfMaterialId);
        Task<BillOfOperation> FindByProductIdAsync(int productId);
    }
}
