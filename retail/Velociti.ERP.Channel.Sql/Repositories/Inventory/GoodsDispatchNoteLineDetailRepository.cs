using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class GoodsDispatchNoteLineDetailRepository : IGoodsDispatchNoteLineDetailRepository
    {
        private readonly MarangoniERPContext context;
        private readonly IAuditLogRepository auditLogRepository;


        public async Task<IEnumerable<GoodsDispatchNoteLineDetail>> GetByHeaderIdAsync(int goodsDispatchNoteLineId)
        {
            return await context.GoodsDispatchNoteLineDetails.Include(c=>c.Warehouse).Where(l => l.GoodsDispatchNoteLineId == goodsDispatchNoteLineId).AsNoTracking()                                              .ToListAsync();
        }

        public Task RemoveAsync(int goodsDispatchNoteLineDetailId)
        {
            throw new NotImplementedException();
        }

        public Task SaveAsync(IEnumerable<GoodsDispatchNoteLineDetail> goodsDispatchNoteLineDetails)
        {
            throw new NotImplementedException();
        }
        public async Task RemoveRangeAsync(IEnumerable<int> goodsDispatchNoteLineDetails)
        {
            IEnumerable<GoodsDispatchNoteLineDetail> loadDetailsLines = await this.context.GoodsDispatchNoteLineDetails.Where(eol => goodsDispatchNoteLineDetails.Contains(eol.GoodsDispatchNoteLineDetailId)).ToListAsync();

            this.context.GoodsDispatchNoteLineDetails.RemoveRange(loadDetailsLines);

            await this.context.SaveChangesAsync();
        }
        public async Task AddRangeAsync(IEnumerable<GoodsDispatchNoteLineDetail> goodsDispatchNoteLineDetails)
        {
            await this.context.AddRangeAsync(goodsDispatchNoteLineDetails);
            await this.context.SaveChangesAsync();
        }
        public async Task<IEnumerable<Domain.Entities.Inventory.GoodsDispatchNoteLineSummary>> GetDetailsByHeaderId(int goodsDispatchNoteId)
        {
            var gdn = await context.GoodsDispatchNotes.FindAsync(goodsDispatchNoteId);

            var results = from g in context.GoodsDispatchNotes
                          join l in context.GoodsDispatchNoteLines on g.GoodsDispatchNoteId equals l.GoodsDispatchNoteId
                          //join d in context.GoodsDispatchNoteLineDetails on l.GoodsDispatchNoteLineId equals d.GoodsDispatchNoteLineId
                          join duom in context.UnitOfMeasures on l.DocUnitOfMeasureId equals duom.UnitOfMeasureId into duom_join
                          from duom in duom_join.DefaultIfEmpty()
                          join p in this.context.Products on l.ProductId equals p.ProductId
                          where g.GoodsDispatchNoteId == goodsDispatchNoteId
                          select new Domain.Entities.Inventory.GoodsDispatchNoteLineSummary
                          {
                              ProductName = p.ProductDescription,
                              ProductId = p.ProductId,
                              Price = l.Price,
                              DiscountPct = l.DiscountPct,
                              DiscountValue = l.DiscountValue,
                              GrossValue = l.GrossValue,
                              NetValue = l.NetValue,
                              Quantity = l.Quantity,
                              RefDocQuantity = l.Quantity,
                              TaxGroupId = l.TaxGroupId,
                              TaxValue = l.TaxValue,
                              DocUnitOfMeasureId = l.DocUnitOfMeasureId,
                              DocUnitOfMeasureName = duom.UnitOfMeasure1
                          };

            var allReturnLines = new List<Model.SalesReturnLine>();

            var dataItems = await results.ToListAsync();
            foreach (var item in dataItems)
            {
                var totalReturnQty = allReturnLines.Where(p => p.ProductId == item.ProductId && p.Price == item.Price).Sum(p => p.Quantity);

                item.RemainingQuantity = item.RefDocQuantity.Value - (totalReturnQty.HasValue ? totalReturnQty.Value : 0);
                item.Quantity = item.RemainingQuantity;
            }

            return dataItems;           
        }
    }
}
