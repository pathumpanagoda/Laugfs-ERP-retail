using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement
{
    public interface IPurchaseOrderLinesRepository
    {
        Task<int?> FindTaxGroupByDocNumberAsync(string docNumber, int productId);
        Task<IEnumerable<PurchaseOrderLine>> GetAsync(int purchaseOrderId);
        Task<IEnumerable<PurchaseOrderLine>> FindByProductIds(IEnumerable<int?> productIds);
        Task SaveAsync(PurchaseOrderLine purchaseOrderLine);
        Task DeleteAsync(int id);
        Task<PurchaseOrderLine> GetLastPurchaseDetailsByProductAsync(int productId);
        Task<PurchaseOrderLine> GetByShipmentQualityControlLineIdAsync(int shipmentQualityControlLineId);
        PurchaseOrderLine GetByGoodsReceivedNoteLineIdAsync(int goodsReceivedNoteLineId);
        Task<IEnumerable<PurchaseOrderLine>> FindByProductIds(List<int> list);

    }
}
