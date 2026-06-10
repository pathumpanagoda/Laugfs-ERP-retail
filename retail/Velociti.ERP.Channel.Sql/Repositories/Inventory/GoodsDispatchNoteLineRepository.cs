using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class GoodsDispatchNoteLineRepository : IGoodsDispatchNoteLineRepository
    {
        private readonly IGoodsDispatchNoteLineDetailRepository _goodsDispatchNoteLineDetailRepository;
        private readonly MarangoniERPContext _context;

        public GoodsDispatchNoteLineRepository(IGoodsDispatchNoteLineDetailRepository goodsDispatchNoteLineDetailRepository
            , MarangoniERPContext context)
        {
            _goodsDispatchNoteLineDetailRepository = goodsDispatchNoteLineDetailRepository;
            _context = context;
        }

        public async Task<IEnumerable<GoodsDispatchNoteLine>> GetByHeaderId(int goodsDispatchNoteId)
        {
            return await _context.GoodsDispatchNoteLines.Where(l => l.GoodsDispatchNoteId == goodsDispatchNoteId)
                                                        .AsNoTracking()
                                                        .Include(l => l.Product)
                                                        .Include(l => l.DocUnitOfMeasure)
                                                        .Include(l => l.BaseUnitOfMeasure)
                                                        .Include(l => l.TaxGroup)
                                                        .Include(l => l.GoodsDispatchNote)
                                                        .Include(l => l.GoodsDispatchNoteLineDetails)
                                                        .ToListAsync();
        }

        public async Task<IEnumerable<GoodsDispatchNoteLine>> GetSubmittedBySOId(int salesOrderId)  
        {
            return await _context.GoodsDispatchNoteLines.AsNoTracking()
                                                        .Include(p => p.GoodsDispatchNote)
                                                        .Include(l => l.Product)
                                                        .Include(l => l.DocUnitOfMeasure)
                                                        .Include(l => l.BaseUnitOfMeasure)
                                                        .Include(l => l.TaxGroup)
                                                        .Where(l => l.GoodsDispatchNote.SalesOrderId == salesOrderId
                                                            && l.GoodsDispatchNote.SubmittedDate != null)
                                                        .ToListAsync();
        }

        public async Task<IEnumerable<GoodsDispatchNoteLine>> GetSubmittedBySOIdsAsync(IEnumerable<int?> salesOrderIds)  
        {
            var excludingStatusEnums = new byte?[] {
                (byte)Domain.Entities.Inventory.GoodsDispatchNote.Status.New,
                (byte)Domain.Entities.Inventory.GoodsDispatchNote.Status.Cancelled,
                (byte)Domain.Entities.Inventory.GoodsDispatchNote.Status.Reversed,
                (byte)Domain.Entities.Inventory.GoodsDispatchNote.Status.Rejected
            };

            return await _context.GoodsDispatchNoteLines.AsNoTracking()
                                                        .Where(l => salesOrderIds.Contains(l.GoodsDispatchNote.SalesOrderId)
                                                                 && !excludingStatusEnums.Contains(l.GoodsDispatchNote.StatusEnum))
                                                        .Include(li => li.GoodsDispatchNote)
                                                        .AsNoTracking()
                                                        .ToListAsync();
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.GoodsDispatchNoteLine>> GetByHeader(int goodsDispatchNoteId)
        {
            var gdn = await _context.GoodsDispatchNotes.FirstAsync(p => p.GoodsDispatchNoteId == goodsDispatchNoteId);

            var result = (from g in _context.GoodsDispatchNotes
                          join l in _context.GoodsDispatchNoteLines on g.GoodsDispatchNoteId equals l.GoodsDispatchNoteId
                          join p in _context.Products on l.ProductId equals p.ProductId
                          join TS in _context.TyreSpecifications on p.ProductId equals TS.ProductId into TS_join
                          from TS in TS_join.DefaultIfEmpty()
                          join bu in _context.UnitOfMeasures on l.BaseUnitOfMeasureId equals bu.UnitOfMeasureId
                          join du in _context.UnitOfMeasures on l.DocUnitOfMeasureId equals du.UnitOfMeasureId
                          join t in _context.TaxGroups on l.TaxGroupId equals t.TaxGroupId into t_join
                          from t in t_join.DefaultIfEmpty()
                          where l.GoodsDispatchNoteId == goodsDispatchNoteId
                            && TS.ExpiryDate == null
                          select new Domain.Entities.Inventory.GoodsDispatchNoteLine
                          {
                              GoodsDispatchNoteLineId = l.GoodsDispatchNoteLineId,
                              GoodsDispatchNoteId = l.GoodsDispatchNoteId,
                              WarehouseId = l.WarehouseId,
                              ProductId = l.ProductId,
                              BaseUnitOfMeasureId = l.BaseUnitOfMeasureId,
                              DocUnitOfMeasureId = l.DocUnitOfMeasureId,
                              Quantity = l.Quantity,
                              Price = l.Price,
                              DiscountPct = l.DiscountPct,
                              DiscountValue = l.DiscountValue,
                              GrossValue = l.GrossValue,
                              TaxValue = l.TaxValue,
                              TaxGroupId = l.TaxGroupId,
                              NetValue = l.NetValue,
                              UnitCost = l.UnitCost,
                              WarrantyDate = l.WarrantyDate,
                              LotNumber = l.LotNumber,
                              ProductName = p.ProductDescription,
                              TaxGroupName = t.TaxGroupName,
                              DocUnitOfMeasureName = du.UnitOfMeasure1,
                              BaseUnitOfMeasureName = bu.UnitOfMeasure1,
                              ProductNatureEnum = p.NatureEnum,
                              BalanceQuantity = l.Quantity,
                              UnitWeight = TS != null ? TS.GrossWeight : 0,
                              TotalWeight = TS != null ? TS.GrossWeight * l.Quantity : 0
                          }).ToList();                        

            if (gdn.SalesOrderId > 0)
            {
                foreach (var line in result)
                {
                    decimal salesOrderLineQty = Convert.ToDecimal(_context.SalesOrderLines.Where(p => p.SalesOrderId == gdn.SalesOrderId && p.ProductId == line.ProductId && p.Price == line.Price).Sum(p => p.Quantity ?? 0));
                    decimal gdnSubmittedQty = _context.GoodsDispatchNoteLines.Include(p => p.GoodsDispatchNote).Where(p => p.ProductId == line.ProductId.Value && p.Price == line.Price.Value && p.GoodsDispatchNote.SalesOrderId == gdn.SalesOrderId && p.GoodsDispatchNote.SubmittedDate != null).Sum(p => p.Quantity ?? 0);

                    line.BalanceQuantity = salesOrderLineQty - gdnSubmittedQty;
                }
            }
            return result;
        }

        public async Task SaveAsync(GoodsDispatchNoteLine goodsDispatchNoteLine)
        {
            if (goodsDispatchNoteLine.GoodsDispatchNoteLineId == default)
            {
                await _context.GoodsDispatchNoteLines.AddAsync(goodsDispatchNoteLine);
            }
            else
            {
                GoodsDispatchNoteLine goodsDispatchNoteLineInDb = await _context.GoodsDispatchNoteLines.FirstAsync(l => l.GoodsDispatchNoteLineId == goodsDispatchNoteLine.GoodsDispatchNoteLineId);

                goodsDispatchNoteLineInDb.DocUnitOfMeasureId = goodsDispatchNoteLine.DocUnitOfMeasureId;
                goodsDispatchNoteLineInDb.WarrantyDate = goodsDispatchNoteLine.WarrantyDate;
                goodsDispatchNoteLineInDb.Price = goodsDispatchNoteLine.Price;
                goodsDispatchNoteLineInDb.Quantity = goodsDispatchNoteLine.Quantity;
                goodsDispatchNoteLineInDb.DiscountValue = goodsDispatchNoteLine.DiscountValue;
                goodsDispatchNoteLineInDb.DiscountPct = goodsDispatchNoteLine.DiscountPct;
                goodsDispatchNoteLineInDb.TaxValue = goodsDispatchNoteLine.TaxValue;
                goodsDispatchNoteLineInDb.TaxGroupId = goodsDispatchNoteLine.TaxGroupId;
                goodsDispatchNoteLineInDb.GrossValue = goodsDispatchNoteLine.GrossValue;
                goodsDispatchNoteLineInDb.NetValue = goodsDispatchNoteLine.NetValue;
                goodsDispatchNoteLineInDb.ModifiedUserId = goodsDispatchNoteLine.ModifiedUserId;
            }

            await _context.SaveChangesAsync();
        }

        public async Task RemoveAsync(int goodsDispatchNoteLineId)
        {
            GoodsDispatchNoteLine goodsDispatchNoteLine = await _context.GoodsDispatchNoteLines.Include(p => p.GoodsDispatchNoteLineDetails).FirstAsync(l => l.GoodsDispatchNoteLineId == goodsDispatchNoteLineId);

            if(goodsDispatchNoteLine.GoodsDispatchNoteLineDetails.Count > 0)
                _context.RemoveRange(goodsDispatchNoteLine.GoodsDispatchNoteLineDetails);

            _context.Remove(goodsDispatchNoteLine);

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<GoodsDispatchNoteLine>> GetLinesByIdToConvertAsync(int goodsDispatchNoteId)
        {
            return await _context.GoodsDispatchNoteLines.Where(l => l.GoodsDispatchNoteId == goodsDispatchNoteId).AsNoTracking()
                                                       .ToListAsync();
        }
    }
}
