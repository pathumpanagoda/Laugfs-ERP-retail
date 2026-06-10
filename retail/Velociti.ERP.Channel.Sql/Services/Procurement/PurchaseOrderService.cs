using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Retail.ERP.Domain.Entities.Common;
using Retail.ERP.Domain.Entities.Procurement;
using Retail.ERP.Domain.Services.Procurement;
using static Retail.ERP.Channel.Sql.Repositories.Procurement.PurchaseOrderRepository;

namespace Retail.ERP.Channel.Sql.Services.Procurement
{
    public class PurchaseOrderService : IPurchaseOrderService
    {
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IServiceInvoiceRepository _serviceInvoiceRepository;
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IPurchaseOrderAdditionalChargeRepository _purchaseOrderAdditionalChargeRepository;
        private readonly IPurchaseOrderAdditionalChargeLineRepository _purchaseOrderAdditionalChargeLineRepository;
        private readonly IMapper _mapper;

        public PurchaseOrderService(IPurchaseOrderRepository purchaseOrderRepository
                                   , IServiceInvoiceRepository serviceInvoiceRepository
                                   , IDocCodeConfigRepository docCodeConfigRepository
                                   , IPurchaseOrderAdditionalChargeRepository purchaseOrderAdditionalChargeRepository
                                   , IPurchaseOrderAdditionalChargeLineRepository purchaseOrderAdditionalChargeLineRepository
                                   , IMapper mapper)
        {
            _purchaseOrderRepository = purchaseOrderRepository;
            _serviceInvoiceRepository = serviceInvoiceRepository;
            _docCodeConfigRepository = docCodeConfigRepository;
            _purchaseOrderAdditionalChargeRepository = purchaseOrderAdditionalChargeRepository;
            _purchaseOrderAdditionalChargeLineRepository = purchaseOrderAdditionalChargeLineRepository;
            _mapper = mapper;
        }

        public class PurchaseOrderCreationResult
        {
            public bool Success { get; set; }
            public int PoId { get; set; }
            public string Message { get; set; }
        }

        public async Task<int> CreatePurchaseOrderFromPRDocNumbers(string prDocNumbers, int userId)
        {
            // Split the doc numbers to validate them
            var docNumbers = prDocNumbers.Split(',').Select(d => d.Trim()).ToList();

            // Validate PRNs exist and are in correct status
            //var prns = await _prnRepository.GetByDocNumbers(docNumbers);
            //if (prns.Count != docNumbers.Count)
            //{
            //    throw new Exception("One or more PRNs not found");
            //}

            //if (prns.Any(p => p.StatusName != "Submitted" && p.StatusName != "Converted"))
            //{
            //    throw new Exception("One or more PRNs are not in valid status for PO creation");
            //}

            // Call repository to create PO - now we can pass the docNumbers directly
            var po = await _purchaseOrderRepository.CreatePurchaseOrderFromPRDocNumbers(prDocNumbers, userId);

            // Update PRN status to "Converted"
            //await _prnRepository.UpdateStatusByDocNumbers(docNumbers, "Converted");

            return po.PoId;
        }

        public async Task<PurchaseOrder> FindByIdAsync(int id)
        {
            var item = await _purchaseOrderRepository.FindByIdAsync(id);
            var dataItem = _mapper.Map<PurchaseOrder>(item);

            return dataItem;
        }

        public async Task<IEnumerable<ShortList>> GetShortListAsync(int companyId, int supplierId)
        {
            IEnumerable<Model.PurchaseOrder> item = await _purchaseOrderRepository.GetActiveAllBySupplierAsync(companyId, supplierId);

            IEnumerable<ShortList> dataItem = _mapper.Map<IEnumerable<ShortList>>(item);

            return dataItem;
        }
        public async Task<IEnumerable<PurchaseOrder>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate, byte typeEnum)
        {
            return await _purchaseOrderRepository.GetAllAsync(companyId, userId, startDate, endDate, typeEnum);
        }

        public async Task GeneratePurchaseOrderAsync(PurchaseOrder purchaseOrder)
        {
            Model.PurchaseOrder dataItem = _mapper.Map<Model.PurchaseOrder>(purchaseOrder);

            await _purchaseOrderRepository.GeneratePurchaseOrderAsync(dataItem);
        }

