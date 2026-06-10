using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IGoodsDispatchNoteLineDetailRepository
    {
        Task<IEnumerable<GoodsDispatchNoteLineDetail>> GetByHeaderIdAsync(int goodsDispatchNoteLineId);
        Task SaveAsync(IEnumerable<GoodsDispatchNoteLineDetail> goodsDispatchNoteLineDetails);
        Task RemoveAsync(int goodsDispatchNoteLineDetailId);
        Task RemoveRangeAsync(IEnumerable<int> goodsDispatchNoteLineDetails);
        Task AddRangeAsync(IEnumerable<GoodsDispatchNoteLineDetail> goodsDispatchNoteLineDetails);
        Task<IEnumerable<Domain.Entities.Inventory.GoodsDispatchNoteLineSummary>> GetDetailsByHeaderId(int goodsDispatchNoteLineId);
    }
}
