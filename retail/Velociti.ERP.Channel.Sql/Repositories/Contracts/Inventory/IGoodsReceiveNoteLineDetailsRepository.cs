using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IGoodsReceiveNoteLineDetailsRepository
    {
        Task<IEnumerable<GoodsReceiveNoteLineDetail>> GetAsync(int grnLineId);
        Task SaveListAsync(List<GoodsReceiveNoteLineDetail> goodsReceiveNoteLineDetails);
        Task DeleteAsync(int id);
        Task DeleteByGRNLineIdAsync(int grnLineId);
        Task<IEnumerable<GoodsReceiveNoteLineDetail>> GetByLineIds(IEnumerable<int> grnLineIds);
        Task<IEnumerable<GoodsReceiveNoteLineDetail>> GetByIds(IEnumerable<int> goodsReceiveNoteLineDetailIds);
        Task RemoveRangeAsync(IEnumerable<GoodsReceiveNoteLineDetail> goodsReceiveNoteLineDetails);
        Task AddRangeAsync(IEnumerable<GoodsReceiveNoteLineDetail> goodsReceiveNoteLineDetails);
    }
}
