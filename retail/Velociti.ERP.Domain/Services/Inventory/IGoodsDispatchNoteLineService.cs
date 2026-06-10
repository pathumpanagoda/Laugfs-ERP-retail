using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IGoodsDispatchNoteLineService
    {
        Task<IEnumerable<GoodsDispatchNoteLine>> GetByHeaderIdAsync(int goodsDispatchNoteId);
        Task<IEnumerable<GoodsDispatchNoteLine>> GetByHeaderAsync(int goodsDispatchNoteId);
        Task SaveAsync(GoodsDispatchNoteLine goodsDispatchNoteLine);
        Task RemoveAsync(int goodsDispatchNoteLineId);

    }
}
