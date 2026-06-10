using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Manufacturing;

namespace Retail.ERP.Domain.Services.Manufacturing
{
    public interface IProductionOrderService
    {
        Task<IEnumerable<ProductionOrder>> GetAllAsync(byte docTypeEnum, DateTime startDate, DateTime endDate, int companyId);
        Task<IEnumerable<ProductionOrder>> GetForBarcodePrintAsync(Domain.Entities.Administration.Module.DocumentType documentType, int companyId);
        Task<IEnumerable<ProductionOrder>> GetForOtherMachineTouchScreenIFunctionAsync(Domain.Entities.Administration.Module.DocumentType documentType, int machineId);
        Task<IEnumerable<ProductionOrder>> GetForOtherMachineTouchScreenIIFunctionAsync(int machineId);
        Task SaveSemiFinishedGoodsOrderAsync(ProductionOrder productionOrder);
        Task ConfirmAsync(ProductionOrder productionOrder);
        Task UpdateBarcodePrintDateAsync(int id);
        Task ScrapProductionOrderAsync(ProductionOrderLine productionOrderLine);
        Task DisposeFinishedGoodsAsync(List<int> productionOrderLineIds);
        Task<IEnumerable<ProductionOrder>> GetForSemiFinishedGoodsAsync(DateTime startDate, DateTime endDate, int companyId);
        Task<IEnumerable<ProductionOrder>> GetSemiFinishedGoodsForBarcodePrintAsync(int companyId);
        Task ScrapFinishedGoodsAsync(List<int> productionOrderLineIds);
        Task SaveProductionStockLineAsync(int warehouseId, string barcode);
        Task DeleteProductionStockLineAsync(int warehouseProductId);
        Task DeleteAsync(int id, int userId);
    }
}
