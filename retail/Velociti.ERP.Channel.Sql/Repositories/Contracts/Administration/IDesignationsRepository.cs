using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Administration
{
    public interface IDesignationsRepository
    {
        Task<IEnumerable<Designation>> GetHierarchyAsync(int companyId);
        Task<IEnumerable<Designation>> GetActiveAllAsync(int companyId);
        Task<Designation> FindByCodeAsync(string code);
        Task SaveAsync(Designation designation);
        Task ToggleActivationAsync(int id);
    }
}
