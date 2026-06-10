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
using Retail.ERP.Domain.Services.Procurement;

namespace Retail.ERP.Channel.Sql.Services.Procurement
{
    public class OutboundLoanService : IOutboundLoanService
    {
        private readonly IMapper mapper;
        private readonly IOutboundLoanRepository outBoundLoanRepository;
        private readonly IDocCodeConfigRepository docCodeConfigRepository;
        private readonly IOutboundLoanLineRepository outBoundLoanLineRepository;

        public OutboundLoanService(IMapper mapper, IOutboundLoanRepository outBoundLoanRepository, IDocCodeConfigRepository docCodeConfigRepository, IOutboundLoanLineRepository outBoundLoanLineRepository)
        {
            this.mapper = mapper;
            this.outBoundLoanRepository = outBoundLoanRepository;
            this.docCodeConfigRepository = docCodeConfigRepository;
            this.outBoundLoanLineRepository = outBoundLoanLineRepository;
        }

        public async Task CancelAsync(LoanOrder loanOrder)
        {
            loanOrder.StatusEnum = (byte)LoanOrder.Status.Cancelled;
            loanOrder.ExpiryDate = DateTime.Now;

            Model.LoanOrder mappedLoanOrder = this.mapper.Map<Model.LoanOrder>(loanOrder);
            await this.outBoundLoanRepository.CancelAsync(mappedLoanOrder);

        }

        public async Task CompleteAsync(LoanOrder loanOrder)
        {
            loanOrder.StatusEnum = (byte)LoanOrder.Status.Completed;

            Model.LoanOrder mappedLoanOrder = this.mapper.Map<Model.LoanOrder>(loanOrder);
            await this.outBoundLoanRepository.CompleteAsync(mappedLoanOrder);
        }

        public async Task<int> ConvertToShipmentDispatchAsync(LoanOrder loanOrder)
        {
            return await this.outBoundLoanRepository.ConvertToShipmentDispatchAsync(this.mapper.Map<Model.LoanOrder>(loanOrder));
        }

        public async Task<IEnumerable<LoanOrder>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate,int typeEnum)
        {
            IEnumerable<LoanOrder> mappedLoanOrder = this.mapper.Map<IEnumerable<LoanOrder>>(await this.outBoundLoanRepository.GetAllAsync(companyId, userId, startDate, endDate, typeEnum));
            return mappedLoanOrder;
        }

        public async Task<LoanOrder> GetByIdAsync(int loanOrderId)
        {
            LoanOrder exchangeOrder = this.mapper.Map<LoanOrder>(await outBoundLoanRepository.GetByIdAsync(loanOrderId));
            return exchangeOrder;
        }

        public async Task ReverseAsync(LoanOrder loanOrder)
        {
            Model.LoanOrder mappedLoanOrder = this.mapper.Map<Model.LoanOrder>(loanOrder);
            await this.outBoundLoanRepository.ReverseAsync(mappedLoanOrder);
        }

        public async Task SaveAsync(LoanOrder loanOrder)
        {

            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            Model.LoanOrder mappedLoanOrder = this.mapper.Map<Model.LoanOrder>(loanOrder);

            if (loanOrder.LoanOrderId == default)
            {
                mappedLoanOrder.DocNumber = await this.docCodeConfigRepository.GetNextSequenceNumberAsync(Module.DocumentType.OutboundLoanRequest, loanOrder.CompanyId.Value);
                mappedLoanOrder.StatusEnum = (byte)ExchangeOrder.Status.New;
                mappedLoanOrder.TypeEnum = (byte)Module.DocumentType.OutboundLoanRequest;

            }
            else
            {
                Model.LoanOrder exchangeOrderModel = await this.outBoundLoanRepository.GetByIdAsync(loanOrder.LoanOrderId);
                IEnumerable<int> currentLineIds = loanOrder.LoanOrderLines.Where(lo => lo.LoanOrderId != default).Select(lo => lo.LoanOrderLineId);

                IEnumerable<Model.LoanOrderLine> linesToRemove = exchangeOrderModel.LoanOrderLines.Where(ol => !currentLineIds.Contains(ol.LoanOrderLineId));
                IEnumerable<Model.LoanOrderLine> linesToAdd = mappedLoanOrder.LoanOrderLines.Where(ol => ol.LoanOrderLineId == default);
                if(linesToRemove.Count() != 0)
                     await this.outBoundLoanLineRepository.RemoveRangeAsync(linesToRemove.Select(eol => eol.LoanOrderLineId));

                await this.outBoundLoanLineRepository.AddRangeAsync(linesToAdd);

            }

            await this.outBoundLoanRepository.SaveAsync(mappedLoanOrder);

            transactionScope.Complete();
        }

        public async Task SubmitAsync(LoanOrder loanOrder)
        {
            loanOrder.StatusEnum = (byte)LoanOrder.Status.Submitted;
            loanOrder.SubmittedDate = DateTime.Now;

            await this.outBoundLoanRepository.SubmitAsync(this.mapper.Map<Model.LoanOrder>(loanOrder));
        }
    }
}