        public async Task SaveAsync(PurchaseOrder purchaseOrder)
        {
            //Model.PurchaseOrder dataItem = _mapper.Map<Model.PurchaseOrder>(purchaseOrder);
            Model.PurchaseOrder pOrder = new Model.PurchaseOrder
            {
                PurchaseOrderId = purchaseOrder.PurchaseOrderId,
                CompanyId = purchaseOrder.CompanyId.Value,
                DocNumber = purchaseOrder.DocNumber,
                DocDate = purchaseOrder.DocDate,
                TypeEnum = purchaseOrder.TypeEnum,
                StatusEnum = purchaseOrder.StatusEnum,
                AssetTypeEnum = purchaseOrder.AssetTypeEnum,
                VersionNo = purchaseOrder.VersionNo,
                SupplierReference = purchaseOrder.SupplierReference,
                CurrencyId = purchaseOrder.CurrencyId,
                ExchangeRate = purchaseOrder.ExchangeRate,
                SupplierId = purchaseOrder.SupplierId,
                GoodsReceiveNoteId = purchaseOrder.GoodsReceiveNoteId,
                SupplierAddress = purchaseOrder.SupplierAddress,
                ShippingAddress = purchaseOrder.ShippingAddress,
                PaymentTermId = purchaseOrder.PaymentTermId,
                PortOfShipment = purchaseOrder.PortOfShipment,
                ShippingTermId = purchaseOrder.ShippingTermId,
                AccountId = purchaseOrder.AccountId,
                ParentId = purchaseOrder.ParentId,
                GrossValueTotal = purchaseOrder.GrossValueTotal,
                LineDiscTotal = purchaseOrder.LineDiscTotal,
                DocDiscPct = purchaseOrder.DocDiscPct,
                DocDiscValue = purchaseOrder.DocDiscValue,
                TaxValueTotal = purchaseOrder.TaxValueTotal,
                NetValue = purchaseOrder.NetValue,
                FinalValue = purchaseOrder.FinalValue ?? purchaseOrder.NetValue + (purchaseOrder.TaxValueTotal),
                ShipmentPackingMethodId = purchaseOrder.ShipmentPackingMethodId,
                OrderTerms = purchaseOrder.OrderTerms,
                Remarks = purchaseOrder.Remarks,
                TxnWorkFlowId = purchaseOrder.TxnWorkFlowId,
                CreationDate = DateTime.Now,
                ExpectedDate = purchaseOrder.ExpectedDate,
                CreatedUserId = purchaseOrder.CreatedUserId,
                ModifiedUserId = purchaseOrder.ModifiedUserId,
                OrderTypeEnum = purchaseOrder.OrderTypeEnum,
                EmployeeId = purchaseOrder.EmployeeId,
                DepartmentId = purchaseOrder.DepartmentId,
                Aodnumber = purchaseOrder.AodNumber
            };

            pOrder.PurchaseOrderLines = new List<Model.PurchaseOrderLine>();
            foreach (var line in purchaseOrder.PurchaseOrderLines)
            {
                var orderLine = new Model.PurchaseOrderLine
                {
                    PurchaseOrderLineId = line.PurchaseOrderLineId,
                    PurchaseOrderId = line.PurchaseOrderId,
                    PurchaseRequisitionNoteLineId = line.PurchaseRequisitionNoteLineId,
                    QuotationLineId = line.QuotationLineId,
                    ProductId = line.ProductId,
                    BaseUnitOfMeasureId = line.BaseUnitOfMeasureId,
                    DocUnitOfMeasureId = line.DocUnitOfMeasureId,
                    Quantity = line.Quantity,
                    ExpectedDeliveryDate = line.ExpectedDeliveryDate,
                    TargetRate = line.TargetRate,
                    SupplierQuantity = line.SupplierQuantity,
                    Price = line.Price,
                    DiscountPct = line.DiscountPct,
                    DiscountValue = line.DiscountValue,
                    GrossValue = line.GrossValue,
                    TaxGroupId = line.TaxGroupId,
                    TaxValue = line.TaxValue,
                    NetValue = line.NetValue,
                    DeliveryDate = line.DeliveryDate,
                    DeliveryWeek = line.DeliveryWeek,
                    LeadDays = line.LeadDays,
                    WarrantyPeriod = line.WarrantyPeriod,
                    Remarks = line.Remarks,
                    Tolerance = line.Tolerance,
                    FixedAssetGroupId = line.FixedAssetGroupId,
                    FixedAssetRegisterId = line.FixedAssetRegisterId,
                    FixedAssetId = line.FixedAssetId,
                    IsIndividualRegistryMech = line.IsIndividualRegistryMech,
                    IsAcquisitionWithTax = line.IsAcquisitionWithTax,
                    CreationDate = DateTime.Now,
                    CreatedUserId = purchaseOrder.CreatedUserId,
                    ModifiedUserId = purchaseOrder.CreatedUserId
                };

                orderLine.PurchaseOrderLineDetails = new List<Model.PurchaseOrderLineDetail>();
                if (line.PurchaseOrderLineDetails != null)
                {
                    foreach (var lineDetail in line.PurchaseOrderLineDetails)
                    {
                        var orderLineDetail = new Model.PurchaseOrderLineDetail
                        {
                            PurchaseOrderLineDetailId = lineDetail.PurchaseOrderLineDetailId,
                            PurchaseOrderLineId = lineDetail.PurchaseOrderLineId,
                            FixedAssetId = lineDetail.FixedAssetId,
                            CreationDate = DateTime.Now,
                            CreatedUserId = purchaseOrder.CreatedUserId,
                            ModifiedUserId = purchaseOrder.CreatedUserId,
                        };
                        orderLine.PurchaseOrderLineDetails.Add(orderLineDetail);
                    }
                }
                pOrder.PurchaseOrderLines.Add(orderLine);

            }

            pOrder.PurchaseOrderSalesInvoices = new List<Model.PurchaseOrderSalesInvoice>();

            if (purchaseOrder.PurchaseOrderSalesInvoices != null)
            {
                foreach (var salesInvoice in purchaseOrder.PurchaseOrderSalesInvoices)
                {
                    var siLine = new Model.PurchaseOrderSalesInvoice
                    {
                        PurchaseOrderId = pOrder.PurchaseOrderId,
                        SalesInvoiceId = salesInvoice.SalesInvoiceId,
                        ModifiedUserId = pOrder.CreatedUserId,
                        CreationDate = DateTime.Now,
                    };

                    pOrder.PurchaseOrderSalesInvoices.Add(siLine);
                }
            }

            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            await _purchaseOrderRepository.SaveAsync(pOrder);

            if (purchaseOrder.PurchaseOrderAdditionalCharge != null)
            {
                if (purchaseOrder.PurchaseOrderAdditionalCharge.PurchaseOrderAdditionalChargeLines.Count() > 0)
                {
                    if (purchaseOrder.PurchaseOrderAdditionalCharge.PurchaseOrderAdditionalChargeId == default)
                    {
                        purchaseOrder.PurchaseOrderAdditionalCharge.PurchaseOrderId = pOrder.PurchaseOrderId;
                        await _purchaseOrderAdditionalChargeRepository.SaveAsync(_mapper.Map<Model.PurchaseOrderAdditionalCharge>(purchaseOrder.PurchaseOrderAdditionalCharge));
                    }
                    else
                    {
                        var purchaseOrderAdditionalCharge = _mapper.Map<Model.PurchaseOrderAdditionalCharge>(purchaseOrder.PurchaseOrderAdditionalCharge);
                        IEnumerable<Model.PurchaseOrderAdditionalChargeLine> purchaseOrderAdditionalChargeLines = purchaseOrderAdditionalCharge.PurchaseOrderAdditionalChargeLines;

                        Model.PurchaseOrderAdditionalCharge purchaseOrderAdditionalChargeInDb = await _purchaseOrderAdditionalChargeRepository.GetByIdAsync(purchaseOrder.PurchaseOrderAdditionalCharge.PurchaseOrderAdditionalChargeId);

                        IEnumerable<Model.PurchaseOrderAdditionalChargeLine> addedLines = purchaseOrderAdditionalChargeLines.Where(li => li.PurchaseOrderAdditionalChargeLineId == default);
                        IEnumerable<Model.PurchaseOrderAdditionalChargeLine> removedLines = purchaseOrderAdditionalChargeInDb.PurchaseOrderAdditionalChargeLines.Where(li => !purchaseOrderAdditionalChargeLines.Where(p => p.PurchaseOrderAdditionalChargeLineId != default)
                                                                                                                                                                                                                .Select(p => p.PurchaseOrderAdditionalChargeLineId).Contains(li.PurchaseOrderAdditionalChargeLineId));

                        if (addedLines.Count() > 0)
                            await _purchaseOrderAdditionalChargeLineRepository.AddRangeAsync(addedLines);
                        if (removedLines.Count() > 0)
                            await _purchaseOrderAdditionalChargeLineRepository.RemoveRangeAsync(removedLines);

                        await _purchaseOrderAdditionalChargeRepository.SaveAsync(purchaseOrderAdditionalCharge);
                    }
                }
                else if (purchaseOrder.PurchaseOrderAdditionalCharge.PurchaseOrderAdditionalChargeId != default)
                {
                    Model.PurchaseOrderAdditionalCharge purchaseOrderAdditionalChargeInDb = await _purchaseOrderAdditionalChargeRepository.GetByIdAsync(purchaseOrder.PurchaseOrderAdditionalCharge.PurchaseOrderAdditionalChargeId);
                    await _purchaseOrderAdditionalChargeRepository.RemoveAsync(purchaseOrderAdditionalChargeInDb);
                }
            }
            transactionScope.Complete();
        }

