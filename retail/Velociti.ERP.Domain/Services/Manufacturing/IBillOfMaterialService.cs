using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Manufacturing;

namespace Retail.ERP.Domain.Services.Manufacturing
{
    public interface IBillOfMaterialService
    {
        Task<IEnumerable<ShortList>> GetShortListAsync(int companyId);
        Task<IEnumerable<ShortList>> GetShortListAsync(int companyId, int productId);
        Task<IEnumerable<BillOfMaterial>> GetAllActiveListForProductAsync(int companyId, int productId);
        Task<IEnumerable<ShortList>> GetBillOfMaterialsShortListAsync(int companyId);  
        Task<BillOfMaterial> FindByIdAsync(int id);
        Task<IEnumerable<BillOfMaterial>> GetActiveAllAsync(int companyId);
        Task<IEnumerable<BillOfMaterial>> GetAllAsync(int companyId, int userId);  
        Task SaveAsync(BillOfMaterial billOfMaterial);
        Task ToggleActivationAsync(int billOfMaterialId, int modifiedUserId, int companyId);  

    }
}
