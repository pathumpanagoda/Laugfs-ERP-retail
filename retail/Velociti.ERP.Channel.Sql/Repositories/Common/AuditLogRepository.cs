using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;

namespace Retail.ERP.Channel.Sql.Repositories.Common
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly MarangoniERPContext _context;

        public AuditLogRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task SaveAsync(string docNumber
            , Domain.Entities.Administration.Module.DocumentType documentType
            , string description
            , int companyId
            , int userId
            , string additionalData = null)
        {
            var auditLog = new AuditLog
            {
                CompanyId = companyId,
                EventDocNumber = docNumber,
                EventDocTypeEnum = (byte)documentType,
                EventDescription = description,
                AdditionalData = additionalData,
                CreatedUserId = userId,
                CreationDate = DateTime.Now
            };

            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();
        }

        public async Task SaveAsync(string docNumber
            , string description
            , int companyId
            , int userId
            , string additionalData = null)
        {
            var auditLog = new AuditLog
            {
                CompanyId = companyId,
                EventDocNumber = docNumber,
                EventDescription = description,
                AdditionalData = additionalData,
                CreatedUserId = userId,
                CreationDate = DateTime.Now
            };

            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();
        }
    }
}