        public async Task CancelAsync(int purchaseOrderId, int modifiedUserId, string remarks = null)
        {
            await _purchaseOrderRepository.CancelAsync(purchaseOrderId, modifiedUserId, remarks);
        }

        public async Task SubmitAsync(int purchaseOrderId, int modifiedUserId)
        {
            await _purchaseOrderRepository.SubmitAsync(purchaseOrderId, modifiedUserId);
        }

        public async Task CopyAsync(int purchaseOrderId, int modifiedUserId)
        {
            await _purchaseOrderRepository.CopyAsync(purchaseOrderId, modifiedUserId);
        }

        public async Task UpdateStatusAsync(int purchaseOrderId, byte statusEnum, DateTime? expectedDate, int modifiedUserId)
        {
            await _purchaseOrderRepository.UpdateStatusAsync(purchaseOrderId, statusEnum, expectedDate, modifiedUserId);
        }

        public async Task<int> ConvertAsync(PurchaseOrder purchaseOrder)
        {
            using var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            Model.PurchaseOrder purchaseOrderModel = await _purchaseOrderRepository.FindByIdAsync(purchaseOrder.PurchaseOrderId);

            var convertedServiceInvoices = await _serviceInvoiceRepository.GetByOrderIdAsync(purchaseOrder.PurchaseOrderId);

            var convertedServiceInvoice = convertedServiceInvoices.FirstOrDefault(p => p.StatusEnum != (byte)ServiceInvoice.Status.Cancelled
                                && p.StatusEnum != (byte)ServiceInvoice.Status.Reversed);

            if (convertedServiceInvoice != null)
                throw new Exception("Service Invoice already created.");

            Model.ServiceInvoice serviceInvoice = GetServiceInvoice(purchaseOrderModel, purchaseOrder.CreatedUserId);
            serviceInvoice.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(Domain.Entities.Administration.Module.DocumentType.ServiceInvoice, purchaseOrder.CompanyId.Value);
            serviceInvoice.ServiceInvoiceLines = GetServiceInvoiceLines(purchaseOrderModel.PurchaseOrderLines.ToList(), purchaseOrder.CreatedUserId);
            serviceInvoice.ServiceInvoiceSalesInvoices = GetPurchaseOrderSalesInvoices(purchaseOrderModel.PurchaseOrderSalesInvoices.ToList(), purchaseOrder.CreatedUserId);

            await _serviceInvoiceRepository.SaveAsync(serviceInvoice);

            transactionScope.Complete();

            return serviceInvoice.ServiceInvoiceId;
        }

