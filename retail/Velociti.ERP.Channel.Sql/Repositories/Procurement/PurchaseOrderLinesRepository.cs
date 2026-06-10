using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;

namespace Retail.ERP.Channel.Sql.Repositories.Procurement
{
    public class PurchaseOrderLinesRepository : IPurchaseOrderLinesRepository
    {
        private readonly MarangoniERPContext _context;

        public PurchaseOrderLinesRepository(MarangoniERPContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<int?> FindTaxGroupByDocNumberAsync(string docNumber, int productId)  
        {
            var result = await _context.PurchaseOrderLines.Include(p => p.PurchaseOrder).FirstAsync(c => c.PurchaseOrder.DocNumber == docNumber && c.ProductId == productId);
            return result.TaxGroupId;
        }

        public async Task<IEnumerable<PurchaseOrderLine>> GetAsync(int purchaseOrderId)
        {
            var result = await _context.PurchaseOrderLines
                                       .Include(p => p.Product)
                                       .Include(p => p.BaseUnitOfMeasure)
                                       .Include(p => p.DocUnitOfMeasure)
                                       .Include(p => p.FixedAsset)
                                       .Where(p => p.PurchaseOrderId == purchaseOrderId).ToListAsync();

            return result;
        }

        //get On Shipment qty
        public async Task<IEnumerable<PurchaseOrderLine>> FindByProductIds(IEnumerable<int?> productIds)
        {
            if (productIds == null)
                return Enumerable.Empty<PurchaseOrderLine>();

            var cleanedProductIds = productIds
                .Where(p => p.HasValue)
                .Select(p => p.Value)
                .ToList();

            var result = await (from grn in _context.GoodsReceiveNotes
                                join po in _context.PurchaseOrders on grn.PurchaseOrderId equals po.PurchaseOrderId
                                join pol in _context.PurchaseOrderLines on po.PurchaseOrderId equals pol.PurchaseOrderId
                                where cleanedProductIds.Contains((int)pol.ProductId) &&
                                      grn.ExpiryDate == null &&
                                      grn.SubmittedDate == null
                                select pol)
                                .AsNoTracking()
                                .ToListAsync();

            return result;
        }

        public async Task SaveAsync(PurchaseOrderLine purchaseOrderLine)
        {
            var line = await _context.PurchaseOrderLines.Include(ql => ql.PurchaseOrder).FirstAsync(ql => ql.PurchaseOrderLineId == purchaseOrderLine.PurchaseOrderLineId);

            line.Quantity = purchaseOrderLine.Quantity;
            line.DocUnitOfMeasureId = purchaseOrderLine.DocUnitOfMeasureId;
            line.TaxGroupId = purchaseOrderLine.TaxGroupId;
            line.ExpectedDeliveryDate = purchaseOrderLine.ExpectedDeliveryDate;
            line.SupplierQuantity = purchaseOrderLine.SupplierQuantity;
            line.Price = purchaseOrderLine.Price;
            line.DiscountValue = purchaseOrderLine.DiscountValue;
            line.GrossValue = line.PurchaseOrder.TypeEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Type.Normal ? line.Price * line.Quantity
                                                                                                                         : line.Price;
            line.NetValue = line.GrossValue - (line.DiscountValue ?? 0);
            line.DeliveryDate = purchaseOrderLine.DeliveryDate;
            line.DeliveryWeek = purchaseOrderLine.DeliveryWeek;
            line.LeadDays = purchaseOrderLine.LeadDays;
            line.WarrantyPeriod = purchaseOrderLine.WarrantyPeriod;
            line.Tolerance = purchaseOrderLine.Tolerance;
            line.FixedAssetGroupId = purchaseOrderLine.FixedAssetGroupId;
            line.FixedAssetRegisterId = purchaseOrderLine.FixedAssetRegisterId;
            line.IsIndividualRegistryMech = purchaseOrderLine.IsIndividualRegistryMech;
            line.IsAcquisitionWithTax = purchaseOrderLine.IsAcquisitionWithTax;
            line.ModifiedUserId = purchaseOrderLine.ModifiedUserId;

            if (line.NetValue < 0)
                throw new Exception("Invalid discount value.");
            await _context.SaveChangesAsync();

            await _context.Database.ExecuteSqlRawAsync($"EXEC UpdatePurchaseOrderValues @PurchaseOrderId={line.PurchaseOrderId}");
        }

        public async Task<PurchaseOrderLine> GetLastPurchaseDetailsByProductAsync(int productId)
        {
            return await _context.PurchaseOrderLines.Include(pol => pol.PurchaseOrder)
                                                        .ThenInclude(po => po.Supplier)
                                                    .Where(pol => pol.ProductId == productId && pol.PurchaseOrder.SubmittedDate != null)
                                                    .OrderByDescending(pol => pol.PurchaseOrder.SubmittedDate)
                                                    .FirstOrDefaultAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var line = await _context.PurchaseOrderLines.FirstAsync(p => p.PurchaseOrderLineId == id);
            _context.PurchaseOrderLines.Remove(line);
            await _context.SaveChangesAsync();

            await _context.Database.ExecuteSqlRawAsync($"EXEC UpdatePurchaseOrderValues @PurchaseOrderId={line.PurchaseOrderId}");
        }

        public async Task<PurchaseOrderLine> GetByShipmentQualityControlLineIdAsync(int shipmentQualityControlLineId)
        {
            var record = from sqcl in _context.ShipmentQualityControlLines
                         join sql in _context.ShipmentQualityControls on sqcl.ShipmentQualityControlId equals sql.ShipmentQualityControlId
                         join grn in _context.GoodsReceiveNotes on sql.RefDocNumber equals grn.DocNumber
                         join po in _context.PurchaseOrders on grn.RefDocNumber equals po.DocNumber
                         join pol in _context.PurchaseOrderLines on po.PurchaseOrderId equals pol.PurchaseOrderId
                         where sqcl.ShipmentQualityControlLineId == shipmentQualityControlLineId
                         select new PurchaseOrderLine
                         {
                             PurchaseOrderLineId = pol.PurchaseOrderLineId,
                             ProductId = pol.ProductId,
                             IsIndividualRegistryMech = pol.IsIndividualRegistryMech,
                             FixedAssetGroupId = pol.FixedAssetGroupId,
                             FixedAsset = pol.FixedAsset
                         };

            return await record.FirstOrDefaultAsync();
        }

        public PurchaseOrderLine GetByGoodsReceivedNoteLineIdAsync(int goodsReceivedNoteLineId)
        {
            var record = from sqcl in _context.GoodsReceiveNoteLines
                         join grn in _context.GoodsReceiveNotes on sqcl.GoodsReceiveNoteId equals grn.GoodsReceiveNoteId
                         join po in _context.PurchaseOrders on grn.RefDocNumber equals po.DocNumber
                         join pol in _context.PurchaseOrderLines on po.PurchaseOrderId equals pol.PurchaseOrderId
                         where sqcl.GoodsReceiveNoteLineId == goodsReceivedNoteLineId
                         select new PurchaseOrderLine
                         {
                             PurchaseOrderLineId = pol.PurchaseOrderLineId,
                             ProductId = pol.ProductId,
                             IsIndividualRegistryMech = pol.IsIndividualRegistryMech,
                             FixedAssetGroupId = pol.FixedAssetGroupId,
                             FixedAsset = pol.FixedAsset
                         };

            return record.FirstOrDefault();
        }

        public Task<IEnumerable<PurchaseOrderLine>> FindByProductIds(List<int> list)
        {
            throw new NotImplementedException();
        }
    }
}
