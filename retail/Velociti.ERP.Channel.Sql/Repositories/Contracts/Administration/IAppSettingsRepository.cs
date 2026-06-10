using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Administration
{
    public interface IAppSettingsRepository
    {
        Task<bool> ValidateTouchScreenPINAsync(string pin, int companyId);
        Task<AppSetting> GetAllAsync(int companyId);
        Task SaveAsync(AppSetting appSetting, int userId);
    }
}
