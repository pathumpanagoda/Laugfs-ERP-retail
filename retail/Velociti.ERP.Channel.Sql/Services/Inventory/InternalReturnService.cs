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
    public class InternalReturnService : IInternalReturnService
    {
        private readonly IInternalReturnRepository _internalReturnRepository;
        private readonly IInternalDispatchRepository _internalDispatchRepository;
        private readonly IMapper _mapper;


        public async Task<InternalReturn> FindByIdAsync(int id)
        {
            var item = await _internalReturnRepository.FindByIdAsync(id);
            var dataItem = _mapper.Map<InternalReturn>(item);

            return dataItem;
        }

        public async Task<IEnumerable<InternalReturn>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            return await _internalReturnRepository.GetAllAsync(companyId, userId, startDate, endDate);
        }

        public async Task SaveAsync(InternalReturn internalReturn)
        {
            Model.InternalReturn dataItem = _mapper.Map<Model.InternalReturn>(internalReturn);

            await _internalReturnRepository.SaveAsync(dataItem);
        }

        public async Task CancelAsync(int internalReturnId, int modifiedUserId)
        {
            await _internalReturnRepository.CancelAsync(internalReturnId, modifiedUserId);
        }

        public async Task SubmitAsync(int internalReturnId, int modifiedUserId)
        {
            var totalCostOfProducts = new Dictionary<int, decimal>();
            var generalLedgerLines = new List<Model.GeneralLedgerLine>();

            Model.InternalReturn internalReturn = await _internalReturnRepository.FindByIdAsync(internalReturnId);
            IEnumerable<Model.InternalReturnLine> internalReturnLines = internalReturn.InternalReturnLines;

            if (internalReturn.SubmittedDate.HasValue)
                throw new Exception("Already submitted");

            Model.InternalDispatch internalDispatch = await _internalDispatchRepository.GetByDocNumberWithLinesAsync(internalReturn.RefDocNumber, internalReturn.CompanyId.Value);
            IEnumerable<Model.InternalDispatchLine> internalDispatchLines = internalDispatch.InternalDispatchLines;

            if (internalDispatch != null)
            {
                IEnumerable<Model.Product> products = internalReturnLines.Select(li => li.Product).Distinct();

                foreach (Model.Product product in products)
                {
                    decimal totalCost = 0;
                    Model.InternalDispatchLine internalDispatchLine = internalDispatchLines.FirstOrDefault();

                    if (internalDispatchLine != null)
                    {
                        if (product.NatureEnum == (byte)Product.Nature.Serial || product.NatureEnum == (byte)Product.Nature.Batch)
                        {
                            foreach (Model.InternalDispatchLineDetail internalDispatchLineDetail in internalDispatchLine.InternalDispatchLineDetails)
                            {
                                if (product.NatureEnum == (byte)Product.Nature.Serial)
                                {
                                    Model.InternalReturnLine internalReturnLine = internalReturnLines.FirstOrDefault(rl => rl.ProductId == product.ProductId && rl.SerialNumber == internalDispatchLineDetail.SerialNumber);

                                    totalCost += (internalDispatchLineDetail.UnitCost ?? 0) * (internalReturnLine?.ReturnQuantity ?? 0);
                                }
                                else
                                {
                                    Model.InternalReturnLine internalReturnLine = internalReturnLines.FirstOrDefault(rl => rl.ProductId == product.ProductId && rl.BatchNumber == internalDispatchLineDetail.BatchNumber);

                                    totalCost += (internalDispatchLineDetail.UnitCost ?? 0) * (internalReturnLine?.ReturnQuantity ?? 0);
                                }
                            }
                        }
                        else
                        {
                            Model.InternalReturnLine internalReturnLine = internalReturnLines.FirstOrDefault(rl => rl.ProductId == product.ProductId);

                            totalCost += (internalDispatchLine?.UnitCost) ?? 0 * (internalReturnLine?.ReturnQuantity ?? 0);
                        }
                    }

                    totalCostOfProducts.Add(product.ProductId, totalCost);
                }

                if (internalDispatch.MaterialRequisitionNote.TypeEnum == (byte)MaterialRequisitionNote.Type.Production)
                {
                    // General Inventory

     

                    // Production Inventory
                    
                    // General Inventory
                    

                    // Inventory Consumption
                    
                }
            }

            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            if (generalLedgerLines.Count > 0)
            {
                generalLedgerLines.ForEach(li =>
                {
                    li.CompanyId = internalReturn.CompanyId;
                    li.CreationDate = DateTime.Now;
                    li.Date = internalReturn.DocDate;
                    li.ModifiedUserId = modifiedUserId;
                    li.CurrencyId = 79; // LKR
                    li.ExchangeRate = 1;
                    li.LinkTxnId = internalReturn.InternalReturnId;
                    li.LinkTxnDocNumber = internalReturn.DocNumber;
                    li.LinkTxnDocType = (byte)Module.DocumentType.InternalReturn;
                    li.LinkSourceDocType = (byte)Module.DocumentType.InternalReturn;
                    li.OriginalAmountInDocCurrency = li.OriginalAmount;
                    li.BalanceAmount = li.OriginalAmount;
                    li.Notes = internalReturn.Remarks;
                });

                decimal creditTotal = Math.Round(generalLedgerLines.Where(li => li.IsCr).Sum(li => li.OriginalAmount), 2);
                decimal debitTotal = Math.Round(generalLedgerLines.Where(li => !li.IsCr).Sum(li => li.OriginalAmount), 2);

                if (creditTotal != debitTotal)
                    throw new Exception("Unbalanced Ledger.");
            }

            internalReturn.ModifiedUserId = modifiedUserId;

            await _internalReturnRepository.SubmitAsync(internalReturn);

            transactionScope.Complete();
        }

        public async Task ReversedAsync(int internalReturnId, int modifiedUserId)
        {
            await _internalReturnRepository.ReverseAsync(internalReturnId, modifiedUserId);
        }
    }
}
