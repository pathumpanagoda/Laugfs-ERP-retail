using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IQCParameterService  
    {
        Task<Qcparameter> FindByIdAsync(int parameterId);  
        Task<Response<IEnumerable<Qcparameter>>> GetAllAsync(int companyId);
        Task<IEnumerable<ShortList>> GetShortListAsync(int companyId);
        Task ToggleActivationAsync(int parameterId, int modifiedUserId);  
        Task SaveAsync(Qcparameter qcparameter);


    }
}
