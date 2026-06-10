using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Common;

namespace Retail.ERP.Domain.Services.Administration
{
    public interface IDivisionService
    {
        Task<Response<IEnumerable<ShortList>>> GetShortListForAssignUserAsync(int userId, int departmentId);
        Task<Division> GetSingleDivisionAsync(int divisionId);
    }
}
