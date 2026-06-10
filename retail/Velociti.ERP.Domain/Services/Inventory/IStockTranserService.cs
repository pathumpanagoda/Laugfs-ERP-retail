using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IStockTranserService
    {
        Task<IEnumerable<StockTransferLine>> GetStockByWarehouses(int fromWarehouseId, int toWarehouseId, int productId);
        Task<IEnumerable<StockTransferLine>> GetStockByBarcodeAsync(int fromWarehouseId, int toWarehouseId, string barcode);
        Task<IEnumerable<StockTransferLine>> GetStockByPalletAsync(int fromWarehouseId, int toWarehouseId, string palletCode);
        Task<string> SaveAsync(StockTransfer stockTransfer);
        Task<IEnumerable<Domain.Entities.Inventory.StockTransfer>> GetAll(int companyId, int userId, DateTime startDate, DateTime endDate, byte typeEnum);
        Task<IEnumerable<Domain.Entities.Inventory.StockTransfer>> GetAllByLocation(int companyId, int userId, DateTime startDate, byte typeEnum, string fromLocation, string toLocation);
        Task<IEnumerable<ShortList>> GetShortListAsync(int companyId);
        Task<Domain.Entities.Inventory.StockTransfer> GetStockTransfer(int stockTransferId);
        Task SubmitStockTransfer(int stockTransferId, int modifiedUserId);
        Task<StockTransfer> FindByIdAsync(int stockTransferId);  
        Task CancelAsync(int stockTransferId, int modifiedUserId);
        Task<int> ConvertAsync(StockTransfer stockTransfer);
        Task SaveFromWarehouseToMachineAsync(List<MachineStockTransfer> stockTransfers);
        Task SaveMachineStockTransferAsync(List<MachineStockTransfer> stockTransfers);
    }
}
