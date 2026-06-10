using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class GoodsReceivedNoteLinesRepository : IGoodsReceivedNoteLinesRepository
    {
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IPurchaseOrderAdditionalChargeRepository _purchaseOrderAdditionalChargeRepository;
        private readonly MarangoniERPContext _context;

        public GoodsReceivedNoteLinesRepository(MarangoniERPContext context
                                                , IAuditLogRepository auditLogRepository
                                                , IPurchaseOrderAdditionalChargeRepository purchaseOrderAdditionalChargeRepository)
        {
            _auditLogRepository = auditLogRepository;
            _purchaseOrderAdditionalChargeRepository = purchaseOrderAdditionalChargeRepository;
            _context = context;
        }

        public async Task<IEnumerable<GoodsReceiveNoteLine>> GetAsync(int grnId)
        {
            var result = await _context.GoodsReceiveNoteLines
                            .Include(p => p.Product)
                            .Include(p => p.BaseUnitOfMeasure)
                            .Include(p => p.DocUnitOfMeasure)
                            .Include(p => p.TaxGroup)
                            .Where(p => p.GoodsReceiveNoteId == grnId).ToListAsync();

            return result;
        }

        public async Task<GoodsReceiveNoteLine> FindByIdAsync(int id)
        {
            return await _context.GoodsReceiveNoteLines
                                 .Include(li => li.GoodsReceiveNoteLineDetails)
                                 .AsNoTracking()
                                 .FirstOrDefaultAsync(c => c.GoodsReceiveNoteLineId == id);
        }

        public async Task<List<GoodsReceiveNoteLine>> GetByPurchaseOrderIdAsync(int purchaseOrderId)
        {
            
            var result = (from grn in _context.GoodsReceiveNotes
                        join gl in _context.GoodsReceiveNoteLines on grn.GoodsReceiveNoteId equals gl.GoodsReceiveNoteId
                        where grn.PurchaseOrderId == purchaseOrderId
                            && grn.StatusEnum != (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.Cancelled
                            && grn.StatusEnum != (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.Reversed
                        select gl).ToListAsync();

            return await result;
        }

        public async Task UpdateAsync(GoodsReceiveNoteLine goodsReceiveNoteLine)
        {
            if (goodsReceiveNoteLine.GoodsReceiveNoteLineId == default)
            {
                await _context.GoodsReceiveNoteLines.AddAsync(goodsReceiveNoteLine);
            }
            else
            {
                _context.GoodsReceiveNoteLines.Attach(goodsReceiveNoteLine);
                var entry = _context.Entry(goodsReceiveNoteLine);

                entry.Property(p => p.Price).IsModified = true;
                entry.Property(p => p.GrossValue).IsModified = true;
                entry.Property(p => p.DiscountPct).IsModified = true;
                entry.Property(p => p.DiscountValue).IsModified = true;
                entry.Property(p => p.Tolerance).IsModified = true;
                entry.Property(p => p.NetValue).IsModified = true;
                entry.Property(p => p.TaxGroupId).IsModified = true;
                entry.Property(p => p.TaxValue).IsModified = true;
                entry.Property(p => p.ReceivedQuantity).IsModified = goodsReceiveNoteLine.ReceivedQuantity.HasValue;

                await _context.SaveChangesAsync();

                await _context.Database.ExecuteSqlRawAsync($"EXEC UpdateGRNValues @GoodsReceiveNoteId={goodsReceiveNoteLine.GoodsReceiveNoteId}");
            }

            var grn = await _context.GoodsReceiveNotes.FindAsync(goodsReceiveNoteLine.GoodsReceiveNoteId);

            await _auditLogRepository.SaveAsync(grn.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.GRN
                        , Domain.Entities.Common.AuditLog.UPDATE
                        , grn.CompanyId.Value
                        , goodsReceiveNoteLine.ModifiedUserId.Value);
        }

        public async Task DeleteAsync(int id)
        {
            var record = await _context.GoodsReceiveNoteLines.Include(p => p.GoodsReceiveNote)
                                                             .Include(p => p.GoodsReceiveNoteLineDetails)
                                                             .SingleAsync(p => p.GoodsReceiveNoteLineId == id);
            GoodsReceiveNote grn = record.GoodsReceiveNote;

            if (grn.PurchaseOrderId.HasValue)
            {
                List<GoodsReceiveNoteLine> grnLines = await _context.GoodsReceiveNoteLines.Where(li => li.GoodsReceiveNoteId == grn.GoodsReceiveNoteId
                                                                                                      && li.GoodsReceiveNoteLineId != record.GoodsReceiveNoteLineId
                                                                                                      && li.ReceivedQuantity > 0)
                                                                                          .ToListAsync();

                PurchaseOrderAdditionalCharge purchaseOrderAdditionalCharge = await _purchaseOrderAdditionalChargeRepository.GetByPuchaseOrderAsync(grn.PurchaseOrderId.Value);
                decimal receivedQtyTotal = grnLines.Sum(li => li.ReceivedQuantity.Value);

                if (purchaseOrderAdditionalCharge?.TotalAllocatedCharges > 0 && receivedQtyTotal > 0)
                {
                    decimal apportion = purchaseOrderAdditionalCharge.TotalAllocatedCharges.Value / receivedQtyTotal;

                    grnLines.ForEach(li =>
                    {
                        li.NetValue -= li.ApportionedValue ?? 0;
                        li.ApportionedValue = apportion * li.ReceivedQuantity.Value;
                        li.NetValue += li.ApportionedValue;
                    });
                }
            }

            _context.GoodsReceiveNoteLineDetails.RemoveRange(record.GoodsReceiveNoteLineDetails);
            _context.GoodsReceiveNoteLines.Remove(record);

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<GoodsReceiveNoteLine>> GetSubmittedGoodsReceiveNoteLinesByPurchaseOrderIdAsync(int? purchaseOrderId)
        {
            return await _context.GoodsReceiveNoteLines.Where(li => li.GoodsReceiveNote.PurchaseOrderId == purchaseOrderId
                                                                 && (li.GoodsReceiveNote.StatusEnum == (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.Submitted || li.GoodsReceiveNote.StatusEnum == (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.Completed))
                                                       .AsNoTracking()
                                                       .ToListAsync();
        }
    }
}
