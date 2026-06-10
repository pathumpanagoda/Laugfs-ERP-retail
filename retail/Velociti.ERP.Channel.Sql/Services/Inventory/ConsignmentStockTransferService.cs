using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class ConsignmentStockTransferService : IConsignmentStockTransferService
    {
        private readonly IConsignmentStockTransferRepository _consignmentStockTransferRepository;
        private readonly IConsignmentStockTransferLineRepository _consignmentStockTransferLineRepository;
        private readonly IStockTransferReceiptsRepository _stockTransferReceiptsRepository;
        private readonly IStockTransferDetailRepository _stockTransferDetailRepository;
        private readonly IMapper _mapper;
        private readonly IProductUnitOfMeasuresRepository _unitOfMeasureRepository;

        public ConsignmentStockTransferService(IConsignmentStockTransferRepository consignmentStockTransferRepository, IConsignmentStockTransferLineRepository consignmentStockTransferLineRepository,
                                     IStockTransferReceiptsRepository stockTransferReceiptsRepository, IStockTransferDetailRepository stockTransferDetailRepository,
                                     IProductUnitOfMeasuresRepository unitOfMeasureRepository,
                                     IMapper mapper)
        {
            _consignmentStockTransferRepository = consignmentStockTransferRepository;
            _consignmentStockTransferLineRepository = consignmentStockTransferLineRepository;
            _stockTransferReceiptsRepository = stockTransferReceiptsRepository;
            _stockTransferDetailRepository = stockTransferDetailRepository;
            _unitOfMeasureRepository = unitOfMeasureRepository;
            _mapper = mapper;
        }
        public async Task<StockTransfer> FindByIdAsync(int stockTransferId)
        {
            return _mapper.Map<StockTransfer>(await _consignmentStockTransferRepository.FindByIdAsync(stockTransferId));
        }
        public async Task CancelAsync(int stockTransferId, int modifiedUserId)
        {
            await _consignmentStockTransferRepository.CancelAsync(stockTransferId, modifiedUserId);
        }

        public async Task<IEnumerable<ConsignmentStockTransfer>> GetAll(int companyId, int userId, DateTime startDate, DateTime endDate, byte typeEnum)
        {
            return await _consignmentStockTransferRepository.GetAll(companyId, userId, startDate, endDate, typeEnum);
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int companyId)
        {
            IEnumerable<Model.ConsignmentStockTransfer> items = await _consignmentStockTransferRepository.GetActiveAllAsync(companyId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<ConsignmentStockTransferLine>> GetStockByWarehouses(int fromWarehouseId, int toWarehouseId, int productId)
        {
            var stockTransfers = await _consignmentStockTransferRepository.GetStockByWarehouses(fromWarehouseId, toWarehouseId, productId);
            foreach (var item in stockTransfers)
            {
                if (item.BaseUnitOfMeasureId != null)
                {
                    item.DocUnitOfMeasureId = (await _unitOfMeasureRepository.GetProductSecondaryUnitOfMeasure((int)item.ProductId, (int)item.BaseUnitOfMeasureId)).UnitOfMeasureId;
                }
            }


            return stockTransfers;
        }

        public async Task<IEnumerable<ConsignmentStockTransferLine>> GetStockByBarcodeAsync(int fromWarehouseId, int toWarehouseId, string barcode)
        {
            var stockTransfers = await _consignmentStockTransferRepository.GetStockByBarcodeAsync(fromWarehouseId, toWarehouseId, barcode);
            foreach (var item in stockTransfers)
            {
                if (item.BaseUnitOfMeasureId != null)
                {
                    item.DocUnitOfMeasureId = (await _unitOfMeasureRepository.GetProductSecondaryUnitOfMeasure((int)item.ProductId, (int)item.BaseUnitOfMeasureId)).UnitOfMeasureId;
                }
            }
            return stockTransfers;
        }

        public async Task<IEnumerable<ConsignmentStockTransferLine>> GetStockByPalletAsync(int fromWarehouseId, int toWarehouseId, string palletCode)
        {
            var stockTransfers = await _consignmentStockTransferRepository.GetStockByPalletAsync(fromWarehouseId, toWarehouseId, palletCode);
            foreach (var item in stockTransfers)
            {
                if (item.BaseUnitOfMeasureId != null)
                {
                    item.DocUnitOfMeasureId = (await _unitOfMeasureRepository.GetProductSecondaryUnitOfMeasure((int)item.ProductId, (int)item.BaseUnitOfMeasureId)).UnitOfMeasureId;
                }
            }
            return stockTransfers;
        }

        public async Task<ConsignmentStockTransfer> GetStockTransfer(int stockTransferId)
        {
            var stockTransferEntity = await _consignmentStockTransferRepository.GetStockTransfer(stockTransferId);
            var stockTransferDomain = _mapper.Map<ConsignmentStockTransfer>(stockTransferEntity);
            return stockTransferDomain;

        }

        public async Task<string> SaveAsync(ConsignmentStockTransfer stockTransfer)
        {
            string result = await _consignmentStockTransferRepository.SaveAsync(stockTransfer);
            if (stockTransfer.ConsignmentStockTransferId > 0 && stockTransfer.ConsignmentStockTransferLines != null)
            {
                await _consignmentStockTransferLineRepository.SaveAsync(stockTransfer.ConsignmentStockTransferLines, stockTransfer.ConsignmentStockTransferId);
            }
            return result;
        }

        public Task SubmitStockTransfer(int stockTransferId, int modifiedUserId)
        {
            return _consignmentStockTransferRepository.SubmitStockTransfer(stockTransferId, modifiedUserId);
        }

        public Task ApproveTransfer(int stockTransferId, int modifiedUserId)
        {
            return _consignmentStockTransferRepository.ApproveTransfer(stockTransferId, modifiedUserId);
        }

        public Task RejectStockTransfer(int stockTransferId, int modifiedUserId)
        {
            return _consignmentStockTransferRepository.RejectStockTransfer(stockTransferId, modifiedUserId);
        }

        public async Task<int> ConvertAsync(ConsignmentStockTransfer stockTransfer)
        {
            Model.ConsignmentStockTransfer stockTransferInDb = await _consignmentStockTransferRepository.GetStockTransfer(stockTransfer.ConsignmentStockTransferId);

            if (stockTransferInDb.ConsignmentStockTransferLines.Count == 0)
                throw new Exception("Cannot convert without lines.");

            IEnumerable<Model.ConsignmentStockTransferDetail> stockTransferDetails = await _consignmentStockTransferLineRepository.GetByStockTransferLineIdsAsync(stockTransferInDb.ConsignmentStockTransferLines.Select(stl => stl.ConsignmentStockTransferLineId));

            //stockTransferInDb.StockTransferLines.ToList().ForEach(stl =>
            //{
            //    stl.UnitCost = stockTransferDetails.Where(std => std.StockTransferLineId == stl.StockTransferLineId).Sum(std => std.TransferCost ?? 0);
            //});

            Model.StockTransferReceipt stockTransferReceipt = _mapper.Map<Model.StockTransferReceipt>(stockTransferInDb);
            //stockTransferReceipt.StockTransferReceiptLines = _mapper.Map<ICollection<Model.StockTransferReceiptLine>>(stockTransferInDb.StockTransferLines);
            foreach (var transferLine in stockTransferInDb.ConsignmentStockTransferLines)
            {
                var transferLineDetails = stockTransferDetails.Where(p => p.ConsignmentStockTransferLineId == transferLine.ConsignmentStockTransferLineId);
                foreach (var transferLineDetail in transferLineDetails)
                {
                    var stockReceiptLine = new Model.StockTransferReceiptLine
                    {
                        ProductId = transferLine.ProductId,
                        BaseUnitOfMeasureId = transferLine.BaseUnitOfMeasureId,
                        BatchNumber = transferLineDetail.BatchNumber,
                        SerialNumber = transferLineDetail.SerialNumber,
                        Quantity = transferLineDetail.Quantity,
                        UnitCost = transferLineDetail.UnitCost,
                        TransferCost = transferLineDetail.TransferCost,
                        DocUnitOfMeasureId = transferLine.DocUnitOfMeasureId,
                        CreatedUserId = stockTransfer.ModifiedUserId,
                        CreationDate = DateTime.Now
                    };

                    stockTransferReceipt.StockTransferReceiptLines.Add(stockReceiptLine);
                }
            }

            await _stockTransferReceiptsRepository.SaveAsync(stockTransferReceipt);

            return stockTransferReceipt.StockTransferReceiptId;
        }

        public async Task SaveMachineStockTransferAsync(List<MachineStockTransfer> stockTransfers)
        {
            await _consignmentStockTransferRepository.SaveMachineStockTransferAsync(stockTransfers);
        }

        public async Task SaveFromWarehouseToMachineAsync(List<MachineStockTransfer> stockTransfers)
        {
            await _consignmentStockTransferRepository.SaveFromWarehouseToMachineAsync(stockTransfers);
        }
    }
}
