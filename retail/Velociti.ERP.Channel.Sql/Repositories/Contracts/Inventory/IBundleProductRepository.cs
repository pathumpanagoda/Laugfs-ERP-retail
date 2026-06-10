using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IBundleProductRepository
    {
        Task<BundleProduct> GetByIdAsync(int bundleProductId);
        Task<IEnumerable<BundleProduct>> GetAllAsync(int companyId, DateTime startDate, DateTime endDate);
        Task SaveAsync(BundleProduct bundleProduct);
        Task CancelAsync(BundleProduct bundleProduct);
        Task SubmitAsync(BundleProduct bundleProduct);
    }
}
