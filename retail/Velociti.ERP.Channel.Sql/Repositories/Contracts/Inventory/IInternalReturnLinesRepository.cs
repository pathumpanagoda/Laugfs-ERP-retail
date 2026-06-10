using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IInternalReturnLinesRepository
    {
        Task<IEnumerable<InternalReturnLine>> GetAsync(int internalReturnId);  
        Task SaveAsync(InternalReturnLine internalReturnLine);    
        Task DeleteAsync(int id);
    }
}
