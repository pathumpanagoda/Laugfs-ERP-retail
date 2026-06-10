using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
   public interface IConsignmentStockTransferService
    {
        Task<IEnumerable<ConsignmentStockTransferLine>> GetStockByWarehouses(int fromWarehouseId, int toWarehouseId, int productId);
        Task<IEnumerable<ConsignmentStockTransferLine>> GetStockByBarcodeAsync(int fromWarehouseId, int toWarehouseId, string barcode);
        Task<IEnumerable<ConsignmentStockTransferLine>> GetStockByPalletAsync(int fromWarehouseId, int toWarehouseId, string palletCode);
        Task<string> SaveAsync(ConsignmentStockTransfer stockTransfer);
        Task<IEnumerable<Domain.Entities.Inventory.ConsignmentStockTransfer>> GetAll(int companyId, int userId, DateTime startDate, DateTime endDate, byte typeEnum);
        Task<IEnumerable<ShortList>> GetShortListAsync(int companyId);
        Task<Domain.Entities.Inventory.ConsignmentStockTransfer> GetStockTransfer(int stockTransferId);
        Task SubmitStockTransfer(int stockTransferId, int modifiedUserId);
        Task RejectStockTransfer(int stockTransferId, int modifiedUserId);
        Task<StockTransfer> FindByIdAsync(int stockTransferId);
        Task CancelAsync(int stockTransferId, int modifiedUserId);
        Task<int> ConvertAsync(ConsignmentStockTransfer stockTransfer);
        Task SaveFromWarehouseToMachineAsync(List<MachineStockTransfer> stockTransfers);
        Task SaveMachineStockTransferAsync(List<MachineStockTransfer> stockTransfers);
        Task ApproveTransfer(int stockTransferId, int modifiedUserId);
    }
}
