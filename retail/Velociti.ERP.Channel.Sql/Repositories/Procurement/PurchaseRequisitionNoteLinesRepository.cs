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
    public class PurchaseRequisitionNoteLinesRepository : IPurchaseRequisitionNoteLinesRepository
    {
        private readonly MarangoniERPContext _context;

        public PurchaseRequisitionNoteLinesRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<PurchaseRequisitionNoteLine> FindByIdAsync(int id)
        {
            return await _context.PurchaseRequisitionNoteLines.Include(p => p.PurchaseRequisitionNote).FirstAsync(p => p.PurchaseRequisitionNoteLineId == id);
        }

        public async Task<IEnumerable<PurchaseRequisitionNoteLine>> GetAsync(int purchaseRequisitionNoteId)
        {
            var result = await _context.PurchaseRequisitionNoteLines
                            .Include(p => p.Product)
                            .Include(p => p.BaseUnitOfMeasure)
                            .Include(p => p.DocUnitOfMeasure)
                            .Include(p => p.PurchaseOrderLines)
                                .ThenInclude(pol => pol.PurchaseOrder)
                            .Include(p => p.Warehouse).Where(p=> p.PurchaseRequisitionNoteId == purchaseRequisitionNoteId).ToListAsync();

            return result;
        }

        public async Task<IEnumerable<PurchaseRequisitionNoteLine>> GetSubmittedLinesAsync(int companyId)
        {
            var result = await _context.PurchaseRequisitionNoteLines
                            .Include(p => p.Product)
                            .Include(p => p.BaseUnitOfMeasure)
                            .Include(p => p.DocUnitOfMeasure)
                            .Include(p => p.PurchaseRequisitionNote)
                            .Include(p => p.Warehouse).Where(p => p.PurchaseRequisitionNote.StatusEnum == (byte)Domain.Entities.Procurement.PurchaseRequisitionNote.Status.Submitted 
                                    && p.PurchaseRequisitionNote.CompanyId == companyId
                                    && p.ClosedDate == null).ToListAsync();

            var submittedPRNlineIds = await _context.PurchaseOrderLines
                                        .Include(p => p.PurchaseOrder)
                                        .Where(p => p.PurchaseOrder.CompanyId == companyId && p.PurchaseOrder.StatusEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Submitted).Select(p=> p.PurchaseRequisitionNoteLineId).ToListAsync();

            //remove PRN lines that are in submitted Purchase Orders
            result = result.Where(p => !submittedPRNlineIds.Contains(p.PurchaseRequisitionNoteLineId)).ToList();

            return result;
        }

        public async Task UpdateClosedDateAsync(List<int> prnlineIds, int userId)
        {
            foreach (var prnId in prnlineIds)
            {
                var prnLine = await _context.PurchaseRequisitionNoteLines.FindAsync(prnId);

                prnLine.ClosedDate = DateTime.Now;
                prnLine.ModifiedUserId = userId;
            }

            await _context.SaveChangesAsync();
        }
    }
}
