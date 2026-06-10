using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface ISemiFinishedGoodsQCScanningsRepository
    {
        Task<SemiFinishedGoodsQcscanning> FindByIdAsync(int id);
        Task<SemiFinishedGoodsQcscanning> FindByBarcodeAsync(int productId, string barcode);
        Task<IEnumerable<Domain.Entities.Inventory.SemiFinishedGoodsQCScanning>> GetAllAsync(int companyId, DateTime startDate, DateTime endDate, int userId);
        Task SaveAsync(SemiFinishedGoodsQcscanning semiFinishedGoodsQCScanning);  
        Task CancelAsync(int semiFinishedGoodsQCScanningId, int modifiedUserId);  
        Task ValidateAsync(int semiFinishedGoodsQCScanningId, int modifiedUserId);
        Task SubmitAsync(int semiFinishedGoodsQcscanningId, int modifiedUserId, byte statusEnum, string reworkAction);  

    }

}
