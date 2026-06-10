using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Services.Common;
using System.Linq;
using Retail.ERP.Channel.Sql.Model;
using System.IO;

namespace Retail.ERP.Channel.Sql.Services.Common
{
    public class DocumentUploadService : IDocumentUploadService
    {

        private readonly IDocumentUploadRepository _documentUploadRepository;
        private readonly IMapper _mapper;

        public DocumentUploadService(IDocumentUploadRepository documentUploadRepository, IMapper mapper)
        {
            _documentUploadRepository = documentUploadRepository;
            _mapper = mapper;
        }

        public Task DeleteAsync(int typeEnum, int companyId, int transactionId, string fileName,int userId,string timestamp)
        {
            var result =this._documentUploadRepository.DeleteAsync(typeEnum, companyId, transactionId, fileName, userId, timestamp);
            return Task.FromResult(result);
        }

        public async Task<IEnumerable<TransactionDocuments>> GetAsync(int transactionId, int companyId, int documentTypeEnum)
        {
            var result = await _documentUploadRepository.FindByTransactionIdAsync(transactionId, companyId, documentTypeEnum);
            var dataItems = _mapper.Map<IEnumerable<TransactionDocuments>>(result);

            return dataItems;

        }

        public async Task<TransactionDocumentVM> FindByTransactionIdAsync(int transactionId, int companyId, int documentTypeEnum)
        {
            var result = await this._documentUploadRepository.FindByTransactionIdAsync(transactionId, companyId, documentTypeEnum);

            TransactionDocumentVM transDocs = new TransactionDocumentVM();
            if (result.Count() > 0)
            {
               
                transDocs.DocTypeEnum = result.FirstOrDefault().DocTypeEnum;
                transDocs.CompanyId = result.FirstOrDefault().CompanyId;
                transDocs.TransactionDocumentId = result.FirstOrDefault().TransactionDocumentId;
                transDocs.TransactionId = result.FirstOrDefault().TransactionId;
                transDocs.FileNames = new List<string>();

                foreach (TransactionDocument item in result)
                {
                    transDocs.FileNames.Add(item.FileName);
                }
            }
            return transDocs;
        }

        public Task<int> SaveAsync(TransactionDocuments transactionDocumnts, int userId, int companyId)
        {
            List<TransactionDocument> list = new List<TransactionDocument>();

            if(transactionDocumnts.FileNames != null)
            {
                foreach (var fileName in transactionDocumnts.FileNames)
                {
                    TransactionDocument trans = new TransactionDocument();
                    trans.DocTypeEnum = (byte)transactionDocumnts.DocTypeEnum;
                    trans.CompanyId = transactionDocumnts.CompanyId;
                    trans.FileName = fileName;
                    trans.TransactionDocumentId = transactionDocumnts.TransactionDocumentId;
                    trans.TransactionId = transactionDocumnts.TransactionId;
                    list.Add(trans);

                }
            }
            //else
            //{
            //    foreach (var item in transactionDocumnts.Files)
            //    {
            //        TransactionDocument trans = new TransactionDocument();
            //        trans.DocTypeEnum = (byte)transactionDocumnts.DocTypeEnum;
            //        trans.CompanyId = transactionDocumnts.CompanyId;
            //        trans.FileName = item.FileName;
            //        trans.TransactionDocumentId = transactionDocumnts.TransactionDocumentId;
            //        trans.TransactionId = transactionDocumnts.TransactionId;
            //        list.Add(trans);

            //    }
            //}
            
            return this._documentUploadRepository.SaveAsync(list, companyId, userId);
        }

        public async Task DeleteAsync(int id)
        {
            await _documentUploadRepository.DeleteAsync(id);
        }
    }
}
