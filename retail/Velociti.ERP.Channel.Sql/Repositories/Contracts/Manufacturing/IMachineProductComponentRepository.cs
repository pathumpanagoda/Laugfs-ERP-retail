using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing
{
    public interface IMachineProductComponentRepository
    {
        Task<IEnumerable<MachineProductComponent>> GetAsync(int machineId);
        Task<IEnumerable<Domain.Entities.Manufacturing.MachineProductComponent>> GetWithStockAsync(int machineId);
    }
}
