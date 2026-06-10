using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Velociti.ERP.Channel.Sql.Model;

namespace Velociti.ERP.Channel.Sql.Repositories.Contracts.Administration
{
    public interface ITaxGroupRepository
    {
        Task<IEnumerable<TaxGroup>> GetAllAsync();
        Task<TaxGroup> FindByIdAsync(int id);
    }
}
