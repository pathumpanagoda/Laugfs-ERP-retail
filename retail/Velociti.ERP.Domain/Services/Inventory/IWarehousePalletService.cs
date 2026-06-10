using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IWarehousePalletService
    {
        Task<WarehousePallet> GetByBarcodeAsync(string barcode, int companyId);
        Task<List<WarehousePallet>> GenerateBarcodesAsync(int companyId, int qty, string location);
        Task GeneratePalletBarcodesAsync(int qty, int companyId, int userId);  
    }
}
