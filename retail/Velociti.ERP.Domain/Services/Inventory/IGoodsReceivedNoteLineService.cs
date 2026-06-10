using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IGoodsReceivedNoteLineService
    {
        Task<IEnumerable<GoodsReceiveNoteLine>> GetAsync(int grnId, int companyId);
        Task UpdateAsync(GoodsReceiveNoteLine goodsReceiveNoteLine);
        Task DeleteAsync(int id);
    }
}
