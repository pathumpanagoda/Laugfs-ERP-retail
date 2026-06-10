using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class GoodsReceiveNoteLineDetailService : IGoodsReceiveNoteLineDetailService
    {
        private readonly IGoodsReceiveNoteLineDetailsRepository _goodsReceiveNoteLineDetailsRepository;
        private readonly IGoodsReceivedNoteLinesRepository _goodsReceivedNoteLinesRepository;
        private readonly IProductRepository _productRepository;
        private readonly IWarehouseProductsRepository _warehouseProductsRepository;
        private readonly IMapper _mapper;

        public GoodsReceiveNoteLineDetailService(IGoodsReceivedNoteLinesRepository goodsReceivedNoteLinesRepository
                                                 , IGoodsReceiveNoteLineDetailsRepository goodsReceiveNoteLineDetailsRepository
                                                 , IProductRepository productRepository
                                                 , IWarehouseProductsRepository warehouseProductsRepository
                                                 , IMapper mapper)
        {
            _goodsReceiveNoteLineDetailsRepository = goodsReceiveNoteLineDetailsRepository;
            _goodsReceivedNoteLinesRepository = goodsReceivedNoteLinesRepository;
            _productRepository = productRepository;
            _warehouseProductsRepository = warehouseProductsRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<GoodsReceiveNoteLineDetail>> GetAsync(int grnLineId)
        {
            var items = await _goodsReceiveNoteLineDetailsRepository.GetAsync(grnLineId);

            var dataItems = _mapper.Map<IEnumerable<GoodsReceiveNoteLineDetail>>(items);

            return dataItems;
        }

        public async Task<int> SaveListAsync(GRNLineDetailSummary grnLineDetailSummary)
        {
            if (grnLineDetailSummary.GenerateBarcodes)
            {
                var goodsReceiveNoteLine = new Model.GoodsReceiveNoteLine();
                Model.Product product = await _productRepository.FindByIdAsync(grnLineDetailSummary.ProductId.Value);

                using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
                if (product.NatureEnum == (byte)Product.Nature.Batch || product.NatureEnum == (byte)Product.Nature.Serial)
                {
                    if (product.NatureEnum == (byte)Product.Nature.Batch && grnLineDetailSummary.BatchCount < 1)
                        throw new Exception("Please enter valid batch count.");

                    int codeCount = product.NatureEnum == (byte)Product.Nature.Batch ? grnLineDetailSummary.BatchCount : (int)grnLineDetailSummary.Quantity;
                    decimal lineDetailQuantity = product.NatureEnum == (byte)Product.Nature.Batch ? grnLineDetailSummary.Quantity / grnLineDetailSummary.BatchCount
                                                                                                  : 1;
                }
                else
                {
                    goodsReceiveNoteLine.GoodsReceiveNoteLineDetails.Add(new Model.GoodsReceiveNoteLineDetail
                    {
                        Quantity = grnLineDetailSummary.Quantity,
                        ModifiedUserId = grnLineDetailSummary.CreatedUserId,
                        CreatedUserId = grnLineDetailSummary.CreatedUserId,
                        WarehouseId = grnLineDetailSummary.WarehouseId,
                        CreationDate = DateTime.Now,
                        GoodsReceiveNoteLineId = grnLineDetailSummary.GoodsReceiveNoteLineId,
                        ProductExpiryDate = grnLineDetailSummary.ProductExpiryDate,
                        WarrantyDate = grnLineDetailSummary.WarrantyDate
                    });
                }

                if (grnLineDetailSummary.GoodsReceiveNoteLineId > 0)
                {
                    Model.GoodsReceiveNoteLine goodsReceiveNoteLineInDb = await _goodsReceivedNoteLinesRepository.FindByIdAsync(grnLineDetailSummary.GoodsReceiveNoteLineId);

                    goodsReceiveNoteLineInDb.Quantity = grnLineDetailSummary.Quantity;
                    goodsReceiveNoteLineInDb.ReceivedQuantity = grnLineDetailSummary.Quantity;
                    goodsReceiveNoteLineInDb.GrossValue = goodsReceiveNoteLineInDb.Price * goodsReceiveNoteLineInDb.ReceivedQuantity;
                    goodsReceiveNoteLineInDb.DiscountValue = 0;
                    goodsReceiveNoteLineInDb.NetValue = goodsReceiveNoteLineInDb.GrossValue;
                    goodsReceiveNoteLineInDb.Tolerance = 0;
                    goodsReceiveNoteLineInDb.ModifiedUserId = grnLineDetailSummary.CreatedUserId;

                    await _goodsReceiveNoteLineDetailsRepository.RemoveRangeAsync(goodsReceiveNoteLineInDb.GoodsReceiveNoteLineDetails);
                    await _goodsReceiveNoteLineDetailsRepository.AddRangeAsync(goodsReceiveNoteLine.GoodsReceiveNoteLineDetails);
                    await _goodsReceivedNoteLinesRepository.UpdateAsync(goodsReceiveNoteLineInDb);
                }
                else
                {
                    IEnumerable<Model.WarehouseProduct> warehouseProducts = await _warehouseProductsRepository.GetByWarehouseProducts(grnLineDetailSummary.WarehouseId.Value
                                                                                                                                     , goodsReceiveNoteLine.ProductId.Value);
                    goodsReceiveNoteLine.Quantity = grnLineDetailSummary.Quantity;
                    goodsReceiveNoteLine.BaseUnitOfMeasureId = product.DefaultUnitOfMeasureId;
                    goodsReceiveNoteLine.ReceivedQuantity = grnLineDetailSummary.Quantity;
                    goodsReceiveNoteLine.DocUnitOfMeasureId = product.DefaultUnitOfMeasureId;
                    goodsReceiveNoteLine.ProductId = grnLineDetailSummary.ProductId;
                    goodsReceiveNoteLine.GoodsReceiveNoteId = grnLineDetailSummary.GoodsReceiveNoteId;
                    goodsReceiveNoteLine.Price = warehouseProducts.OrderByDescending(wp => wp.CreationDate).FirstOrDefault()?.UnitCost ?? 0;
                    goodsReceiveNoteLine.GrossValue = goodsReceiveNoteLine.Price * goodsReceiveNoteLine.ReceivedQuantity;
                    goodsReceiveNoteLine.NetValue = goodsReceiveNoteLine.GrossValue;
                    goodsReceiveNoteLine.CreatedUserId = grnLineDetailSummary.CreatedUserId;
                    goodsReceiveNoteLine.ModifiedUserId = grnLineDetailSummary.CreatedUserId;
                    goodsReceiveNoteLine.CreationDate = DateTime.Now;

                    await _goodsReceivedNoteLinesRepository.UpdateAsync(goodsReceiveNoteLine);
                    grnLineDetailSummary.GoodsReceiveNoteLineId = goodsReceiveNoteLine.GoodsReceiveNoteLineId;
                }

                transactionScope.Complete();
            }
            else
            {
                var grnLineDetailsList = new List<GoodsReceiveNoteLineDetail>();

                if (grnLineDetailSummary.ProductNatureEnum == (byte)Product.Nature.General)
                {
                    var goodsReceiveNoteLineDetail = new GoodsReceiveNoteLineDetail();
                    goodsReceiveNoteLineDetail.GoodsReceiveNoteLineId = grnLineDetailSummary.GoodsReceiveNoteLineId;
                    goodsReceiveNoteLineDetail.ProductExpiryDate = grnLineDetailSummary.ProductExpiryDate;
                    goodsReceiveNoteLineDetail.WarrantyDate = grnLineDetailSummary.WarrantyDate;
                    goodsReceiveNoteLineDetail.CreatedUserId = grnLineDetailSummary.CreatedUserId;
                    goodsReceiveNoteLineDetail.CreationDate = DateTime.Now;
                    goodsReceiveNoteLineDetail.Quantity = grnLineDetailSummary.Quantity;
                    goodsReceiveNoteLineDetail.WarehouseId = grnLineDetailSummary.WarehouseId;

                    grnLineDetailsList.Add(goodsReceiveNoteLineDetail);
                }
                else if (grnLineDetailSummary.ProductNatureEnum == (byte)Product.Nature.Batch)
                {
                    var goodsReceiveNoteLineDetail = new GoodsReceiveNoteLineDetail();
                    goodsReceiveNoteLineDetail.GoodsReceiveNoteLineId = grnLineDetailSummary.GoodsReceiveNoteLineId;
                    goodsReceiveNoteLineDetail.ProductExpiryDate = grnLineDetailSummary.ProductExpiryDate;
                    goodsReceiveNoteLineDetail.WarrantyDate = grnLineDetailSummary.WarrantyDate;
                    goodsReceiveNoteLineDetail.CreatedUserId = grnLineDetailSummary.CreatedUserId;
                    goodsReceiveNoteLineDetail.CreationDate = DateTime.Now;
                    goodsReceiveNoteLineDetail.BatchNumber = grnLineDetailSummary.BatchNumber;
                    goodsReceiveNoteLineDetail.Quantity = grnLineDetailSummary.Quantity;
                    goodsReceiveNoteLineDetail.WarehouseId = grnLineDetailSummary.WarehouseId;

                    grnLineDetailsList.Add(goodsReceiveNoteLineDetail);
                }
                else if (grnLineDetailSummary.ProductNatureEnum == (byte)Product.Nature.Serial)
                {
                    long startSerialNumber = 0;
                    decimal quantity = grnLineDetailSummary.Quantity;

                    if (long.TryParse(grnLineDetailSummary.StartSerialNumber, out startSerialNumber))
                    {
                        if (quantity > 0)
                        {
                            for (int i = 1; i <= quantity; i++)
                            {
                                var goodsReceiveNoteLineDetail = new GoodsReceiveNoteLineDetail
                                {
                                    GoodsReceiveNoteLineId = grnLineDetailSummary.GoodsReceiveNoteLineId,
                                    SerialNumber = (i == 1) ? startSerialNumber.ToString() : (startSerialNumber + (i - 1)).ToString(),
                                    ProductExpiryDate = grnLineDetailSummary.ProductExpiryDate,
                                    WarrantyDate = grnLineDetailSummary.WarrantyDate,
                                    Quantity = 1,
                                    WarehouseId = grnLineDetailSummary.WarehouseId,
                                    CreatedUserId = grnLineDetailSummary.CreatedUserId,
                                    CreationDate = DateTime.Now
                                };

                                grnLineDetailsList.Add(goodsReceiveNoteLineDetail);
                            }
                        }
                        else
                        {
                            long endSerialNumber = Convert.ToInt64(grnLineDetailSummary.EndSerialNumber);

                            while (startSerialNumber <= endSerialNumber)
                            {
                                var goodsReceiveNoteLineDetail = new GoodsReceiveNoteLineDetail
                                {
                                    GoodsReceiveNoteLineId = grnLineDetailSummary.GoodsReceiveNoteLineId,
                                    SerialNumber = startSerialNumber.ToString(),
                                    ProductExpiryDate = grnLineDetailSummary.ProductExpiryDate,
                                    WarrantyDate = grnLineDetailSummary.WarrantyDate,
                                    Quantity = 1,
                                    WarehouseId = grnLineDetailSummary.WarehouseId,
                                    CreatedUserId = grnLineDetailSummary.CreatedUserId,
                                    CreationDate = DateTime.Now
                                };

                                grnLineDetailsList.Add(goodsReceiveNoteLineDetail);

                                startSerialNumber++;
                            }
                        }
                    }

                    if (grnLineDetailsList.Count == 0)
                        throw new Exception("Invalid serial number range and quantity");
                }

                var list = _mapper.Map<List<Model.GoodsReceiveNoteLineDetail>>(grnLineDetailsList);
                await _goodsReceiveNoteLineDetailsRepository.SaveListAsync(list);
            }

            return grnLineDetailSummary.GoodsReceiveNoteLineId;
        }

        public async Task DeleteAsync(int id)
        {
            await _goodsReceiveNoteLineDetailsRepository.DeleteAsync(id);
        }

        public async Task DeleteByGRNLineIdAsync(int grnLineId)
        {
            await _goodsReceiveNoteLineDetailsRepository.DeleteByGRNLineIdAsync(grnLineId);
        }
    }
}
