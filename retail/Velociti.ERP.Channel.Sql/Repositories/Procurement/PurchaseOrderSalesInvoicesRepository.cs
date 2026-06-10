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
    public class PurchaseOrderSalesInvoicesRepository : IPurchaseOrderSalesInvoicesRepository
    {
        private readonly MarangoniERPContext _context;

        public PurchaseOrderSalesInvoicesRepository(MarangoniERPContext context)  
        {
            _context = context;
        }

        public async Task<IEnumerable<PurchaseOrderSalesInvoice>> GetAll(int purchaseOrderId)  
        {
            return await this._context.PurchaseOrderSalesInvoices.Where(c => c.PurchaseOrderId == purchaseOrderId).ToListAsync();
        }

        public async Task SaveAsync(IEnumerable<PurchaseOrderSalesInvoice> purchaseOrderSalesInvoices)  
        {

            if (purchaseOrderSalesInvoices.Count() > 0)
            {
                var purchaseOrderId = purchaseOrderSalesInvoices.FirstOrDefault().PurchaseOrderId;
                if (purchaseOrderId > 0)
                {
                    foreach (var item in purchaseOrderSalesInvoices)
                    {
                        item.CreationDate = DateTime.Now;
                        item.ModifiedUserId = item.ModifiedUserId;
                    }

                    var records = await _context.PurchaseOrderSalesInvoices.Where(c => c.PurchaseOrderId == purchaseOrderId).ToListAsync();
                    _context.PurchaseOrderSalesInvoices.RemoveRange(records);

                    await this._context.AddRangeAsync(purchaseOrderSalesInvoices);
                    await this._context.SaveChangesAsync();
                }

            }

        }
    }
}