        private Model.ServiceInvoice GetServiceInvoice(Model.PurchaseOrder purchaseOrder, int? createdUserId)
        {
            return new Model.ServiceInvoice()
            {
                CompanyId = purchaseOrder.CompanyId.Value,
                CreatedUserId = createdUserId,
                SupplierInvoiceNumber = purchaseOrder.SupplierReference,
                CurrencyId = purchaseOrder.CurrencyId,
                ExchangeRate = purchaseOrder.ExchangeRate,
                DocDate = DateTime.Now,
                StatusEnum = (byte)PurchaseOrder.Status.New,
                ModifiedUserId = createdUserId,
                Remarks = purchaseOrder.Remarks,
                PaymentTermId = purchaseOrder.PaymentTermId,
                SupplierId = purchaseOrder.SupplierId,
                GoodsReceiveNoteId = purchaseOrder.GoodsReceiveNoteId,
                GrossValueTotal = purchaseOrder.GrossValueTotal,
                DocDiscPct = purchaseOrder.DocDiscPct,
                DocDiscValue = purchaseOrder.DocDiscValue,
                LineDiscTotal = purchaseOrder.LineDiscTotal,
                ServiceOrderId = purchaseOrder.PurchaseOrderId,
                NetValue = purchaseOrder.NetValue,
                TaxValueTotal = purchaseOrder.TaxValueTotal,
                FinalValue = purchaseOrder.FinalValue,
                RefDocNumber = purchaseOrder.DocNumber,
                CreationDate = DateTime.Now
            };
        }

