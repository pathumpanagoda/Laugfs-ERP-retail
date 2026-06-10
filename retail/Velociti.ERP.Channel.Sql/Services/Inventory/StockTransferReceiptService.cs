using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class StockTransferReceiptService : IStockTransferReceiptService
    {
        private readonly IStockTransferReceiptsRepository _stockTransferReceiptsRepository;
        private readonly IProductUnitOfMeasuresRepository _productUnitOfMeasuresRepository;
        private readonly IMapper _mapper;

        public StockTransferReceiptService(IStockTransferReceiptsRepository stockTransferReceiptsRepository
                                          , IProductUnitOfMeasuresRepository productUnitOfMeasuresRepository
                                          , IMapper mapper)
        {
            _stockTransferReceiptsRepository = stockTransferReceiptsRepository;
            _productUnitOfMeasuresRepository = productUnitOfMeasuresRepository;
            _mapper = mapper;
        }

        public async Task<StockTransferReceipt> FindByIdAsync(int id)
        {
            var item = await _stockTransferReceiptsRepository.FindByIdAsync(id);
            var dataItem = _mapper.Map<StockTransferReceipt>(item);

            return dataItem;
        }

        public async Task<IEnumerable<StockTransferReceipt>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            return await _stockTransferReceiptsRepository.GetAllAsync(companyId, userId, startDate, endDate);
        }

        public async Task SaveAsync(StockTransferReceipt stockTransferReceipt)
        {
            Model.StockTransferReceipt dataItem = new Model.StockTransferReceipt();

            dataItem.StockTransferReceiptId = stockTransferReceipt.StockTransferReceiptId;
            dataItem.StockTransferId = stockTransferReceipt.StockTransferId;
            dataItem.CompanyId = stockTransferReceipt.CompanyId;
            dataItem.DocNumber = stockTransferReceipt.DocNumber;
            dataItem.DocDate = stockTransferReceipt.DocDate;
            dataItem.StatusEnum = stockTransferReceipt.StatusEnum;
            dataItem.FromWarehouseId = stockTransferReceipt.FromWarehouseId;
            dataItem.ToWarehouseId = stockTransferReceipt.ToWarehouseId;
            dataItem.VehicleDetails = stockTransferReceipt.VehicleDetails;
            dataItem.Remarks = stockTransferReceipt.Remarks;
            dataItem.CreationDate = stockTransferReceipt.CreationDate;
            dataItem.CreatedUserId = stockTransferReceipt.CreatedUserId;
            dataItem.ModifiedUserId = stockTransferReceipt.ModifiedUserId;
            dataItem.PostDate = stockTransferReceipt.PostDate;
            dataItem.DepartmentId = stockTransferReceipt.DepartmentId;
            dataItem.StockTransferReceiptLines = new List<Model.StockTransferReceiptLine>();

            foreach (var line in stockTransferReceipt.StockTransferReceiptLines)
            {
                Model.StockTransferReceiptLine receiptLine = new Model.StockTransferReceiptLine();
                receiptLine.StockTransferReceiptId = line.StockTransferReceiptId;
                receiptLine.StockTransferReceiptLineId = line.StockTransferReceiptLineId;
                receiptLine.ProductId = line.ProductId;
                receiptLine.BaseUnitOfMeasureId = line.BaseUnitOfMeasureId;
                receiptLine.DocUnitOfMeasureId = line.DocUnitOfMeasureId;
                receiptLine.Quantity = line.Quantity;
                receiptLine.UnitCost = line.UnitCost;
                receiptLine.CreationDate = line.CreationDate;
                receiptLine.CreatedUserId = line.CreatedUserId;
                receiptLine.ModifiedUserId = line.ModifiedUserId;
                dataItem.StockTransferReceiptLines.Add(receiptLine);
            }

            await _stockTransferReceiptsRepository.SaveAsync(dataItem);
        }

        public async Task CancelAsync(int stockTransferReceiptId, int modifiedUserId)
        {
            await _stockTransferReceiptsRepository.CancelAsync(stockTransferReceiptId, modifiedUserId);
        }

        public async Task SubmitAsync(int stockTransferReceiptId, int modifiedUserId)
        {
            var generalLedgerLines = new List<Model.GeneralLedgerLine>();

            Model.StockTransferReceipt stockTransferReceipt = await _stockTransferReceiptsRepository.FindByIdAsync(stockTransferReceiptId);

            if (stockTransferReceipt.StatusEnum == (byte)StockTransferReceipt.Status.Submitted)
                return;

            if (stockTransferReceipt.StockTransferId.HasValue)
            {
                // General Inventory

                // Transfer Cost


            }

            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            if (generalLedgerLines.Count > 0)
            {
                generalLedgerLines.ForEach(li =>
                {
                    li.CompanyId = stockTransferReceipt.CompanyId;
                    li.DepartmentId = stockTransferReceipt.DepartmentId;
                    li.CreationDate = DateTime.Now;
                    li.Date = stockTransferReceipt.DocDate;
                    li.ModifiedUserId = modifiedUserId;
                    li.CurrencyId = 79; // LKR
                    li.LinkTxnId = stockTransferReceipt.StockTransferReceiptId;
                    li.LinkTxnDocNumber = stockTransferReceipt.DocNumber;
                    li.LinkTxnDocType = (byte)Module.DocumentType.StockTransferReceipt;
                    li.LinkSourceDocType = (byte)Module.DocumentType.StockTake;
                    li.OriginalAmountInDocCurrency = li.OriginalAmount;
                    li.BalanceAmount = li.OriginalAmount;
                    li.Notes = stockTransferReceipt.Remarks;
                });

                decimal creditTotal = Math.Round(generalLedgerLines.Where(li => li.IsCr).Sum(li => li.OriginalAmount), 2);
                decimal debitTotal = Math.Round(generalLedgerLines.Where(li => !li.IsCr).Sum(li => li.OriginalAmount), 2);

                if (creditTotal != debitTotal)
                    throw new Exception("Unbalanced Ledger.");
            }

            stockTransferReceipt.ModifiedUserId = modifiedUserId;

            await _stockTransferReceiptsRepository.SubmitAsync(stockTransferReceipt);

            transactionScope.Complete();
        }
    }
}
