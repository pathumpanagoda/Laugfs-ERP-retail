using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Velociti.ERP.Domain.Entities.Common;

namespace Velociti.ERP.Domain.Services.Administration
{
    public interface ITaxGroupService
    {
        Task<IEnumerable<ShortList>> GetShortListAsync();
    }
}
