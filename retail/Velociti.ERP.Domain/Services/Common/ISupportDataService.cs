using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Common;
using static Retail.ERP.Domain.Entities.Common.SupportData;

namespace Retail.ERP.Domain.Services.Common
{
    public interface ISupportDataService
    {
        Task<SupportData> FindByIdAsync(int supportDataId);  
        Task<Response<IEnumerable<ShortList>>> GetShortListAsync(TypeEnum typeEnum, int companyId, bool isAll = false);
        Task<Response<IEnumerable<SupportData>>> GetActiveAllByTypeAsync(int companyId, TypeEnum typeEnum);
        Task SaveAsync(TypeEnum typeEnum, SupportData supportData);  
        Task ToggleActivationAsync(int id, int loggedInUserId);
        Task<Response<IEnumerable<SupportData>>> GetActiveAllReasonsAsync(int companyId);
        Task<Response<IEnumerable<SupportData>>> GetAllByTypeAsync(int companyId, TypeEnum typeEnum);
        Task<IEnumerable<SupportData>> GetActiveAllOverheadInformationsAsync(int companyId);  
        Task<IEnumerable<SupportData>> GetChargeGroupsByChargeInformationAsync(int supportDataId);    
    }
}
