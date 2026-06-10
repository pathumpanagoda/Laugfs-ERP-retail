using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Domain.Entities.Procurement;

namespace Retail.ERP.Domain.Services.Procurement
{
    public interface ISupplierContactService  
    {
        Task<IEnumerable<SupplierContact>> GetBySupplierIdAsync(int supplierId);    
        Task SaveAsync(SupplierContact supplierContact);  
        Task ToggleActivationAsync(int supplierId, int contactId, int userId);  
    }
}
