using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing
{
    public interface IProductionOrdersRepository
    {
        Task<IEnumerable<Domain.Entities.Manufacturing.ProductionOrder>> GetAllAsync(byte docTypeEnum, DateTime startDate, DateTime endDate, int companyId);
        Task<IEnumerable<Domain.Entities.Manufacturing.ProductionOrder>> GetForBarcodePrintAsync(Domain.Entities.Administration.Module.DocumentType documentType, int companyId);
        Task<IEnumerable<Domain.Entities.Manufacturing.ProductionOrder>> GetForOtherMachineTouchScreenIFunctionAsync(Domain.Entities.Administration.Module.DocumentType documentType, int machineId);
        Task<IEnumerable<Domain.Entities.Manufacturing.ProductionOrder>> GetForOtherMachineTouchScreenIIFunctionAsync(int machineId);
        Task SaveAsync(ProductionOrder productionOrder);
        Task ConfirmAsync(ProductionOrder productionOrder);
        Task UpdateBarcodePrintDateAsync(int id);
        Task DeleteByRefDocumentIdAsync(int refDocId, Domain.Entities.Administration.Module.DocumentType documentType);
        Task<int> SaveSemiFinishedGoodsOrderAsync(ProductionOrder productionOrder);
        Task ScrapProductionOrderAsync(Domain.Entities.Manufacturing.ProductionOrderLine productionOrderLine);
        Task<ProductionOrder> GetFromRefDocAsync(int refDocId, byte refDocTypeEnum);
        Task<ProductionOrder> FindByIdAsync(int id);
        Task DisposeFinishedGoodsAsync(List<int> productionOrderLineIds);
        Task<IEnumerable<Domain.Entities.Manufacturing.ProductionOrder>> GetForSemiFinishedGoodsAsync(DateTime startDate, DateTime endDate, int companyId);
        Task<IEnumerable<Domain.Entities.Manufacturing.ProductionOrder>> GetSemiFinishedGoodsForBarcodePrintAsync(int companyId);
        Task ScrapFinishedGoodsAsync(List<int> productionOrderLineIds);
        Task SaveProductionStockLineAsync(int warehouseId, string barcode);
        Task DeleteProductionStockLineAsync(int warehouseProductId);
    }
}
