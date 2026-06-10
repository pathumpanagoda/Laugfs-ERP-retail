using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IStockTransferRepository
    {
        Task<IEnumerable<Domain.Entities.Inventory.StockTransferLine>> GetStockByWarehouses(int fromWarehouseId, int toWarehouseId, int productId);
        Task<IEnumerable<Domain.Entities.Inventory.StockTransferLine>> GetStockByBarcodeAsync(int fromWarehouseId, int toWarehouseId, string barcode);
        Task<IEnumerable<Domain.Entities.Inventory.StockTransferLine>> GetStockByPalletAsync(int fromWarehouseId, int toWarehouseId, string palletCode);
        Task<string> SaveAsync(Domain.Entities.Inventory.StockTransfer stockTransfer);
        Task<IEnumerable<Domain.Entities.Inventory.StockTransfer>> GetAll(int companyId, int userId, DateTime startDate, DateTime endDate, byte typeEnum);
        Task<IEnumerable<Domain.Entities.Inventory.StockTransfer>> GetAllByLocation(int companyId, int userId, DateTime startDate, byte typeEnum, string fromLocation, string toLocation);
        Task<StockTransfer> GetStockTransfer(int stockTransferId);
        Task<IEnumerable<Model.StockTransfer>> GetActiveAllAsync(int companyId);
        Task<StockTransfer> FindByIdAsync(int id);
        Task SubmitStockTransfer(int stockTransferId, int modifiedUserId);
        Task CancelAsync(int stockTransferId, int modifiedUserId);
        Task ConvertAsync(int stockTransferId, int? modifiedUserId);
        Task SaveFromWarehouseToMachineAsync(List<Domain.Entities.Inventory.MachineStockTransfer> stockTransfers);
        Task SaveMachineStockTransferAsync(List<Domain.Entities.Inventory.MachineStockTransfer> stockTransfers);
        Task<IEnumerable<StockTransferLine>> GetLastSubmittedStockTransferLinesAsync(int warehouseId, int companyId);
        Task<IEnumerable<StockTransferLine>> GetLastSubmittedStockTransferLinesFromWarehouseAsync(int warehouseId, int companyId);
    }
}
