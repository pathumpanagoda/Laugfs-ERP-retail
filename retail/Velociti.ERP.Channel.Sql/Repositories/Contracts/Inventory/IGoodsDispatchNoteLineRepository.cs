using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IGoodsDispatchNoteLineRepository
    {
        Task<IEnumerable<GoodsDispatchNoteLine>> GetByHeaderId(int goodsDispatchNoteId);
        Task<IEnumerable<GoodsDispatchNoteLine>> GetSubmittedBySOId(int salesOrderId);
        Task<IEnumerable<GoodsDispatchNoteLine>> GetSubmittedBySOIdsAsync(IEnumerable<int?> salesOrderIds);
        Task<IEnumerable<Domain.Entities.Inventory.GoodsDispatchNoteLine>> GetByHeader(int goodsDispatchNoteId);
        Task<IEnumerable<GoodsDispatchNoteLine>> GetLinesByIdToConvertAsync(int goodsDispatchNoteId);
        Task SaveAsync(GoodsDispatchNoteLine goodsDispatchNoteLine);
        Task RemoveAsync(int goodsDispatchNoteLineId);
    }
}
