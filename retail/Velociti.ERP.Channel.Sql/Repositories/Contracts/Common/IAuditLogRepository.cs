using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Common
{
    public interface IAuditLogRepository
    {
        Task SaveAsync(string docNumber
            , Domain.Entities.Administration.Module.DocumentType documentType
            , string description
            , int companyId
            , int userId
            , string additionalData = null);

        Task SaveAsync(string docNumber
            , string description
            , int companyId
            , int userId
            , string additionalData = null);
    }
}
