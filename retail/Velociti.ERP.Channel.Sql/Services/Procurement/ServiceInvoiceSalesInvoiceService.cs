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
    public class ServiceInvoiceSalesInvoiceService : IServiceInvoiceSalesInvoiceService
    {
        private readonly IServiceInvoiceSalesInvoicesRepository serviceInvoiceSalesInvoicesRepository;    
        private readonly IMapper mapper;

        public ServiceInvoiceSalesInvoiceService(IServiceInvoiceSalesInvoicesRepository serviceInvoiceSalesInvoicesRepository, IMapper mapper)  
        {
            this.serviceInvoiceSalesInvoicesRepository = serviceInvoiceSalesInvoicesRepository;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<ServiceInvoiceSalesInvoice>> GetAll(int serviceInvoiceId)  
        {
            var linesMap = mapper.Map<IEnumerable<Domain.Entities.Procurement.ServiceInvoiceSalesInvoice>>(await this.serviceInvoiceSalesInvoicesRepository.GetAll(serviceInvoiceId));
            return linesMap;
        }

        public async Task SaveAsync(IEnumerable<ServiceInvoiceSalesInvoice> serviceInvoiceSalesInvoices)    
        {
            var linesMap = mapper.Map<IEnumerable<Model.ServiceInvoiceSalesInvoice>>(serviceInvoiceSalesInvoices);
            await this.serviceInvoiceSalesInvoicesRepository.SaveAsync(linesMap);
        }
    }
}
