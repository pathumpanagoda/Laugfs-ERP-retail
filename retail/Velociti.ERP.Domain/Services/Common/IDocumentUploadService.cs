using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Domain.Services.Common
{
    public interface IDocumentUploadService
    {
        Task<IEnumerable<TransactionDocuments>> GetAsync(int transactionId, int companyId, int documentTypeEnum);
        Task<TransactionDocumentVM> FindByTransactionIdAsync(int transactionId, int companyId,int documentTypeEnum);
        Task<int> SaveAsync(TransactionDocuments transactionDocumnts, int userId, int companyId);
        Task DeleteAsync(int typeEnum, int companyId, int transactionId, string fileName,int userId,string timestamp);
        Task DeleteAsync(int id);
    }
}
