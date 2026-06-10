using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Manufacturing;

namespace Retail.ERP.Domain.Services.Manufacturing
{
    public interface IProductDieService
    {
        Task<IEnumerable<ProductDy>> GetAllAsync(int companyId);
        Task SaveAsync(ProductDy productDy);
        Task DeleteAsync(int id);
    }
}
