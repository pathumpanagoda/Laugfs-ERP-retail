using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Procurement;

namespace Retail.ERP.Domain.Services.Procurement
{
    public interface ISupplementaryManufacturerContactService
    {
        Task<IEnumerable<SupplementaryManufacturerContact>> GetBySupplementaryManufacturerIdAsync(int supplementaryManufacturerId);
        Task SaveAsync(SupplementaryManufacturerContact supplementaryManufacturerContact);
        Task ToggleActivationAsync(int supplementaryManufacturerId, int contactId, int userId);
    }
}
