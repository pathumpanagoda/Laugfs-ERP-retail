using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Entities.Manufacturing;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class InternalOrderService : IInternalOrderService
    {
        private readonly IInternalOrderRepository _internalOrderRepository;
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IBillOfOperationsRepository _billOfOperationsRepository;
        private readonly ISemiFinishedGoodsProductionPlansRepository _semiFinishedGoodsProductionPlansRepository;
        private readonly IMaterialRequisitionPlansRepository _materialRequisitionPlansRepository;
        private readonly IBillOfMaterialsRepository _billOfMaterialsRepository;
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public InternalOrderService(IInternalOrderRepository internalOrderRepository
                                   , IDocCodeConfigRepository docCodeConfigRepository
                                   , IBillOfOperationsRepository billOfOperationsRepository
                                   , ISemiFinishedGoodsProductionPlansRepository semiFinishedGoodsProductionPlansRepository
                                   , IMaterialRequisitionPlansRepository materialRequisitionPlansRepository
                                   , IBillOfMaterialsRepository billOfMaterialsRepository
                                   , IProductRepository productRepository
                                   , IMapper mapper)
        {
            _internalOrderRepository = internalOrderRepository;
            _billOfOperationsRepository = billOfOperationsRepository;
            _docCodeConfigRepository = docCodeConfigRepository;
            _semiFinishedGoodsProductionPlansRepository = semiFinishedGoodsProductionPlansRepository;
            _materialRequisitionPlansRepository = materialRequisitionPlansRepository;
            _billOfMaterialsRepository = billOfMaterialsRepository;
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<InternalOrder> FindByIdAsync(int id)
        {
            var item = await _internalOrderRepository.FindByIdAsync(id);
            var dataItem = _mapper.Map<InternalOrder>(item);

            return dataItem;
        }

        public async Task<IEnumerable<InternalOrder>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            return await _internalOrderRepository.GetAllAsync(companyId, userId, startDate, endDate);
        }

        public async Task SaveAsync(InternalOrder internalOrder)
        {
            Model.InternalOrder dataItem = _mapper.Map<Model.InternalOrder>(internalOrder);

            await _internalOrderRepository.SaveAsync(dataItem);
        }

        public async Task CancelAsync(int internalOrderId, int modifiedUserId)
        {
            await _internalOrderRepository.CancelAsync(internalOrderId, modifiedUserId);
        }

        public async Task SubmitAsync(int internalOrderId, int modifiedUserId)
        {
            await _internalOrderRepository.SubmitAsync(internalOrderId, modifiedUserId);
        }

        public async Task ConvertAsync(int internalOrderId, int modifiedUserId)
        {
            Model.InternalOrder internalOrder = await _internalOrderRepository.FindByIdAsync(internalOrderId);

            if (internalOrder.StatusEnum == (byte)InternalOrder.Status.Converted)
                return;

                throw new Exception("Invalid document type.");

            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            foreach (Model.InternalOrderLine internalOrderLine in internalOrder.InternalOrderLines)
            {
                Model.BillOfOperation billOfOperationLine = await _billOfOperationsRepository.FindByProductIdAsync(internalOrderLine.ProductId.Value);

                if (billOfOperationLine == null)
                    throw new Exception("Please setup Bill Of Operations for lines before conversion.");

                //If the BOM of SFG in internal order has another SFG then it is a level 2 SFG. 
                var bomLevel = 1;
                var billOfMaterial = await _billOfMaterialsRepository.FindByIdAsync(billOfOperationLine.BillOfMaterialId.Value);
                var semifinishedProduct = billOfMaterial.BillOfMaterialLines.FirstOrDefault(p => p.Product.CategoryEnum == (byte)Product.Category.SemiFinishedGoods);
                if (semifinishedProduct != default)
                    bomLevel = 2;

                var semiFinishedGoodsProductionPlan = new Model.SemiFinishedGoodsProductionPlan
                {
                    CompanyId = internalOrder.CompanyId,
                    RefDocLineId = internalOrderLine.InternalOrderLineId,
                    RefDocTypeEnum = (byte)Module.DocumentType.InternalOrder,
                    SemiFinishedGoodsProductionPlanCode = await _docCodeConfigRepository.GetNextSequenceNumberAsync(Module.DocumentType.SemiFinishedGoodsProductionPlan, internalOrder.CompanyId.Value),
                    StartDateTime = internalOrder.DocDate,
                    EndDateTime = internalOrder.DocDate,
                    StatusEnum = 1,
                    ProductId = internalOrderLine.ProductId,
                    RequiredQuantity = internalOrderLine.Quantity,
                    ProductionQuantity = internalOrderLine.Quantity,
                    ProductionOrderIdLinkedToRework = internalOrderLine.ProductionOrderIdLinkedToRework,
                    Bomlevel = (byte)bomLevel,
                    CreationDate = DateTime.Now,
                    CreatedUserId = modifiedUserId
                };

                await _semiFinishedGoodsProductionPlansRepository.SaveAsync(semiFinishedGoodsProductionPlan);

                await _materialRequisitionPlansRepository.CreateFromSemifinishedGoodsProductionPlanAsync(semiFinishedGoodsProductionPlan);

                if(semiFinishedGoodsProductionPlan.TypeEnum != (byte)ProductionOrder.Type.ReWork)
                {
                    #region Add semi finished production plan for the semi finished good in the semi finished good bom
                    if (bomLevel == 2)
                    {
                        var bomLines = billOfMaterial.BillOfMaterialLines;
                        foreach (var bl in bomLines)
                        {
                            var product = await _productRepository.FindByIdAsync(bl.ProductId.Value);
                            if (product.CategoryEnum == (byte)Product.Category.SemiFinishedGoods)
                            {
                                var multiplyFactor = bl.Quantity / (decimal)billOfMaterial.Quantity;
                                var billOfOperation = await _billOfOperationsRepository.FindByProductIdAsync(bl.ProductId.Value);
                                //billOfMaterial = await _billOfMaterialsRepository.FindByIdAsync(billOfOperation.BillOfMaterialId.Value);

                                var line = new SemiFinishedGoodsProductionPlan
                                {
                                    CompanyId = internalOrder.CompanyId,
                                    RefDocLineId = internalOrderLine.InternalOrderLineId,
                                    RefDocTypeEnum = (byte)Module.DocumentType.InternalOrder,
                                    SemiFinishedGoodsProductionPlanCode = await _docCodeConfigRepository.GetNextSequenceNumberAsync(Module.DocumentType.SemiFinishedGoodsProductionPlan, internalOrder.CompanyId.Value),
                                    StartDateTime = internalOrder.DocDate,
                                    EndDateTime = internalOrder.DocDate,
                                    StatusEnum = 1,
                                    ProductId = bl.ProductId,
                                    RequiredQuantity = Convert.ToInt32(multiplyFactor * semiFinishedGoodsProductionPlan.RequiredQuantity),
                                    ProductionQuantity = Convert.ToInt32(multiplyFactor * semiFinishedGoodsProductionPlan.RequiredQuantity),
                                    Bomlevel = 1,
                                    CreationDate = DateTime.Now,
                                    CreatedUserId = modifiedUserId
                                };

                                var semiFinishedGoodsProductionPlanLevel1 = _mapper.Map<Model.SemiFinishedGoodsProductionPlan>(line);
                                await _semiFinishedGoodsProductionPlansRepository.SaveAsync(semiFinishedGoodsProductionPlanLevel1);

                                await _materialRequisitionPlansRepository.CreateFromSemifinishedGoodsProductionPlanAsync(semiFinishedGoodsProductionPlanLevel1);
                            }
                        }
                    }
                    #endregion
                }
            }

            await _internalOrderRepository.ConvertAsync(internalOrderId, modifiedUserId);

            transaction.Complete();
        }
    }
}
