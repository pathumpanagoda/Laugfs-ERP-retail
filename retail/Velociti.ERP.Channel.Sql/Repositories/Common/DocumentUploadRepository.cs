using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Transactions;

namespace Retail.ERP.Channel.Sql.Repositories.Common
{
    public class DocumentUploadRepository : IDocumentUploadRepository
    {
        private readonly MarangoniERPContext _context;

        public DocumentUploadRepository(MarangoniERPContext context)
        {
            _context = context;
        }

        public Task<int> DeleteAsync(int typeEnum, int companyId, int transactionId, string fileName,int userId,string timestamp)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            try
            {
                TransactionDocument transDoc =  _context.TransactionDocuments.FirstOrDefault(p => p.TransactionId == transactionId && p.CompanyId == companyId && p.DocTypeEnum == typeEnum && p.FileName == fileName && (p.IsDeleted == null || p.IsDeleted == false));

                if (transDoc != null)
                {
                    transDoc.IsDeleted = true;
                    transDoc.LastModifeDate = DateTime.Now;
                    transDoc.LastModifiedUser = userId;
                    transDoc.Remarks = string.Concat("Deleted_", timestamp);

                    _context.TransactionDocuments.Attach(transDoc);
                    _context.Entry(transDoc).State = EntityState.Modified;

                    _context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }


            transactionScope.Complete();

            return Task.FromResult(1);
        }

        public async Task<IEnumerable<TransactionDocument>> FindByTransactionIdAsync(int transactionId, int companyId,int documentTypeEnum)
        {
            return await _context.TransactionDocuments.Where(p => p.TransactionId == transactionId && p.CompanyId == companyId && p.DocTypeEnum == documentTypeEnum && (p.IsDeleted == null || p.IsDeleted == false)).ToListAsync();
        }

        public async Task<int> SaveAsync(List<TransactionDocument> transactionDocumnts, int companyId, int userId)
        {
            try
            {
                if (transactionDocumnts.Count >= 0)
                {
                    //var result = await _context.TransactionDocuments.Where(s => s.TransactionId == transactionDocumnts[0].TransactionId && s.CompanyId == companyId).ToListAsync();
                    //_context.TransactionDocuments.RemoveRange(result);
                    
                    foreach (TransactionDocument item in transactionDocumnts)
                    {

                        //var fileName = item.TransactionId.ToString() + "_" + item.DocTypeEnum + "_" + item.FileName;
                        //TransactionDocument transDoc = _context.TransactionDocuments.FirstOrDefault(p => p.TransactionId == item.TransactionId && p.CompanyId == companyId && p.DocTypeEnum == item.DocTypeEnum && p.FileName == fileName && (p.IsDeleted == null || p.IsDeleted == false));

                        //if (transDoc != null)
                        //{
                        //    transDoc.IsDeleted = true;
                        //    transDoc.LastModifeDate = DateTime.Now;
                        //    transDoc.LastModifiedUser = userId;

                        //    _context.TransactionDocuments.Attach(transDoc);
                        //    _context.Entry(transDoc).State = EntityState.Modified;
                        //}

                        //item.FileName = fileName;
                        item.CreationDate = DateTime.Now;
                        item.CompanyId = item.CompanyId;
                        item.CreatedUserId = userId;

                        await _context.TransactionDocuments.AddAsync(item);
                    } 
                }
                 
                await _context.SaveChangesAsync();

                return 1;
            }catch(Exception ex)
            {
                throw ex;
            }

        }

        public async Task DeleteAsync(int id)
        {
            var record = await _context.TransactionDocuments.FindAsync(id);

            _context.TransactionDocuments.Remove(record);
            await _context.SaveChangesAsync();
        }
    }
}
