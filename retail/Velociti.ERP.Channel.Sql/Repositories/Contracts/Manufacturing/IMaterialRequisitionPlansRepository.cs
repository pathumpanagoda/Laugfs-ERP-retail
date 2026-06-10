using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing
{
    public interface IMaterialRequisitionPlansRepository
    {
        Task<MaterialRequisitionPlan> FindByDateAndProductAsync(DateTime date, int productId, byte typeEnum, int companyId);
        Task<IEnumerable<Domain.Entities.Manufacturing.MaterialRequisitionPlan>> GetAllAsync(DateTime startDate, DateTime endDate, int companyId);
        Task CreateFromSemifinishedGoodsProductionPlanAsync(SemiFinishedGoodsProductionPlan semiFinishedGoodsProductionPlan);
        Task CreateFromProductionOrderAsync(ProductionOrder productionOrder);
    }
}
