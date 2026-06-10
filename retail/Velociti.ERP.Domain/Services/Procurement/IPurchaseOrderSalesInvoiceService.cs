using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Procurement;

namespace Retail.ERP.Domain.Services.Procurement
{
   public interface IPurchaseOrderSalesInvoiceService  
    {
        Task SaveAsync(IEnumerable<PurchaseOrderSalesInvoice> purchaseOrderSalesInvoices);  
        Task<IEnumerable<PurchaseOrderSalesInvoice>> GetAll(int purchaseOrderId);  
    }
}
