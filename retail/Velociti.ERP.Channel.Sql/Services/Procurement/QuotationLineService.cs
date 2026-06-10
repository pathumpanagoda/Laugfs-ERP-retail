using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Retail.ERP.Domain.Entities.Procurement;
using Retail.ERP.Domain.Services.Procurement;

namespace Retail.ERP.Channel.Sql.Services.Procurement
{
    public class QuotationLineService : IQuotationLineService
    {
        private readonly IQuotationLineRepository _quotationLineRepository;
        private readonly IQuotationRepository _quotationRepository;
        private readonly IWarehouseProductsRepository _warehouseProductsRepository;
        private readonly IMapper _mapper;

        public QuotationLineService(IQuotationLineRepository quotationLineRepository
            , IQuotationRepository quotationRepository
            , IWarehouseProductsRepository warehouseProductsRepository
            , IMapper mapper)
        {
            _quotationLineRepository = quotationLineRepository;
            _quotationRepository = quotationRepository;
            _warehouseProductsRepository = warehouseProductsRepository;
            _mapper = mapper;
        }

        public async Task DeleteAsync(QuotationLine quotationLine)
        {
            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            await _quotationLineRepository.DeleteAsync(quotationLine.QuotationLineId);
            await SaveQuotationAsync(quotationLine.QuotationHeader);

            transactionScope.Complete();
        }

        public async Task<IEnumerable<QuotationLine>> GetAsync(int quotationId)
        {
            IEnumerable<Model.QuotationLine> items = await _quotationLineRepository.GetAsync(quotationId);
            IEnumerable<QuotationLine> dataItems = _mapper.Map<IEnumerable<QuotationLine>>(items);

            foreach (var item in dataItems)
            {
                if (item.ProductId != null)
                {
                    item.OnHandQuantity = await _warehouseProductsRepository.GetTotalQuantityInHandByProductIdAsync((int)item.ProductId);
                }
                else
                {
                    item.OnHandQuantity = 0;
                }
                
            }

            return dataItems;
        }

        public async Task SaveAsync(QuotationLine quotationLine)
        {
            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            quotationLine.GrossValue = quotationLine.QuotationHeader.TypeEnum == (byte)Quotation.Type.Normal ? quotationLine.Price * quotationLine.Quantity
                                                                                                       : quotationLine.Price;
            quotationLine.NetValue = quotationLine.GrossValue - (quotationLine.DiscountValue ?? 0);

            if (quotationLine.NetValue < 0)
                throw new Exception("Net value cannot be minus.");

            await _quotationLineRepository.SaveAsync(_mapper.Map<Model.QuotationLine>(quotationLine));
            await SaveQuotationAsync(quotationLine.QuotationHeader);

            transactionScope.Complete();
        }

        private async Task SaveQuotationAsync(QuotationHeader quotation)
        {
            IEnumerable<Model.QuotationLine> quotationLines = await _quotationLineRepository.GetAsync(quotation.QuotationId);

            quotation.GrossValueTotal = quotationLines.Sum(ql => ql.GrossValue);
            quotation.NetValue = quotationLines.Sum(ql => ql.NetValue);
            quotation.LineDiscTotal = quotationLines.Sum(ql => ql.DiscountValue);
            quotation.TaxValueTotal = quotationLines.Sum(ql => ql.TaxValue);
            quotation.FinalValue = (quotation.NetValue ?? 0) + (quotation.TaxValueTotal ?? 0);

            await _quotationRepository.SaveAsync(_mapper.Map<Model.Quotation>(quotation));
        }
    }
}
