using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IStockCountSheetsRepository
    {
        Task<StockCountSheet> FindByIdAsync(int id);
        Task<IEnumerable<StockCountSheet>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task SaveAsync(StockCountSheet stockCountSheet);
        Task SubmitAsync(int stockCountSheetId, int modifiedUserId);
        Task<int> ConvertToSalesInvoiceAsync(int stockCountSheetId, int modifiedUserId);
        Task ReverseAsync(int stockCountSheetId, int modifiedUserId);
    }
}
