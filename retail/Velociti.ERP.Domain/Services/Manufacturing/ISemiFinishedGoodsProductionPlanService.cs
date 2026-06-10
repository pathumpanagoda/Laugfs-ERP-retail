using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Manufacturing;

namespace Retail.ERP.Domain.Services.Manufacturing
{
    public interface ISemiFinishedGoodsProductionPlanService  
    {
        Task<IEnumerable<SemiFinishedGoodsProductionPlan>> GetActiveAllAsync(DateTime startDate, DateTime endDate, int companyId);
        Task<IEnumerable<SemiFinishedGoodsProductionPlan>> GetActiveAllMRPAsync(DateTime startDate, DateTime endDate, int companyId);  
        Task SaveAsync(SemiFinishedGoodsProductionPlan semiFinishedGoodsProductionPlan);
        Task UpdateProductionQuantity(int id, string date, int qty);  
        Task<IEnumerable<SemiFinishedGoodsProductionPlan>> GetForProductionAsync(DateTime startDate, DateTime endDate, int companyId);
        Task<IEnumerable<SemiFinishedGoodsProductionPlanSummary>> GetActiveAllSummaryAsync(DateTime startDate, DateTime endDate, int companyId);
        Task<IEnumerable<SemiFinishedGoodsProductionPlan>> GetByTypeForProductionAsync(ProductionOrder.Type typeEnum
            , DateTime startDate, DateTime endDate, int companyId);
    }
}
