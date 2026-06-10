using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using static Retail.ERP.Domain.Entities.Administration.Module;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class GoodsDispatchNoteRepository : IGoodsDispatchNoteRepository
    {
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IGoodsDispatchNoteLineRepository goodsDispatchNoteLineRepository;
        private readonly IGoodsDispatchNoteLineDetailRepository goodsDispatchNoteLineDetailRepository;
        private readonly IWarehouseProductsRepository warehouseProductsRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly ISubContractOrderRepository _subContractOrderRepository;
        private readonly IProductUnitOfMeasuresRepository _productUnitOfMeasuresRepository;
        private readonly ITxnLineHistoryRepository _txnLineHistoryRepository;
        private readonly IProductRepository _productRepository;
        private readonly MarangoniERPContext _context;
        private readonly IUsersRepository _usersRepository;
        private readonly IShipmentQualityControlsRepository _shipmentQualityControlsRepository;

        public GoodsDispatchNoteRepository(MarangoniERPContext context
            , IDocCodeConfigRepository docCodeConfigRepository
            , IGoodsDispatchNoteLineRepository goodsDispatchNoteLineRepository
            , IGoodsDispatchNoteLineDetailRepository goodsDispatchNoteLineDetailRepository
            , IWarehouseProductsRepository warehouseProductsRepository
            , ISubContractOrderRepository subContractOrderRepository
            , IProductUnitOfMeasuresRepository productUnitOfMeasuresRepository
            , IShipmentQualityControlsRepository shipmentQualityControlsRepository
            , ITxnLineHistoryRepository txnLineHistoryRepository
            , IProductRepository productRepository
            , IAuditLogRepository auditLogRepository
            , IUsersRepository usersRepository)
        {
            _docCodeConfigRepository = docCodeConfigRepository;
            this.goodsDispatchNoteLineRepository = goodsDispatchNoteLineRepository;
            this.goodsDispatchNoteLineDetailRepository = goodsDispatchNoteLineDetailRepository;
            this.warehouseProductsRepository = warehouseProductsRepository;
            _auditLogRepository = auditLogRepository;
            _subContractOrderRepository = subContractOrderRepository;
            _productUnitOfMeasuresRepository = productUnitOfMeasuresRepository;
            _txnLineHistoryRepository = txnLineHistoryRepository;
            _shipmentQualityControlsRepository = shipmentQualityControlsRepository;
            _productRepository = productRepository;
            _context = context;
            _usersRepository = usersRepository;
        }

        public async Task<IEnumerable<GoodsDispatchNote>> GetByLoadingPlanIdAsync(int loadingPlanId)
        {
            var record = await _context.GoodsDispatchNotes.Where(p => p.LoadingPlanId == loadingPlanId).ToListAsync();

            return record;
        }

        public async Task SaveAsync(GoodsDispatchNote goodsDispatchNote)
        {
            //Check if doc UOM is equal to default UOM but quantity is in decimal
            foreach (var line in goodsDispatchNote.GoodsDispatchNoteLines)
            {
                await _productRepository.ValidateTxnQuantityAsync(line.ProductId.Value, line.DocUnitOfMeasureId.Value, line.Quantity.Value);

                if (goodsDispatchNote.SalesOrderId > 0)
                {
                    decimal salesOrderLineQty = Convert.ToDecimal(_context.SalesOrderLines.Where(p => p.SalesOrderId == goodsDispatchNote.SalesOrderId && p.ProductId == line.ProductId && p.Price == line.Price).Sum(p => p.Quantity ?? 0));
                    decimal gdnSubmittedQty = _context.GoodsDispatchNoteLines.Include(p => p.GoodsDispatchNote).Where(p => p.ProductId == line.ProductId.Value && p.Price == line.Price.Value && p.GoodsDispatchNote.SalesOrderId == goodsDispatchNote.SalesOrderId && p.GoodsDispatchNote.SubmittedDate != null).Sum(p => p.Quantity ?? 0);

                    if (gdnSubmittedQty + line.Quantity > salesOrderLineQty)
                        throw new Exception("GDN qty cannot exceed the sales order qty.");
                }
            }

            if (goodsDispatchNote.GoodsDispatchNoteId == default)
            {
                goodsDispatchNote.StatusEnum = (byte)Domain.Entities.Inventory.GoodsDispatchNote.Status.New;
                goodsDispatchNote.DocDate = DateTime.Now;
                goodsDispatchNote.CreationDate = DateTime.Now;
                goodsDispatchNote.SubmittedDate = null;

                await _context.GoodsDispatchNotes.AddAsync(goodsDispatchNote);
            }
            else
            {
                GoodsDispatchNote goodsDispatchNoteInDb = await _context.GoodsDispatchNotes.FirstAsync(gdn => gdn.GoodsDispatchNoteId == goodsDispatchNote.GoodsDispatchNoteId);
                if (goodsDispatchNoteInDb.StatusEnum != (byte)Domain.Entities.Inventory.GoodsDispatchNote.Status.New)
                    throw new Exception("Document is not in open state.");

                goodsDispatchNoteInDb.StatusEnum = (byte)Domain.Entities.Inventory.GoodsDispatchNote.Status.New;
                goodsDispatchNoteInDb.DocDate = goodsDispatchNote.DocDate;
                goodsDispatchNoteInDb.DeliveryDate = goodsDispatchNote.DeliveryDate;
                goodsDispatchNoteInDb.DocDiscPct = goodsDispatchNote.DocDiscPct;
                goodsDispatchNoteInDb.DocDiscValue = goodsDispatchNote.DocDiscValue;
                goodsDispatchNoteInDb.CustomerReference = goodsDispatchNote.CustomerReference;
                goodsDispatchNoteInDb.CustomerAddress = goodsDispatchNote.CustomerAddress;
                goodsDispatchNoteInDb.ShippingAddress = goodsDispatchNote.ShippingAddress;
                goodsDispatchNoteInDb.ShipmentPackingMethodId = goodsDispatchNote.ShipmentPackingMethodId;
                goodsDispatchNoteInDb.CurrencyId = goodsDispatchNote.CurrencyId;
                goodsDispatchNoteInDb.ExchangeRate = goodsDispatchNote.ExchangeRate;
                goodsDispatchNoteInDb.TaxGroupId = goodsDispatchNote.TaxGroupId;
                goodsDispatchNoteInDb.PaymentTermId = goodsDispatchNote.PaymentTermId;
                goodsDispatchNoteInDb.ShippingTermId = goodsDispatchNote.ShippingTermId;
                goodsDispatchNoteInDb.PortOfShipment = goodsDispatchNote.PortOfShipment;
                goodsDispatchNoteInDb.VehicleNo = goodsDispatchNote.VehicleNo;
                goodsDispatchNoteInDb.VesselNo = goodsDispatchNote.VesselNo;
                goodsDispatchNoteInDb.ContainerNo = goodsDispatchNote.ContainerNo;
                goodsDispatchNoteInDb.Aodnumber = goodsDispatchNote.Aodnumber;
                goodsDispatchNoteInDb.SealNumber = goodsDispatchNote.SealNumber;
                goodsDispatchNoteInDb.Reason = goodsDispatchNote.Reason;
                goodsDispatchNoteInDb.TermsAndConditions = goodsDispatchNote.TermsAndConditions;
                goodsDispatchNoteInDb.Remarks = goodsDispatchNote.Remarks;
                goodsDispatchNoteInDb.ModifiedUserId = goodsDispatchNote.ModifiedUserId;
                goodsDispatchNoteInDb.TimeOut = goodsDispatchNote.TimeOut;
                goodsDispatchNoteInDb.DriverName = goodsDispatchNote.DriverName;
                goodsDispatchNoteInDb.DriverId = goodsDispatchNote.DriverId;
                goodsDispatchNoteInDb.DepartmentId = goodsDispatchNote.DepartmentId;

            }

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<GoodsDispatchNote>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            var user = await _usersRepository.GetIsDepartmentFilterByUserIdAsync(userId);
            List<int?> departmentIds = user.UserDepartments.Where(p => p.ExpiryDate == null).Select(p => (int?)p.DepartmentId).ToList();

            return await _context.GoodsDispatchNotes.Where(dn => dn.CompanyId == companyId && dn.DocDate >= startDate && dn.DocDate <= endDate && (user.IsFilteredByDepartment == false || (user.IsFilteredByDepartment == true && departmentIds.Contains(dn.DepartmentId))))
                                                    .AsNoTracking()
                                                    .Include(dn => dn.Currency)
                                                    .Include(dn => dn.Customer)
                                                    .Include(dn => dn.ShipmentPackingMethod)
                                                    .Include(dn => dn.PaymentTerm)
                                                    .Include(dn => dn.Supplier)
                                                    .Include(dn => dn.TaxGroup)
                                                    .Include(p => p.LoanOrder.SupplementaryManufacturer)
                                                    .OrderByDescending(p => p.DocDate)
                                                        .ThenByDescending(p => p.GoodsDispatchNoteId)
                                                    .ToListAsync();
        }

        public async Task<IEnumerable<GoodsDispatchNote>> GetAllByVehicleId(int companyId, int userId, DateTime startDate, DateTime endDate, string vehNo, byte status)
        {
            var user = await _usersRepository.GetIsDepartmentFilterByUserIdAsync(userId);
            List<int?> departmentIds = user.UserDepartments.Where(p => p.ExpiryDate == null).Select(p => (int?)p.DepartmentId).ToList();

            return await _context.GoodsDispatchNotes.Where(dn => dn.CompanyId == companyId && dn.DocDate >= startDate && dn.DocDate <= endDate && dn.VehicleNo == vehNo && dn.StatusEnum == status && (user.IsFilteredByDepartment == false || (user.IsFilteredByDepartment == true && departmentIds.Contains(dn.DepartmentId))))
                                                    .AsNoTracking()
                                                    .Include(dn => dn.Currency)
                                                    .Include(dn => dn.Customer)
                                                    .Include(dn => dn.ShipmentPackingMethod)
                                                    .Include(dn => dn.PaymentTerm)
                                                    .Include(dn => dn.Supplier)
                                                    .Include(dn => dn.TaxGroup)
                                                    .Include(p => p.LoanOrder.SupplementaryManufacturer)
                                                    .OrderByDescending(p => p.DocDate)
                                                        .ThenByDescending(p => p.GoodsDispatchNoteId)
                                                    .ToListAsync();
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.GoodsDispatchNote>> GetSubmittedAllAsync(int companyId, DateTime startDate, DateTime endDate)  
        {
            var result = from g in _context.GoodsDispatchNotes
                         join gl in _context.GoodsDispatchNoteLines on g.GoodsDispatchNoteId equals gl.GoodsDispatchNoteId
                         join p in _context.Products on gl.ProductId equals p.ProductId
                         join u in _context.UnitOfMeasures on gl.DocUnitOfMeasureId equals u.UnitOfMeasureId into u_join
                         from u in u_join.DefaultIfEmpty()
                         join c in _context.Customers on g.CustomerId equals c.CustomerId into c_join
                         from c in c_join.DefaultIfEmpty()
                         where g.CompanyId == companyId
                            && g.DocDate >= startDate
                            && g.DocDate < endDate
                            && g.StatusEnum == (byte)Domain.Entities.Inventory.GoodsDispatchNote.Status.Submitted
                         select new Domain.Entities.Inventory.GoodsDispatchNote
                         {
                             DocNumber = g.DocNumber,
                             DocDate = g.DocDate,
                             CustomerCode = c.CustomerCode,
                             CustomerReference = g.CustomerReference,
                             ProductCode = p.ProductCode,
                             ProductName = p.ProductDescription,
                             DocUnitOfMeasureName = u.UnitOfMeasure1,
                             Quantity = gl.Quantity,
                             Price = gl.Price
                         };
            return await result.ToListAsync();
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.GoodsDispatchNote>> GetForDownloadAllAsync(int companyId, DateTime startDate, DateTime endDate)
        {
            var result = from g in _context.GoodsDispatchNotes
                         join gl in _context.GoodsDispatchNoteLines on g.GoodsDispatchNoteId equals gl.GoodsDispatchNoteId
                         join p in _context.Products on gl.ProductId equals p.ProductId
                         join u in _context.UnitOfMeasures on gl.DocUnitOfMeasureId equals u.UnitOfMeasureId into u_join
                         from u in u_join.DefaultIfEmpty()
                         join c in _context.Customers on g.CustomerId equals c.CustomerId into c_join
                         from c in c_join.DefaultIfEmpty()
                         where g.CompanyId == companyId
                            && g.DocDate >= startDate
                            && g.DocDate < endDate
                            && (g.StatusEnum == (byte)Domain.Entities.Inventory.GoodsDispatchNote.Status.Submitted
                                || g.StatusEnum == (byte)Domain.Entities.Inventory.GoodsDispatchNote.Status.ConvertToInvoice)
                         select new Domain.Entities.Inventory.GoodsDispatchNote
                         {
                             DocNumber = g.DocNumber,
                             DocDate = g.DocDate,
                             CustomerCode = c.CustomerCode,
                             CustomerReference = g.CustomerReference,
                             ProductCode = p.ProductCode,
                             ProductName = p.ProductDescription,
                             DocUnitOfMeasureName = u.UnitOfMeasure1,
                             Quantity = gl.Quantity,
                             Price = gl.Price
                         };
            return await result.ToListAsync();
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.GoodsDispatchNote>> GetByDocNumbersAsync(List<string> docNumbersList)
        {
            try
            {
                var result = from gdn in _context.GoodsDispatchNotes
                             where docNumbersList.Contains(gdn.DocNumber)
                             select new Domain.Entities.Inventory.GoodsDispatchNote
                             {
                                 GoodsDispatchNoteId = gdn.GoodsDispatchNoteId,
                                 DocNumber = gdn.DocNumber,
                                 RefDocNumber = gdn.RefDocNumber,
                                 CustomerReference = gdn.CustomerReference
                             };

                return await result.ToListAsync();
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<IEnumerable<GoodsDispatchNote>> GetAllBySIAsync(int salesInvoiceId)    
        {
            var gdns = await _context.GoodsDispatchNotes
                        .Include(p => p.SalesInvoice)
                        .Where(gdn => gdn.SalesInvoiceId == salesInvoiceId && gdn.StatusEnum != (byte)Domain.Entities.Inventory.GoodsDispatchNote.Status.Cancelled 
                        && gdn.StatusEnum != (byte)Domain.Entities.Inventory.GoodsDispatchNote.Status.Reversed).ToListAsync();

            return gdns;
        }

        public async Task<GoodsDispatchNote> GetByIdAsync(int goodsDispatchNoteId)
        {
            var gdn = await _context.GoodsDispatchNotes
                        .Include(p => p.LoanOrder.SupplementaryManufacturer)
                        .Include(p => p.SalesInvoice)
                        .FirstAsync(gdn => gdn.GoodsDispatchNoteId == goodsDispatchNoteId);

            return gdn;
        }

        public async Task<GoodsDispatchNote> GetByIdWithLinesAsync(int goodsDispatchNoteId)
        {
            return await _context.GoodsDispatchNotes.Include(gdn => gdn.SalesInvoice)
                                                    .Include(gdn => gdn.LoanOrder.SupplementaryManufacturer)
                                                    .Include(gdn => gdn.LoadingPlan)
                                                    .Include(gdn => gdn.GoodsDispatchNoteLines)
                                                        .ThenInclude(gdn => gdn.TaxGroup)
                                                    .Include(gdn => gdn.GoodsDispatchNoteLines)
                                                       .ThenInclude(li => li.Product)
                                                    .Include(gdn => gdn.GoodsDispatchNoteLines)
                                                        .ThenInclude(li => li.GoodsDispatchNoteLineDetails)
                                                    .Include(gdn => gdn.Supplier)
                                                        .ThenInclude(s => s.CreditPeriod)
                                                    .FirstAsync(gdn => gdn.GoodsDispatchNoteId == goodsDispatchNoteId);
        }

        public async Task<bool> IsGeneratedFromExchangeOrderAsync(string docNumber)      
        {
            var result = await _context.GoodsDispatchNotes.FirstOrDefaultAsync(p => p.DocNumber == docNumber && p.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.ExchangeOrder);

            if (result != null)
                return true;
            else
                return false;
        }

        public async Task SubmitAsync(GoodsDispatchNote goodsDispatchNote)
        {
            if (goodsDispatchNote.SubmittedDate.HasValue)
                throw new Exception("Already submitted");

            goodsDispatchNote.StatusEnum = (byte)Domain.Entities.Inventory.GoodsDispatchNote.Status.Submitted;
            goodsDispatchNote.SubmittedDate = DateTime.Now;

            if (goodsDispatchNote.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.OutboundLoanRequest)
            {
                LoanOrder loanOrder = await _context.LoanOrders.FirstAsync(lo => lo.LoanOrderId == goodsDispatchNote.LoanOrderId);

                loanOrder.StatusEnum = (byte)Domain.Entities.Procurement.LoanOrder.Status.Dispatched;
                loanOrder.ModifiedUserId = goodsDispatchNote.ModifiedUserId;
            }
            else if (goodsDispatchNote.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.ShipmentQC)
            {
                ShipmentQualityControl shipmentQualityControl = await _context.ShipmentQualityControls
                                                                              .Include(sqc => sqc.GoodsReceiveNote)
                                                                              .AsNoTracking()
                                                                              .FirstAsync(sqc => sqc.DocNumber == goodsDispatchNote.RefDocNumber && sqc.CompanyId == goodsDispatchNote.CompanyId);

                if (shipmentQualityControl.GoodsReceiveNote?.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.InboundLoanRequest)
                {
                    LoanOrder loanOrder = await _context.LoanOrders.FirstAsync(lo => lo.LoanOrderId == shipmentQualityControl.GoodsReceiveNote.LoanOrderId);

                    loanOrder.StatusEnum = (byte)Domain.Entities.Procurement.LoanOrder.Status.Dispatched;
                    loanOrder.ModifiedUserId = goodsDispatchNote.ModifiedUserId;
                }
            }

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(goodsDispatchNote.DocNumber
                      , Domain.Entities.Administration.Module.DocumentType.GoodsDispatchNotes
                      , Domain.Entities.Common.AuditLog.SUBMIT
                      , goodsDispatchNote.CompanyId.Value
                      , goodsDispatchNote.ModifiedUserId.Value);
        }

        public async Task CancelAsync(int goodsDispatchNoteId, int? modifiedUserId)
        {
            GoodsDispatchNote goodsDispatchNote = await _context.GoodsDispatchNotes.FirstAsync(gdn => gdn.GoodsDispatchNoteId == goodsDispatchNoteId);

            goodsDispatchNote.StatusEnum = (byte)Domain.Entities.Inventory.GoodsDispatchNote.Status.Cancelled;
            goodsDispatchNote.ExpiryDate = DateTime.Now;
            goodsDispatchNote.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();
        }

        public async Task<GoodsDispatchNote> SaveCalculatedValuesAsync(int goodsDispatchNoteId)
        {
            GoodsDispatchNote goodsDispatchNote = await _context.GoodsDispatchNotes.Include(gdn => gdn.GoodsDispatchNoteLines)
                                                                                   .FirstAsync(gdn => gdn.GoodsDispatchNoteId == goodsDispatchNoteId);

            AppSetting appSetting = await _context.AppSettings.FirstAsync(p => p.CompanyId == goodsDispatchNote.CompanyId);
            var taxInclusivePricing = appSetting.TaxInclusivePricing ?? false;

            IEnumerable<GoodsDispatchNoteLine> goodsDispatchNoteLines = goodsDispatchNote.GoodsDispatchNoteLines;

            goodsDispatchNote.GrossValueTotal = goodsDispatchNoteLines.Sum(l => l.GrossValue ?? 0);
            goodsDispatchNote.LineDiscTotal = goodsDispatchNoteLines.Sum(l => l.DiscountValue ?? 0);
            goodsDispatchNote.NetValue = (decimal)goodsDispatchNote.GrossValueTotal - (goodsDispatchNote.LineDiscTotal ?? 0) - (goodsDispatchNote.DocDiscValue ?? 0);
            goodsDispatchNote.TaxValueTotal = goodsDispatchNoteLines.Sum(l => l.TaxValue ?? 0);
            
            if (taxInclusivePricing)
                goodsDispatchNote.FinalValue = (goodsDispatchNote.NetValue ?? 0);
            else
                goodsDispatchNote.FinalValue = (goodsDispatchNote.NetValue ?? 0) + (goodsDispatchNote.TaxValueTotal ?? 0);

            await _context.SaveChangesAsync();

            return goodsDispatchNote;
        }

        public async Task<GoodsDispatchNote> GetByIdToConvertAsync(int goodsDispatchNoteId)
        {
            return await _context.GoodsDispatchNotes
                                  .Include(eo => eo.GoodsDispatchNoteLines)
                                  .AsNoTracking()
                                  .FirstAsync(eo => eo.GoodsDispatchNoteId == goodsDispatchNoteId);
        }

        public async Task ConvertToSalesInvoice(GoodsDispatchNote goodsDispatchNote)
        {
            _context.GoodsDispatchNotes.Attach(goodsDispatchNote);
            _context.Entry(goodsDispatchNote).State = EntityState.Modified;

            await _context.SaveChangesAsync();

        }

        public async Task<int> ConvertToSalesReturnAsync(int id, int userId)
        {
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var record = await _context.GoodsDispatchNotes.Include(p => p.GoodsDispatchNoteLines).Where(p => p.GoodsDispatchNoteId == id).FirstAsync();
            var goodsDispatchNoteLines = record.GoodsDispatchNoteLines;

            if (record.StatusEnum == (byte)Domain.Entities.Inventory.GoodsDispatchNote.Status.ConvertToInvoice)
            {
                SalesInvoice salesInvoice = await _context.SalesInvoices.FirstOrDefaultAsync(p => p.RefDocNumber == record.DocNumber && p.SubmittedDate == null && p.ExpiryDate == null);

                if (salesInvoice != null)
                    throw new Exception("Cannot convert to return. Relevant sales invoice is in progress.");
            }

            var salesReturn = new SalesReturn
            {
                CompanyId = record.CompanyId.Value,
                DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(Domain.Entities.Administration.Module.DocumentType.SalesReturn, record.CompanyId.Value),
                RefDocNumber = record.DocNumber,
                DocDate = DateTime.Now,
                CustomerId = record.CustomerId,
                CustomerReferenceNo = record.CustomerReference,
                CustomerAddress = record.CustomerAddress,
                DeliveryAddress = record.ShippingAddress,
                CurrencyId = record.CurrencyId,
                ExchangeRate = record.ExchangeRate,
                DeliveryDate = record.DeliveryDate,
                PaymentTermId = record.PaymentTermId,
                GrossValueTotal = record.GrossValueTotal,
                LineDiscTotal = record.LineDiscTotal,
                DocDiscPct = record.DocDiscPct,
                DocDiscValue = record.DocDiscValue,
                TaxValueTotal = record.TaxValueTotal,
                NetValue = record.NetValue,
                Remarks = record.Remarks,
                CreatedUserId = userId,
                CreationDate = DateTime.Now
            };

            foreach (var gdnLine in goodsDispatchNoteLines)
            {
                var returnLine = new SalesReturnLine
                {
                    DocUnitOfMeasureId = gdnLine.DocUnitOfMeasureId,
                    DispatchWarehouseId = gdnLine.WarehouseId,
                    ProductId = gdnLine.ProductId,
                    Quantity = gdnLine.Quantity,
                    Price = gdnLine.Price,
                    DiscountPct = gdnLine.DiscountPct,
                    DiscountValue = gdnLine.DiscountValue,
                    GrossValue = gdnLine.GrossValue,
                    TaxGroupId = gdnLine.TaxGroupId,
                    TaxValue = gdnLine.TaxValue,
                    NetValue = gdnLine.NetValue,
                    CreatedUserId = userId,
                    CreationDate = DateTime.Now
                };

                var gdnLineDetails = await _context.GoodsDispatchNoteLineDetails.Where(p => p.GoodsDispatchNoteLineId == gdnLine.GoodsDispatchNoteLineId).ToListAsync();
                foreach (var gdnLineDetail in gdnLineDetails)
                {
                    var returnLineDetail = new SalesReturnLineDetail
                    {
                        SerialNumber = gdnLineDetail.SerialNumber,
                        BatchNumber = gdnLineDetail.BatchNumber,
                        ProductExpiryDate = gdnLineDetail.ProductExpiryDate,
                        LotNumber = gdnLineDetail.LotNumber,
                        WarrantyDate = gdnLineDetail.WarrantyDate,
                        Quantity = gdnLineDetail.Quantity,
                        CreatedUserId = userId,
                        CreationDate = DateTime.Now
                    };

                    returnLine.SalesReturnLineDetails.Add(returnLineDetail);
                }

                salesReturn.SalesReturnLines.Add(returnLine);
            }

            _context.SalesReturns.Add(salesReturn);
            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(salesReturn.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.SalesReturn
                        , Domain.Entities.Common.AuditLog.CREATE
                        , salesReturn.CompanyId
                        , userId);


            transaction.Complete();

            return salesReturn.SalesReturnId;
        }

        public async Task<int> ConvertToPackingListAsync(int id, int modifiedUserId)
        {
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var record = await _context.GoodsDispatchNotes.Include(p => p.GoodsDispatchNoteLines).Where(p => p.GoodsDispatchNoteId == id).FirstAsync();
            record.StatusEnum = (byte)Domain.Entities.Inventory.GoodsDispatchNote.Status.ConvertToPackingList;
            record.ModifiedUserId = modifiedUserId;

            var loadingPlan = await _context.LoadingPlans.Include(p => p.LoadingPlanLines).ThenInclude(p => p.LoadingPlanLineDetails).FirstAsync(p => p.LoadingPlanId == record.LoadingPlanId);
            var commercialInvoice = await _context.SalesInvoices.FindAsync(record.SalesInvoiceId);
            //DocumentType = 35
            var goodsDispatchNoteLines = record.GoodsDispatchNoteLines;

            var packingList = new PackingList
            {
                CompanyId = record.CompanyId.Value,
                GoodsDispatchNoteId = record.GoodsDispatchNoteId,
                DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(Domain.Entities.Administration.Module.DocumentType.PackingList, record.CompanyId.Value),
                DocDate = DateTime.Now,
                RefDocNumber = record.DocNumber,
                CustomerId = record.CustomerId,
                SalesOrderId = record.SalesOrderId,
                TrailerNo = record.ContainerNo,
                ContainerNo = record.VehicleNo,
                SealNo = record.SealNumber,
                DestinationPort = commercialInvoice.DestinationPort,
                Measurement = commercialInvoice.Measurement,
                GrossWeight = commercialInvoice.GrossWeight,
                PlannedShipmentDate = record.DeliveryDate,
                CreatedUserId = modifiedUserId,
                CreationDate = DateTime.Now
            };

            foreach (var gdnLine in goodsDispatchNoteLines)
            {
                var loadingPlanLine = loadingPlan.LoadingPlanLines.First(p => p.ProductId == gdnLine.ProductId);
                var loadingPlanLineDetails = loadingPlanLine.LoadingPlanLineDetails;
                string palletCodes = loadingPlanLineDetails != null ? string.Join(",", loadingPlanLineDetails.Select(p => p.PalletCode).Distinct()) : null;

                var tyerSpec = await _context.TyreSpecifications.FirstOrDefaultAsync(p => p.ProductId == gdnLine.ProductId && p.ExpiryDate == null);
                if (tyerSpec == null)
                    throw new Exception("Tyre specification not found for product.");

                var netWeight = tyerSpec != null ? tyerSpec.NetWeight.Value : 0;
                var tyresPerPallet = tyerSpec != null ? tyerSpec.NoOfTyresPerPallet.Value : 0;
                var tyresPerBox = tyerSpec != null ? tyerSpec.NoOfTyresPerBox.Value : 0;
                var grossWeight = tyerSpec?.GrossWeight ?? 0;

                var packingListLine = new PackingListLine
                {
                    ProductId = gdnLine.ProductId,
                    Quantity = gdnLine.Quantity,
                    TotalNetWeight = loadingPlanLine.TotalNetWeight,
                    GrossWeight = grossWeight * gdnLine.Quantity,
                    TyresPerPallet = tyresPerPallet,
                    TyresPerBox = tyresPerBox,
                    PalletCount = loadingPlanLine.PalletCount,// tyresPerPallet > 0 ? (int)Math.Ceiling((decimal)gdnLine.Quantity / (decimal)tyresPerPallet) : 0,
                    BoxCount = loadingPlanLine.BoxCount,// tyresPerBox > 0 ? (int)Math.Ceiling((decimal)gdnLine.Quantity / (decimal)tyresPerBox) : 0,'
                    LooseTyresCount = loadingPlanLine.LooseTyresCount,
                    SalesOrderLineId = gdnLine.SalesOrderLineId,
                    CustomerReferenceNo = gdnLine.CustomerReferenceNo,
                    PalletNumbers = palletCodes,
                    CreatedUserId = modifiedUserId,
                    CreationDate = DateTime.Now
                };

                packingList.PackingListLines.Add(packingListLine);
            }

            _context.PackingLists.Add(packingList);
            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(packingList.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.PackingList
                        , Domain.Entities.Common.AuditLog.CREATE
                        , packingList.CompanyId
                        , modifiedUserId);

            await _auditLogRepository.SaveAsync(record.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.GoodsDispatchNotes
                        , Domain.Entities.Common.AuditLog.CONVERTED_PACKING_LIST
                        , record.CompanyId.Value
                        , modifiedUserId);

            transaction.Complete();

            return packingList.PackingListId;
        }

        public async Task<int> ConvertToGRNAsync(int id, int modifiedUserId)
        {
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var record = await _context.GoodsDispatchNotes.Include(p => p.LoanOrder).Include(p => p.GoodsDispatchNoteLines).Where(p => p.GoodsDispatchNoteId == id).FirstAsync();
            record.StatusEnum = (byte)Domain.Entities.Inventory.GoodsDispatchNote.Status.ConvertToGRN;
            record.ModifiedUserId = modifiedUserId;

            var grn = new GoodsReceiveNote
            {
                CompanyId = record.CompanyId,
                RefDocNumber = record.DocNumber,
                RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.GoodsDispatchNotes,
                LoanOrderId = record.LoanOrderId,
                SupplierId = record.SupplierId,
                ShippingAddress = record.ShippingAddress,
                SupplementaryManufacturerId = record.LoanOrder?.SupplementaryManufacturerId,
                CustomerId = record.CustomerId,
                DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(_context, Domain.Entities.Administration.Module.DocumentType.GRN, record.CompanyId.Value),
                DocDate = DateTime.Now,
                StatusEnum = (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.New,
                ShipmentPackingMethodId = record.ShipmentPackingMethodId,
                TermsAndConditionsId = record.TermsAndConditions,
                CurrencyId = record.CurrencyId,
                ExchangeRate = record.ExchangeRate,
                PaymentTermId = record.PaymentTermId,
                PortOfShipment = record.PortOfShipment,
                VehicleNo = record.VehicleNo,
                VesselNo = record.VesselNo,
                ContainerNo = record.ContainerNo,
                ShippingTermId = record.ShippingTermId,
                GrossValueTotal = record.GrossValueTotal,
                LineDiscTotal = record.LineDiscTotal,
                DocDiscPct = record.DocDiscPct,
                DocDiscValue = record.DocDiscValue,
                TaxValueTotal = record.TaxValueTotal,
                NetValue = record.NetValue,
                Remarks = record.Remarks,
                CreatedUserId = modifiedUserId,
                CreationDate = DateTime.Now
            };

            if (record.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.InboundSubContractOrder)
            {
                var inboundSubContractOrder = await _subContractOrderRepository.GetByDocNumberAsync(record.CompanyId.Value, record.RefDocNumber);

                if (inboundSubContractOrder.SubContractOrderLines != null)
                {
                    foreach (var line in inboundSubContractOrder.SubContractOrderLines)
                    {
                        if (line.TypeEnum == (byte)Domain.Entities.Procurement.SubContractOrderLine.Type.FinishedItem)
                        {
                            var grnLine = new GoodsReceiveNoteLine
                            {
                                ProductId = line.ProductId,
                                BaseUnitOfMeasureId = line.Product.DefaultUnitOfMeasureId,
                                DocUnitOfMeasureId = line.DocUnitOfMeasureId,
                                Quantity = line.Quantity,
                                ReceivedQuantity = 0,
                                CreatedUserId = modifiedUserId,
                                CreationDate = DateTime.Now
                            };
                            grn.GoodsReceiveNoteLines.Add(grnLine);
                        }
                    }
                }
            }
            else if (record.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.ExchangeOrder)
            {
                var gdnLines = record.GoodsDispatchNoteLines;
                foreach (var gdnLine in gdnLines)
                {
                    var grnLine = new GoodsReceiveNoteLine
                    {
                        ProductId = gdnLine.ProductId,
                        BaseUnitOfMeasureId = gdnLine.BaseUnitOfMeasureId,
                        DocUnitOfMeasureId = gdnLine.DocUnitOfMeasureId,
                        Quantity = gdnLine.Quantity,
                        ReceivedQuantity = 0,
                        TaxGroupId = gdnLine.TaxGroupId,
                        Price = gdnLine.Price,
                        DiscountPct = gdnLine.DiscountPct,
                        DiscountValue = gdnLine.DiscountValue,
                        GrossValue = gdnLine.GrossValue,
                        TaxValue = gdnLine.TaxValue,
                        NetValue = gdnLine.NetValue,
                        UnitCost = gdnLine.UnitCost,
                        SerialNumber = gdnLine.SerialNumber,
                        BatchNumber = gdnLine.BatchNumber,
                        WarrantyDate = gdnLine.WarrantyDate,
                        LotNumber = gdnLine.LotNumber,
                        CreatedUserId = modifiedUserId,
                        CreationDate = DateTime.Now
                    };
                    grn.GoodsReceiveNoteLines.Add(grnLine);
                }
            }
            else
            {
                var gdnLines = record.GoodsDispatchNoteLines;
                foreach (var gdnLine in gdnLines)
                {
                    var grnLine = new GoodsReceiveNoteLine
                    {
                        ProductId = gdnLine.ProductId,
                        BaseUnitOfMeasureId = gdnLine.BaseUnitOfMeasureId,
                        DocUnitOfMeasureId = gdnLine.DocUnitOfMeasureId,
                        Quantity = gdnLine.Quantity,
                        ReceivedQuantity = 0,
                        TaxGroupId = gdnLine.TaxGroupId,
                        Price = gdnLine.Price,
                        DiscountPct = gdnLine.DiscountPct,
                        DiscountValue = gdnLine.DiscountValue,
                        GrossValue = gdnLine.GrossValue,
                        TaxValue = gdnLine.TaxValue,
                        NetValue = gdnLine.NetValue,
                        UnitCost = gdnLine.UnitCost,
                        SerialNumber = gdnLine.SerialNumber,
                        BatchNumber = gdnLine.BatchNumber,
                        WarrantyDate = gdnLine.WarrantyDate,
                        LotNumber = gdnLine.LotNumber,
                        CreatedUserId = modifiedUserId,
                        CreationDate = DateTime.Now
                    };

                    var gdnLineDetails = _context.GoodsDispatchNoteLineDetails.Where(p => p.GoodsDispatchNoteLineId == gdnLine.GoodsDispatchNoteLineId);
                    foreach (var gdnLineDetail in gdnLineDetails)
                    {
                        var grnLineDetail = new GoodsReceiveNoteLineDetail
                        {
                            WarehouseId = gdnLineDetail.WarehouseId,
                            SerialNumber = gdnLineDetail.SerialNumber,
                            BatchNumber = gdnLineDetail.BatchNumber,
                            ProductExpiryDate = gdnLineDetail.ProductExpiryDate,
                            LotNumber = gdnLineDetail.LotNumber,
                            WarrantyDate = gdnLineDetail.WarrantyDate,
                            Quantity = gdnLineDetail.Quantity,
                            CreatedUserId = modifiedUserId,
                            CreationDate = DateTime.Now
                        };

                        grnLine.ReceivedQuantity += grnLineDetail.Quantity;
                        grnLine.GoodsReceiveNoteLineDetails.Add(grnLineDetail);
                    }

                    grn.GoodsReceiveNoteLines.Add(grnLine);
                }
            }

            _context.GoodsReceiveNotes.Add(grn);
            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(grn.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.GRN
                       , Domain.Entities.Common.AuditLog.CREATE
                       , grn.CompanyId.Value
                       , modifiedUserId);

            await _auditLogRepository.SaveAsync(record.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.GoodsDispatchNotes
                       , Domain.Entities.Common.AuditLog.CONVERTED_GRN
                       , record.CompanyId.Value
                       , modifiedUserId);

            transaction.Complete();

            return grn.GoodsReceiveNoteId;
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.GoodsDispatchNoteSummary>> GetSummaries(int companyId)
        {
            var results = from c in _context.GoodsDispatchNotes
                          where c.CompanyId == companyId
                            && c.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.SalesOrder
                            && c.StatusEnum == (byte)Domain.Entities.Inventory.GoodsDispatchNote.Status.Submitted
                          select new Domain.Entities.Inventory.GoodsDispatchNoteSummary
                          {
                              DocDate = c.DocDate,
                              GoodsDispatchNoteId = c.GoodsDispatchNoteId,
                              DocNumber = c.DocNumber,
                              GrossValueTotal = c.GrossValueTotal,
                              NetValue = c.NetValue,
                              LineDiscTotal = c.LineDiscTotal,
                              DocDiscValue = c.DocDiscValue
                          };

            return await results.ToListAsync();

        }

        public async Task<IEnumerable<Domain.Entities.Inventory.GoodsDispatchNoteSummary>> GetByCustomer(int customerId)
        {
            var results = from c in _context.GoodsDispatchNotes
                          where c.CustomerId == customerId
                            //&& c.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.SalesInvoice
                            && (c.StatusEnum == (byte)Domain.Entities.Inventory.GoodsDispatchNote.Status.Submitted
                                || c.StatusEnum == (byte)Domain.Entities.Inventory.GoodsDispatchNote.Status.ConvertToInvoice)
                          select new Domain.Entities.Inventory.GoodsDispatchNoteSummary
                          {
                              DocDate = c.DocDate,
                              GoodsDispatchNoteId = c.GoodsDispatchNoteId,
                              DocNumber = c.DocNumber,
                              GrossValueTotal = c.GrossValueTotal,
                              NetValue = c.NetValue,
                              LineDiscTotal = c.LineDiscTotal,
                              DocDiscValue = c.DocDiscValue
                          };

            return await results.ToListAsync();

        }

        public async Task<GoodsDispatchNote> GetByDocNumber(int companyId, string docNumber)
        {
            return await _context.GoodsDispatchNotes.FirstOrDefaultAsync(c => c.DocNumber == docNumber && c.CompanyId == companyId);
        }

        public async Task<IEnumerable<GoodsDispatchNoteLine>> GetLinesByDocNumber(int companyId, string docNumber)
        {
            var record = await this._context.GoodsDispatchNotes.Where(c => c.DocNumber == docNumber && c.CompanyId == companyId).FirstOrDefaultAsync();

            return await this._context.GoodsDispatchNoteLines.Include(c => c.GoodsDispatchNoteLineDetails).Where(c => c.GoodsDispatchNoteId == record.GoodsDispatchNoteId).ToListAsync();
        }

        public async Task<GoodsDispatchNote> GetGoodsDispatchNoteByDocNumber(int companyId, string docNumber)
        {
            return await _context.GoodsDispatchNotes.FirstOrDefaultAsync(gdn => gdn.DocNumber == docNumber && gdn.CompanyId == companyId);
        }

        public async Task SendForApprovalAsync(int id, int companyId, int userId)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var gdn = await _context.GoodsDispatchNotes.FindAsync(id);

            IEnumerable<Model.GoodsDispatchNoteLine> goodsDispatchNoteLines = await this.goodsDispatchNoteLineRepository.GetByHeaderId(id);
            bool hasLines = goodsDispatchNoteLines.Count() > 0;

            if (!hasLines)
                throw new Exception("Cannot send for approval without lines.");

            foreach (var line in goodsDispatchNoteLines)
            {
                IEnumerable<GoodsDispatchNoteLineDetail> details = line.GoodsDispatchNoteLineDetails;
                if (details.Count() == 0)
                    throw new Exception("Line Details Not Found");

                if (line.Quantity != details.Sum(p => p.Quantity))
                    throw new Exception("Sum of the line detail qty must be equal to the GDN line qty");

                foreach (var item in details)
                {
                    var warehouseProducts = await warehouseProductsRepository.GetProductDetails(item.WarehouseId.Value, line.ProductId.Value, item.SerialNumber, item.BatchNumber);
                    decimal reqQty = item.Quantity.Value;

                    var productUOM = await _productUnitOfMeasuresRepository.GetAsync(line.ProductId.Value, line.DocUnitOfMeasureId.Value);
                }
            }

            var workFlows = _context.WorkFlows.Include(p => p.WorkFlowLines)
                    .Where(p => p.DocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.GoodsDispatchNotes
                        && p.DocStatusEnum == (byte)Domain.Entities.Common.WorkFlow.TxnStatus.New
                        && p.StatusEnum == (byte)Domain.Entities.Common.WorkFlow.Status.Submitted
                        && p.CompanyId == companyId);

            if (workFlows.Count() == 0)
                throw new Exception("Work flows not found.");
            if (workFlows.Count() > 1)
                throw new Exception("More than one work flow found.");

            var workFlow = await workFlows.SingleAsync();
            var workFlowLines = workFlow.WorkFlowLines.Where(p => p.SequenceNumber == 1);
            if (workFlowLines.Count() == 0)
                throw new Exception("Invalid work flow line sequence numbers.");

            var txnWorkFlow = new TxnWorkFlow
            {
                CompanyId = companyId,
                WorkFlowId = workFlow.WorkFlowId,
                StatusEnum = (byte)Domain.Entities.Common.TxnWorkFlow.Status.PendingApproval,
                CreatedUserId = userId,
                CreationDate = DateTime.Now
            };

            foreach (var workFlowLine in workFlowLines)
            {
                var txnWorkFlowLine = new TxnWorkFlowLine
                {
                    WorkFlowLineId = workFlowLine.WorkFlowLineId,
                    SequenceNumber = workFlowLine.SequenceNumber,
                    DesignationId = workFlowLine.UserId.HasValue ? null : workFlowLine.DesignationId,
                    UserId = workFlowLine.UserId,
                    CombinationEnum = workFlowLine.CombinationEnum,
                    StatusEnum = (byte)Domain.Entities.Common.TxnWorkFlow.Status.PendingApproval,
                    CreatedUserId = userId,
                    CreationDate = DateTime.Now
                };

                txnWorkFlow.TxnWorkFlowLines.Add(txnWorkFlowLine);
            }

            _context.TxnWorkFlows.Add(txnWorkFlow);

            gdn.TxnWorkFlow = txnWorkFlow;
            gdn.ModifiedUserId = userId;
            gdn.StatusEnum = (byte)Domain.Entities.Inventory.GoodsDispatchNote.Status.PendingApproval;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(gdn.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.GoodsDispatchNotes
                       , Domain.Entities.Common.AuditLog.PENDING_APPROVAL
                       , gdn.CompanyId.Value
                       , userId);

            transactionScope.Complete();
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.GoodsDispatchNote>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            using (SqlConnection connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
            {
                var result = await connection.QueryAsync<Domain.Entities.Inventory.GoodsDispatchNote>("GetGoodsDispatchNotesForApproval",
                        new { CompanyId = companyId, UserId = userId, StartDate = startDate, EndDate = endDate },
                        commandType: CommandType.StoredProcedure);

                return result;
            }
        }

        public async Task UpdateWorkFlowStatusAsync(int id, int txnWorkFlowId, int txnWorkFlowLineId, Domain.Entities.Common.TxnWorkFlow.Status status, int userId)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var gdn = await _context.GoodsDispatchNotes.Include(p => p.GoodsDispatchNoteLines).FirstAsync(p => p.GoodsDispatchNoteId == id);

            if (gdn.SalesOrderId > 0)
            {
                IEnumerable<Model.SalesOrderLine> salesOrderLines = await _context.SalesOrderLines.Where(p => p.SalesOrderId == gdn.SalesOrderId).ToListAsync();
                IEnumerable<Model.GoodsDispatchNoteLine> gdnLines = await _context.GoodsDispatchNoteLines.Include(p => p.GoodsDispatchNote).Where(p => p.GoodsDispatchNote.SalesOrderId == gdn.SalesOrderId && p.GoodsDispatchNote.SubmittedDate != null).ToListAsync();

                foreach (var line in gdn.GoodsDispatchNoteLines)
                {
                    decimal salesOrderLineQty = Convert.ToDecimal(salesOrderLines.Where(p => p.ProductId == line.ProductId && p.Price == line.Price).Sum(p => p.Quantity ?? 0));
                    decimal gdnLineQty = Convert.ToDecimal(gdnLines.Where(p => p.ProductId == line.ProductId && p.Price == line.Price).Sum(p => p.Quantity ?? 0));
                    decimal balanceQty = salesOrderLineQty - gdnLineQty;

                    if (line.Quantity > balanceQty)
                        throw new Exception("GDN qty cannot exceed the sales order qty");
                }
            }

            var txnWorkFlow = await _context.TxnWorkFlows.Include(p => p.TxnWorkFlowLines).FirstAsync(p => p.TxnWorkFlowId == txnWorkFlowId);
            var txnWorkFlowLines = txnWorkFlow.TxnWorkFlowLines;
            var txnWorkFlowLine = await _context.TxnWorkFlowLines.FindAsync(txnWorkFlowLineId);

            var workFlowLines = await _context.WorkFlowLines.Where(p => p.WorkFlowId == txnWorkFlow.WorkFlowId).ToListAsync();

            txnWorkFlowLine.ModifiedUserId = userId;
            txnWorkFlowLine.StatusEnum = (byte)status;
            txnWorkFlowLine.ModifiedDate = DateTime.Now;

            if (status == Domain.Entities.Common.TxnWorkFlow.Status.Approved)
            {
                if (txnWorkFlowLine.CombinationEnum == (byte)Domain.Entities.Common.WorkFlowLine.Combination.AND)
                {
                    var sameLevelPendingLines = txnWorkFlowLines.Where(p => p.StatusEnum == (byte)Domain.Entities.Common.TxnWorkFlow.Status.PendingApproval && p.TxnWorkFlowLineId != txnWorkFlowLineId);
                    if (sameLevelPendingLines.Count() == 0)
                    {
                        int nextSequenceNumber = txnWorkFlowLine.SequenceNumber + 1;
                        var nextLevelPendingLines = workFlowLines.Where(p => p.SequenceNumber == nextSequenceNumber);

                        if (nextLevelPendingLines.Count() == 0)
                        {
                            txnWorkFlow.StatusEnum = (byte)Domain.Entities.Common.TxnWorkFlow.Status.Approved;
                            txnWorkFlow.ModifiedUserId = userId;

                            string aodNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(DocumentType.AdviceOfDispatch, gdn.CompanyId.Value);
                            string gatePassNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(DocumentType.GatePass, gdn.CompanyId.Value);

                            var totalCostOfProducts = new Dictionary<int, decimal>();

                            foreach (var line in gdn.GoodsDispatchNoteLines)
                            {
                                IEnumerable<Model.GoodsDispatchNoteLineDetail> details = await _context.GoodsDispatchNoteLineDetails.Where(p => p.GoodsDispatchNoteLineId == line.GoodsDispatchNoteLineId && p.ExpiryDate == null).ToListAsync();
                                if (details.Count() == 0)
                                    throw new Exception("Line Details Not Found");

                                if (line.Quantity != details.Sum(p => p.Quantity))
                                    throw new Exception("Sum of the line detail qty must be equal to the GDN line qty");

                                decimal totalCost = 0;

                                foreach (var item in details)
                                {
                                    var warehouseProducts = await warehouseProductsRepository.GetProductDetails(item.WarehouseId.Value, line.ProductId.Value, item.SerialNumber, item.BatchNumber);
                                    decimal reqQty = item.Quantity.Value;

                                    var productUOM = await _productUnitOfMeasuresRepository.GetAsync(line.ProductId.Value, line.DocUnitOfMeasureId.Value);

                                    long qty = Convert.ToInt64(reqQty * (productUOM.Conversion ?? 0));

                                    long transferQty = 0;
                                    foreach (var stockLine in warehouseProducts)
                                    {
                                        if (stockLine.AllocatedQuantity > qty)
                                        {
                                            stockLine.AllocatedQuantity -= qty;
                                            transferQty = qty;
                                            reqQty = 0;
                                        }
                                        else
                                        {
                                            reqQty -= stockLine.AllocatedQuantity.Value;
                                            transferQty = stockLine.AllocatedQuantity.Value;
                                            stockLine.AllocatedQuantity = 0;
                                        }

                                        if (stockLine.AllocatedQuantity < 0)
                                            throw new Exception("Stock cannot be minus");

                                        totalCost += (stockLine.UnitCost ?? 0) * transferQty;

                                        #region Insert stock transaction to TxnLineHistory
                                        var txnLineHistory = new Model.TxnLineHistory
                                        {
                                            CompanyId = stockLine.CompanyId,
                                            RefDocId = gdn.GoodsDispatchNoteId,
                                            RefDocTypeEnum = (byte)DocumentType.GoodsDispatchNotes,
                                            RefDocNumber = gdn.DocNumber,
                                            SrcWarehouseId = stockLine.WarehouseId,
                                            ProductId = stockLine.ProductId,
                                            LotNumber = stockLine.LotNumber,
                                            BatchNumber = stockLine.BatchNumber,
                                            SerialNumber = stockLine.SerialNumber,
                                            UnitCost = stockLine.UnitCost,
                                            UnitOfMeasureId = stockLine.UnitOfMeasureId,
                                            Quantity = -transferQty,
                                            CreatedUserId = gdn.ModifiedUserId,
                                            CreationDate = DateTime.Now
                                        };

                                        await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                                        #endregion

                                        if (reqQty == 0)
                                            break;
                                    }
                                    if (reqQty > 0)
                                    {
                                        throw new Exception("Not enough stock for " + line.Product.ProductDescription);
                                    }
                                }

                                if (totalCostOfProducts.ContainsKey(line.ProductId.Value))
                                    totalCostOfProducts[line.ProductId.Value] += totalCost;
                                else
                                    totalCostOfProducts.Add(line.ProductId.Value, totalCost);
                            }

                            gdn.Aodnumber = aodNumber;
                            gdn.GatePassNumber = gatePassNumber;
                            gdn.StatusEnum = (byte)Domain.Entities.Inventory.GoodsDispatchNote.Status.Submitted;
                            gdn.SubmittedDate = DateTime.Now;
                            gdn.ModifiedUserId = userId;

                            if (gdn.RefDocTypeEnum == (byte)DocumentType.OutboundLoanRequest)
                            {
                                LoanOrder loanOrder = await _context.LoanOrders.FirstAsync(lo => lo.LoanOrderId == gdn.LoanOrderId);

                                loanOrder.StatusEnum = (byte)Domain.Entities.Procurement.LoanOrder.Status.Dispatched;
                                loanOrder.ModifiedUserId = userId;
                            }
                            else if (gdn.RefDocTypeEnum == (byte)DocumentType.ShipmentQC)
                            {
                                ShipmentQualityControl shipmentQualityControl = await _context.ShipmentQualityControls
                                                                                              .Include(sqc => sqc.GoodsReceiveNote)
                                                                                              .AsNoTracking()
                                                                                              .FirstAsync(sqc => sqc.DocNumber == gdn.RefDocNumber && sqc.CompanyId == gdn.CompanyId);

                                if (shipmentQualityControl.GoodsReceiveNote?.RefDocTypeEnum == (byte)DocumentType.InboundLoanRequest)
                                {
                                    LoanOrder loanOrder = await _context.LoanOrders.FirstAsync(lo => lo.LoanOrderId == shipmentQualityControl.GoodsReceiveNote.LoanOrderId);

                                    loanOrder.StatusEnum = (byte)Domain.Entities.Procurement.LoanOrder.Status.Dispatched;
                                    loanOrder.ModifiedUserId = userId;
                                }
                            }

                            IEnumerable<Model.GeneralLedgerLine> generalLedgerLines = await GetLedgerLinesAsync(gdn, totalCostOfProducts);

                            if (generalLedgerLines.Count() > 0)
                            {
                                foreach (var li in generalLedgerLines)
                                {
                                    li.DepartmentId = gdn.DepartmentId;
                                }

                                decimal creditTotal = Math.Round(generalLedgerLines.Where(li => li.IsCr).Sum(li => li.OriginalAmount), 2);
                                decimal debitTotal = Math.Round(generalLedgerLines.Where(li => !li.IsCr).Sum(li => li.OriginalAmount), 2);

                                if (creditTotal != debitTotal)
                                    throw new Exception("Unbalanced Ledger.");

                            }

                            await _auditLogRepository.SaveAsync(gdn.DocNumber
                               , Domain.Entities.Administration.Module.DocumentType.GoodsDispatchNotes
                               , Domain.Entities.Common.AuditLog.SUBMIT
                               , gdn.CompanyId.Value
                               , userId);
                        }
                        else
                        {
                            foreach (var workFlowLine in nextLevelPendingLines)
                            {
                                var newTxnWorkFlowLine = new TxnWorkFlowLine
                                {
                                    WorkFlowLineId = workFlowLine.WorkFlowLineId,
                                    SequenceNumber = workFlowLine.SequenceNumber,
                                    DesignationId = workFlowLine.DesignationId,
                                    UserId = workFlowLine.UserId,
                                    CombinationEnum = workFlowLine.CombinationEnum,
                                    StatusEnum = (byte)Domain.Entities.Common.TxnWorkFlow.Status.PendingApproval,
                                    CreatedUserId = userId,
                                    CreationDate = DateTime.Now
                                };

                                txnWorkFlow.TxnWorkFlowLines.Add(newTxnWorkFlowLine);
                            }
                        }

                    }
                }
                else // N/A , OR
                {
                    var sameLevelPendingLines = txnWorkFlowLines.Where(p => p.StatusEnum == (byte)Domain.Entities.Common.TxnWorkFlow.Status.PendingApproval && p.TxnWorkFlowLineId != txnWorkFlowLineId);
                    foreach (var workFlowLine in sameLevelPendingLines)
                    {
                        workFlowLine.StatusEnum = (byte)Domain.Entities.Common.TxnWorkFlow.Status.NA;
                        workFlowLine.ExpiryDate = DateTime.Now;
                    }

                    int nextSequenceNumber = txnWorkFlowLine.SequenceNumber + 1;
                    var nextLevelPendingLines = workFlowLines.Where(p => p.SequenceNumber == nextSequenceNumber);

                    if (nextLevelPendingLines.Count() == 0)
                    {
                        txnWorkFlow.StatusEnum = (byte)Domain.Entities.Common.TxnWorkFlow.Status.Approved;
                        txnWorkFlow.ModifiedUserId = userId;

                        string aodNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(DocumentType.AdviceOfDispatch, gdn.CompanyId.Value);
                        string gatePassNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(DocumentType.GatePass, gdn.CompanyId.Value);

                        var totalCostOfProducts = new Dictionary<int, decimal>();

                        foreach (var line in gdn.GoodsDispatchNoteLines)
                        {
                            IEnumerable<Model.GoodsDispatchNoteLineDetail> details = await _context.GoodsDispatchNoteLineDetails.Where(p => p.GoodsDispatchNoteLineId == line.GoodsDispatchNoteLineId && p.ExpiryDate == null).ToListAsync();
                            if (details.Count() == 0)
                                throw new Exception("Line Details Not Found");

                            if (line.Quantity != details.Sum(p => p.Quantity))
                                throw new Exception("Sum of the line detail qty must be equal to the GDN line qty");

                            decimal totalCost = 0;

                            foreach (var item in details)
                            {
                                var warehouseProducts = await warehouseProductsRepository.GetProductDetails(item.WarehouseId.Value, line.ProductId.Value, item.SerialNumber, item.BatchNumber);
                                decimal reqQty = item.Quantity.Value;

                                var productUOM = await _productUnitOfMeasuresRepository.GetAsync(line.ProductId.Value, line.DocUnitOfMeasureId.Value);

                                long qty = Convert.ToInt64(reqQty * (productUOM.Conversion ?? 0));

                                long transferQty = 0;
                                foreach (var stockLine in warehouseProducts)
                                {
                                    if (stockLine.AllocatedQuantity > qty)
                                    {
                                        stockLine.AllocatedQuantity -= qty;
                                        transferQty = qty;
                                        reqQty = 0;
                                    }
                                    else
                                    {
                                        reqQty -= stockLine.AllocatedQuantity.Value;
                                        transferQty = stockLine.AllocatedQuantity.Value;
                                        stockLine.AllocatedQuantity = 0;
                                    }

                                    if (stockLine.AllocatedQuantity < 0)
                                        throw new Exception("Stock cannot be minus");

                                    totalCost += (stockLine.UnitCost ?? 0) * transferQty;

                                    #region Insert stock transaction to TxnLineHistory
                                    var txnLineHistory = new Model.TxnLineHistory
                                    {
                                        CompanyId = stockLine.CompanyId,
                                        RefDocId = gdn.GoodsDispatchNoteId,
                                        RefDocTypeEnum = (byte)DocumentType.GoodsDispatchNotes,
                                        RefDocNumber = gdn.DocNumber,
                                        SrcWarehouseId = stockLine.WarehouseId,
                                        ProductId = stockLine.ProductId,
                                        LotNumber = stockLine.LotNumber,
                                        BatchNumber = stockLine.BatchNumber,
                                        SerialNumber = stockLine.SerialNumber,
                                        UnitCost = stockLine.UnitCost,
                                        UnitOfMeasureId = stockLine.UnitOfMeasureId,
                                        Quantity = -transferQty,
                                        CreatedUserId = gdn.ModifiedUserId,
                                        CreationDate = DateTime.Now
                                    };

                                    await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                                    #endregion

                                    if (reqQty == 0)
                                        break;
                                }
                                if (reqQty > 0)
                                {
                                    throw new Exception("Not enough stock for " + line.Product.ProductDescription);
                                }
                            }

                            if (totalCostOfProducts.ContainsKey(line.ProductId.Value))
                                totalCostOfProducts[line.ProductId.Value] += totalCost;
                            else
                                totalCostOfProducts.Add(line.ProductId.Value, totalCost);
                        }

                        gdn.Aodnumber = aodNumber;
                        gdn.GatePassNumber = gatePassNumber;
                        gdn.StatusEnum = (byte)Domain.Entities.Inventory.GoodsDispatchNote.Status.Submitted;
                        gdn.SubmittedDate = DateTime.Now;
                        gdn.ModifiedUserId = userId;

                        if (gdn.RefDocTypeEnum == (byte)DocumentType.OutboundLoanRequest)
                        {
                            LoanOrder loanOrder = await _context.LoanOrders.FirstAsync(lo => lo.LoanOrderId == gdn.LoanOrderId);

                            loanOrder.StatusEnum = (byte)Domain.Entities.Procurement.LoanOrder.Status.Dispatched;
                            loanOrder.ModifiedUserId = userId;
                        }
                        else if (gdn.RefDocTypeEnum == (byte)DocumentType.ShipmentQC)
                        {
                            ShipmentQualityControl shipmentQualityControl = await _context.ShipmentQualityControls
                                                                                          .Include(sqc => sqc.GoodsReceiveNote)
                                                                                          .AsNoTracking()
                                                                                          .FirstAsync(sqc => sqc.DocNumber == gdn.RefDocNumber && sqc.CompanyId == gdn.CompanyId);

                            if (shipmentQualityControl.GoodsReceiveNote?.RefDocTypeEnum == (byte)DocumentType.InboundLoanRequest)
                            {
                                LoanOrder loanOrder = await _context.LoanOrders.FirstAsync(lo => lo.LoanOrderId == shipmentQualityControl.GoodsReceiveNote.LoanOrderId);

                                loanOrder.StatusEnum = (byte)Domain.Entities.Procurement.LoanOrder.Status.Dispatched;
                                loanOrder.ModifiedUserId = userId;
                            }
                        }

                        IEnumerable<Model.GeneralLedgerLine> generalLedgerLines = await GetLedgerLinesAsync(gdn, totalCostOfProducts);

                        if (generalLedgerLines.Count() > 0)
                        {
                            foreach (var li in generalLedgerLines)
                            {
                                li.DepartmentId = gdn.DepartmentId;
                            }

                            decimal creditTotal = Math.Round(generalLedgerLines.Where(li => li.IsCr).Sum(li => li.OriginalAmount), 2);
                            decimal debitTotal = Math.Round(generalLedgerLines.Where(li => !li.IsCr).Sum(li => li.OriginalAmount), 2);

                            if (creditTotal != debitTotal)
                                throw new Exception("Unbalanced Ledger.");
                        }

                        await _auditLogRepository.SaveAsync(gdn.DocNumber
                           , Domain.Entities.Administration.Module.DocumentType.GoodsDispatchNotes
                           , Domain.Entities.Common.AuditLog.SUBMIT
                           , gdn.CompanyId.Value
                           , userId);
                    }
                    else
                    {
                        foreach (var workFlowLine in nextLevelPendingLines)
                        {
                            var newTxnWorkFlowLine = new TxnWorkFlowLine
                            {
                                WorkFlowLineId = workFlowLine.WorkFlowLineId,
                                SequenceNumber = workFlowLine.SequenceNumber,
                                DesignationId = workFlowLine.DesignationId,
                                UserId = workFlowLine.UserId,
                                CombinationEnum = workFlowLine.CombinationEnum,
                                StatusEnum = (byte)Domain.Entities.Common.TxnWorkFlow.Status.PendingApproval,
                                CreatedUserId = userId,
                                CreationDate = DateTime.Now
                            };

                            txnWorkFlow.TxnWorkFlowLines.Add(newTxnWorkFlowLine);
                        }
                    }
                }
            }   //Approved
            else
            {
                txnWorkFlow.StatusEnum = (byte)Domain.Entities.Common.TxnWorkFlow.Status.Rejected;
                txnWorkFlow.ModifiedUserId = userId;

                gdn.StatusEnum = (byte)Domain.Entities.Inventory.GoodsDispatchNote.Status.Rejected;
                gdn.ModifiedUserId = userId;

                foreach (var line in gdn.GoodsDispatchNoteLines)
                {
                    IEnumerable<Model.GoodsDispatchNoteLineDetail> details = await _context.GoodsDispatchNoteLineDetails.Where(p => p.GoodsDispatchNoteLineId == line.GoodsDispatchNoteLineId && p.ExpiryDate == null).ToListAsync();
                    if (details.Count() == 0)
                        throw new Exception("Line Details Not Found");

                    if (line.Quantity != details.Sum(p => p.Quantity))
                        throw new Exception("Sum of the line detail qty must be equal to the GDN line qty");

                    foreach (var item in details)
                    {
                        var warehouseProducts = await this.warehouseProductsRepository.GetProductDetails(item.WarehouseId.Value, line.ProductId.Value, item.SerialNumber, item.BatchNumber);
                        decimal reqQty = item.Quantity.Value;

                        var productUOM = await _productUnitOfMeasuresRepository.GetAsync(line.ProductId.Value, line.DocUnitOfMeasureId.Value);

                        long qty = Convert.ToInt64(reqQty * (productUOM.Conversion ?? 0));

                        long transferQty = 0;
                        foreach (var stockLine in warehouseProducts)
                        {
                            if (stockLine.AllocatedQuantity > qty)
                            {
                                stockLine.AllocatedQuantity -= qty;
                                stockLine.OnHandQuantity += qty;
                                transferQty = qty;
                                reqQty = 0;
                            }
                            else
                            {
                                reqQty -= stockLine.AllocatedQuantity.Value;
                                transferQty = stockLine.AllocatedQuantity.Value;
                                stockLine.OnHandQuantity += stockLine.AllocatedQuantity.Value;
                                stockLine.AllocatedQuantity = 0;
                            }

                            if (stockLine.OnHandQuantity < 0)
                                throw new Exception("Stock cannot be minus");

                            if (reqQty == 0)
                                break;
                        }
                        if (reqQty > 0)
                        {
                            throw new Exception("Not enough stock for " + line.Product.ProductDescription);
                        }
                    }
                }

                await _auditLogRepository.SaveAsync(gdn.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.GoodsDispatchNotes
                       , Domain.Entities.Common.AuditLog.REJECTED
                       , gdn.CompanyId.Value
                       , userId);
            }

            await _context.SaveChangesAsync();

            transactionScope.Complete();
        }
        private async Task<IEnumerable<Model.GeneralLedgerLine>> GetLedgerLinesAsync(Model.GoodsDispatchNote goodsDispatchNote, Dictionary<int, decimal> totalCostOfProducts)
        {
            int baseCurrencyId = 79;
            var generalLedgerLines = new List<Model.GeneralLedgerLine>();
            byte? refDocTypeEnum = goodsDispatchNote.RefDocTypeEnum;

            if (refDocTypeEnum == (byte)DocumentType.ShipmentQC)
            {
                Model.GoodsReceiveNote goodsReceiveNote = (await _shipmentQualityControlsRepository.GetByDocNumberAsync(goodsDispatchNote.CompanyId.Value, goodsDispatchNote.RefDocNumber)).GoodsReceiveNote;

                if (goodsReceiveNote.RefDocTypeEnum == (byte)DocumentType.InboundLoanRequest || goodsReceiveNote.RefDocTypeEnum == (byte)DocumentType.OutboundSubContractOrder)
                    refDocTypeEnum = goodsReceiveNote.RefDocTypeEnum;
            }

            generalLedgerLines.ForEach(li =>
            {
                li.CompanyId = goodsDispatchNote.CompanyId;
                li.CreationDate = DateTime.Now;
                li.Date = goodsDispatchNote.DocDate;
                li.ModifiedUserId = goodsDispatchNote.ModifiedUserId;
                li.SupplierId = goodsDispatchNote.SupplierId;
                li.CustomerId = goodsDispatchNote.CustomerId;
                li.LinkTxnId = goodsDispatchNote.GoodsDispatchNoteId;
                li.LinkTxnDocNumber = goodsDispatchNote.DocNumber;
                li.LinkTxnDocType = (byte)DocumentType.GoodsDispatchNotes;
                li.LinkSourceDocType = refDocTypeEnum;
                li.CurrencyId = goodsDispatchNote.CurrencyId;
                li.ExchangeRate = goodsDispatchNote.ExchangeRate;
                li.OriginalAmountInDocCurrency = li.OriginalAmount;
                li.OriginalAmount = goodsDispatchNote.CurrencyId != baseCurrencyId ? (li.OriginalAmount * (goodsDispatchNote.ExchangeRate ?? 0)) : li.OriginalAmount;
                li.BalanceAmount = li.OriginalAmount;
            });

            return generalLedgerLines;
        }
		Task IGoodsDispatchNoteRepository.ReverseAsync(int goodsDispatchNoteId, int? modifiedUserId)
		{
			throw new NotImplementedException();
		}
	}
}
