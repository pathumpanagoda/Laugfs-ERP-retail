using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Retail.ERP.Domain.Entities.Procurement;
using Retail.ERP.Domain.Services.Procurement;

namespace Retail.ERP.Channel.Sql.Services.Procurement
{
    public class PurchaseOrderSalesInvoiceService : IPurchaseOrderSalesInvoiceService
    {
        private readonly IPurchaseOrderSalesInvoicesRepository purchaseOrderSalesInvoicesRepository;  
        private readonly IMapper mapper;

        public PurchaseOrderSalesInvoiceService(IPurchaseOrderSalesInvoicesRepository purchaseOrderSalesInvoicesRepository, IMapper mapper)  
        {
            this.purchaseOrderSalesInvoicesRepository = purchaseOrderSalesInvoicesRepository;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<PurchaseOrderSalesInvoice>> GetAll(int purchaseOrderId)  
        {
            var linesMap = mapper.Map<IEnumerable<Domain.Entities.Procurement.PurchaseOrderSalesInvoice>>(await this.purchaseOrderSalesInvoicesRepository.GetAll(purchaseOrderId));
            return linesMap;
        }

        public async Task SaveAsync(IEnumerable<PurchaseOrderSalesInvoice> purchaseOrderSalesInvoices)    
        {
            var linesMap = mapper.Map<IEnumerable<Model.PurchaseOrderSalesInvoice>>(purchaseOrderSalesInvoices);
            await this.purchaseOrderSalesInvoicesRepository.SaveAsync(linesMap);
        }
    }
}
