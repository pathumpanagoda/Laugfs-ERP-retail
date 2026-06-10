using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Procurement;
using Retail.ERP.Domain.Services.Inventory;
using Retail.ERP.Domain.Services.Procurement;

namespace Retail.ERP.Channel.Sql.Services.Procurement
{
    public class InboundLoanService : IInboundLoanService
    {
        private readonly IMapper mapper;
        private readonly IInboundLoanRepository inboundLoanRepository;
        private readonly IDocCodeConfigRepository docCodeConfigRepository;
        private readonly IInboundLoanLineRepository inboundLoanLineRepository;

        public InboundLoanService(IMapper mapper,IInboundLoanRepository inboundLoanRepository
            , IDocCodeConfigRepository docCodeConfigRepository
            , IInboundLoanLineRepository inboundLoanLineRepository)
        {
            this.mapper = mapper;
            this.inboundLoanRepository = inboundLoanRepository;
            this.docCodeConfigRepository = docCodeConfigRepository;
            this.inboundLoanLineRepository = inboundLoanLineRepository;

        }

        public async Task CancelAsync(LoanOrder loanOrder)
        {
            loanOrder.StatusEnum = (byte)LoanOrder.Status.Cancelled;
            loanOrder.ExpiryDate = DateTime.Now;

            Model.LoanOrder mappedLoanOrder = this.mapper.Map<Model.LoanOrder>(loanOrder);
            await this.inboundLoanRepository.CancelAsync(mappedLoanOrder);
        }

        public async Task CompleteAsync(LoanOrder loanOrder)
        {
            loanOrder.StatusEnum = (byte)LoanOrder.Status.Completed;
            
            Model.LoanOrder mappedLoanOrder = this.mapper.Map<Model.LoanOrder>(loanOrder);
            await this.inboundLoanRepository.CompleteAsync(mappedLoanOrder);
        }

        public async Task<int> ConvertToGRNAsync(LoanOrder loanOrder)
        {
           return await this.inboundLoanRepository.ConvertToGRNAsync(this.mapper.Map<Model.LoanOrder>(loanOrder));
        }

        public async Task<IEnumerable<LoanOrder>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate,int typeEnum)
        {
            IEnumerable<LoanOrder> mappedLoanOrder = this.mapper.Map<IEnumerable<LoanOrder>>(await this.inboundLoanRepository.GetAllAsync(companyId, userId, startDate, endDate, typeEnum));
            return mappedLoanOrder;
        }

        public async Task<LoanOrder> GetByIdAsync(int loanOrderId)
        {
            LoanOrder exchangeOrder = this.mapper.Map<LoanOrder>(await inboundLoanRepository.GetByIdAsync(loanOrderId));
            return exchangeOrder;
        }

        public async Task ReverseAsync(LoanOrder loanOrder)
        {
            await this.inboundLoanRepository.ReverseAsync(this.mapper.Map<Model.LoanOrder>(loanOrder));
        }

        public async Task SaveAsync(LoanOrder loanOrder)
        {

            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            Model.LoanOrder mappedLoanOrder = this.mapper.Map<Model.LoanOrder>(loanOrder);

            if (loanOrder.LoanOrderId == default)
            {
                mappedLoanOrder.DocNumber = await this.docCodeConfigRepository.GetNextSequenceNumberAsync(Module.DocumentType.InboundLoanRequest, loanOrder.CompanyId.Value);
                mappedLoanOrder.StatusEnum = (byte)ExchangeOrder.Status.New;
                mappedLoanOrder.TypeEnum = (byte)Module.DocumentType.InboundLoanRequest;
               
            }
            else
            {
                Model.LoanOrder exchangeOrderModel = await this.inboundLoanRepository.GetByIdAsync(loanOrder.LoanOrderId);
                IEnumerable<int> currentLineIds = loanOrder.LoanOrderLines.Where(lo => lo.LoanOrderId != default).Select(lo => lo.LoanOrderLineId);

                IEnumerable<Model.LoanOrderLine> linesToRemove = exchangeOrderModel.LoanOrderLines.Where(ol => !currentLineIds.Contains(ol.LoanOrderLineId));
                IEnumerable<Model.LoanOrderLine> linesToAdd = mappedLoanOrder.LoanOrderLines.Where(ol => ol.LoanOrderLineId == default);
                if(linesToRemove.Count() != 0)
                     await this.inboundLoanLineRepository.RemoveRangeAsync(linesToRemove.Select(eol => eol.LoanOrderLineId));

                await this.inboundLoanLineRepository.AddRangeAsync(linesToAdd);

            }

            await this.inboundLoanRepository.SaveAsync(mappedLoanOrder);

            transactionScope.Complete();
        }

        public async Task SubmitAsync(LoanOrder loanOrder)
        {
            loanOrder.StatusEnum = (byte)LoanOrder.Status.Submitted;
            loanOrder.SubmittedDate = DateTime.Now;

            await this.inboundLoanRepository.SubmitAsync(this.mapper.Map<Model.LoanOrder>(loanOrder));
        }
    }
}
