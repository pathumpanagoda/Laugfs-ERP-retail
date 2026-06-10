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
    public class QuotationLineRepository : IQuotationLineRepository
    {
        private readonly MarangoniERPContext _context;

        public QuotationLineRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<QuotationLine>> GetAsync(int quotationId)
        {
            var result = await _context.QuotationLines
                            .Include(p => p.Product)
                            .Include(p => p.BaseUnitOfMeasure)
                            .Include(p => p.DocUnitOfMeasure)
                            .Include(p => p.Quotation)
                            .Include(p => p.PurchaseRequisitionNoteLine)
                                .ThenInclude(prnl => prnl.PurchaseRequisitionNote)
                            .Where(p => p.QuotationId == quotationId).ToListAsync();

            return result;
        }

        public async Task SaveAsync(QuotationLine quotationLine)
        {
            QuotationLine quotationLineInDb = await _context.QuotationLines.FirstAsync(ql => ql.QuotationLineId == quotationLine.QuotationLineId);

            quotationLineInDb.Quantity = quotationLine.Quantity;
            quotationLineInDb.DocUnitOfMeasureId = quotationLine.DocUnitOfMeasureId;
            quotationLineInDb.TargetRate = quotationLine.TargetRate;
            quotationLineInDb.ExpectedDeliveryDate = quotationLine.ExpectedDeliveryDate;
            quotationLineInDb.WarrantyPeriod = quotationLine.WarrantyPeriod;
            quotationLineInDb.Remarks = quotationLine.Remarks;
            quotationLineInDb.TaxGroupId = quotationLine.TaxGroupId;
            quotationLineInDb.SupplierQuantity = quotationLine.SupplierQuantity;
            quotationLineInDb.Price = quotationLine.Price;
            quotationLineInDb.DeliveryDate = quotationLine.DeliveryDate;
            quotationLineInDb.LeadDays = quotationLine.LeadDays;
            quotationLineInDb.DiscountValue = quotationLine.DiscountValue;
            quotationLineInDb.GrossValue = quotationLine.GrossValue;
            quotationLineInDb.NetValue = quotationLine.NetValue;
            quotationLineInDb.TaxValue = quotationLine.TaxValue;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int quotationLineId)
        {
            QuotationLine quotation = await _context.QuotationLines.FirstAsync(ql => ql.QuotationLineId == quotationLineId);

            _context.Remove(quotation);

            await _context.SaveChangesAsync();
        }
    }
}
