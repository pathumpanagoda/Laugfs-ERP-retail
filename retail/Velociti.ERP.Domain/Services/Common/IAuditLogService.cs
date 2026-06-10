using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Retail.ERP.Domain.Services.Common
{
    public interface IAuditLogService
    {
        Task SaveAsync(string docNumber
            , Entities.Administration.Module.DocumentType documentType
            , string description
            , int companyId
            , int userId);
    }
}
