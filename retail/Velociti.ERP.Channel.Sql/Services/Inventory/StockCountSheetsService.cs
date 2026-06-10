using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Services.Inventory;
using static Retail.ERP.Domain.Entities.Administration.Module;

namespace Retail.ERP.Channel.Sql.Services.Inventory
{
    public class StockCountSheetsService : IStockCountSheetsService
    {
        private readonly IStockCountSheetsRepository _stockCountSheetsRepository;
        private readonly IWarehouseProductsRepository _warehouseProductsRepository;
        private readonly IProductRepository _productRepository;
        private readonly IProductUnitOfMeasuresRepository _productUnitOfMeasuresRepository;
        private readonly IMapper _mapper;

        public StockCountSheetsService(IStockCountSheetsRepository repository
            , IWarehouseProductsRepository warehouseProductsRepository
            , IProductRepository productRepository
            , IProductUnitOfMeasuresRepository productUnitOfMeasuresRepository
            , IMapper mapper)
        {
            _stockCountSheetsRepository = repository;
            _warehouseProductsRepository = warehouseProductsRepository;
            _productRepository = productRepository;
            _productUnitOfMeasuresRepository = productUnitOfMeasuresRepository;
            _mapper = mapper;
        }

        public async Task<StockCountSheet> FindByIdAsync(int id)
        {
            var item = await _stockCountSheetsRepository.FindByIdAsync(id);

            return _mapper.Map<StockCountSheet>(item);
        }

        public async Task<IEnumerable<StockCountSheet>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            var items = await _stockCountSheetsRepository.GetAllAsync(companyId, userId, startDate, endDate);
            var dataItems = _mapper.Map<IEnumerable<StockCountSheet>>(items);

            return dataItems;

        }

        public async Task SaveAsync(StockCountSheet stockCountSheet)
        {
            await _stockCountSheetsRepository.SaveAsync(_mapper.Map<Model.StockCountSheet>(stockCountSheet));
        }

        public async Task SubmitAsync(int stockCountSheetId, int modifiedUserId)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            int baseCurrencyId = 79; // LKR
            var generalLedgerLines = new List<Model.GeneralLedgerLine>();
            Model.AccountMappingLine accountMappingLine;
            Model.StockCountSheet stockCountSheet = await _stockCountSheetsRepository.FindByIdAsync(stockCountSheetId);
            DateTime? dueDate = null;
            var productWiseOriginalAmount = new List<KeyValuePair<int, decimal>>();
            
            if (stockCountSheet.Customer?.CreditPeriod?.IntegerData != null)
                dueDate = stockCountSheet.DocDate.AddDays(stockCountSheet.Customer.CreditPeriod.IntegerData.Value);
            
            IEnumerable<Model.WarehouseProduct> warehouseProducts = await _warehouseProductsRepository.GetByProductIdsAndWarehouseIdAndDateAsync(stockCountSheet.StockCountSheetLines.Select(il => il.ProductId)
                                                                                                                                        , stockCountSheet.WarehouseId);            
            foreach (Model.StockCountSheetLine stockCountSheetLine in stockCountSheet.StockCountSheetLines)
            {
                var secondaryUOM = await _productUnitOfMeasuresRepository.GetProductSecondaryUnitOfMeasure(stockCountSheetLine.ProductId);

                decimal conversionValue = 1;
                if(secondaryUOM != null && stockCountSheetLine.DocUnitOfMeasureId == secondaryUOM.UnitOfMeasureId)
                {
                    conversionValue = secondaryUOM.Conversion.Value;
                }
                var varianceQty = stockCountSheetLine.VarianceQuantity * conversionValue;
                var warehouseProductList = warehouseProducts.Where(wp => wp.ProductId == stockCountSheetLine.ProductId).ToList();
                decimal originalAmount = 0;
                foreach (var productW in warehouseProductList)
                {
                    if(varianceQty >= productW.OnHandQuantity)
                    {
                        originalAmount += ((productW.OnHandQuantity ?? 0) * (productW.UnitCost ?? 0));
                    }
                    else if( varianceQty > 0)
                    {
                        originalAmount += (varianceQty ?? 0) * (productW.UnitCost ?? 0);
                    }

                    varianceQty -= (int)productW.OnHandQuantity;
                }
                productWiseOriginalAmount.Add(new KeyValuePair<int, decimal>(stockCountSheetLine.ProductId, originalAmount));
            }
            
            
            
            
            
            decimal creditTotal = Math.Round(generalLedgerLines.Where(li => li.IsCr).Sum(li => li.OriginalAmount), 2);
            decimal debitTotal = Math.Round(generalLedgerLines.Where(li => !li.IsCr).Sum(li => li.OriginalAmount), 2);
            
            if (creditTotal != debitTotal)
                throw new Exception("Unbalanced Ledger.");
            
