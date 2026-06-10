using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IConsignmentStockTransferRepository
    {
        Task<IEnumerable<Domain.Entities.Inventory.ConsignmentStockTransferLine>> GetStockByWarehouses(int fromWarehouseId, int toWarehouseId, int productId);
        Task<IEnumerable<Domain.Entities.Inventory.ConsignmentStockTransferLine>> GetStockByBarcodeAsync(int fromWarehouseId, int toWarehouseId, string barcode);
        Task<IEnumerable<Domain.Entities.Inventory.ConsignmentStockTransferLine>> GetStockByPalletAsync(int fromWarehouseId, int toWarehouseId, string palletCode);
        Task<string> SaveAsync(Domain.Entities.Inventory.ConsignmentStockTransfer stockTransfer);
        Task<IEnumerable<Domain.Entities.Inventory.ConsignmentStockTransfer>> GetAll(int companyId, int userId, DateTime startDate, DateTime endDate, byte typeEnum);
        Task<ConsignmentStockTransfer> GetStockTransfer(int stockTransferId);
        Task<IEnumerable<Model.ConsignmentStockTransfer>> GetActiveAllAsync(int companyId);
        Task<ConsignmentStockTransfer> FindByIdAsync(int id);
        Task SubmitStockTransfer(int stockTransferId, int modifiedUserId);
        Task RejectStockTransfer(int stockTransferId, int modifiedUserId);
        Task CancelAsync(int stockTransferId, int modifiedUserId);
        Task ConvertAsync(int stockTransferId, int? modifiedUserId);
        Task SaveFromWarehouseToMachineAsync(List<Domain.Entities.Inventory.MachineStockTransfer> stockTransfers);
        Task SaveMachineStockTransferAsync(List<Domain.Entities.Inventory.MachineStockTransfer> stockTransfers);
        Task<IEnumerable<ConsignmentStockTransferLine>> GetLastSubmittedStockTransferLinesAsync(int warehouseId, int companyId);
        Task<IEnumerable<ConsignmentStockTransferLine>> GetLastSubmittedStockTransferLinesFromWarehouseAsync(int warehouseId, int companyId);
        Task ApproveTransfer(int stockTransferId, int modifiedUserId);
    }
}
