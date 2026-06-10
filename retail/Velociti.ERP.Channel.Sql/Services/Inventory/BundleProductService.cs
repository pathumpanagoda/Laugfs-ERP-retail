using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class BundleProductService : IBundleProductService
    {
        private readonly IMapper _mapper;
        private readonly IBundleProductRepository _bundleProductRepository;
        private readonly IBundleProductLineRepository _bundleProductLineRepository;
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IWarehouseProductsRepository _warehouseProductsRepository;
        private readonly IProductUnitOfMeasuresRepository _productUnitOfMeasuresRepository;

        public BundleProductService(IMapper mapper
                                   , IBundleProductRepository bundleProductRepository
                                   , IBundleProductLineRepository bundleProductLineRepository
                                   , IDocCodeConfigRepository docCodeConfigRepository
                                   , IWarehouseProductsRepository warehouseProductsRepository
                                   , IProductUnitOfMeasuresRepository productUnitOfMeasuresRepository)
        {
            _mapper = mapper;
            _bundleProductRepository = bundleProductRepository;
            _bundleProductLineRepository = bundleProductLineRepository;
            _docCodeConfigRepository = docCodeConfigRepository;
            _warehouseProductsRepository = warehouseProductsRepository;
            _productUnitOfMeasuresRepository = productUnitOfMeasuresRepository;
        }

        public async Task<BundleProduct> GetByIdAsync(int bundleProductId)
        {
            return _mapper.Map<BundleProduct>(await _bundleProductRepository.GetByIdAsync(bundleProductId));
        }

        public async Task<IEnumerable<BundleProduct>> GetAllAsync(int companyId, DateTime start, DateTime end)
        {
            return _mapper.Map<IEnumerable<BundleProduct>>(await _bundleProductRepository.GetAllAsync(companyId, start, end));
        }

        public async Task SaveAsync(BundleProduct bundleProduct)
        {
            var bundleProductModel = _mapper.Map<Model.BundleProduct>(bundleProduct);

            if (bundleProductModel.BundleProductId > 0)
            {
                IEnumerable<Model.BundleProductLine> bundleProductLines = await _bundleProductLineRepository.GetByBundleProductIdAsync(bundleProduct.BundleProductId);
                IEnumerable<Model.BundleProductLine> addedBundleProductLines = bundleProductModel.BundleProductLines.Where(li => li.BundleProductLineId == default);
                IEnumerable<Model.BundleProductLine> removedBundleProductLines = bundleProductLines.Where(li => !bundleProductModel.BundleProductLines.Where(p => p.BundleProductLineId != default)
                                                                                                                                                      .Select(p => p.BundleProductLineId)
                                                                                                                                                      .Contains(li.BundleProductLineId));

                if (addedBundleProductLines.Count() > 0)
                    await _bundleProductLineRepository.AddRangeAsync(addedBundleProductLines);
                if (removedBundleProductLines.Count() > 0)
                    await _bundleProductLineRepository.RemoveRangeAsync(removedBundleProductLines);
            }
            else
            {
                bundleProductModel.StatusEnum = (byte)BundleProduct.Status.New;
                bundleProductModel.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(Domain.Entities.Administration.Module.DocumentType.BundleProduct, bundleProductModel.CompanyId);
            }

            await _bundleProductRepository.SaveAsync(bundleProductModel);
        }

        public async Task SubmitAsync(BundleProduct bundleProduct)
        {
            Model.BundleProduct bundleProductModel = await _bundleProductRepository.GetByIdAsync(bundleProduct.BundleProductId);
            IEnumerable<Model.BundleProductLine> bundleProductLines = bundleProductModel.BundleProductLines;
            decimal totalCost = 0;

            if (bundleProductModel.StatusEnum == (byte)BundleProduct.Status.Submitted)
                return;

            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            foreach (Model.BundleProductLine bundleProductLine in bundleProductLines)
            {
                IEnumerable<Model.WarehouseProduct> warehouseProducts = await _warehouseProductsRepository.GetProductDetails(bundleProductModel.WarehouseId.Value
                                                                                                                             , bundleProductLine.ProductId.Value
                                                                                                                             , bundleProductLine.SerialNumber
                                                                                                                             , bundleProductLine.BatchNumber);

                Model.ProductUnitOfMeasure productUOM = await _productUnitOfMeasuresRepository.GetAsync(bundleProductLine.ProductId.Value, bundleProductLine.DocUnitOfMeasureId.Value);

                long qtyToDeduct = Convert.ToInt64(bundleProductLine.Quantity.Value * (productUOM.Conversion ?? 0));

                foreach (Model.WarehouseProduct warehouseProduct in warehouseProducts)
                {
                    long transferQty = 0;

                    if (qtyToDeduct == 0)
                        break;

                    if (warehouseProduct.OnHandQuantity > qtyToDeduct)
                    {
                        warehouseProduct.OnHandQuantity -= qtyToDeduct;
                        transferQty = qtyToDeduct;
                        qtyToDeduct = 0;
                    }
                    else
                    {
                        qtyToDeduct -= warehouseProduct.OnHandQuantity.Value;
                        transferQty = warehouseProduct.OnHandQuantity.Value;

                        await _warehouseProductsRepository.DeleteAsync(warehouseProduct);
                    }

                    if (warehouseProduct.OnHandQuantity < 0)
                        throw new Exception("Stock cannot be minus");

                    totalCost += transferQty * warehouseProduct.UnitCost.Value;
                }
            }

            Model.ProductUnitOfMeasure unitOfMeasure = await _productUnitOfMeasuresRepository.GetAsync(bundleProduct.ProductId.Value
                                                                                                      , bundleProduct.DocUnitOfMeasureId.Value);

            int qtyToAdd = Convert.ToInt32(bundleProduct.Quantity.Value * (unitOfMeasure.Conversion ?? 0));
            if (qtyToAdd < 1)
                throw new Exception("Invalid qty");

            decimal unitCost = Math.Round((totalCost / qtyToAdd), 4);

            Model.WarehouseProduct warehouseProductInDb = await _warehouseProductsRepository.GetByWarehouseProductByUnitCost(bundleProduct.WarehouseId.Value
                                                                                                                             , bundleProduct.ProductId.Value
                                                                                                                             , unitCost);
            if (warehouseProductInDb != default)
            {
                warehouseProductInDb.OnHandQuantity += qtyToAdd;
                warehouseProductInDb.ModifiedUserId = bundleProduct.ModifiedUserId;
            }
            else
            {
                var newWarehouseProduct = new Model.WarehouseProduct
                {
                    CompanyId = bundleProductModel.CompanyId,
                    WarehouseId = bundleProductModel.WarehouseId.Value,
                    ProductId = bundleProductModel.ProductId.Value,
                    UnitOfMeasureId = bundleProductModel.DocUnitOfMeasureId.Value,
                    AllocatedQuantity = 0,
                    OnHandQuantity = qtyToAdd,
                    PhysicalQuantity = qtyToAdd,
                    CreationDate = DateTime.Now,
                    UnitCost = unitCost,
                    ModifiedUserId = bundleProduct.ModifiedUserId
                };

                await _warehouseProductsRepository.SaveAsync(newWarehouseProduct);
            }

            bundleProductModel.ModifiedUserId = bundleProduct.ModifiedUserId;

            await _bundleProductRepository.SubmitAsync(bundleProductModel);

            transactionScope.Complete();
        }

        public async Task CancelAsync(BundleProduct bundleProduct)
        {
            await _bundleProductRepository.CancelAsync(_mapper.Map<Model.BundleProduct>(bundleProduct));
        }
    }
}
