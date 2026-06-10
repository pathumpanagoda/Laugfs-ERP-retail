using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Services.Inventory;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class StockTransferService : IStockTranserService
    {
        private readonly IStockTransferRepository _stockTransferRepository;
        private readonly IStockTransferLineRepository _stockTransferLineRepository;
        private readonly IStockTransferReceiptsRepository _stockTransferReceiptsRepository;
        private readonly IStockTransferDetailRepository _stockTransferDetailRepository;
        private readonly IMapper _mapper;
        private readonly IProductUnitOfMeasuresRepository _unitOfMeasureRepository;

        public StockTransferService(IStockTransferRepository stockTransferRepository, IStockTransferLineRepository stockTransferLineRepository, 
                                    IStockTransferReceiptsRepository stockTransferReceiptsRepository, IStockTransferDetailRepository stockTransferDetailRepository,
                                    IProductUnitOfMeasuresRepository unitOfMeasureRepository,
                                    IMapper mapper)
        {
            _stockTransferRepository = stockTransferRepository;
            _stockTransferLineRepository = stockTransferLineRepository;
            _stockTransferReceiptsRepository = stockTransferReceiptsRepository;
            _stockTransferDetailRepository = stockTransferDetailRepository;
            _unitOfMeasureRepository = unitOfMeasureRepository;
            _mapper = mapper;
        }

        public async Task<StockTransfer> FindByIdAsync(int stockTransferId)
        {
            return _mapper.Map<StockTransfer>(await _stockTransferRepository.FindByIdAsync(stockTransferId));
        }
        public async Task CancelAsync(int stockTransferId, int modifiedUserId)
        {
            await _stockTransferRepository.CancelAsync(stockTransferId, modifiedUserId);
        }

        public async Task<IEnumerable<StockTransfer>> GetAll(int companyId, int userId, DateTime startDate, DateTime endDate, byte typeEnum)
        {
            return await _stockTransferRepository.GetAll(companyId, userId, startDate, endDate, typeEnum);
        }
        public async Task<IEnumerable<StockTransfer>> GetAllByLocation(int companyId, int userId, DateTime startDate, byte typeEnum, string fromLocation, string toLocation)
        {
            return await _stockTransferRepository.GetAllByLocation(companyId, userId, startDate, typeEnum, fromLocation, toLocation);
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int companyId)
        {
            IEnumerable<Model.StockTransfer> items = await _stockTransferRepository.GetActiveAllAsync(companyId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<StockTransferLine>> GetStockByWarehouses(int fromWarehouseId, int toWarehouseId, int productId)
        {
            var stockTransfers = await _stockTransferRepository.GetStockByWarehouses(fromWarehouseId, toWarehouseId, productId);
            foreach (var item in stockTransfers)
            {
                if(item.BaseUnitOfMeasureId != null)
                {
                    item.DocUnitOfMeasureId = (await _unitOfMeasureRepository.GetProductSecondaryUnitOfMeasure((int)item.ProductId, (int)item.BaseUnitOfMeasureId)).UnitOfMeasureId;
                }
            }
            

            return stockTransfers;
        }

        public async Task<IEnumerable<StockTransferLine>> GetStockByBarcodeAsync(int fromWarehouseId, int toWarehouseId, string barcode)
        {
            var stockTransfers = await _stockTransferRepository.GetStockByBarcodeAsync(fromWarehouseId, toWarehouseId, barcode);
            foreach (var item in stockTransfers)
            {
                if (item.BaseUnitOfMeasureId != null)
                {
                    item.DocUnitOfMeasureId = (await _unitOfMeasureRepository.GetProductSecondaryUnitOfMeasure((int)item.ProductId, (int)item.BaseUnitOfMeasureId)).UnitOfMeasureId;
                }
            }
            return stockTransfers;
        }

        public async Task<IEnumerable<StockTransferLine>> GetStockByPalletAsync(int fromWarehouseId, int toWarehouseId, string palletCode)
        {
            var stockTransfers = await _stockTransferRepository.GetStockByPalletAsync(fromWarehouseId, toWarehouseId, palletCode);
            foreach (var item in stockTransfers)
            {
                if (item.BaseUnitOfMeasureId != null)
                {
                    item.DocUnitOfMeasureId = (await _unitOfMeasureRepository.GetProductSecondaryUnitOfMeasure((int)item.ProductId, (int)item.BaseUnitOfMeasureId)).UnitOfMeasureId;
                }
            }
            return stockTransfers;
        }

        public async Task<StockTransfer> GetStockTransfer(int stockTransferId)
        {
            var stockTransferEntity = await _stockTransferRepository.GetStockTransfer(stockTransferId);
            var stockTransferDomain = _mapper.Map<StockTransfer>(stockTransferEntity);
            return stockTransferDomain;
            
        }

        public async Task<string> SaveAsync(StockTransfer stockTransfer)
        {
            string result = await _stockTransferRepository.SaveAsync(stockTransfer);
            if(stockTransfer.StockTransferId > 0 && stockTransfer.StockTransferLines != null)
            {
                await _stockTransferLineRepository.SaveAsync(stockTransfer.StockTransferLines, stockTransfer.StockTransferId);
            }
            return result;
        }

        public Task SubmitStockTransfer(int stockTransferId, int modifiedUserId)
        {
            return _stockTransferRepository.SubmitStockTransfer(stockTransferId, modifiedUserId);
        }

        public async Task<int> ConvertAsync(StockTransfer stockTransfer)
        {
            Model.StockTransfer stockTransferInDb = await _stockTransferRepository.GetStockTransfer(stockTransfer.StockTransferId);

            if (stockTransferInDb.StockTransferLines.Count() == 0)
                throw new Exception("Cannot convert without lines.");

            IEnumerable<Model.StockTransferDetail> stockTransferDetails = await _stockTransferDetailRepository.GetByStockTransferLineIdsAsync(stockTransferInDb.StockTransferLines.Select(stl => stl.StockTransferLineId));

            //stockTransferInDb.StockTransferLines.ToList().ForEach(stl =>
            //{
            //    stl.UnitCost = stockTransferDetails.Where(std => std.StockTransferLineId == stl.StockTransferLineId).Sum(std => std.TransferCost ?? 0);
            //});

            Model.StockTransferReceipt stockTransferReceipt = _mapper.Map<Model.StockTransferReceipt>(stockTransferInDb);
            //stockTransferReceipt.StockTransferReceiptLines = _mapper.Map<ICollection<Model.StockTransferReceiptLine>>(stockTransferInDb.StockTransferLines);
            foreach(var transferLine in stockTransferInDb.StockTransferLines)
            {
                var transferLineDetails = stockTransferDetails.Where(p => p.StockTransferLineId == transferLine.StockTransferLineId);
                foreach(var transferLineDetail in transferLineDetails)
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
            await _stockTransferRepository.SaveMachineStockTransferAsync(stockTransfers);
        }

        public async Task SaveFromWarehouseToMachineAsync(List<MachineStockTransfer> stockTransfers)
        {
            await _stockTransferRepository.SaveFromWarehouseToMachineAsync(stockTransfers);
        }
    }
}
