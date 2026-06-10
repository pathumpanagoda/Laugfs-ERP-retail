using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;

namespace Retail.ERP.Channel.Sql.Repositories.Administration
{
    public class DocCodeConfigRepository : IDocCodeConfigRepository
    {
        private readonly MarangoniERPContext _context;

        public DocCodeConfigRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DocCodeConfig>> GetAllAsync()
        {
            return await _context.DocCodeConfigs.AsNoTracking().ToListAsync();
        }

        public async Task<string> GetNextSequenceNumberAsync(MarangoniERPContext context, Domain.Entities.Administration.Module.DocumentType documentType, int companyId)
        {
            var docCodeConfig = await context.DocCodeConfigs.FirstAsync(p => p.CompanyId == companyId && p.DocTypeEnum == (byte)documentType && p.IsDefault == true);
            string documentNumber = docCodeConfig.CodePrefix;
            if (docCodeConfig.CodePrefixSeperator != null)
                documentNumber += docCodeConfig.CodePrefixSeperator;

            int nextSeqNumber = docCodeConfig.CodeStartingNumber.Value;

            documentNumber += nextSeqNumber.ToString().PadLeft(docCodeConfig.CodeLength.Value, '0');

            if (docCodeConfig.CodeSufixSeperator != null)
                documentNumber += docCodeConfig.CodeSufixSeperator;
            if (docCodeConfig.CodeSufix != null)
                documentNumber += docCodeConfig.CodeSufix;

            docCodeConfig.CodeStartingNumber = docCodeConfig.CodeStartingNumber + 1;

            await context.SaveChangesAsync();

            return documentNumber;
        }

        public async Task<string> GetNextSequenceNumberAsync(Domain.Entities.Administration.Module.DocumentType documentType, int companyId)
        {
            var docCodeConfig = await _context.DocCodeConfigs.FirstAsync(p => p.CompanyId == companyId && p.DocTypeEnum == (byte)documentType && p.IsDefault == true);
            string documentNumber = docCodeConfig.CodePrefix;
            if (docCodeConfig.CodePrefixSeperator != null)
                documentNumber += docCodeConfig.CodePrefixSeperator;

            int nextSeqNumber = docCodeConfig.CodeStartingNumber.Value;

            documentNumber += nextSeqNumber.ToString().PadLeft(docCodeConfig.CodeLength.Value, '0');

            if (docCodeConfig.CodeSufixSeperator != null)
                documentNumber += docCodeConfig.CodeSufixSeperator;
            if (docCodeConfig.CodeSufix != null)
                documentNumber += docCodeConfig.CodeSufix;

            docCodeConfig.CodeStartingNumber = docCodeConfig.CodeStartingNumber + 1;

            await _context.SaveChangesAsync();

            return documentNumber;
        }

        public async Task<int> GetNextSequenceNumberValueAsync(Domain.Entities.Administration.Module.DocumentType documentType, int companyId)
        {
            var docCodeConfig = await _context.DocCodeConfigs.FirstAsync(p => p.CompanyId == companyId && p.DocTypeEnum == (byte)documentType && p.IsDefault == true);
           
            int nextSeqNumber = docCodeConfig.CodeStartingNumber.Value;

            docCodeConfig.CodeStartingNumber = docCodeConfig.CodeStartingNumber + 1;

            await _context.SaveChangesAsync();

            return nextSeqNumber;
        }

        public async Task<string> GetNextSequenceNumberForProductAsync(Domain.Entities.Administration.Module.DocumentType documentType, int companyId, int categoryId)
        {
            var docCodeConfig = await _context.DocCodeConfigs.FirstAsync(p => p.CompanyId == companyId && p.DocTypeEnum == (byte)documentType && p.IsDefault == true);

            string documentNumber = categoryId == 3 ? "CS" :
                                    categoryId == 4 ? "SC" :
                                    categoryId == 5 ? "OT" :
                                    categoryId == 6 ? "SE" :
                                    categoryId == 7 ? "CP" : "P-";


            int nextSeqNumber = docCodeConfig.CodeStartingNumber.Value;

            documentNumber += nextSeqNumber.ToString().PadLeft(5, '0');

            docCodeConfig.CodeStartingNumber = docCodeConfig.CodeStartingNumber + 1;

            await _context.SaveChangesAsync();

            return documentNumber;
        }
        public async Task SaveAsync(DocCodeConfig docCodeConfig)
        {
            if (docCodeConfig.DocCodeConfigId == default)
            {
                docCodeConfig.CreationDate = DateTime.Now;
                await _context.DocCodeConfigs.AddAsync(docCodeConfig);
            }
            else
            {
                _context.DocCodeConfigs.Attach(docCodeConfig);
                _context.Entry(docCodeConfig).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
        }

        public async Task ToggleActivationAsync(int id, int modifiedUserId)
        {
            DocCodeConfig docCodeConfig = await _context.DocCodeConfigs.FirstAsync(c => c.DocCodeConfigId == id);

            docCodeConfig.ExpiryDate = docCodeConfig.ExpiryDate == null ? DateTime.Now : (DateTime?)null;
            docCodeConfig.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }
    }
}
