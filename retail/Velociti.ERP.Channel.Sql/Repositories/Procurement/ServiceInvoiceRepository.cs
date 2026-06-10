using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Channel.Sql.Repositories.Procurement
{
    public class ServiceInvoiceRepository : IServiceInvoiceRepository
    {
        private readonly MarangoniERPContext _context;

        public ServiceInvoiceRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int companyId)
        {
            var result = from si in _context.ServiceInvoices
                         where si.ExpiryDate == null
                         && si.StatusEnum == (byte)Domain.Entities.Procurement.ServiceInvoice.Status.Submitted
                         && si.CompanyId == companyId
                         select new ShortList
                         {
                             Id = si.ServiceInvoiceId,
                             Description = si.DocNumber
                         };
            return await result.ToListAsync();
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int companyId, int supplierId)
        {
            var result = from si in _context.ServiceInvoices
                         where si.ExpiryDate == null
                         && si.StatusEnum == (byte)Domain.Entities.Procurement.ServiceInvoice.Status.Submitted
                         && si.CompanyId == companyId
                         && si.SupplierId == supplierId
                         select new ShortList
                         {
                             Id = si.ServiceInvoiceId,
                             Description = si.DocNumber
                         };
            return await result.ToListAsync();
        }
        public async Task SaveAsync(ServiceInvoice serviceInvoice)
        {
            if (serviceInvoice.ServiceInvoiceId == default)
                await _context.ServiceInvoices.AddAsync(serviceInvoice);
            else
            {
                ServiceInvoice serviceInvoiceEntity = await _context.ServiceInvoices.Include(p => p.ServiceInvoiceSalesInvoices).FirstAsync(si => si.ServiceInvoiceId == serviceInvoice.ServiceInvoiceId);
                if (serviceInvoiceEntity.StatusEnum != (byte)Domain.Entities.Procurement.ServiceInvoice.Status.New)
                    throw new Exception("Document is not in open state.");

                serviceInvoiceEntity.CurrencyId = serviceInvoice.CurrencyId;
                serviceInvoiceEntity.ModifiedUserId = serviceInvoice.ModifiedUserId;
                serviceInvoiceEntity.SupplierInvoiceNumber = serviceInvoice.SupplierInvoiceNumber;
                serviceInvoiceEntity.PaymentTermId = serviceInvoice.PaymentTermId;
                serviceInvoiceEntity.DocDate = serviceInvoice.DocDate;
                serviceInvoiceEntity.Remarks = serviceInvoice.Remarks;
                serviceInvoiceEntity.ExchangeRate = serviceInvoice.ExchangeRate;
                serviceInvoiceEntity.GrossValueTotal = serviceInvoice.GrossValueTotal;
                serviceInvoiceEntity.LineDiscTotal = serviceInvoice.LineDiscTotal;
                serviceInvoiceEntity.DocDiscValue = serviceInvoice.DocDiscValue ?? 0;
                serviceInvoiceEntity.DocDiscPct = serviceInvoice.DocDiscPct;
                //serviceInvoiceEntity.Quantity = serviceInvoice.Quantity;
                if (serviceInvoice.DocDiscPct > 0 && serviceInvoiceEntity.DocDiscValue == 0)
                    serviceInvoiceEntity.DocDiscValue = (serviceInvoiceEntity.GrossValueTotal - serviceInvoiceEntity.LineDiscTotal) * serviceInvoiceEntity.DocDiscPct;

                serviceInvoiceEntity.NetValue = serviceInvoice.GrossValueTotal - (serviceInvoice.LineDiscTotal ?? 0) - (serviceInvoice.DocDiscValue ?? 0);
                serviceInvoiceEntity.TaxValueTotal = serviceInvoice.TaxValueTotal ?? 0;
                serviceInvoiceEntity.FinalValue = serviceInvoiceEntity.NetValue + (serviceInvoice.TaxValueTotal ?? 0);

                #region ServiceInvoiceSalesInvoices
                string cmdTxt = $"DELETE FROM prc.ServiceInvoiceSalesInvoices WHERE ServiceInvoiceId = {serviceInvoiceEntity.ServiceInvoiceId}";
                await _context.Database.ExecuteSqlRawAsync(cmdTxt);

                foreach (var si in serviceInvoice.ServiceInvoiceSalesInvoices)
                {
                    var sirl = new ServiceInvoiceSalesInvoice
                    {
                        ServiceInvoiceId = si.ServiceInvoiceId,
                        SalesInvoiceId = si.SalesInvoiceId,
                        ModifiedUserId = serviceInvoice.CreatedUserId,
                        CreationDate = DateTime.Now
                    };

                    serviceInvoiceEntity.ServiceInvoiceSalesInvoices.Add(sirl);
                }

                #endregion
            }

            await _context.SaveChangesAsync();
        }

        public async Task<ServiceInvoice> GetByIdAsync(int serviceInvoiceId)
        {
            return await _context.ServiceInvoices.Include(si => si.ServiceInvoiceLines)
                                                    .ThenInclude(il => il.Product)
                                                 .Include(si => si.ServiceInvoiceLines)
                                                    .ThenInclude(il => il.TaxGroup)
                                                 .Include(si => si.Supplier)
                                                    .ThenInclude(s => s.CreditPeriod)
                                                 .AsNoTracking()
                                                 .FirstAsync(si => si.ServiceInvoiceId == serviceInvoiceId);
        }

        public async Task<IEnumerable<ServiceInvoice>> GetByIds(IEnumerable<int> ids)
        {
            return await _context.ServiceInvoices.Where(pa => ids.Contains(pa.ServiceInvoiceId))
                                                         .AsNoTracking()
                                                         .ToListAsync();
        }
        public async Task<IEnumerable<ServiceInvoice>> GetAllAsync(int companyId, DateTime startDate, DateTime endDate)
        {
            return await _context.ServiceInvoices
                                 .Include(si => si.Currency)
                                 .Include(si => si.Supplier)
                                 .Include(si => si.GoodsReceiveNote)
                                 .Include(si => si.ServiceInvoiceLines)
                                    .ThenInclude(il => il.Product)
                                 .Include(si => si.ServiceInvoiceLines)
                                    .ThenInclude(il => il.TaxGroup)
                                 .AsNoTracking()
                                 .Where(si => si.CompanyId == companyId && si.DocDate >= startDate && si.DocDate <= endDate)
                                 .OrderByDescending(p => p.DocDate)
                                    .ThenByDescending(p => p.ServiceInvoiceId)
                                 .ToListAsync();
        }

        public async Task SubmitAsync(ServiceInvoice serviceInvoice)
        {
            var dbServiceInvoice = await _context.ServiceInvoices.FindAsync(serviceInvoice.ServiceInvoiceId);
            dbServiceInvoice.StatusEnum = serviceInvoice.StatusEnum;
            dbServiceInvoice.SubmittedDate = DateTime.Now;
            dbServiceInvoice.ModifiedUserId = serviceInvoice.ModifiedUserId;

            //_context.ServiceInvoices.Attach(serviceInvoice);

            //var entry = _context.Entry(serviceInvoice);

            //entry.Property(p => p.StatusEnum).IsModified = true;
            //entry.Property(p => p.SubmittedDate).IsModified = true;
            //entry.Property(p => p.ModifiedUserId).IsModified = true;

            await _context.SaveChangesAsync();
        }

        public async Task CancelAsync(int serviceInvoiceId, int modifiedUserId)
        {
            ServiceInvoice serviceInvoice = await _context.ServiceInvoices.FirstAsync(si => si.ServiceInvoiceId == serviceInvoiceId);

            serviceInvoice.StatusEnum = (byte)Domain.Entities.Procurement.ServiceInvoice.Status.Cancelled;
            serviceInvoice.ExpiryDate = DateTime.Now;
            serviceInvoice.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }

        public async Task ReverseAsync(int serviceInvoiceId, int? modifiedUserId)
        {
            ServiceInvoice serviceInvoice = await _context.ServiceInvoices.FirstAsync(si => si.ServiceInvoiceId == serviceInvoiceId);

            serviceInvoice.SubmittedDate = null;
            serviceInvoice.StatusEnum = (byte)Domain.Entities.Procurement.ServiceInvoice.Status.Reversed;
            serviceInvoice.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<ServiceInvoice>> GetByOrderIdAsync(int serviceOrderId)
        {
            return await _context.ServiceInvoices.Where(si => si.ServiceOrderId == serviceOrderId).ToListAsync();                                 
        }
    }
}
