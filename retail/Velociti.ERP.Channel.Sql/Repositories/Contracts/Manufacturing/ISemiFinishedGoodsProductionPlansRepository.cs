using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing
{
    public interface ISemiFinishedGoodsProductionPlansRepository  
    {
        Task<SemiFinishedGoodsProductionPlan> FindByIdAsync(int id);
        Task<IEnumerable<Domain.Entities.Manufacturing.SemiFinishedGoodsProductionPlan>> GetActiveAllAsync(DateTime startDate, DateTime endDate, int companyId);
        Task<IEnumerable<Domain.Entities.Manufacturing.SemiFinishedGoodsProductionPlan>> GetActiveAllMRPAsync(DateTime startDate, DateTime endDate, int companyId);
        Task<SemiFinishedGoodsProductionPlan> SaveAsync(SemiFinishedGoodsProductionPlan semiFinishedGoodsProductionPlan);
        Task UpdateProductionQuantity(int id, string date, int qty);  
        Task DeleteAsync(int productionPlanLineId);
        Task<IEnumerable<Domain.Entities.Manufacturing.SemiFinishedGoodsProductionPlan>> GetForProductionAsync(DateTime startDate, DateTime endDate, int companyId);
        Task<IEnumerable<Domain.Entities.Manufacturing.SemiFinishedGoodsProductionPlanSummary>> GetProductionPlanSummaryAsync(DateTime startDate, DateTime endDate, int companyId);
        Task<IEnumerable<Domain.Entities.Manufacturing.SemiFinishedGoodsProductionPlan>> GetByTypeForProductionAsync(Domain.Entities.Manufacturing.ProductionOrder.Type typeEnum
            , DateTime startDate, DateTime endDate, int companyId);
    }
}
