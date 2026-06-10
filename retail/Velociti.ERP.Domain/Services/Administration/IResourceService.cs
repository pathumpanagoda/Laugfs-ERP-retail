using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface IResourceService
    {
        Task<IEnumerable<ShortList>> GetShortListAsync(int moduleId);
        Task<IEnumerable<Permission>> GetForAssignAsync(int companyId, int moduleId, int roleId);
    }
}
