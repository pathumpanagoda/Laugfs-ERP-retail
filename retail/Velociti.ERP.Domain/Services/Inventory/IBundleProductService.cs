using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IBundleProductService
    {
        Task<BundleProduct> GetByIdAsync(int bundleProductId);
        Task<IEnumerable<BundleProduct>> GetAllAsync(int companyId, DateTime start, DateTime end);
        Task SaveAsync(BundleProduct bundleProduct);
        Task SubmitAsync(BundleProduct bundleProduct);
        Task CancelAsync(BundleProduct bundleProduct);
    }
}
