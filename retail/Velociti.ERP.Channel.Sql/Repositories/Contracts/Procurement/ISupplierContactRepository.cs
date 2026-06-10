using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;

namespace Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement
{
    public interface ISupplierContactRepository  
    {
        Task<IEnumerable<SupplierContact>> GetBySupplierIdAsync(int supplierId);  
        Task SaveAsync(SupplierContact supplierContact);
        Task<SupplierContact> FindAsync(int supplierId, int contactId);
        Task ToggleActivationAsync(int supplierId, int contactId, int modifiedUserId);
    }
}
