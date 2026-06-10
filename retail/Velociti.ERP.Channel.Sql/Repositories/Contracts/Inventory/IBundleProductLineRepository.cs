using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IBundleProductLineRepository
    {
        Task<IEnumerable<BundleProductLine>> GetByBundleProductIdAsync(int bundleProductId);
        Task AddRangeAsync(IEnumerable<BundleProductLine> bundleProductLines);
        Task RemoveRangeAsync(IEnumerable<BundleProductLine> bundleProductLines);
    }
}
