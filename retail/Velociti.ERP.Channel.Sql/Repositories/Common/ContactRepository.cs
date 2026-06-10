using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;

namespace Retail.ERP.Channel.Sql.Repositories.Common
{
    public class ContactRepository : IContactRepository
    {
        private readonly MarangoniERPContext _context;

        public ContactRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<Contact> SaveAsync(Contact contact)
        {
            if (contact.ContactId == default)
            {
                contact.CreationDate = DateTime.Now;
                await _context.Contacts.AddAsync(contact);
            }
            else
            {
                _context.Contacts.Attach(contact);
                _context.Entry(contact).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();

            return contact;
        }
    }
}
