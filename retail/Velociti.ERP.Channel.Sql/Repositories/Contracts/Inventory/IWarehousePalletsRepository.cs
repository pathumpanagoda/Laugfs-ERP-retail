using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IWarehousePalletsRepository
    {
        Task<WarehousePallet> GetByBarcodeAsync(string barcode, int companyId);
        Task<List<WarehousePallet>> GenerateBarcodesAsync(int companyId, int qty, string location);
        Task GeneratePalletBarcodesAsync(int qty, int companyId, int userId);
    }
}
