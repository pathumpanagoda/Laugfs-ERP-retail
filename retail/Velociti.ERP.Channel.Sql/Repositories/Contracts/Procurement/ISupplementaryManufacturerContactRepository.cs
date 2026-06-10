using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement
{
    public interface ISupplementaryManufacturerContactRepository
    {
        Task<IEnumerable<SupplementaryManufacturerContact>> GetBySupplementaryManufacturerIdAsync(int supplementaryManufacturerId);
        Task SaveAsync(SupplementaryManufacturerContact supplementaryManufacturerContact);
        Task<SupplementaryManufacturerContact> FindAsync(int supplementaryManufacturerId, int contactId);
        Task ToggleActivationAsync(int supplementaryManufacturerId, int contactId, int modifiedUserId);
    }
}
