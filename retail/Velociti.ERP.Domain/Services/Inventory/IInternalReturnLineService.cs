using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Inventory;

namespace Retail.ERP.Domain.Services.Inventory
{
    public interface IInternalReturnLineService  
    {
        Task<IEnumerable<InternalReturnLine>> GetAsync(int internalReturnId, int companyId);
        Task<InternalReturnLine> AddInternalReturnLineAsync(InternalReturnLine internalReturnLine);
    }
}
