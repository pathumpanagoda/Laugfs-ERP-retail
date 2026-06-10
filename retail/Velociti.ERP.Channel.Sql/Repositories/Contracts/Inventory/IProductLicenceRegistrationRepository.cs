using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IProductLicenceRegistrationRepository
    {
        Task<IEnumerable<ProductLicenceRegistration>> GetAllAsync(int companyId);
        Task<ProductLicenceRegistration> GetProductLicenceByProductIdAsync(int productId);
        Task SaveAsync(ProductLicenceRegistration productLicenceRegistration);
    }
}
