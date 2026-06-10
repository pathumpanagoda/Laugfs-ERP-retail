using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Procurement;

using Retail.ERP.Domain.Services.Procurement;

namespace Retail.ERP.Channel.Sql.Services.Procurement
{
    public class ServiceInvoiceService : IServiceInvoiceService
    {
        private readonly IServiceInvoiceRepository _serviceInvoiceRepository;
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IMapper _mapper;

        public ServiceInvoiceService(IServiceInvoiceRepository serviceInvoiceRepository
                                    , IPurchaseOrderRepository purchaseOrderRepository  
                                    , IMapper mapper)
        {
            _serviceInvoiceRepository = serviceInvoiceRepository;
            _purchaseOrderRepository = purchaseOrderRepository;
            _mapper = mapper;
        }

        public async Task<ServiceInvoice> GetByIdAsync(int serviceInvoiceId)
        {
            return _mapper.Map<ServiceInvoice>(await _serviceInvoiceRepository.GetByIdAsync(serviceInvoiceId));
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int companyId)
        {
            return await _serviceInvoiceRepository.GetShortListAsync(companyId);
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int companyId, int supplierId)
        {
            return await _serviceInvoiceRepository.GetShortListAsync(companyId, supplierId);
        }


        public async Task<IEnumerable<ServiceInvoice>> GetAllAsync(int companyId, DateTime startDate, DateTime endDate)
        {
            var serviceInvoices = _mapper.Map<IEnumerable<ServiceInvoice>>(await _serviceInvoiceRepository.GetAllAsync(companyId, startDate, endDate));

            IEnumerable<int?> txnIds = serviceInvoices.Select(si => (int?)si.ServiceInvoiceId);
            return serviceInvoices;
        }

        public async Task SubmitAsync(ServiceInvoice serviceInvoice)
        {
            int baseCurrencyId = 79;
            var generalLedgerLines = new List<Model.GeneralLedgerLine>();
            var assetRegistries = new List<Model.FixedAssetRegistry>();
            Model.AccountMappingLine accountMappingLine;
            Model.ServiceInvoice serviceInvoiceInDb = await _serviceInvoiceRepository.GetByIdAsync(serviceInvoice.ServiceInvoiceId);

            if (serviceInvoiceInDb.ServiceOrderId.HasValue)
            {

                
            }

            generalLedgerLines.ForEach(li =>
            {
                li.CompanyId = serviceInvoiceInDb.CompanyId;
                li.CreationDate = DateTime.Now;
                li.EmployeeId = serviceInvoiceInDb.EmployeeId;
                li.Date = serviceInvoiceInDb.DocDate;
                li.ModifiedUserId = serviceInvoice.ModifiedUserId;
                li.SupplierId = serviceInvoiceInDb.SupplierId;
                li.LinkTxnId = serviceInvoiceInDb.ServiceInvoiceId;
                li.LinkTxnDocNumber = serviceInvoiceInDb.DocNumber;
                li.LinkTxnDocType = (byte)Module.DocumentType.ServiceInvoice;
                li.LinkSourceDocType = (byte)Module.DocumentType.ServiceOrder;
                li.LinkSourceId = serviceInvoiceInDb.ServiceOrderId;
                li.CurrencyId = serviceInvoiceInDb.CurrencyId;
                li.ExchangeRate = serviceInvoiceInDb.ExchangeRate;
                li.OriginalAmountInDocCurrency = li.OriginalAmount;
                li.OriginalAmount = serviceInvoiceInDb.CurrencyId != baseCurrencyId ? (li.OriginalAmount * (serviceInvoiceInDb.ExchangeRate ?? 0)) : li.OriginalAmount;
                li.BalanceAmount = li.OriginalAmount;
                li.Notes = serviceInvoiceInDb.Remarks;
            });

            decimal creditTotal = Math.Round(generalLedgerLines.Where(li => li.IsCr).Sum(li => li.OriginalAmount), 2);
            decimal debitTotal = Math.Round(generalLedgerLines.Where(li => !li.IsCr).Sum(li => li.OriginalAmount), 2);

            if (creditTotal != debitTotal)
                throw new Exception("Unbalanced Ledger.");

            using var transcationScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            serviceInvoiceInDb.StatusEnum = (byte)ServiceInvoice.Status.Submitted;
            serviceInvoiceInDb.SubmittedDate = DateTime.Now;
            serviceInvoiceInDb.ModifiedUserId = serviceInvoice.ModifiedUserId;

            await _serviceInvoiceRepository.SubmitAsync(serviceInvoiceInDb);

            transcationScope.Complete();
        }

        public async Task CancelAsync(ServiceInvoice serviceInvoice)
        {
            await _serviceInvoiceRepository.CancelAsync(serviceInvoice.ServiceInvoiceId, serviceInvoice.ModifiedUserId.Value);
        }

        public async Task SaveAsync(ServiceInvoice serviceInvoice)
        {
            await _serviceInvoiceRepository.SaveAsync(_mapper.Map<Model.ServiceInvoice>(serviceInvoice));
        }

        public async Task ReverseAsync(ServiceInvoice serviceInvoice)
        {
            var generalLedgerLines = new List<Model.GeneralLedgerLine>();
            var oldGeneralLedgerLines = new List<Model.GeneralLedgerLine>();  
            var newGeneralLedgerLines = new List<Model.GeneralLedgerLine>();
            var generalLedgerLine = new Model.GeneralLedgerLine();
            var oldGeneralLedgerLine = new Model.GeneralLedgerLine();  
            Model.ServiceInvoice serviceInvoiceInDb = await _serviceInvoiceRepository.GetByIdAsync(serviceInvoice.ServiceInvoiceId);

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
                    generalLedgerLine.CompanyId = serviceInvoiceInDb.CompanyId;
                    generalLedgerLine.CreationDate = DateTime.Now;
                    generalLedgerLine.EmployeeId = serviceInvoiceInDb.EmployeeId;
                    generalLedgerLine.Date = serviceInvoiceInDb.DocDate;
                    generalLedgerLine.ModifiedUserId = serviceInvoice.ModifiedUserId;
                    generalLedgerLine.SupplierId = serviceInvoiceInDb.SupplierId;
                    generalLedgerLine.LinkTxnId = serviceInvoiceInDb.ServiceInvoiceId;
                    generalLedgerLine.LinkTxnDocNumber = serviceInvoiceInDb.DocNumber;
                    generalLedgerLine.LinkTxnDocType = (byte)Module.DocumentType.ServiceInvoiceReversal;
                    generalLedgerLine.LinkSourceDocType = (byte)Module.DocumentType.ServiceOrder;
                    generalLedgerLine.LinkSourceId = serviceInvoiceInDb.ServiceOrderId;
                    generalLedgerLine.CurrencyId = serviceInvoiceInDb.CurrencyId;
                    generalLedgerLine.ExchangeRate = serviceInvoiceInDb.ExchangeRate;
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

                await _serviceInvoiceRepository.ReverseAsync(serviceInvoice.ServiceInvoiceId, serviceInvoice.ModifiedUserId);

                transcationScope.Complete();
            }
        }
    }
}
