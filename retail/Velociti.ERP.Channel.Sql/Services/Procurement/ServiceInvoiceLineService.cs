using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Retail.ERP.Domain.Entities.Procurement;
using Retail.ERP.Domain.Services.Procurement;

namespace Retail.ERP.Channel.Sql.Services.Procurement
{
    public class ServiceInvoiceLineService : IServiceInvoiceLineService
    {
        private readonly IServiceInvoiceRepository _serviceInvoiceRepository;
        private readonly IServiceInvoiceLineRepository _serviceInvoiceLineRepository;
        private readonly IMapper _mapper;

        public ServiceInvoiceLineService(IServiceInvoiceRepository serviceInvoiceRepository
            , IServiceInvoiceLineRepository serviceInvoiceLineRepository
            , IMapper mapper)
        {
            _serviceInvoiceRepository = serviceInvoiceRepository;
            _serviceInvoiceLineRepository = serviceInvoiceLineRepository;
            _mapper = mapper;
        }

        public async Task SaveAsync(ServiceInvoiceLine serviceInvoiceLine)
        {
            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            serviceInvoiceLine.GrossValue = serviceInvoiceLine.Price * serviceInvoiceLine.Quantity;
            serviceInvoiceLine.DiscountValue = serviceInvoiceLine.DiscountValue ?? 0;
            if (serviceInvoiceLine.DiscountPct > 0 && serviceInvoiceLine.DiscountValue == 0)
                serviceInvoiceLine.DiscountValue = serviceInvoiceLine.GrossValue * serviceInvoiceLine.DiscountPct / 100;
            serviceInvoiceLine.NetValue = serviceInvoiceLine.GrossValue - (serviceInvoiceLine.DiscountValue ?? 0);

            if (serviceInvoiceLine.NetValue < 0)
                throw new Exception("Net value cannot be minus.");

            if (serviceInvoiceLine.TaxGroupId > 0)
            {
            }

            await _serviceInvoiceLineRepository.SaveAsync(_mapper.Map<Model.ServiceInvoiceLine>(serviceInvoiceLine));
            await SaveServiceInvoiceAsync(serviceInvoiceLine.ServiceInvoiceId.Value, serviceInvoiceLine.ModifiedUserId.Value);

            transactionScope.Complete();
        }

        public async Task DeleteAsync(ServiceInvoiceLine serviceInvoiceLine)
        {
            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            await _serviceInvoiceLineRepository.DeleteAsync(serviceInvoiceLine.ServiceInvoiceLineId);

            await SaveServiceInvoiceAsync(serviceInvoiceLine.ServiceInvoiceId.Value, serviceInvoiceLine.ModifiedUserId.Value);

            transactionScope.Complete();
        }

        private async Task SaveServiceInvoiceAsync(int serviceInvoiceId, int modifiedUserId)
        {
            Model.ServiceInvoice serviceInvoice = await _serviceInvoiceRepository.GetByIdAsync(serviceInvoiceId);

            serviceInvoice.GrossValueTotal = serviceInvoice.ServiceInvoiceLines.Sum(il => il.GrossValue);
            serviceInvoice.NetValue = serviceInvoice.ServiceInvoiceLines.Sum(il => il.NetValue);
            serviceInvoice.LineDiscTotal = serviceInvoice.ServiceInvoiceLines.Sum(il => il.DiscountValue);
            serviceInvoice.TaxValueTotal = serviceInvoice.ServiceInvoiceLines.Sum(il => il.TaxValue ?? 0);
            serviceInvoice.FinalValue = serviceInvoice.NetValue + serviceInvoice.TaxValueTotal;
            serviceInvoice.ModifiedUserId = modifiedUserId;

            await _serviceInvoiceRepository.SaveAsync(serviceInvoice);

        }
    }
}
