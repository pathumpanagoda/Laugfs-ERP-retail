using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Procurement;

namespace Retail.ERP.Domain.Services.Procurement
{
    public interface ISupplementaryManufacturerService
    {
        Task<IEnumerable<SupplementaryManufacturer>> GetActiveAllAsync(int companyId);
        Task<IEnumerable<ShortList>> GetShorListAsync(int companyId);
        Task SaveAsync(SupplementaryManufacturer supplementaryManufacturer);
        Task ToggleActivationAsync(int supplementaryManufacturerId, int modifiedUserId);
        Task<IEnumerable<SupplementaryManufacturer>> GetAllAsync(int companyId);
    }
}
