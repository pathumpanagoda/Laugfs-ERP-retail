using AutoMapper;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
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
    public class QuotationService : IQuotationService
    {
        private readonly IProductRepository _productRepository;
        private readonly IQuotationRepository _quotationRepository;
        private readonly IQuotationLineRepository _quotationLineRepository;
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IMapper _mapper;

        public QuotationService(IQuotationRepository quotationRepository
            , IQuotationLineRepository quotationLineRepository
            , IPurchaseOrderRepository purchaseOrderRepository
            , IProductRepository productRepository
            , IMapper mapper)
        {
            _productRepository = productRepository;
            _quotationRepository = quotationRepository;
            _quotationLineRepository = quotationLineRepository;
            _purchaseOrderRepository = purchaseOrderRepository;
            _mapper = mapper;
        }

        public async Task GenerateQuotationsAsync(List<Quotation> quotations)
        {
            List<Model.Quotation> dataItems = _mapper.Map<List<Model.Quotation>>(quotations);

            await _quotationRepository.GenerateQuotationsAsync(dataItems);
        }

        public async Task<IEnumerable<Quotation>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            return await _quotationRepository.GetAllAsync(companyId, userId, startDate, endDate);
        }

        public async Task SaveAsync(Quotation quotation)
        {
            await _quotationRepository.SaveAsync(_mapper.Map<Model.Quotation>(quotation));
        }

        public async Task CancelAsync(int quotationId, int modifiedUserId)
        {
            await _quotationRepository.CancelAsync(quotationId, modifiedUserId);
        }

        public async Task SubmitAsync(int quotationId, int modifiedUserId)
        {
            IEnumerable<Model.QuotationLine> quotationLines = await _quotationLineRepository.GetAsync(quotationId);

            if (quotationLines.Count() == 0)
                throw new Exception("Quotation doesn't have lines to submit.");

            await _quotationRepository.SubmitAsync(quotationId, modifiedUserId);
        }

        public async Task CompleteAsync(int quotationId, int modifiedUserId)
        {
            await _quotationRepository.CompleteAsync(quotationId, modifiedUserId);
        }

        public async Task CloneAsync(Quotation quotation)
        {
            await _quotationRepository.CloneAsync(_mapper.Map<Model.Quotation>(quotation));
        }

        public async Task<Quotation> GetByIdAsync(int quotationId)
        {
            Quotation quotation = _mapper.Map<Quotation>(await _quotationRepository.GetByIdAsync(quotationId));
            IEnumerable<Model.QuotationLine> quotationLines = await _quotationLineRepository.GetAsync(quotationId);

            quotation.TargetRateGrossValueTotal = quotationLines.Sum(ql => (ql.TargetRate ?? 0) * ql.Quantity.Value);

            return quotation;
        }

        public async Task<int> ConvertToPurchaseOrderAsync(Quotation quotation)
        {
            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            IEnumerable<Model.QuotationLine> quotationLines = await _quotationLineRepository.GetAsync(quotation.QuotationId);

            Model.Quotation quotationEntity = quotationLines.First().Quotation;

            Model.PurchaseOrder purchaseOrder = GetPurchaseOrderHeaders(quotationEntity, quotation.CreatedUserId);

            purchaseOrder.PurchaseOrderLines = GetPurchasOrderLines(quotationLines, quotation.CreatedUserId);

            await _quotationRepository.ConvertAsync(quotation.QuotationId, quotation.CreatedUserId.Value);

            int purchaseOrderId = await _purchaseOrderRepository.AddAsync(purchaseOrder);

            transactionScope.Complete();

            return purchaseOrderId;
        }

        public async Task ConfirmAsync(Quotation quotation)
        {
            await _quotationRepository.ConfirmAsync(quotation.QuotationId, quotation.ModifiedUserId);
        }

        public async Task ReverseAsync(Quotation quotation)
        {
            await _quotationRepository.ReverseAsync(quotation.QuotationId, quotation.ModifiedUserId);
        }

        public async Task<LoadResult> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate, DataSourceLoadOptionsBase loadOptions)
        {
            return await _quotationRepository.GetAllAsync(companyId, userId, startDate, endDate, loadOptions);
        }

        public async Task SendForApprovalAsync(int quotationId, int companyId, int userId)
        {
            await _quotationRepository.SendForApprovalAsync(quotationId, companyId, userId);
        }

        public async Task<IEnumerable<Quotation>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            return await _quotationRepository.GetForApprovalAsync(companyId, userId, startDate, endDate);
        }

        public async Task UpdateWorkFlowStatusAsync(Quotation quotation)
        {
            await _quotationRepository.UpdateWorkFlowStatusAsync(quotation.QuotationId
                , quotation.TxnWorkFlowId.Value
                , quotation.TxnWorkFlowLineId.Value
                , (Domain.Entities.Common.TxnWorkFlow.Status)quotation.StatusEnum
                , quotation.ModifiedUserId.Value);
        }

        #region private methods
        private Model.PurchaseOrder GetPurchaseOrderHeaders(Model.Quotation quotation, int? createdUserId)
        {
            return new Model.PurchaseOrder()
            {
                AccountId = quotation.AccountId,
                CompanyId = quotation.CompanyId,
                CreatedUserId = createdUserId,
                CreationDate = DateTime.Now,
                DocDate = DateTime.Now,
                CurrencyId = quotation.CurrencyId,
                ExchangeRate = quotation.ExchangeRate,
                GrossValueTotal = quotation.GrossValueTotal,
                DocDiscPct = quotation.DocDiscPct,
                LineDiscTotal = quotation.LineDiscTotal,
                DocDiscValue = quotation.DocDiscValue,
                ModifiedUserId = createdUserId,
                QuotationId = quotation.QuotationId,
                NetValue = quotation.NetValue,
                PaymentTermId = quotation.PaymentTermId,
                PortOfShipment = quotation.PortOfShipment,
                Remarks = quotation.Remarks,
                ShippingTermId = quotation.ShippingTermId,
                SupplierId = quotation.SupplierId,
                TaxValueTotal = quotation.TaxValueTotal,
                VersionNo = 1,
                TypeEnum = quotation.TypeEnum
            };
        }

        private List<Model.PurchaseOrderLine> GetPurchasOrderLines(IEnumerable<Model.QuotationLine> quotationLines, int? createdUserId)
        {
            var purchaseOrderLines = new List<Model.PurchaseOrderLine>();

            quotationLines.ToList().ForEach(ql =>
            {
                var product = _productRepository.FindById(ql.ProductId.Value);

                Model.PurchaseOrderLine purchaseOrderLine = new Model.PurchaseOrderLine()
                {
                    BaseUnitOfMeasureId = ql.BaseUnitOfMeasureId,
                    DeliveryDate = ql.DeliveryDate,
                    DeliveryWeek = ql.DeliveryWeek,
                    DiscountPct = ql.DiscountPct,
                    ExpectedDeliveryDate = ql.ExpectedDeliveryDate,
                    DiscountValue = ql.DiscountValue,
                    DocUnitOfMeasureId = ql.DocUnitOfMeasureId,
                    PurchaseRequisitionNoteLineId = ql.PurchaseRequisitionNoteLineId,
                    QuotationLineId = ql.QuotationLineId,
                    GrossValue = ql.GrossValue,
                    LeadDays = ql.LeadDays,
                    NetValue = ql.NetValue,
                    ModifiedUserId = createdUserId,
                    Price = ql.Price,
                    ProductId = ql.ProductId,
                    Quantity = ql.Quantity,
                    Remarks = ql.Remarks,
                    SupplierQuantity = ql.SupplierQuantity,
                    TargetRate = ql.TargetRate,
                    TaxGroupId = ql.TaxGroupId,
                    TaxValue = ql.TaxValue,
                    WarrantyPeriod = ql.WarrantyPeriod,
                    Tolerance = product.Tolerance,
                    CreationDate = DateTime.Now
                };

                purchaseOrderLines.Add(purchaseOrderLine);
            });

            return purchaseOrderLines;
        }

        #endregion
    }
}
