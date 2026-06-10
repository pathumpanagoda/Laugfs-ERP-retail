using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Domain.Services.Common;

namespace Retail.ERP.Channel.Sql.Services.Common
{
    public class AuditLogService : IAuditLogService
    {
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IMapper _mapper;

        public AuditLogService(IAuditLogRepository repository, IMapper mapper)
        {
            _auditLogRepository = repository;
            _mapper = mapper;
        }

        public async Task SaveAsync(string docNumber
            , Domain.Entities.Administration.Module.DocumentType documentType
            , string description
            , int companyId
            , int userId)
        {
            await _auditLogRepository.SaveAsync(docNumber
                , documentType
                , description
                , companyId
                , userId);
        }
    }
}
