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
    public class HOReturnStockTransferService : IHOReturnStockTransferService
    {
        private readonly IHOReturnStockTransferRepository _hoReturnStockTransferRepository;
        private readonly IHOReturnStockTransferLineRepository _hoReturnStockTransferLineRepository;
        private readonly IStockTransferReceiptsRepository _stockTransferReceiptsRepository;
        private readonly IStockTransferDetailRepository _stockTransferDetailRepository;
        private readonly IMapper _mapper;
        private readonly IProductUnitOfMeasuresRepository _unitOfMeasureRepository;

        public HOReturnStockTransferService(IHOReturnStockTransferRepository hoReturnStockTransferRepository, IHOReturnStockTransferLineRepository hoReturnStockTransferLineRepository,
                                     IStockTransferReceiptsRepository stockTransferReceiptsRepository, IStockTransferDetailRepository stockTransferDetailRepository,
                                     IProductUnitOfMeasuresRepository unitOfMeasureRepository,
                                     IMapper mapper)
        {
            _hoReturnStockTransferRepository = hoReturnStockTransferRepository;
            _hoReturnStockTransferLineRepository = hoReturnStockTransferLineRepository;
            _stockTransferReceiptsRepository = stockTransferReceiptsRepository;
            _stockTransferDetailRepository = stockTransferDetailRepository;
            _unitOfMeasureRepository = unitOfMeasureRepository;
            _mapper = mapper;
        }
        public async Task<HOReturnStockTransfer> FindByIdAsync(int stockTransferId)
        {
            return _mapper.Map<HOReturnStockTransfer>(await _hoReturnStockTransferRepository.FindByIdAsync(stockTransferId));
        }
        public async Task CancelAsync(int stockTransferId, int modifiedUserId)
        {
            await _hoReturnStockTransferRepository.CancelAsync(stockTransferId, modifiedUserId);
        }

        public async Task<IEnumerable<HOReturnStockTransfer>> GetAll(int companyId, int userId, DateTime startDate, DateTime endDate, byte typeEnum)
        {
            return await _hoReturnStockTransferRepository.GetAll(companyId, userId, startDate, endDate, typeEnum);
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int companyId)
        {
            IEnumerable<Model.HoreturnStockTransfer> items = await _hoReturnStockTransferRepository.GetActiveAllAsync(companyId);
            IEnumerable<ShortList> dataItems = _mapper.Map<IEnumerable<ShortList>>(items);

            return dataItems;
        }

        public async Task<IEnumerable<HOReturnStockTransferLine>> GetStockByWarehouses(int fromWarehouseId, int toWarehouseId, int productId)
        {
            var stockTransfers = await _hoReturnStockTransferRepository.GetStockByWarehouses(fromWarehouseId, toWarehouseId, productId);
            foreach (var item in stockTransfers)
            {
                if (item.BaseUnitOfMeasureId != null)
                {
                    item.DocUnitOfMeasureId = (await _unitOfMeasureRepository.GetProductSecondaryUnitOfMeasure((int)item.ProductId, (int)item.BaseUnitOfMeasureId)).UnitOfMeasureId;
                }
            }


            return stockTransfers;
        }

        public async Task<IEnumerable<HOReturnStockTransferLine>> GetStockByBarcodeAsync(int fromWarehouseId, int toWarehouseId, string barcode)
        {
            var stockTransfers = await _hoReturnStockTransferRepository.GetStockByBarcodeAsync(fromWarehouseId, toWarehouseId, barcode);
            foreach (var item in stockTransfers)
            {
                if (item.BaseUnitOfMeasureId != null)
                {
                    item.DocUnitOfMeasureId = (await _unitOfMeasureRepository.GetProductSecondaryUnitOfMeasure((int)item.ProductId, (int)item.BaseUnitOfMeasureId)).UnitOfMeasureId;
                }
            }
            return stockTransfers;
        }

        public async Task<IEnumerable<HOReturnStockTransferLine>> GetStockByPalletAsync(int fromWarehouseId, int toWarehouseId, string palletCode)
        {
            var stockTransfers = await _hoReturnStockTransferRepository.GetStockByPalletAsync(fromWarehouseId, toWarehouseId, palletCode);
            foreach (var item in stockTransfers)
            {
                if (item.BaseUnitOfMeasureId != null)
                {
                    item.DocUnitOfMeasureId = (await _unitOfMeasureRepository.GetProductSecondaryUnitOfMeasure((int)item.ProductId, (int)item.BaseUnitOfMeasureId)).UnitOfMeasureId;
                }
            }
            return stockTransfers;
        }

        public async Task<HOReturnStockTransfer> GetStockTransfer(int stockTransferId)
        {
            var stockTransferEntity = await _hoReturnStockTransferRepository.GetStockTransfer(stockTransferId);
            var stockTransferDomain = _mapper.Map<HOReturnStockTransfer>(stockTransferEntity);
            return stockTransferDomain;

        }

        public async Task<string> SaveAsync(HOReturnStockTransfer stockTransfer)
        {
            string result = await _hoReturnStockTransferRepository.SaveAsync(stockTransfer);
            if (stockTransfer.HOReturnStockTransferId > 0 && stockTransfer.HOReturnStockTransferLines != null)
            {
                await _hoReturnStockTransferLineRepository.SaveAsync(stockTransfer.HOReturnStockTransferLines, stockTransfer.HOReturnStockTransferId);
            }
            return result;
        }

        public Task SubmitStockTransfer(int stockTransferId, int modifiedUserId)
        {
            return _hoReturnStockTransferRepository.SubmitStockTransfer(stockTransferId, modifiedUserId);
        }

        public Task RejectStockTransfer(int stockTransferId, int modifiedUserId)
        {
            return _hoReturnStockTransferRepository.RejectStockTransfer(stockTransferId, modifiedUserId);
        }

        public async Task<int> ConvertAsync(HOReturnStockTransfer stockTransfer)
        {
            Model.HoreturnStockTransfer stockTransferInDb = await _hoReturnStockTransferRepository.GetStockTransfer(stockTransfer.HOReturnStockTransferId);

            if (stockTransferInDb.HoreturnStockTransferLines.Count == 0)
                throw new Exception("Cannot convert without lines.");

            IEnumerable<Model.HoreturnStockTransferDetail> stockTransferDetails = await _hoReturnStockTransferLineRepository.GetByStockTransferLineIdsAsync(stockTransferInDb.HoreturnStockTransferLines.Select(stl => stl.HoreturnStockTransferLineId));

            //stockTransferInDb.StockTransferLines.ToList().ForEach(stl =>
            //{
            //    stl.UnitCost = stockTransferDetails.Where(std => std.StockTransferLineId == stl.StockTransferLineId).Sum(std => std.TransferCost ?? 0);
            //});

            Model.StockTransferReceipt stockTransferReceipt = _mapper.Map<Model.StockTransferReceipt>(stockTransferInDb);
            //stockTransferReceipt.StockTransferReceiptLines = _mapper.Map<ICollection<Model.StockTransferReceiptLine>>(stockTransferInDb.StockTransferLines);
            foreach (var transferLine in stockTransferInDb.HoreturnStockTransferLines)
            {
                var transferLineDetails = stockTransferDetails.Where(p => p.HoreturnStockTransferLineId == transferLine.HoreturnStockTransferLineId);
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
            await _hoReturnStockTransferRepository.SaveMachineStockTransferAsync(stockTransfers);
        }

        public async Task SaveFromWarehouseToMachineAsync(List<MachineStockTransfer> stockTransfers)
        {
            await _hoReturnStockTransferRepository.SaveFromWarehouseToMachineAsync(stockTransfers);
        }
    }
}
