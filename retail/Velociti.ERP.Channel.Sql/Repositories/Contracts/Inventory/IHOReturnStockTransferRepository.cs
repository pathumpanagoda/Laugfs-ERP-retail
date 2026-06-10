using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IHOReturnStockTransferRepository
    {
        Task<IEnumerable<Domain.Entities.Inventory.HOReturnStockTransferLine>> GetStockByWarehouses(int fromWarehouseId, int toWarehouseId, int productId);
        Task<IEnumerable<Domain.Entities.Inventory.HOReturnStockTransferLine>> GetStockByBarcodeAsync(int fromWarehouseId, int toWarehouseId, string barcode);
        Task<IEnumerable<Domain.Entities.Inventory.HOReturnStockTransferLine>> GetStockByPalletAsync(int fromWarehouseId, int toWarehouseId, string palletCode);
        Task<string> SaveAsync(Domain.Entities.Inventory.HOReturnStockTransfer stockTransfer);
        Task<IEnumerable<Domain.Entities.Inventory.HOReturnStockTransfer>> GetAll(int companyId, int userId, DateTime startDate, DateTime endDate, byte typeEnum);
        Task<HoreturnStockTransfer> GetStockTransfer(int stockTransferId);
        Task<IEnumerable<Model.HoreturnStockTransfer>> GetActiveAllAsync(int companyId);
        Task<HoreturnStockTransfer> FindByIdAsync(int id);
        Task SubmitStockTransfer(int stockTransferId, int modifiedUserId);
        Task RejectStockTransfer(int stockTransferId, int modifiedUserId);
        Task CancelAsync(int stockTransferId, int modifiedUserId);
        Task ConvertAsync(int stockTransferId, int? modifiedUserId);
        Task SaveFromWarehouseToMachineAsync(List<Domain.Entities.Inventory.MachineStockTransfer> stockTransfers);
        Task SaveMachineStockTransferAsync(List<Domain.Entities.Inventory.MachineStockTransfer> stockTransfers);
        Task<IEnumerable<HoreturnStockTransferLine>> GetLastSubmittedStockTransferLinesAsync(int warehouseId, int companyId);
        Task<IEnumerable<HoreturnStockTransferLine>> GetLastSubmittedStockTransferLinesFromWarehouseAsync(int warehouseId, int companyId);
    }
}
