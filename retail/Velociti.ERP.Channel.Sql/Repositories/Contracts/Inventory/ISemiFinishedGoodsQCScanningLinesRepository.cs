using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface ISemiFinishedGoodsQCScanningLinesRepository
    {
        Task<IEnumerable<Domain.Entities.Inventory.SemiFinishedGoodsQCScanningLine>> GetAsync(int semiFinishedGoodsQcscanningId);
        Task<IEnumerable<Domain.Entities.Inventory.SemiFinishedGoodsQCScanningLine>> GetAllAsync(int semiFinishedGoodsQcscanningId, int productId, int companyId);
    }
}
