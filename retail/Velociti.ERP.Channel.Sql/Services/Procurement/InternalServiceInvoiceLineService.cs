using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Retail.ERP.Domain.Entities.Procurement;
using Retail.ERP.Domain.Services.Inventory;
using Retail.ERP.Domain.Services.Procurement;

namespace Retail.ERP.Channel.Sql.Services.Procurement
{
    public class InternalServiceInvoiceLineService : IInternalServiceInvoiceLineService  
    {
        private readonly IProductRepository _productRepository;
        private readonly IInternalServiceInvoiceLinesRepository _internalServiceInvoiceLinesRepository;  
        private readonly IMapper _mapper;

        public InternalServiceInvoiceLineService(IProductRepository productRepository  
            , IInternalServiceInvoiceLinesRepository internalServiceInvoiceLinesRepository  
            , IMapper mapper)
        {
            _productRepository = productRepository;
            _internalServiceInvoiceLinesRepository = internalServiceInvoiceLinesRepository;  
            _mapper = mapper;
        }

        public async Task<IEnumerable<InternalServiceInvoiceLine>> GetAsync(int internalServiceInvoiceId)  
        {
            var items = await _internalServiceInvoiceLinesRepository.GetAsync(internalServiceInvoiceId);
            IEnumerable<InternalServiceInvoiceLine> dataItems = _mapper.Map<IEnumerable<InternalServiceInvoiceLine>>(items);

            return dataItems;
        }

        public async Task<InternalServiceInvoiceLine> AddInternalServiceInvoiceLineAsync(InternalServiceInvoiceLine internalServiceInvoiceLine)    
        {
            var product = await _productRepository.FindByIdAsync(internalServiceInvoiceLine.ProductId.Value);

            internalServiceInvoiceLine.ProductName = product.ProductDescription;

            return internalServiceInvoiceLine;
        }

        public async Task<IEnumerable<InternalServiceInvoiceLine>> GetSubmittedLinesAsync(int companyId)  
        {
            var items = await _internalServiceInvoiceLinesRepository.GetSubmittedLinesAsync(companyId);
            IEnumerable<InternalServiceInvoiceLine> dataItems = _mapper.Map<IEnumerable<InternalServiceInvoiceLine>>(items);

            return dataItems;
        }
        public async Task<IEnumerable<InternalServiceInvoiceLine>> GetSelectedLinesAsync(List<int> salesOrderLineIds, int companyId)
        {
            var items = await _internalServiceInvoiceLinesRepository.GetSelectedLinesAsync(salesOrderLineIds);

            IEnumerable<InternalServiceInvoiceLine> dataItems = _mapper.Map<IEnumerable<InternalServiceInvoiceLine>>(items);

            return dataItems;
        }
    }
}
