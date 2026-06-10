using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface ISemiFinishedGoodsQCScanningService  
    {
        Task<SemiFinishedGoodsQCScanning> FindByIdAsync(int id);
        Task<SemiFinishedGoodsQCScanning> FindByBarcodeAsync(int productId, string barcode);
        Task<IEnumerable<SemiFinishedGoodsQCScanning>> GetAllAsync(int companyId, DateTime startDate, DateTime endDate, int userId);
        Task SaveAsync(SemiFinishedGoodsQCScanning semiFinishedGoodsQCScanning);    
        Task CancelAsync(int semiFinishedGoodsQCScanningId, int modifiedUserId);  
        Task ValidateAsync(int semiFinishedGoodsQCScanningId, int modifiedUserId);
        Task SubmitAsync(int internalOrderId, int modifiedUserId, byte statusEnum, string reworkAction);

    }
}
