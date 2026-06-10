using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory
{
    public interface IQCParameterMappingsRepository
    {
        Task<IEnumerable<QcparameterMapping>> GetAllAsync(int companyId);
        Task<IEnumerable<QcparameterMapping>> GetActiveAllAsync(int companyId);
        Task<QcparameterMapping> FindAsync(int parameterId, int productId);
        Task<IEnumerable<QcparameterMapping>> GetActiveAllByProductAsync(int productId, int companyId);
        Task ToggleActivationAsync(int parameterId, int productId, int modifiedUserId);
        Task SaveAsync(QcparameterMapping qcParameterMapping);    
    }
}
