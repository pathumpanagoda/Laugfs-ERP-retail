using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing
{
    public interface IProductDiesRepository
    {
        Task<IEnumerable<ProductDy>> GetAllAsync(int companyId);
        Task SaveAsync(int dieId, List<string> productIds, int companyId, int userId);
        Task DeleteAsync(int id);
    }
}
