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
    public class ServiceInvoiceMatarialRequestNotesService : IServiceInvoiceMatarialRequestNotesService
    {
        private readonly IServiceInvoiceMatarialRequestNotesRepository serviceInvoiceMatarialRequestNotesRepository;
        private readonly IMapper mapper;

        public ServiceInvoiceMatarialRequestNotesService(IServiceInvoiceMatarialRequestNotesRepository serviceInvoiceMatarialRequestNotesRepository, IMapper mapper)
        {
            this.serviceInvoiceMatarialRequestNotesRepository = serviceInvoiceMatarialRequestNotesRepository;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<ServiceInvoiceMatarialRequestNote>> GetAll(int InternalServiceInvoiceId)
        {
            var linesMap = mapper.Map<IEnumerable<Domain.Entities.Procurement.ServiceInvoiceMatarialRequestNote>>(await this.serviceInvoiceMatarialRequestNotesRepository.GetAll(InternalServiceInvoiceId));
            return linesMap;
        }

        public async Task SaveAsync(IEnumerable<ServiceInvoiceMatarialRequestNote> serviceInvoiceMatarialRequestNotes)
        {
            var linesMap = mapper.Map<IEnumerable<Model.ServiceInvoiceMatarialRequestNote>>(serviceInvoiceMatarialRequestNotes);
            await this.serviceInvoiceMatarialRequestNotesRepository.SaveAsync(linesMap);
        }
    }
}
