using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Procurement;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Domain.Services.Procurement
{
    public interface ISupplierService
    {
        Task<Response<Supplier>> FindByIdAsync(int supplierId);
        Task<Response<IEnumerable<Supplier>>> GetAllAsync(int companyId);
        Task<IEnumerable<Supplier>> GeByProductsAsync(List<int> productIds, int companyId);
        Task<IEnumerable<ShortList>> GetShortListAsync(int companyId);
        Task<Supplier> SaveAsync(Supplier supplier);
        Task ToggleActivationAsync(int supplierId, int modifiedUserId);
        Task<IEnumerable<ShortList>> GetQualifiedShortListAsync(int companyId);
        Task<IEnumerable<ShortList>> GetSubContractorShortListAsync(int companyId);
    }
}
