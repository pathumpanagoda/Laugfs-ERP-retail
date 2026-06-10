using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IStockTransferReceiptLineService
    {
        Task<IEnumerable<StockTransferReceiptLine>> GetAsync(int stockTransferReceiptId, int companyId);  
        Task<StockTransferReceiptLine> AddStockTransferReceiptLineAsync(int companyId, StockTransferReceiptLine stockTransferReceiptLine);
    }  
}
