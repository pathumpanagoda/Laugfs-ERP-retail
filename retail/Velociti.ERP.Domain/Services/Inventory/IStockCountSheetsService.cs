using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IStockCountSheetsService
    {
        Task<StockCountSheet> FindByIdAsync(int id);
        Task<IEnumerable<StockCountSheet>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task SaveAsync(StockCountSheet stockCountSheet);
        Task SubmitAsync(int stockCountSheetId, int modifiedUserId);
        Task<int> ConvertToSalesInvoiceAsync(int stockCountSheetId, int modifiedUserId);
        Task ReverseAsync(StockCountSheet stockCountSheet);
    }
}
