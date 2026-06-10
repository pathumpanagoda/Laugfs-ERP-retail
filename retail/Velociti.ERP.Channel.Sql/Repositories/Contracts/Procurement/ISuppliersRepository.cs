using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement  
{
    public interface ISuppliersRepository  
    {
        Task<Supplier> FindByIdAsync(int supplierId);
        Task<Supplier> FindByCodeAsync(string code);
        Task<IEnumerable<Domain.Entities.Procurement.Supplier>> GetAllAsync(int companyId);
        Task<IEnumerable<Domain.Entities.Procurement.Supplier>> GetByProductsAsync(List<int> productIds, int companyId);
        Task<IEnumerable<Supplier>> GetActiveAllAsync(int companyId);
        Task<IEnumerable<Supplier>> GetByCategoryAsync(int companyId, byte categoryEnum);
        Task<Supplier> SaveAsync(Supplier supplier);
        Task ToggleActivationAsync(int supplierId, int modifiedUserId);
        Task<IEnumerable<Supplier>> GetByIdsAsync(IEnumerable<int> supplierIds);
    }
}
