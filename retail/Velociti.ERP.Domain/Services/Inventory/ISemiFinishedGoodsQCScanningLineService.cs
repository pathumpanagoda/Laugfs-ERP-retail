using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface ISemiFinishedGoodsQCScanningLineService
    {
        Task<IEnumerable<SemiFinishedGoodsQCScanningLine>> GetAsync(int semiFinishedGoodsQCScanningId, int companyId);
        Task<IEnumerable<SemiFinishedGoodsQCScanningLine>> GetAllAsync(int semiFinishedGoodsQCScanningId, int productId, int companyId);
    }
}
