using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface IDesignationService
    {
        Task<Response<IEnumerable<Designation>>> GetHierarchyAsync(int companyId);
        Task<Response<IEnumerable<ShortList>>> GetShortListAsync(int companyId);
        Task SaveAsync(Designation designation);
        Task ToggleActivationAsync(int id);
    }
}