            generalLedgerLines.ForEach(li =>
            {
                li.CompanyId = stockCountSheet.CompanyId;
                li.DepartmentId = stockCountSheet.DepartmentId;
                li.CreationDate = DateTime.Now;
                //li.EmployeeId = stockCountSheet.SalesRepEmployeeId;
                li.Date = stockCountSheet.DocDate;
                li.ModifiedUserId = modifiedUserId;
                li.CustomerId = stockCountSheet.CustomerId;
                li.LinkTxnId = stockCountSheet.StockCountSheetId;
                li.LinkTxnDocNumber = stockCountSheet.StockCountSheetCode;
                li.LinkTxnDocType = (byte)DocumentType.StockCountSheet;
                li.LinkSourceId = stockCountSheet.StockCountSheetId;
                li.LinkSourceDocType = (byte)DocumentType.StockCountSheet;
                li.CurrencyId = baseCurrencyId;
                li.ExchangeRate = 1;
                li.OriginalAmountInDocCurrency = li.OriginalAmount;
                li.OriginalAmount = li.OriginalAmount;
                        });
           
            
            
            await _stockCountSheetsRepository.SubmitAsync(stockCountSheetId, modifiedUserId);
            
            transactionScope.Complete();
            
        }

        public async Task<int> ConvertToSalesInvoiceAsync(int stockCountSheetId, int modifiedUserId)
        {
            return await _stockCountSheetsRepository.ConvertToSalesInvoiceAsync(stockCountSheetId, modifiedUserId);
        }

        public async Task ReverseAsync(StockCountSheet stockCountSheet)
        {
            var generalLedgerLines = new List<Model.GeneralLedgerLine>();
            var oldGeneralLedgerLines = new List<Model.GeneralLedgerLine>();
            var newGeneralLedgerLines = new List<Model.GeneralLedgerLine>();
            var generalLedgerLine = new Model.GeneralLedgerLine();
            var oldGeneralLedgerLine = new Model.GeneralLedgerLine();

            Model.StockCountSheet stockCountSheetInDb = await _stockCountSheetsRepository.FindByIdAsync(stockCountSheet.StockCountSheetId);

            if (generalLedgerLine != null)
                throw new Exception("Payments Already Processed");

            if (generalLedgerLines.Count() > 0)
            {
                generalLedgerLines.ForEach(li =>
                {
                    oldGeneralLedgerLine = new Model.GeneralLedgerLine();
                    oldGeneralLedgerLine = li;
                    oldGeneralLedgerLine.BalanceAmount = 0;
                    oldGeneralLedgerLines.Add(oldGeneralLedgerLine);

                    generalLedgerLine = new Model.GeneralLedgerLine();
                    generalLedgerLine.CompanyId = stockCountSheetInDb.CompanyId;
                    generalLedgerLine.CreationDate = DateTime.Now;
                    generalLedgerLine.DepartmentId = li.DepartmentId;
                    generalLedgerLine.Date = stockCountSheetInDb.DocDate;
                    generalLedgerLine.ModifiedUserId = stockCountSheetInDb.ModifiedUserId;
                    generalLedgerLine.CustomerId = stockCountSheetInDb.CustomerId;
                    generalLedgerLine.LinkTxnId = stockCountSheetInDb.StockCountSheetId;
                    generalLedgerLine.LinkTxnDocNumber = stockCountSheetInDb.StockCountSheetCode;
                    generalLedgerLine.LinkTxnDocType = (byte)DocumentType.SalesInvoiceReversal;
                    generalLedgerLine.LinkSourceDocType = (byte)DocumentType.SalesInvoice;
                    generalLedgerLine.LinkSourceId = stockCountSheetInDb.StockCountSheetId;
                    generalLedgerLine.CurrencyId = stockCountSheetInDb.Customer.BillingCurrencyId;
                    generalLedgerLine.OriginalAmountInDocCurrency = li.OriginalAmountInDocCurrency;
                    generalLedgerLine.OriginalAmount = li.OriginalAmount;
                    generalLedgerLine.BalanceAmount = li.OriginalAmount;
                    generalLedgerLine.ChartOfAccountId = li.ChartOfAccountId;
                    generalLedgerLine.IsCr = li.IsCr == false ? true : false;
                    generalLedgerLine.TypeEnum = li.TypeEnum;
                    newGeneralLedgerLines.Add(generalLedgerLine);
                });

                decimal creditTotal = Math.Round(newGeneralLedgerLines.Where(li => li.IsCr).Sum(li => li.OriginalAmount), 2);
                decimal debitTotal = Math.Round(newGeneralLedgerLines.Where(li => !li.IsCr).Sum(li => li.OriginalAmount), 2);

                if (creditTotal != debitTotal)
                    throw new Exception("Unbalanced Ledger.");

                using var transcationScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

                await _stockCountSheetsRepository.ReverseAsync(stockCountSheet.StockCountSheetId, stockCountSheet.ModifiedUserId ?? 0);
            }
        }
    }
}
