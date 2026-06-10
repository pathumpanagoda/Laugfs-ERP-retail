using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing
{
    public interface IProductionOrderLineDetailsRepository
    {
        Task<IEnumerable<ProductionOrderLineDetail>> GetProductLinesAsync(int productionOrderLineId);
        Task<IEnumerable<ProductionOrderLineDetail>> GetOverheadLinesAsync(int productionOrderLineId);
        Task<IEnumerable<ProductionOrderLineDetail>> GetByProductionOrderAndMachineAsync(int productionOrderId, int machineId, byte productCategoryEnum);
        Task<decimal> UpdateBarcodeAndQtyAsync(IEnumerable<ProductionOrderLineDetail> productionOrderLineDetails);
    }
}
