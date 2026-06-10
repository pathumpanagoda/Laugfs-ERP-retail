using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Manufacturing;

namespace Retail.ERP.Domain.Services.Manufacturing
{
    public interface IMachineProductComponentService
    {
        Task<IEnumerable<MachineProductComponent>> GetAsync(int machineId);
        Task<IEnumerable<MachineProductComponent>> GetWithStockAsync(int machineId);
    }
}
