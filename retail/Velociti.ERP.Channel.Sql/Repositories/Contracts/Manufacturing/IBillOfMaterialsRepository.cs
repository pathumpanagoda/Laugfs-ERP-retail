using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing
{
    public interface IBillOfMaterialsRepository  
    {
        Task<BillOfMaterial> FindByIdAsync(int id);
        Task<IEnumerable<BillOfMaterial>> GetActiveAllAsync(int companyId);
        Task<IEnumerable<BillOfMaterial>> GetActiveAllByProductAsync(int companyId, int productId);
        Task<IEnumerable<BillOfMaterial>> GetActiveBillOfMaterialsAsync(int companyId);    
        Task<IEnumerable<Domain.Entities.Manufacturing.BillOfMaterial>> GetAllAsync(int companyId, int userId);  
        Task SaveAsync(BillOfMaterial billOfMaterial);
        Task ToggleActivationAsync(int billOfMaterialId, int modifiedUserId, int companyId);
        Task<BillOfMaterial> GetByProductAndQtyAsync(int productId, int qty);
    }
}
