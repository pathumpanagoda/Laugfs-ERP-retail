using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IQCParameterMappingService
    {
        Task<Response<IEnumerable<QcparameterMapping>>> GetAllAsync(int companyId);
        Task<Response<QcparameterMapping>> GetByParameterAndProductAsync(int parameterId, int productId);
        Task<IEnumerable<ShortList>> GetShortListByProductAsync(int productId, int companyId);
        Task ToggleActivationAsync(int parameterId, int productId, int modifiedUserId);
        Task SaveAsync(QcparameterMapping qcparameterMapping);  
    }
}
