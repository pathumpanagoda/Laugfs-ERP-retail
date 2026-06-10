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
    public class SupplementaryManufacturerContactRepository : ISupplementaryManufacturerContactRepository
    {
        private readonly MarangoniERPContext _context;

        public SupplementaryManufacturerContactRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SupplementaryManufacturerContact>> GetBySupplementaryManufacturerIdAsync(int supplementaryManufacturerId)
        {
            return await _context.SupplementaryManufacturerContacts.Include(c => c.Contact)
                                                                   .Where(smc => smc.SupplementaryManufacturerId == supplementaryManufacturerId)
                                                                   .AsNoTracking()
                                                                   .ToListAsync();
        }

        public async Task SaveAsync(SupplementaryManufacturerContact supplementaryManufacturerContact)
        {
            supplementaryManufacturerContact.CreationDate = DateTime.Now;
            supplementaryManufacturerContact.Contact.CreationDate = DateTime.Now;

            await _context.SupplementaryManufacturerContacts.AddAsync(supplementaryManufacturerContact);

            await _context.SaveChangesAsync();
        }

        public async Task<SupplementaryManufacturerContact> FindAsync(int supplementaryManufacturerId, int contactId)
        {
            return await _context.SupplementaryManufacturerContacts.AsNoTracking().FirstOrDefaultAsync(smc => smc.SupplementaryManufacturerId == supplementaryManufacturerId 
                                                                                                       && smc.ContactId == contactId);
        }

        public async Task ToggleActivationAsync(int supplementaryManufacturerId, int contactId, int modifiedUserId)
        {
            SupplementaryManufacturerContact supplementaryManufacturerContact = await _context.SupplementaryManufacturerContacts.FirstAsync(smc => smc.SupplementaryManufacturerId == supplementaryManufacturerId 
                                                                                                                                            && smc.ContactId == contactId);

            supplementaryManufacturerContact.ExpiryDate = supplementaryManufacturerContact.ExpiryDate == null ? DateTime.Now : (DateTime?)null;
            supplementaryManufacturerContact.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }
    }
}
