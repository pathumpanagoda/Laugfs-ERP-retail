using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IGoodsDispatchNoteLineDetailService
    {
        Task<IEnumerable<GoodsDispatchNoteLineDetail>> GetByHeaderIdAsync(int goodsDispatchNoteLineId);
        Task SaveAsync(IEnumerable<GoodsDispatchNoteLineDetail> goodsDispatchNoteLineDetails);
        Task RemoveAsync(int goodsDispatchNoteLineDetailId);
        Task<IEnumerable<Domain.Entities.Inventory.GoodsDispatchNoteLineSummary>> GetDetailsByHeaderId(int goodsDispatchNoteLineId);


    }
}
