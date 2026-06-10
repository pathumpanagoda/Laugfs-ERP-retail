using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
   public interface IHOReturnStockTransferService
    {
        Task<IEnumerable<HOReturnStockTransferLine>> GetStockByWarehouses(int fromWarehouseId, int toWarehouseId, int productId);
        Task<IEnumerable<HOReturnStockTransferLine>> GetStockByBarcodeAsync(int fromWarehouseId, int toWarehouseId, string barcode);
        Task<IEnumerable<HOReturnStockTransferLine>> GetStockByPalletAsync(int fromWarehouseId, int toWarehouseId, string palletCode);
        Task<string> SaveAsync(HOReturnStockTransfer stockTransfer);
        Task<IEnumerable<Domain.Entities.Inventory.HOReturnStockTransfer>> GetAll(int companyId, int userId, DateTime startDate, DateTime endDate, byte typeEnum);
        Task<IEnumerable<ShortList>> GetShortListAsync(int companyId);
        Task<Domain.Entities.Inventory.HOReturnStockTransfer> GetStockTransfer(int stockTransferId);
        Task SubmitStockTransfer(int stockTransferId, int modifiedUserId);
        Task RejectStockTransfer(int stockTransferId, int modifiedUserId);
        Task<HOReturnStockTransfer> FindByIdAsync(int stockTransferId);
        Task CancelAsync(int stockTransferId, int modifiedUserId);
        Task<int> ConvertAsync(HOReturnStockTransfer stockTransfer);
        Task SaveFromWarehouseToMachineAsync(List<MachineStockTransfer> stockTransfers);
        Task SaveMachineStockTransferAsync(List<MachineStockTransfer> stockTransfers);
    }
}