        public async Task<int> ConvertToGRNAsync(int purchaseOrderId, int modifiedUserId)
        {
            return await _purchaseOrderRepository.ConvertToGRNAsync(purchaseOrderId, modifiedUserId);
        }

        private List<Model.ServiceInvoiceLine> GetServiceInvoiceLines(List<Model.PurchaseOrderLine> purchaseOrderLines, int? createdUserId)
        {
            var serviceInvoiceLines = new List<Model.ServiceInvoiceLine>();

            purchaseOrderLines.ForEach(ol =>
            {
                var serviceInvoiceLine = new Model.ServiceInvoiceLine
                {
                    CreatedUserId = createdUserId,
                    DiscountPct = ol.DiscountPct,
                    TaxGroupId = ol.TaxGroupId,
                    TaxValue = ol.TaxValue,
                    NetValue = ol.NetValue,
                    DiscountValue = ol.DiscountValue,
                    ModifiedUserId = createdUserId,
                    ServiceOrderLineId = ol.PurchaseOrderLineId,
                    Price = ol.Price,
                    ProductId = ol.ProductId,
                    GrossValue = ol.GrossValue,
                    Remarks = ol.Remarks,
                    Quantity = ol.Quantity,
                    CreationDate = DateTime.Now,
                    ServiceDate = ol.DeliveryDate
                };

                serviceInvoiceLines.Add(serviceInvoiceLine);
            });

            return serviceInvoiceLines;
        }

        private List<Model.ServiceInvoiceSalesInvoice> GetPurchaseOrderSalesInvoices(List<Model.PurchaseOrderSalesInvoice> purchaseOrderSalesInvoices, int? createdUserId)
        {
            var serviceInvoiceSalesInvoices = new List<Model.ServiceInvoiceSalesInvoice>();

            purchaseOrderSalesInvoices.ForEach(ol =>
            {
                var serviceInvoiceSalesInvoice = new Model.ServiceInvoiceSalesInvoice
                {
                    SalesInvoiceId = ol.SalesInvoiceId,
                    CreationDate = DateTime.Now,
                    ModifiedUserId = createdUserId
                };

                serviceInvoiceSalesInvoices.Add(serviceInvoiceSalesInvoice);
            });

            return serviceInvoiceSalesInvoices;
        }

        public async Task<IEnumerable<PurchaseOrder>> GetAllByUserId(int companyId, int userId)
        {
            return await this._purchaseOrderRepository.GetAllByUserId(companyId, userId);
        }

        public async Task ReverseAsync(int purchaseOrderId, int? modifiedUserId)
        {
            await _purchaseOrderRepository.ReverseAsync(purchaseOrderId, modifiedUserId);
        }

        public async Task SendForApprovalAsync(int purchaseOrderId, int companyId, int userId, byte typeEnum)
        {
            await _purchaseOrderRepository.SendForApprovalAsync(purchaseOrderId, companyId, userId, typeEnum);
        }

        public async Task<IEnumerable<PurchaseOrder>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate, byte typeEnum)
        {
            return await _purchaseOrderRepository.GetForApprovalAsync(companyId, userId, startDate, endDate, typeEnum);
        }

        public async Task UpdateWorkFlowStatusAsync(PurchaseOrder purchaseOrder)
        {
            await _purchaseOrderRepository.UpdateWorkFlowStatusAsync(purchaseOrder.PurchaseOrderId
                , purchaseOrder.TxnWorkFlowId.Value
                , purchaseOrder.TxnWorkFlowLineId.Value
                , (Domain.Entities.Common.TxnWorkFlow.Status)purchaseOrder.StatusEnum
                , purchaseOrder.ModifiedUserId.Value);
        }
    }
}