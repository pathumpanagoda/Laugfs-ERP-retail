using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using static Retail.ERP.Domain.Entities.Common.SupportData;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Common
{
    public interface ISupportDataRepository
    {
        Task<SupportData> FindByIdAsync(int id);
        Task<IEnumerable<SupportData>> GetActiveAllByTypeAsync(TypeEnum typeEnum);
        Task<IEnumerable<SupportData>> GetActiveAllByTypeAsync(int companyId, TypeEnum typeEnum);
        Task<SupportData> FindByCodeAsync(int companyId, TypeEnum typeEnum, string code);
        Task SaveAsync(TypeEnum typeEnum, SupportData supportData);
        Task ToggleActivationAsync(int id, int loggedInUserId);
        Task<IEnumerable<SupportData>> GetActiveAllReasonsAsync(int companyId);
        Task<IEnumerable<SupportData>> GetActiveAllOverheadInformationsAsync(int companyId);  
        Task<IEnumerable<SupportData>> GetAllByTypeAsync(int companyId, TypeEnum typeEnum);
    }
}
