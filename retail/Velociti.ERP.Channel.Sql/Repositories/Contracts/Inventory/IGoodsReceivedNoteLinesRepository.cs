using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IGoodsReceivedNoteLinesRepository
    {
        Task<IEnumerable<GoodsReceiveNoteLine>> GetAsync(int grnId);
        Task<List<GoodsReceiveNoteLine>> GetByPurchaseOrderIdAsync(int purchaseOrderId);
        Task<GoodsReceiveNoteLine> FindByIdAsync(int id);
        Task DeleteAsync(int id);
        Task UpdateAsync(GoodsReceiveNoteLine goodsReceiveNoteLine);
        Task<IEnumerable<GoodsReceiveNoteLine>> GetSubmittedGoodsReceiveNoteLinesByPurchaseOrderIdAsync(int? purchaseOrderId);
    }
}
