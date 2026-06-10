using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Common
{
    public interface IDocumentUploadRepository
    {
        Task<IEnumerable<TransactionDocument>> FindByTransactionIdAsync(int transactionId, int companyId, int documentTypeEnum);
        Task<int> SaveAsync(List<TransactionDocument> transactionDocumnts,int companyId, int userId);
        Task<int>  DeleteAsync(int typeEnum, int companyId, int transactionId, string fileName ,int userId,string timestamp);
        Task DeleteAsync(int id);
    }
}
