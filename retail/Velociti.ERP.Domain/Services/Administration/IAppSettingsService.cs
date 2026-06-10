using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Administration;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface IAppSettingsService
    {
        Task<bool> ValidateTouchScreenPINAsync(string pin, int companyId);
        Task<AppSetting> GetAllAsync(int companyId);
        Task SaveAsync(AppSetting appSetting);
    }
}
