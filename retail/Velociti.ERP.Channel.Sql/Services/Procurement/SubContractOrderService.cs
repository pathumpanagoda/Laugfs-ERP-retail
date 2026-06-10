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
    public class SubContractOrderService : ISubContractOrderService
    {
        private readonly ISubContractOrderRepository _subContractOrderRepository;
        private readonly ISubContractOrderLineRepository _subContractOrderLineRepository;
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IWarehouseProductsRepository _warehouseProductRepository;
        private readonly IPurchaseOrderLinesRepository _purchaseOrderLinesRepository;
        private readonly IMapper _mapper;

        public SubContractOrderService(ISubContractOrderRepository subContractOrderRepository, ISubContractOrderLineRepository subContractOrderLineRepository
                                       , IDocCodeConfigRepository docCodeConfigRepository, IWarehouseProductsRepository warehouseProductsRepository
                                       , IPurchaseOrderLinesRepository purchaseOrderLinesRepository, IMapper mapper)
        {
            _subContractOrderRepository = subContractOrderRepository;
            _subContractOrderLineRepository = subContractOrderLineRepository;
            _docCodeConfigRepository = docCodeConfigRepository;
            _warehouseProductRepository = warehouseProductsRepository;
            _purchaseOrderLinesRepository = purchaseOrderLinesRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SubContractOrder>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate, byte typeEnum)
        {
            return _mapper.Map<IEnumerable<SubContractOrder>>(await _subContractOrderRepository.GetAllAsync(companyId, userId, startDate, endDate, typeEnum));
        }

        public async Task<SubContractOrder> GetByIdAsync(int subContractOrderId)
        {
            SubContractOrder subContractOrder = _mapper.Map<SubContractOrder>(await _subContractOrderRepository.GetByIdAsync(subContractOrderId));
            IEnumerable<Model.WarehouseProduct> warehouseProducts = await _warehouseProductRepository.GetAllAsync(subContractOrder.CompanyId.Value);
            IEnumerable<Model.PurchaseOrderLine> purchaseOrderLines = await _purchaseOrderLinesRepository.FindByProductIds(subContractOrder.SubContractOrderLines.Select(ol => ol.ProductId));

            subContractOrder.SubContractOrderLines.ToList().ForEach(ol =>
            {
                ol.OnHandQuantity = warehouseProducts.Where(wp => wp.ProductId == ol.ProductId).Sum(wp => wp.OnHandQuantity) ?? default;
                ol.AllocatedQuantity = warehouseProducts.Where(wp => wp.ProductId == ol.ProductId).Sum(wp => wp.AllocatedQuantity) ?? default;
                ol.OnShipmentQuantity = purchaseOrderLines.Where(pol => pol.ProductId == ol.ProductId).Sum(pol => pol.Quantity) ?? default;
            });

            return subContractOrder;
        }

        public async Task SaveAsync(SubContractOrder subContractOrder)
        {
            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            Model.SubContractOrder mappedSubContractOrder = _mapper.Map<Model.SubContractOrder>(subContractOrder);

            if (subContractOrder.SubContractOrderId == default)
            {
                Module.DocumentType docType = subContractOrder.TypeEnum == (byte)SubContractOrder.Type.InBound ? Module.DocumentType.InboundSubContractOrder
                                                                                                               : Module.DocumentType.OutboundSubContractOrder;

                mappedSubContractOrder.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(docType, subContractOrder.CompanyId.Value);
                mappedSubContractOrder.StatusEnum = (byte)SubContractOrder.Status.New;
            }
            else
            {
                IEnumerable<Model.SubContractOrderLine> subContractOrderLines = await _subContractOrderLineRepository.GetByHeaderIdAsync(subContractOrder.SubContractOrderId);
                IEnumerable<int> currentLineIds = subContractOrder.SubContractOrderLines.Where(ol => ol.SubContractOrderLineId != default).Select(ol => ol.SubContractOrderLineId);

                IEnumerable<Model.SubContractOrderLine> linesToRemove = subContractOrderLines.Where(ol => !currentLineIds.Contains(ol.SubContractOrderLineId));
                IEnumerable<Model.SubContractOrderLine> linesToAdd = mappedSubContractOrder.SubContractOrderLines.Where(ol => ol.SubContractOrderLineId == default);

                foreach(var row in linesToRemove)
                {
                    row.Product = null;
                    row.DocUnitOfMeasure = null;
                }

                await _subContractOrderLineRepository.RemoveRangeAsync(linesToRemove);

                await _subContractOrderLineRepository.AddRangeAsync(linesToAdd);
            }

            await _subContractOrderRepository.SaveAsync(mappedSubContractOrder);

            transactionScope.Complete();
        }

        public async Task SubmitAsync(SubContractOrder subContractOrder)
        {
            subContractOrder.StatusEnum = (byte)SubContractOrder.Status.Submitted;
            subContractOrder.SubmittedDate = DateTime.Now;

            //if (subContractOrder.TypeEnum == (byte)SubContractOrder.Type.InBound)
            //{
            //    IEnumerable<Model.SubContractOrderLine> subContractOrderLines = await _subContractOrderLineRepository.GetByHeaderIdAsync(subContractOrder.SubContractOrderId);

            //    if (subContractOrderLines.Any(ol => !ol.BillOfMaterialId.HasValue))
            //        throw new Exception("Please set bill of material for lines.");
            //}

            await _subContractOrderRepository.SubmitAsync(_mapper.Map<Model.SubContractOrder>(subContractOrder));
        }

        public async Task CancelAsync(SubContractOrder subContractOrder)
        {
            subContractOrder.StatusEnum = (byte)SubContractOrder.Status.Cancelled;
            subContractOrder.ExpiryDate = DateTime.Now;

            await _subContractOrderRepository.CancelAsync(_mapper.Map<Model.SubContractOrder>(subContractOrder));
        }
    }
}
