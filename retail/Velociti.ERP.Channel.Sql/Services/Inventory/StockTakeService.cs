using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class StockTakeService : IStockTakeService
    {
        private readonly IStockTakeRepository _stockTakeRepository;
        private readonly IMapper _mapper;

        public StockTakeService(IStockTakeRepository stockTakeRepository
                               , IMapper mapper)
        {
            _stockTakeRepository = stockTakeRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<StockTake>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            return await _stockTakeRepository.GetAllAsync(companyId, userId, startDate, endDate);
        }

        public async Task SaveAsync(int companyId, int warehouseId, int modifiedUserId)
        {
            await _stockTakeRepository.SaveAsync(companyId, warehouseId, modifiedUserId);
        }
        public async Task CancelAsync(int stockTakeId, int modifiedUserId)
        {
            await _stockTakeRepository.CancelAsync(stockTakeId, modifiedUserId);
        }

        public async Task SubmitAsync(int stockTakeId, int modifiedUserId)
        {
            var generalLedgerLines = new List<Model.GeneralLedgerLine>();

            Model.StockTake stockTake = await _stockTakeRepository.GetByIdWithLinesAsync(stockTakeId);

            if (stockTake.StatusEnum == (byte)StockTake.Status.Submitted)
                return;


            // Inventory Adjustment

        

            // General Inventory


            generalLedgerLines.ForEach(li =>
            {
                li.CompanyId = stockTake.CompanyId;
                li.CreationDate = DateTime.Now;
                li.Date = stockTake.DocDate;
                li.ModifiedUserId = modifiedUserId;
                li.CurrencyId = 79; // LKR
                li.LinkTxnId = stockTake.StockTakeId;
                li.LinkTxnDocNumber = stockTake.DocNumber;
                li.LinkTxnDocType = (byte)Module.DocumentType.StockTake;
                li.LinkSourceDocType = (byte)Module.DocumentType.StockTake;
                li.OriginalAmountInDocCurrency = li.OriginalAmount;
                li.BalanceAmount = li.OriginalAmount;
            });

            using var transactionScope = new TransactionScope(
                            TransactionScopeOption.Required,
                            new TransactionOptions { IsolationLevel = IsolationLevel.ReadUncommitted, Timeout = new TimeSpan(0, 30, 0) },
                            TransactionScopeAsyncFlowOption.Enabled);
            //using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            if (generalLedgerLines.Count > 0)
            {
                //decimal creditTotal = Math.Round(generalLedgerLines.Where(li => li.IsCr).Sum(li => li.OriginalAmount), 2);
                //decimal debitTotal = Math.Round(generalLedgerLines.Where(li => !li.IsCr).Sum(li => li.OriginalAmount), 2);

                //if (creditTotal != debitTotal)
                //    throw new Exception("Unbalanced Ledger.");

            }

            stockTake.ModifiedUserId = modifiedUserId;

            await _stockTakeRepository.SubmitAsync(stockTake);

            transactionScope.Complete();
        }

        private IEnumerable<Model.GeneralLedgerLine> GetProductCategoryLedgerLines(IEnumerable<Model.StockTakeLine> stockTakeLines, Model.AccountMappingLine accountMappingLine)
        {
            var productCategoryLedgerLines = new List<Model.GeneralLedgerLine>();
            var isInventoryAdjustment = false;
            var isCr = false;
            foreach (Model.StockTakeLine stockTakeLine in stockTakeLines)
            {
                decimal originalAmount = 0;
                if (stockTakeLine.PhysicalQuantity < 0)
                {
                    originalAmount = (stockTakeLine.PhysicalQuantity ?? 0) * (stockTakeLine.UnitCost ?? 0) * -1;

                    if (isInventoryAdjustment)
                        isCr = false;
                    else
                        isCr = true;
                }
                else
                {
                    originalAmount = (stockTakeLine.PhysicalQuantity ?? 0) * (stockTakeLine.UnitCost ?? 0);

                    if (isInventoryAdjustment)
                        isCr = true;
                    else
                        isCr = false;
                }

                if (originalAmount != 0)
                {


                    
                }
            }

            return productCategoryLedgerLines;
        }

        public async Task SendForApprovalAsync(int stockTakeId, int companyId, int userId)
        {
            await _stockTakeRepository.SendForApprovalAsync(stockTakeId, companyId, userId);
        }

        public async Task<IEnumerable<StockTake>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            return await _stockTakeRepository.GetForApprovalAsync(companyId, userId, startDate, endDate);
        }

        public async Task UpdateWorkFlowStatusAsync(StockTake stockTake)
        {
            await _stockTakeRepository.UpdateWorkFlowStatusAsync(stockTake.StockTakeId
                , stockTake.TxnWorkFlowId.Value
                , stockTake.TxnWorkFlowLineId.Value
                , (Domain.Entities.Common.TxnWorkFlow.Status)stockTake.StatusEnum
                , stockTake.ModifiedUserId.Value);
        }
    }
}
