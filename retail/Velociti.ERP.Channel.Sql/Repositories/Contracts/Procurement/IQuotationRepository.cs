using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement
{
    public interface IQuotationRepository
    {
        Task<Quotation> FindByIdAsync(int id);
        Task GenerateQuotationsAsync(List<Quotation> quotations);
        Task<IEnumerable<Domain.Entities.Procurement.Quotation>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task<LoadResult> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate, DataSourceLoadOptionsBase loadOptions);
        Task CancelAsync(int quotationId, int modifiedUserId);
        Task SubmitAsync(int quotationId, int modifiedUserId);
        Task ConvertAsync(int quotationId, int modifiedUserId);
        Task SaveAsync(Quotation quotation);
        Task CloneAsync(Quotation quotation);
        Task<Quotation> GetByIdAsync(int quotationId);
        Task<IEnumerable<Quotation>> GetByDocNumber(string docNumber);
        Task ConfirmAsync(int quotationId, int? modifiedUserId);
        Task ReverseAsync(int quotationId, int? modifiedUserId);
        Task CompleteAsync(int quotationId, int? modifiedUserId);
        Task SendForApprovalAsync(int quotationId, int companyId, int userId);
        Task<IEnumerable<Domain.Entities.Procurement.Quotation>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task UpdateWorkFlowStatusAsync(int id, int txnWorkFlowId, int txnWorkFlowLineId, Domain.Entities.Common.TxnWorkFlow.Status status, int userId);
    }
}
