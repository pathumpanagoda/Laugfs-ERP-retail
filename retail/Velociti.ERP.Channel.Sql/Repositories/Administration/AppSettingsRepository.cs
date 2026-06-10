using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;

namespace Retail.ERP.Channel.Sql.Repositories.Administration
{
    public class AppSettingsRepository : IAppSettingsRepository
    {
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly MarangoniERPContext _context;

        public AppSettingsRepository(IAuditLogRepository auditLogRepository, MarangoniERPContext context)
        {
            _auditLogRepository = auditLogRepository;
            _context = context;
        }

        public async Task<bool> ValidateTouchScreenPINAsync(string pin, int companyId)
        {
            var record = await _context.AppSettings.SingleAsync(p => p.CompanyId == companyId);

            return record.TouchScreenPin.Equals(pin);
        }

        public async Task<AppSetting> GetAllAsync(int companyId)
        {
            return await _context.AppSettings.SingleAsync(p => p.CompanyId == companyId);
        }

        public async Task SaveAsync(AppSetting appSetting, int userId)
        {
            _context.AppSettings.Attach(appSetting);
            _context.Entry(appSetting).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync("AppSetting"
                       , Domain.Entities.Common.AuditLog.UPDATE
                       , appSetting.CompanyId.Value
                       , userId);
        }
    }
}
