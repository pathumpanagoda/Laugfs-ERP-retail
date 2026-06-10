using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Procurement;

namespace Retail.ERP.Domain.Services.Procurement
{
    public interface IQuotationService
    {
        Task GenerateQuotationsAsync(List<Quotation> quotations);
        Task<IEnumerable<Quotation>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task<LoadResult> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate, DataSourceLoadOptionsBase loadOptions);
        Task CancelAsync(int quotationId, int modifiedUserId);
        Task SubmitAsync(int quotationId, int modifiedUserId);
        Task SaveAsync(Quotation quotation);
        Task CloneAsync(Quotation quotation);
        Task<Quotation> GetByIdAsync(int quotationId);
        Task<int> ConvertToPurchaseOrderAsync(Quotation quotation);
        Task ConfirmAsync(Quotation quotation);
        Task ReverseAsync(Quotation quotation);
        Task CompleteAsync(int quotationId, int modifiedUserId);
        Task SendForApprovalAsync(int quotationId, int companyId, int userId);
        Task<IEnumerable<Quotation>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate);
        Task UpdateWorkFlowStatusAsync(Quotation quotation);
    }
}
