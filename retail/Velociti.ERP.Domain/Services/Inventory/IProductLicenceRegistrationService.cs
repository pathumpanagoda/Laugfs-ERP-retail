using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IProductLicenceRegistrationService
    {
        Task<Response<IEnumerable<ProductLicenceRegistration>>> GetAllAsync(int companyId);
        Task<Response<ProductLicenceRegistration>> GetProductLicenceByProductIdAsync(int productId);
        Task SaveAsync(ProductLicenceRegistration productLicenceRegistration);
    }
}
