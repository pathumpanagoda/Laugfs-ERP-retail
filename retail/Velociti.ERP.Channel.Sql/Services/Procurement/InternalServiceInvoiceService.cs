using AutoMapper;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Retail.ERP.Domain.Entities.Procurement;
using Retail.ERP.Domain.Services.Procurement;

namespace Retail.ERP.Channel.Sql.Services.Procurement
{
    public class InternalServiceInvoiceService : IInternalServiceInvoiceService
    {
        private readonly IInternalServiceInvoicesRepository _internalServiceInvoicesRepository;  
        private readonly IMapper _mapper;

        public InternalServiceInvoiceService(IInternalServiceInvoicesRepository repository, IMapper mapper)  
        {
            _internalServiceInvoicesRepository = repository;
            _mapper = mapper;
        }

        public async Task<InternalServiceInvoice> FindByIdAsync(int id)
        {
            var item = await _internalServiceInvoicesRepository.FindByIdAsync(id);

            return _mapper.Map<InternalServiceInvoice>(item);
        }

        public async Task<IEnumerable<InternalServiceInvoice>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            return await _internalServiceInvoicesRepository.GetAllAsync(companyId, userId, startDate, endDate);
        }

        public async Task<int> SaveAsync(InternalServiceInvoice internalServiceInvoice)  
        {
            try
            {
                Model.InternalServiceInvoice internalService = new Model.InternalServiceInvoice
                {
                    InternalServiceInvoiceId = internalServiceInvoice.InternalServiceInvoiceId,
                    DocNumber = internalServiceInvoice.DocNumber,
                    CompanyId = internalServiceInvoice.CompanyId,
                    EmployeeId = internalServiceInvoice.EmployeeId,
                    DocDate = internalServiceInvoice.DocDate,
                    PostDate = internalServiceInvoice.PostDate,
                    RefDocNumber = internalServiceInvoice.RefDocNumber,
                    Reason = internalServiceInvoice.Reason,
                    StatusEnum = (byte)Domain.Entities.Procurement.PurchaseRequisitionNote.Status.New,
                    CreationDate = DateTime.Now,
                    CreatedUserId = internalServiceInvoice.ModifiedUserId,
                    ModifiedUserId = internalServiceInvoice.ModifiedUserId
                };

                internalService.InternalServiceInvoiceLines = new List<Model.InternalServiceInvoiceLine>();
                foreach(var line in internalServiceInvoice.InternalServiceInvoiceLines)
                {
                    var invoiceLine = new Model.InternalServiceInvoiceLine
                    {
                        InternalServiceInvoiceLineId = line.InternalServiceInvoiceLineId,
                        ProductId = line.ProductId,
                        ServiceDate = line.ServiceDate,
                        Duration = line.Duration,
                        Cost = line.Cost,
                        CreatedUserId = internalService.CreatedUserId,
                        CreationDate = DateTime.Now,
                        ModifiedUserId = internalService.ModifiedUserId
                    };

                    invoiceLine.InternalServiceInvoiceLineDetails = new List<Model.InternalServiceInvoiceLineDetail>();
                    foreach(var lineDetail in line.InternalServiceInvoiceLineDetails)
                    {
                        var invoiceLineDetail = new Model.InternalServiceInvoiceLineDetail
                        {
                            InternalServiceInvoiceLineDetailId = lineDetail.InternalServiceInvoiceLineDetailId,
                            ProductId = lineDetail.ProductId,
                            UnitOfMeasureId = lineDetail.UnitOfMeasureId,
                            Quantity = lineDetail.Quantity,
                            CreatedUserId = internalService.CreatedUserId,
                            CreationDate = DateTime.Now,
                            ModifiedUserId = internalService.ModifiedUserId
                        };

                        invoiceLine.InternalServiceInvoiceLineDetails.Add(invoiceLineDetail);
                    }

                    internalService.InternalServiceInvoiceLines.Add(invoiceLine);
                }

                internalService.ServiceInvoiceMatarialRequestNotes = new List<Model.ServiceInvoiceMatarialRequestNote>();
                foreach(var mrn in internalServiceInvoice.ServiceInvoiceMatarialRequestNotes)
                {
                    var mrnLine = new Model.ServiceInvoiceMatarialRequestNote
                    {
                        InternalServiceInvoiceId = internalService.InternalServiceInvoiceId,
                        MaterialRequisitionNoteId = mrn.MaterialRequisitionNoteId,
                        CreatedUserId = internalService.CreatedUserId,
                        CreationDate = DateTime.Now,
                        ModifiedUserId = internalService.ModifiedUserId
                    };

                    internalService.ServiceInvoiceMatarialRequestNotes.Add(mrnLine);
                }

                internalServiceInvoice.InternalServiceInvoiceId = await _internalServiceInvoicesRepository.SaveAsync(internalService);
            }
            catch(Exception ex)
            {
                throw ex;
            }

            return internalServiceInvoice.InternalServiceInvoiceId;
        }

        public async Task CancelAsync(int internalServiceInvoiceId, int modifiedUserId)
        {
            await _internalServiceInvoicesRepository.CancelAsync(internalServiceInvoiceId, modifiedUserId);
        }

        public async Task SubmitAsync(int internalServiceInvoiceId, int modifiedUserId)
        {
            await _internalServiceInvoicesRepository.SubmitAsync(internalServiceInvoiceId, modifiedUserId);
        }

        public async Task ReverseAsync(int internalServiceInvoiceId, int modifiedUserId)
        {
            await _internalServiceInvoicesRepository.ReverseAsync(internalServiceInvoiceId, modifiedUserId);
        }
    }
}
