using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Procurement;
using Retail.ERP.Domain.Services.Procurement;

namespace Retail.ERP.Channel.Sql.Services.Procurement
{
    public class ExchangeOrderService : IExchangeOrderService
    {
        private readonly IExchangeOrderRepository _exchangeOrderRepository;
        private readonly IExchangeOrderLineRepository _exchangeOrderLineRepository;
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IWarehouseProductsRepository _warehouseProductRepository;
        private readonly IPurchaseOrderLinesRepository _purchaseOrderLinesRepository;
        private readonly IMapper _mapper;

        public ExchangeOrderService(IExchangeOrderRepository exchangeOrderRepository, IExchangeOrderLineRepository exchangeOrderLineRepository, IDocCodeConfigRepository docCodeConfigRepository
                                    , IWarehouseProductsRepository warehouseProductsRepository, IPurchaseOrderLinesRepository purchaseOrderLinesRepository
                                    , IMapper mapper)
        {
            _exchangeOrderRepository = exchangeOrderRepository;
            _exchangeOrderLineRepository = exchangeOrderLineRepository;
            _docCodeConfigRepository = docCodeConfigRepository;
            _warehouseProductRepository = warehouseProductsRepository;
            _purchaseOrderLinesRepository = purchaseOrderLinesRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ExchangeOrder>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            return _mapper.Map<IEnumerable<ExchangeOrder>>(await _exchangeOrderRepository.GetAllAsync(companyId, userId, startDate, endDate));
        }

        public async Task<ExchangeOrder> GetByIdAsync(int exchangeOrderId)
        {
            ExchangeOrder exchangeOrder = _mapper.Map<ExchangeOrder>(await _exchangeOrderRepository.GetByIdAsync(exchangeOrderId));
            IEnumerable<Model.WarehouseProduct> warehouseProducts = await _warehouseProductRepository.GetAllAsync(exchangeOrder.CompanyId.Value);
            IEnumerable<Model.PurchaseOrderLine> purchaseOrderLines = await _purchaseOrderLinesRepository.FindByProductIds(exchangeOrder.ExchangeOrderLines.Select(ol => ol.ProductId));

            exchangeOrder.ExchangeOrderLines.ToList().ForEach(ol =>
            {
                ol.OnHandQuantity = warehouseProducts.Where(wp => wp.ProductId == ol.ProductId).Sum(wp => wp.OnHandQuantity) ?? default;
                ol.AllocatedQuantity = warehouseProducts.Where(wp => wp.ProductId == ol.ProductId).Sum(wp => wp.AllocatedQuantity) ?? default;
                ol.OnShipmentQuantity = purchaseOrderLines.Where(pol => pol.ProductId == ol.ProductId).Sum(pol => pol.Quantity) ?? default;
                ol.UnitCost = warehouseProducts.FirstOrDefault()?.UnitCost;
            });

            return exchangeOrder;
        }

        public async Task SaveAsync(ExchangeOrder exchangeOrder)
        {
            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            Model.ExchangeOrder mappedExchangeOrder = _mapper.Map<Model.ExchangeOrder>(exchangeOrder);

            mappedExchangeOrder.StatusEnum = (byte)ExchangeOrder.Status.New;

            if (exchangeOrder.ExchangeOrderId == default)
            {
                mappedExchangeOrder.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(Module.DocumentType.ExchangeOrder, exchangeOrder.CompanyId.Value);
            }
            else
            {
                Model.ExchangeOrder exchangeOrderModel = await _exchangeOrderRepository.GetByIdAsync(exchangeOrder.ExchangeOrderId);
                IEnumerable<int> currentLineIds = exchangeOrder.ExchangeOrderLines.Where(ol => ol.ExchangeOrderId != default).Select(ol => ol.ExchangeOrderLineId);

                IEnumerable<Model.ExchangeOrderLine> linesToRemove = exchangeOrderModel.ExchangeOrderLines.Where(ol => !currentLineIds.Contains(ol.ExchangeOrderLineId));
                IEnumerable<Model.ExchangeOrderLine> linesToAdd = mappedExchangeOrder.ExchangeOrderLines.Where(ol => ol.ExchangeOrderLineId == default);

                await _exchangeOrderLineRepository.RemoveRangeAsync(linesToRemove.Select(eol => eol.ExchangeOrderLineId));

                await _exchangeOrderLineRepository.AddRangeAsync(linesToAdd);
            }

            await _exchangeOrderRepository.SaveAsync(mappedExchangeOrder);

            transactionScope.Complete();
        }

        public async Task SubmitAsync(ExchangeOrder exchangeOrder)
        {
            exchangeOrder.StatusEnum = (byte)ExchangeOrder.Status.Submitted;
            exchangeOrder.SubmittedDate = DateTime.Now;

            await _exchangeOrderRepository.SubmitAsync(_mapper.Map<Model.ExchangeOrder>(exchangeOrder));
        }

        public async Task CancelAsync(ExchangeOrder exchangeOrder)
        {
            exchangeOrder.StatusEnum = (byte)ExchangeOrder.Status.Cancelled;
            exchangeOrder.ExpiryDate = DateTime.Now;

            await _exchangeOrderRepository.CancelAsync(_mapper.Map<Model.ExchangeOrder>(exchangeOrder));
        }

        public async Task ReverseAsync(ExchangeOrder exchangeOrder)
        {
            await _exchangeOrderRepository.ReverseAsync(exchangeOrder.ExchangeOrderId, exchangeOrder.ModifiedUserId);
        }

        public async Task SendForApprovalAsync(int exchangeOrderId, int companyId, int userId)
        {
            await _exchangeOrderRepository.SendForApprovalAsync(exchangeOrderId, companyId, userId);
        }

        public async Task<IEnumerable<ExchangeOrder>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            return await _exchangeOrderRepository.GetForApprovalAsync(companyId, userId, startDate, endDate);
        }

        public async Task UpdateWorkFlowStatusAsync(ExchangeOrder exchangeOrder)
        {
            await _exchangeOrderRepository.UpdateWorkFlowStatusAsync(exchangeOrder.ExchangeOrderId
                , exchangeOrder.TxnWorkFlowId.Value
                , exchangeOrder.TxnWorkFlowLineId.Value
                , (Domain.Entities.Common.TxnWorkFlow.Status)exchangeOrder.StatusEnum
                , exchangeOrder.ModifiedUserId.Value);
        }

        public async Task CopyAsync(int exchangeOrderId, int modifiedUserId)
        {
            await _exchangeOrderRepository.CopyAsync(exchangeOrderId, modifiedUserId);
        }
    }
}
