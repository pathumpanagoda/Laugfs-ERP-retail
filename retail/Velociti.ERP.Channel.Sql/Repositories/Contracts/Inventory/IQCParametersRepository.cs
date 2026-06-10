using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IQCParametersRepository  
    {
        Task<IEnumerable<Qcparameter>> GetAllAsync(int companyId);
        Task<IEnumerable<Qcparameter>> GetActiveAllAsync(int companyId);
        Task<Qcparameter> FindByIdAsync(int id);
        Task ToggleActivationAsync(int parameterId, int modifiedUserId);
        Task SaveAsync(Qcparameter qcParameter);  
    }
}
