using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement
{
    public interface ISupplementaryManufacturerRepository
    {
        Task<IEnumerable<SupplementaryManufacturer>> GetAllAsync();
        Task<IEnumerable<SupplementaryManufacturer>> GetActiveAllAsync(int companyId);
        Task<IEnumerable<SupplementaryManufacturer>> GetAllAsync(int companyId);
        Task SaveAsync(SupplementaryManufacturer supplementaryManufacturer);
        Task ToggleActivationAsync(int supplementaryManufacturerId, int modifiedUserId);
    }
}
