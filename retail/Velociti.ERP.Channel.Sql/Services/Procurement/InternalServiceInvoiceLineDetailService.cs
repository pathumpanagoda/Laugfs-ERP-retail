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
    public class InternalServiceInvoiceLineDetailService : IInternalServiceInvoiceLineDetailService
    {
        private readonly IProductRepository _productRepository;
        private readonly IInternalServiceInvoiceLineDetailsRepository _internalServiceInvoiceLineDetailsRepository;    
        private readonly IMapper _mapper;

        public InternalServiceInvoiceLineDetailService(IProductRepository productRepository    
            , IInternalServiceInvoiceLineDetailsRepository internalServiceInvoiceLineDetailsRepository  
            , IMapper mapper)
        {
            _productRepository = productRepository;
            _internalServiceInvoiceLineDetailsRepository = internalServiceInvoiceLineDetailsRepository;  
            _mapper = mapper;
        }

        public async Task<IEnumerable<InternalServiceInvoiceLineDetail>> GetAsync(int invoiceLineId)
        {
            var items = await _internalServiceInvoiceLineDetailsRepository.GetAsync(invoiceLineId);

            IEnumerable<InternalServiceInvoiceLineDetail> dataItems = _mapper.Map<IEnumerable<InternalServiceInvoiceLineDetail>>(items);

            return dataItems;
        }

        public async Task<InternalServiceInvoiceLineDetail> AddInternalServiceInvoiceLineDetailAsync(InternalServiceInvoiceLineDetail internalServiceInvoiceLineDetail)
        {
            var product = await _productRepository.FindByIdAsync(internalServiceInvoiceLineDetail.ProductId.Value);

            internalServiceInvoiceLineDetail.ProductName = product.ProductDescription;
            internalServiceInvoiceLineDetail.UnitOfMeasure = product.DefaultUnitOfMeasure.UnitOfMeasure1;
            internalServiceInvoiceLineDetail.UnitOfMeasureId = product.DefaultUnitOfMeasureId;

            return internalServiceInvoiceLineDetail;
        }

        public async Task<IEnumerable<InternalServiceInvoiceLineDetail>> GetSubmittedLineDetailsAsync(int companyId)
        {
            var items = await _internalServiceInvoiceLineDetailsRepository.GetSubmittedLineDetailsAsync(companyId);
            IEnumerable<InternalServiceInvoiceLineDetail> dataItems = _mapper.Map<IEnumerable<InternalServiceInvoiceLineDetail>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<InternalServiceInvoiceLineDetail>> GetSelectedLineDetailsAsync(List<int> salesOrderLineIds, int companyId)
        {
            var items = await _internalServiceInvoiceLineDetailsRepository.GetSelectedLineDetailsAsync(salesOrderLineIds);

            IEnumerable<InternalServiceInvoiceLineDetail> dataItems = _mapper.Map<IEnumerable<InternalServiceInvoiceLineDetail>>(items);

            return dataItems;
        }

        public async Task SaveAsync(InternalServiceInvoiceLineDetail internalServiceInvoiceLineDetail)
        {
            await _internalServiceInvoiceLineDetailsRepository.SaveAsync(_mapper.Map<Model.InternalServiceInvoiceLineDetail>(internalServiceInvoiceLineDetail));
        }

        public async Task DeleteAsync(int id)
        {
            await _internalServiceInvoiceLineDetailsRepository.DeleteAsync(id);
        }
    }
}
