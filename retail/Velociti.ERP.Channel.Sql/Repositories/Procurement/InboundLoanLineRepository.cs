using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;

namespace Retail.ERP.Channel.Sql.Repositories.Procurement
{
    public class InboundLoanLineRepository : IInboundLoanLineRepository
    {
        private readonly MarangoniERPContext context;

        public InboundLoanLineRepository(MarangoniERPContext context)
        {
            this.context = context;
        }
        public async Task AddRangeAsync(IEnumerable<LoanOrderLine> loanOrderLines)
        {
            await this.context.AddRangeAsync(loanOrderLines);
            await this.context.SaveChangesAsync();
        }

        public async Task<IEnumerable<LoanOrderLine>> GetByHeaderIdAsync(int loanOrderId)
        {
            return await this.context.LoanOrderLines
                                .Include(ol => ol.Product)
                                   .ThenInclude(p => p.DefaultUnitOfMeasure)
                                   .Include(ol => ol.Reason)
                                .Include(ol => ol.DocUnitOfMeasure)
                                .Where(ol => ol.LoanOrderId == loanOrderId)
                                .ToListAsync();
        }

        public async Task RemoveRangeAsync(IEnumerable<int> loanOrderLineIds)
        {
            IEnumerable<LoanOrderLine> loanOrderLines = await this.context.LoanOrderLines.Where(eol => loanOrderLineIds.Contains(eol.LoanOrderLineId)).ToListAsync();

            this.context.LoanOrderLines.RemoveRange(loanOrderLines);

            await this.context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.StockAllocationLine>> GetForStockAllocationAsync(int companyId)
        {
            var result = (from grnld in context.GoodsReceiveNoteLineDetails
                          join sqcl in context.ShipmentQualityControlLines on grnld.GoodsReceiveNoteLineDetailId equals sqcl.GoodsReceiveNoteLineDetailId
                          join grnl in context.GoodsReceiveNoteLines on grnld.GoodsReceiveNoteLineId equals grnl.GoodsReceiveNoteLineId
                          join p in context.Products on grnl.ProductId equals p.ProductId
                          join grn in context.GoodsReceiveNotes on grnl.GoodsReceiveNoteId equals grn.GoodsReceiveNoteId
                          join so in context.LoanOrders on grn.LoanOrderId equals so.LoanOrderId
                          join ol in context.LoanOrderLines on new { A = so.LoanOrderId, B = grnl.ProductId } equals new { A = ol.LoanOrderId, B = ol.ProductId }
                          join w in context.Warehouses on grnld.WarehouseId equals w.WarehouseId into w_join
                          from w in w_join.DefaultIfEmpty()
                          join gdn in context.GoodsDispatchNotes on new { A = so.LoanOrderId, B = (byte)Domain.Entities.Inventory.GoodsDispatchNote.Status.New }
                            equals new {A = (int)gdn.LoanOrderId, B = (byte)gdn.StatusEnum} into gdn_join
                          from gdn in gdn_join.DefaultIfEmpty()
                          join wp in (
                             from wp in context.WarehouseProducts
                             join w in context.Warehouses on wp.WarehouseId equals w.WarehouseId
                             where w.CompanyId == companyId
                             group wp by new { wp.WarehouseId, wp.ProductId } into grp
                             select new
                             {
                                 grp.Key.WarehouseId,
                                 grp.Key.ProductId,
                                 TotalAllocatedQty = grp.Sum(p => p.AllocatedQuantity),
                                 TotalOnHandQty = grp.Sum(p => p.OnHandQuantity)
                             }
                          ) on new { A = grnld.WarehouseId, B = grnl.ProductId } equals new { A = (int?)wp.WarehouseId, B = (int?)wp.ProductId } into wp_join
                          from wp in wp_join.DefaultIfEmpty()
                          join sa in (
                             from sa in context.StockAllocations
                             where sa.DocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.InboundLoanRequest
                                 && sa.CompanyId == companyId
                             group sa by new { sa.TxnLineId } into grp
                             select new
                             {
                                 grp.Key.TxnLineId,
                                 AllocatedQty = grp.Sum(p => p.AllocatedQuantity)
                             }
                          ) on ol.LoanOrderLineId equals sa.TxnLineId into sa_join
                          from sa in sa_join.DefaultIfEmpty()
                          where so.CompanyId == companyId
                             && so.StatusEnum == (byte)Domain.Entities.Procurement.LoanOrder.Status.Converted
                          group new { ol, so, grnld, w, p, sa, wp, sqcl } by new { ol.LoanOrderLineId
                            , so.DocNumber
                            , so.DocDate
                            , grnld.WarehouseId
                            , w.WarehouseName
                            , ol.ProductId
                            , p.ProductCode
                            , p.ProductDescription
                            , sa.AllocatedQty
                            , wp.TotalOnHandQty
                            , wp.TotalAllocatedQty
                          } into grp
                          select new Domain.Entities.Inventory.StockAllocationLine
                          {
                              TxnLineId = grp.Key.LoanOrderLineId,
                              DocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.InboundLoanRequest,
                              DocTypeName = "Inbound Loan Order",
                              DocNumber = grp.Key.DocNumber,
                              DocDate = grp.Key.DocDate.Value,
                              WarehouseId = grp.Key.WarehouseId,
                              WarehouseName = grp.Key.WarehouseName,
                              ProductId = grp.Key.ProductId,
                              ProductCode = grp.Key.ProductCode,
                              ProductName = grp.Key.ProductDescription,
                              Quantity = grp.Sum(p => p.grnld.Quantity - p.sqcl.RejectedQuantity),
                              AllocatedQuantity = grp.Key.AllocatedQty,
                              OnHandQuantity = grp.Key.TotalOnHandQty,
                              TotalAllocatedQuantity = grp.Key.TotalAllocatedQty
                          }).ToListAsync();

            return await result;
        }
    }
}
