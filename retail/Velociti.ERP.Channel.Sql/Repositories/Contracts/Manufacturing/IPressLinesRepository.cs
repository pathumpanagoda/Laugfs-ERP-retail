using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing
{
    public interface IPressLinesRepository
    {
        Task<IEnumerable<PressLine>> GetAllAsync(int companyId);
        Task<IEnumerable<PressLine>> GetActiveAllAsync(int companyId);
        Task<PressLine> FindByIdAsync(int id);
    }
}
