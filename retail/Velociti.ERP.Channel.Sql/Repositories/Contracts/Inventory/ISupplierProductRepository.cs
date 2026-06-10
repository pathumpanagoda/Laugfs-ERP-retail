using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface ISupplierProductRepository
    {
        Task<IEnumerable<SupplierProduct>> GetByProductIdAsync(int productId);
        Task SaveAsync(IEnumerable<SupplierProduct> supplierProducts);
        Task DeleteAsync(IEnumerable<SupplierProduct> supplierProducts);
    }
}
