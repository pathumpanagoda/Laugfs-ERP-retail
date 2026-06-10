using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;

namespace Retail.ERP.Channel.Sql.Repositories.Procurement
{
    public class SupplierContactRepository : ISupplierContactRepository
    {
        private readonly MarangoniERPContext _context;

        public SupplierContactRepository(MarangoniERPContext context)  
        {
            _context = context;
        }

        public async Task<IEnumerable<SupplierContact>> GetBySupplierIdAsync(int supplierId)  
        {
            return await _context.SupplierContacts.Include(c => c.Contact)
                                                                   .Where(smc => smc.SupplierId == supplierId)
                                                                   .AsNoTracking()
                                                                   .ToListAsync();
        }

        public async Task SaveAsync(SupplierContact supplierContact)  
        {
            supplierContact.CreationDate = DateTime.Now;
            supplierContact.Contact.CreationDate = DateTime.Now;

            await _context.SupplierContacts.AddAsync(supplierContact);

            await _context.SaveChangesAsync();
        }

        public async Task<SupplierContact> FindAsync(int supplierId, int contactId)  
        {
            return await _context.SupplierContacts.AsNoTracking().FirstOrDefaultAsync(smc => smc.SupplierId == supplierId
                                                                                                       && smc.ContactId == contactId);
        }

        public async Task ToggleActivationAsync(int supplierId, int contactId, int modifiedUserId)
        {
            SupplierContact supplierContact = await _context.SupplierContacts.FirstAsync(smc => smc.SupplierId == supplierId && smc.ContactId == contactId);

            supplierContact.ExpiryDate = supplierContact.ExpiryDate == null ? DateTime.Now : (DateTime?)null;
            supplierContact.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }
    }
}
