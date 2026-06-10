using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Procurement;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Domain.Services.Inventory;
using Microsoft.Data.SqlClient;
using System.Data;
using Dapper;

namespace Retail.ERP.Channel.Sql.Repositories.Procurement
{
    public class PurchaseOrderRepository : IPurchaseOrderRepository
    {
        private readonly IAppSettingsRepository _appSettingsRepository;
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly ICurrencyRepository _currencyRepository;
        private readonly ISuppliersRepository _suppliersRepository;
        private readonly IProductRepository _productRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IServiceInvoiceRepository _serviceInvoiceRepository;
        private readonly IWarehouseProductsRepository _warehouseProductsRepository;
        private readonly IProductUnitOfMeasuresRepository _productUnitOfMeasuresRepository;

        private readonly IWarehouseProductService _warehouseProductService;
        private readonly MarangoniERPContext _context;
        private readonly IUsersRepository _usersRepository;

        public PurchaseOrderRepository(MarangoniERPContext context
            , ICurrencyRepository currencyRepository
            , ICompanyRepository companyRepository
            , IDocCodeConfigRepository docCodeConfigRepository
            , ISuppliersRepository suppliersRepository
            , IProductRepository productRepository
            , IAuditLogRepository auditLogRepository
            , IWarehouseProductService warehouseProductService
            , IServiceInvoiceRepository serviceInvoiceRepository
            , IUsersRepository usersRepository
            , IAppSettingsRepository appSettingsRepository
            , IWarehouseProductsRepository warehouseProductsRepository
            , IProductUnitOfMeasuresRepository productUnitOfMeasuresRepository)
        {
            _currencyRepository = currencyRepository;
            _companyRepository = companyRepository;
            _docCodeConfigRepository = docCodeConfigRepository;
            _suppliersRepository = suppliersRepository;
            _productRepository = productRepository;
            _auditLogRepository = auditLogRepository;
            _serviceInvoiceRepository = serviceInvoiceRepository;
            _warehouseProductService = warehouseProductService;
            _appSettingsRepository = appSettingsRepository;
            _warehouseProductsRepository = warehouseProductsRepository;
            _productUnitOfMeasuresRepository = productUnitOfMeasuresRepository;
            _usersRepository = usersRepository;

            _context = context;
        }

        public class PurchaseOrderCreationResult
        {
            public bool Success { get; set; }
            public int PoId { get; set; }
            public string Message { get; set; }
        }

        public async Task<PurchaseOrderCreationResult> CreatePurchaseOrderFromPRDocNumbers(string prDocNumbers, int userId)
        {
            try
            {
                var parameterPRNs = new SqlParameter("@PRNNumbers", prDocNumbers);

                // Optional: Capture returned PO ID if the SP is modified to return it
                var outputPoId = new SqlParameter
                {
                    ParameterName = "@PoId",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Output
                };

                // Execute stored procedure
                await _context.Database.ExecuteSqlRawAsync(
            "EXEC sp_CreatePurchaseOrdersFromPRNs @PRNNumbers", parameterPRNs);

                // Optionally fetch PoId from output param if SP is changed to support it
                // var poId = (int)outputPoId.Value;

                return new PurchaseOrderCreationResult
                {
                    Success = true,
                    PoId = 3540, // Replace with poId if your SP returns it
                    Message = "Purchase Order created successfully using stored procedure."
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Error executing stored procedure for PO creation: " + ex.Message, ex);
            }
        }


        public async Task<PurchaseOrder> FindByIdAsync(int id)
        {
            return await _context.PurchaseOrders.Include(po => po.PurchaseOrderLines)
                                                .Include(po => po.PurchaseOrderSalesInvoices)
                                                .Include(po => po.PurchaseOrderLines)
                                                    .ThenInclude(po => po.PurchaseOrderLineDetails)
                                                .FirstOrDefaultAsync(c => c.PurchaseOrderId == id);
        }

        public async Task<IEnumerable<PurchaseOrder>> GetActiveAllBySupplierAsync(int companyId, int supplierId)
        {
            return await _context.PurchaseOrders.Where(s => s.CompanyId == companyId
                            && s.SupplierId == supplierId
                            && s.ExpiryDate == null
                            && s.StatusEnum != (byte)Domain.Entities.Procurement.PurchaseOrder.Status.New
                            && s.StatusEnum != (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Cancelled
                            && s.StatusEnum != (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Reversed).ToListAsync();
        }

        public async Task<IEnumerable<Domain.Entities.Procurement.PurchaseOrder>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate, byte typeEnum)
        {
            var user = await _usersRepository.GetIsDepartmentFilterByUserIdAsync(userId);
            List<int?> departmentIds = user.UserDepartments.Where(p => p.ExpiryDate == null).Select(p => (int?)p.DepartmentId).ToList();

            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            var result = from q in _context.PurchaseOrders
                         join qu in _context.Quotations on q.QuotationId equals qu.QuotationId into qu_join
                         from qu in qu_join.DefaultIfEmpty()
                         join g in _context.GoodsReceiveNotes on q.GoodsReceiveNoteId equals g.GoodsReceiveNoteId into g_join
                         from g in g_join.DefaultIfEmpty()
                         join s in _context.Suppliers on q.SupplierId equals s.SupplierId
                         where q.CompanyId == companyId
                            && q.DocDate >= startDate
                            && q.DocDate < endDate
                            && q.TypeEnum == typeEnum
                            && (user.IsFilteredByDepartment == false || (user.IsFilteredByDepartment == true && departmentIds.Contains(q.DepartmentId)))
                         select new Domain.Entities.Procurement.PurchaseOrder
                         {
                             CompanyId = q.CompanyId,
                             PurchaseOrderId = q.PurchaseOrderId,
                             DocNumber = q.DocNumber,
                             RefDocNumber = qu.DocNumber,
                             GRNDocNumber = g.DocNumber,
                             DocDate = q.DocDate,
                             DepartmentId = q.DepartmentId,
                             SupplierCode = s.SupplierCode,
                             SupplierName = s.SupplierName,
                             TypeEnum = q.TypeEnum,
                             StatusEnum = q.StatusEnum,
                             StatusName = q.StatusEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Status.New ? "New"
                                : q.StatusEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Submitted ? "Submitted"
                                : q.StatusEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Shipped ? "Shipped"
                                : q.StatusEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Status.ReachedPort ? "Reached Port"
                                : q.StatusEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Converted ? "Converted"
                                : q.StatusEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Confirmed ? "Confirmed"
                                : q.StatusEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Status.PendingApproval ? "Pending Approval"
                                : q.StatusEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Approved ? "Approved"
                                : q.StatusEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Rejected ? "Rejected"
                                : q.StatusEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Cancelled ? "Cancelled" : "-",
                             VersionNo = q.VersionNo,
                             NetValue = q.NetValue,
                             TaxValueTotal = q.TaxValueTotal ?? 0,
                             FinalValue = q.FinalValue ?? q.NetValue + (q.TaxValueTotal ?? 0),
                             CreationDate = q.CreationDate,
                             SubmittedDate = q.SubmittedDate,
                             ExpectedDate = q.ExpectedDate,
                             ExpiryDate = q.ExpiryDate,
                             OrderTypeEnum = q.OrderTypeEnum,
                             AodNumber = q.Aodnumber
                         };

            await _auditLogRepository.SaveAsync(String.Empty
                        , Domain.Entities.Administration.Module.DocumentType.PurchaseOrder
                        , Domain.Entities.Common.AuditLog.VIEW
                        , companyId
                        , userId);

            return await result.OrderByDescending(p => p.DocDate).ThenByDescending(p => p.PurchaseOrderId).ToListAsync();
        }

        public async Task<IEnumerable<Domain.Entities.Procurement.PurchaseOrder>> GetAllByUserId(int companyId, int userId)
        {
            var serviceOrders = await (from q in _context.PurchaseOrders
                                       join s in _context.ServiceInvoices on q.PurchaseOrderId equals s.ServiceOrderId
                                       select q.PurchaseOrderId).ToListAsync();

            var result = from q in _context.PurchaseOrders
                         join s in _context.Suppliers on q.SupplierId equals s.SupplierId
                         where q.CompanyId == companyId && q.ExpiryDate == null
                         && !serviceOrders.Contains(q.PurchaseOrderId)
                         && (q.StatusEnum != (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Reversed
                         && q.StatusEnum != (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Cancelled
                         && q.StatusEnum != (byte)Domain.Entities.Procurement.PurchaseOrder.Status.New)
                         select new Domain.Entities.Procurement.PurchaseOrder
                         {
                             PurchaseOrderId = q.PurchaseOrderId,
                             DocNumber = q.DocNumber,

                         };

            return await result.ToListAsync();
        }

        public async Task GeneratePurchaseOrderAsync(PurchaseOrder purchaseOrder)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            try
            {
                var company = await _companyRepository.FindByIdAsync(purchaseOrder.CompanyId.Value);
                var currency = await _currencyRepository.FindByIdAsync(company.CurrencyId.Value);

                var supplier = await _suppliersRepository.FindByIdAsync(purchaseOrder.SupplierId.Value);

                if (purchaseOrder.TypeEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Type.Normal)
                    purchaseOrder.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(Domain.Entities.Administration.Module.DocumentType.PurchaseOrder, purchaseOrder.CompanyId.Value);
                else if (purchaseOrder.TypeEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Type.Service)
                    purchaseOrder.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(Domain.Entities.Administration.Module.DocumentType.ServiceOrder, purchaseOrder.CompanyId.Value);

                purchaseOrder.DocDate = DateTime.Now;
                purchaseOrder.StatusEnum = (byte)Domain.Entities.Procurement.Quotation.Status.New;
                purchaseOrder.VersionNo = 1;
                purchaseOrder.CurrencyId = company.CurrencyId;
                purchaseOrder.ExchangeRate = 1;
                purchaseOrder.PaymentTermId = supplier.PaymentTermId;
                purchaseOrder.ShippingTermId = supplier.ShippingTermId;
                purchaseOrder.CreationDate = DateTime.Now;

                foreach (var purchaseOrderLine in purchaseOrder.PurchaseOrderLines)
                {
                    await _productRepository.ValidateTxnQuantityAsync(purchaseOrderLine.ProductId.Value, purchaseOrderLine.DocUnitOfMeasureId.Value, purchaseOrderLine.Quantity.Value);

                    var product = await _productRepository.FindByIdAsync(purchaseOrderLine.ProductId.Value);

                    if (purchaseOrder.TypeEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Type.Normal
                        && Domain.Entities.Inventory.Product.ServiceProductCategories.Contains(product.CategoryEnum.Value))
                    {
                        throw new Exception("Cannot add service products to purchase order.");
                    }
                    if (purchaseOrder.TypeEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Type.Service
                        && !Domain.Entities.Inventory.Product.ServiceProductCategories.Contains(product.CategoryEnum.Value))
                    {
                        throw new Exception("Cannot add normal products to service order.");
                    }

                    purchaseOrderLine.LeadDays = product.LeadDays;
                    purchaseOrderLine.Tolerance = product.Tolerance;
                    purchaseOrderLine.CreationDate = DateTime.Now;
                }

                _context.PurchaseOrders.Add(purchaseOrder);
                await _context.SaveChangesAsync();

                await _auditLogRepository.SaveAsync(purchaseOrder.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.PurchaseOrder
                        , Domain.Entities.Common.AuditLog.CREATE
                        , purchaseOrder.CompanyId.Value
                        , purchaseOrder.ModifiedUserId.Value);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            transactionScope.Complete();
        }

        public async Task SaveAsync(PurchaseOrder purchaseOrder)
        {
            //using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            try
            {
                //Check if doc UOM is equal to default UOM but quantity is in decimal
                foreach (var line in purchaseOrder.PurchaseOrderLines)
                {
                    await _productRepository.ValidateTxnQuantityAsync(line.ProductId.Value, line.DocUnitOfMeasureId, line.Quantity.Value);
                }

                purchaseOrder.StatusEnum = (byte)Domain.Entities.Procurement.PurchaseRequisitionNote.Status.New;

                if (purchaseOrder.PurchaseOrderId == default)
                {
                    if (String.IsNullOrEmpty(purchaseOrder.DocNumber))
                    {
                        if (purchaseOrder.TypeEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Type.Normal)
                            purchaseOrder.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(Domain.Entities.Administration.Module.DocumentType.PurchaseOrder, purchaseOrder.CompanyId.Value);
                        else if (purchaseOrder.TypeEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Type.Service)
                        {
                            purchaseOrder.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(Domain.Entities.Administration.Module.DocumentType.ServiceOrder, purchaseOrder.CompanyId.Value);
                            purchaseOrder.Aodnumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(Domain.Entities.Administration.Module.DocumentType.AOD, purchaseOrder.CompanyId.Value);
                        }

                    }
                    else
                    {
                        var duplicateRecord = await _context.PurchaseOrders.AsNoTracking().FirstOrDefaultAsync(p => p.DocNumber == purchaseOrder.DocNumber);
                        if (duplicateRecord != default)
                            throw new Exception("Doc number already exists.");
                    }

                    purchaseOrder.CreatedUserId = purchaseOrder.ModifiedUserId;
                    purchaseOrder.CreationDate = DateTime.Now;

                    var lines = purchaseOrder.PurchaseOrderLines;
                    foreach (var line in lines)
                    {
                        line.CreationDate = DateTime.Now;
                    }

                    await _context.PurchaseOrders.AddAsync(purchaseOrder);

                    await _auditLogRepository.SaveAsync(purchaseOrder.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.PurchaseOrder
                       , Domain.Entities.Common.AuditLog.CREATE
                       , purchaseOrder.CompanyId.Value
                       , purchaseOrder.ModifiedUserId.Value);
                }
                else
                {
                    var statusEnum = _context.PurchaseOrders.Where(p => p.PurchaseOrderId == purchaseOrder.PurchaseOrderId).AsNoTracking().First().StatusEnum;
                    if (!(statusEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Status.New || statusEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Status.PendingApproval))
                        throw new Exception("Document is not in open state.");

                    var newLines = purchaseOrder.PurchaseOrderLines.Where(p => p.PurchaseOrderLineId == 0);
                    foreach (var line in newLines)
                    {
                        line.CreationDate = DateTime.Now;
                    }

                    var existingLines = purchaseOrder.PurchaseOrderLines.Where(p => p.PurchaseOrderLineId != 0);
                    foreach (var line in existingLines)
                    {
                        line.ModifiedUserId = purchaseOrder.ModifiedUserId;

                        _context.PurchaseOrderLines.Attach(line);
                        _context.Entry(line).State = EntityState.Modified;

                        var currentLineDetailIds = line.PurchaseOrderLineDetails.Where(p => p.PurchaseOrderLineDetailId != 0).Select(p => p.PurchaseOrderLineDetailId).ToList();
                        var removedLineDetails = _context.PurchaseOrderLineDetails.Where(p => p.PurchaseOrderLineId == line.PurchaseOrderLineId && !currentLineDetailIds.Contains(p.PurchaseOrderLineDetailId));
                        _context.PurchaseOrderLineDetails.RemoveRange(removedLineDetails);
                    }

                    var currentLineIds = purchaseOrder.PurchaseOrderLines.Where(p => p.PurchaseOrderLineId != 0).Select(p => p.PurchaseOrderLineId).ToList();
                    var removedLines = _context.PurchaseOrderLines.Where(p => p.PurchaseOrderId == purchaseOrder.PurchaseOrderId && !currentLineIds.Contains(p.PurchaseOrderLineId));
                    _context.PurchaseOrderLines.RemoveRange(removedLines);

                    #region PurchaseOrderSalesInvoices
                    string cmdTxt = $"DELETE FROM prc.PurchaseOrderSalesInvoices WHERE PurchaseOrderId = {purchaseOrder.PurchaseOrderId}";
                    await _context.Database.ExecuteSqlRawAsync(cmdTxt);

                    foreach (var si in purchaseOrder.PurchaseOrderSalesInvoices)
                    {
                        var sirl = new PurchaseOrderSalesInvoice
                        {
                            PurchaseOrderId = si.PurchaseOrderId,
                            SalesInvoiceId = si.SalesInvoiceId,
                            ModifiedUserId = purchaseOrder.CreatedUserId,
                            CreationDate = DateTime.Now
                        };

                        _context.PurchaseOrderSalesInvoices.Add(sirl);
                    }
                    purchaseOrder.PurchaseOrderSalesInvoices = null;
                    #endregion

                    _context.PurchaseOrders.Attach(purchaseOrder);
                    var entry = _context.Entry(purchaseOrder);
                    entry.State = EntityState.Modified;

                    entry.Property(p => p.QuotationId).IsModified = false;
                    entry.Property(p => p.GoodsReceiveNoteId).IsModified = false;

                    await _auditLogRepository.SaveAsync(purchaseOrder.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.PurchaseOrder
                       , Domain.Entities.Common.AuditLog.UPDATE
                       , purchaseOrder.CompanyId.Value
                       , purchaseOrder.ModifiedUserId.Value);
                }

                await _context.SaveChangesAsync();

                await _context.Database.ExecuteSqlRawAsync($"EXEC UpdatePurchaseOrderValues @PurchaseOrderId={purchaseOrder.PurchaseOrderId}");
            }
            catch (Exception ex)
            {
                throw ex;
            }

            //transactionScope.Complete();

        }

        public async Task<int> AddAsync(PurchaseOrder purchaseOrder)
        {
            //Check if doc UOM is equal to default UOM but quantity is in decimal
            foreach (var line in purchaseOrder.PurchaseOrderLines)
            {
                await _productRepository.ValidateTxnQuantityAsync(line.ProductId.Value, line.DocUnitOfMeasureId.Value, line.Quantity.Value);
            }

            if (purchaseOrder.TypeEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Type.Normal)
                purchaseOrder.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(_context, Domain.Entities.Administration.Module.DocumentType.PurchaseOrder, purchaseOrder.CompanyId.Value);
            else if (purchaseOrder.TypeEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Type.Service)
                purchaseOrder.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(_context, Domain.Entities.Administration.Module.DocumentType.ServiceOrder, purchaseOrder.CompanyId.Value);

            purchaseOrder.StatusEnum = (byte)Domain.Entities.Procurement.PurchaseOrder.Status.New;

            await _context.PurchaseOrders.AddAsync(purchaseOrder);

            await _context.SaveChangesAsync();

            await _context.Database.ExecuteSqlRawAsync($"EXEC UpdatePurchaseOrderValues @PurchaseOrderId={purchaseOrder.PurchaseOrderId}");

            await _auditLogRepository.SaveAsync(purchaseOrder.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.PurchaseOrder
                       , Domain.Entities.Common.AuditLog.CREATE
                       , purchaseOrder.CompanyId.Value
                       , purchaseOrder.ModifiedUserId.Value);

            return purchaseOrder.PurchaseOrderId;
        }

        public async Task UpdateStatusAsync(int purchaseOrderId, byte statusEnum, DateTime? expectedDate, int modifiedUserId)
        {
            var record = await _context.PurchaseOrders.FirstAsync(c => c.PurchaseOrderId == purchaseOrderId);

            //if (record.StatusEnum != (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Closed
            //   && record.StatusEnum != (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Shipped
            //   && record.StatusEnum != (byte)Domain.Entities.Procurement.PurchaseOrder.Status.ReachedPort
            //   && statusEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Confirmed) 
            //{
            //    var confirmedPo = await _context.PurchaseOrders.FirstOrDefaultAsync(p => p.DocNumber == record.DocNumber
            //                     && p.StatusEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Confirmed);
            //    if (confirmedPo != null)
            //        throw new Exception("Already confiremd PO exists.");
            //}


            //if (statusEnum == 8) //reversed - check whether there are active GRNs
            //{
            //    var activeGRNs = _context.GoodsReceiveNotes.Where(p => p.PurchaseOrderId == purchaseOrderId && p.ExpiryDate == null && p.StatusEnum != 7);
            //    if (activeGRNs.Count() > 0)
            //        throw new Exception("There are GRNs linked to this purchase order.");
            //}

            record.ExpectedDate = expectedDate;
            record.StatusEnum = statusEnum;
            record.ModifiedUserId = modifiedUserId;

            _context.Entry(record).Property(p => p.ExpectedDate).IsModified = true;
            _context.Entry(record).Property(p => p.StatusEnum).IsModified = true;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.PurchaseOrder
                       , Domain.Entities.Common.AuditLog.UPDATE
                       , record.CompanyId.Value
                       , record.ModifiedUserId.Value);
        }

        public async Task CancelAsync(int purchaseOrderId, int modifiedUserId, string remarks = null)
        {
            var record = await _context.PurchaseOrders.FirstAsync(c => c.PurchaseOrderId == purchaseOrderId);

            record.StatusEnum = (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Cancelled;
            record.ExpiryDate = DateTime.Now;
            record.ModifiedUserId = modifiedUserId;

            // Add this line to update remarks
            if (!string.IsNullOrEmpty(remarks))
            {
                record.Remarks = remarks;
            }

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.PurchaseOrder
                       , Domain.Entities.Common.AuditLog.CANCEL
                       , record.CompanyId.Value
                       , modifiedUserId);
        }

        public async Task SubmitAsync(int purchaseOrderId, int modifiedUserId)
        {
            var record = await _context.PurchaseOrders.Include(p => p.PurchaseOrderLines)
                                                         .ThenInclude(p => p.PurchaseOrderLineDetails)
                                                      .FirstAsync(c => c.PurchaseOrderId == purchaseOrderId);

            var confirmedPo = await _context.PurchaseOrders.FirstOrDefaultAsync(p => p.DocNumber == record.DocNumber
                               && p.StatusEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Confirmed);

            if (confirmedPo != null)
                throw new Exception("Already confiremd PO exists.");

            //var lines = record.PurchaseOrderLines;
            //var fixedAssetLines = lines.Where(p => p.FixedAssetGroupId != null);
            //var normalLines = lines.Where(p => p.FixedAssetGroupId == null);

            //if (fixedAssetLines.Count() > 0 && normalLines.Count() > 0)
            //    throw new Exception("Can't mix fixed asset and normal lines in same purchase order.");

            record.StatusEnum = (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Submitted;
            record.SubmittedDate = DateTime.Now;
            record.ModifiedUserId = modifiedUserId;

            //if (record.TypeEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Type.Service && record.OrderTypeEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.OrderType.FixedAsset)
            //{
            //    foreach (PurchaseOrderLine purchaseOrderLine in lines)
            //    {
            //        foreach (PurchaseOrderLineDetail purchaseOrderLineDetail in purchaseOrderLine.PurchaseOrderLineDetails)
            //        {
            //            if (purchaseOrderLineDetail.FixedAssetId.HasValue)
            //            {
            //                FixedAsset fixedAsset = await _context.FixedAssets.Include(fa => fa.FixedAssetRegistries)
            //                                                                  .FirstAsync(fa => fa.FixedAssetId == purchaseOrderLineDetail.FixedAssetId);

            //                FixedAssetRegistry fixedAssetRegistry = fixedAsset.FixedAssetRegistries.OrderBy(fa => fa.FixedAssetRegistryId).FirstOrDefault();

            //                if (fixedAssetRegistry != null)
            //                {
            //                    await _context.FixedAssetRegistries.AddAsync(new FixedAssetRegistry
            //                    {
            //                        FixedAssetId = fixedAsset.FixedAssetId,
            //                        AcquisitionValue = purchaseOrderLine.NetValue,
            //                        AccumulatedDepreciation = 0,
            //                        NetBookValue = 0,
            //                        DepreciationInterval = fixedAssetRegistry.DepreciationInterval,
            //                        UsefulLife = fixedAssetRegistry.UsefulLife,
            //                        DepreciationStartDate = record.DocDate,
            //                        CreationDate = DateTime.Now,
            //                        CreatedUserId = modifiedUserId,
            //                        RefDocNumber = record.DocNumber,
            //                        RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ServiceOrder,
            //                        RemainingDepPeriods = 0
            //                    });
            //                }
            //            }
            //        }
            //    }
            //}
            //else if (record.TypeEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Type.Normal && record.AssetTypeEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.AssetType.AssetValueAddition)
            //{
            //    foreach (PurchaseOrderLine purchaseOrderLine in lines)
            //    {
            //        if (purchaseOrderLine.FixedAssetId.HasValue)
            //        {
            //            FixedAsset fixedAsset = await _context.FixedAssets.Include(fa => fa.FixedAssetRegistries)
            //                                                              .FirstAsync(fa => fa.FixedAssetId == purchaseOrderLine.FixedAssetId);

            //            FixedAssetRegistry fixedAssetRegistry = fixedAsset.FixedAssetRegistries.OrderBy(fa => fa.FixedAssetRegistryId).FirstOrDefault();

            //            if (fixedAssetRegistry != null)
            //            {
            //                await _context.FixedAssetRegistries.AddAsync(new FixedAssetRegistry
            //                {
            //                    FixedAssetId = fixedAsset.FixedAssetId,
            //                    AcquisitionValue = purchaseOrderLine.NetValue,
            //                    AccumulatedDepreciation = 0,
            //                    NetBookValue = 0,
            //                    DepreciationInterval = fixedAssetRegistry.DepreciationInterval,
            //                    UsefulLife = fixedAssetRegistry.UsefulLife,
            //                    DepreciationStartDate = record.DocDate,
            //                    CreationDate = DateTime.Now,
            //                    CreatedUserId = modifiedUserId,
            //                    RefDocNumber = record.DocNumber,
            //                    RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.PurchaseOrder,
            //                    RemainingDepPeriods = 0
            //                });
            //            }
            //        }
            //    }
            //}

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.PurchaseOrder
                       , Domain.Entities.Common.AuditLog.SUBMIT
                       , record.CompanyId.Value
                       , modifiedUserId);
        }

        public async Task CopyAsync(int purchaseOrderId, int modifiedUserId)
        {
            var record = await _context.PurchaseOrders.AsNoTracking()
                                .Include(p => p.PurchaseOrderLines).FirstAsync(c => c.PurchaseOrderId == purchaseOrderId);

            var maxVersionNumber = _context.PurchaseOrders.Where(p => p.DocNumber == record.DocNumber).Max(p => p.VersionNo) ?? 1;

            record.ParentId = record.PurchaseOrderId;
            record.PurchaseOrderId = default;
            record.StatusEnum = (byte)Domain.Entities.Procurement.PurchaseOrder.Status.New;
            record.CreationDate = DateTime.Now;
            record.CreatedUserId = modifiedUserId;
            record.VersionNo = maxVersionNumber + 1;

            record.PurchaseOrderLines.ToList().ForEach(ql =>
            {
                ql.PurchaseOrderLineId = default;
                ql.CreationDate = DateTime.Now;
                ql.ModifiedUserId = modifiedUserId;
            });

            _context.PurchaseOrders.Add(record);
            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.PurchaseOrder
                       , Domain.Entities.Common.AuditLog.CREATE_NEW_VERSION
                       , record.CompanyId.Value
                       , record.ModifiedUserId.Value);
        }

        public async Task<int> ConvertToGRNAsync(int purchaseOrderId, int modifiedUserId)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var record = await _context.PurchaseOrders.Include(p => p.PurchaseOrderLines).FirstAsync(c => c.PurchaseOrderId == purchaseOrderId);
            var poLines = record.PurchaseOrderLines;

            record.StatusEnum = (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Converted;
            record.ModifiedUserId = modifiedUserId;

            var company = await _context.Companies.FirstAsync(p => p.CompanyId == record.CompanyId);
            var supplier = await _context.Suppliers.FirstAsync(p => p.SupplierId == record.SupplierId);

            var grn = new GoodsReceiveNote
            {
                CompanyId = record.CompanyId,
                PurchaseOrderId = record.PurchaseOrderId,
                SupplierId = record.SupplierId,
                SupplierReference = record.SupplierReference,
                DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(_context, Domain.Entities.Administration.Module.DocumentType.GRN, record.CompanyId.Value),
                DocDate = DateTime.Now,
                RefDocNumber = record.DocNumber,
                RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.PurchaseOrder,
                StatusEnum = (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.New,
                ShipmentPackingMethodId = record.ShipmentPackingMethodId,
                CurrencyId = record.CurrencyId,
                ExchangeRate = record.ExchangeRate ?? 0,
                PaymentTermId = record.PaymentTermId,
                PortOfShipment = record.PortOfShipment,
                ShippingTermId = record.ShippingTermId,
                AccountId = record.AccountId,
                GrossValueTotal = record.GrossValueTotal ?? 0,
                LineDiscTotal = record.LineDiscTotal ?? 0,
                DocDiscPct = record.DocDiscPct ?? 0,
                DocDiscValue = record.DocDiscValue ?? 0,
                TaxValueTotal = record.TaxValueTotal ?? 0,
                NetValue = record.NetValue ?? 0,
                FinalValue = record.FinalValue ?? 0,
                ShippingAddress = company.StreetAddress,
                SupplierAddress = supplier.BillingAddress,
                AssetTypeEnum = record.AssetTypeEnum,
                CreationDate = DateTime.Now,
                CreatedUserId = modifiedUserId
            };

            var appSettings = await _appSettingsRepository.GetAllAsync(record.CompanyId.Value);

            grn.GoodsReceiveNoteLines = new List<GoodsReceiveNoteLine>();
            foreach (var poLine in poLines)
            {
                var productQty = await _warehouseProductService.GetProductQuantity(record.CompanyId.Value, poLine.ProductId.Value);

                var grnLine = new GoodsReceiveNoteLine
                {
                    ProductId = poLine.ProductId,
                    BaseUnitOfMeasureId = poLine.BaseUnitOfMeasureId,
                    DocUnitOfMeasureId = poLine.DocUnitOfMeasureId,
                    Quantity = poLine.Quantity,
                    DeliveryDate = poLine.DeliveryDate,
                    TaxGroupId = poLine.TaxGroupId,
                    Price = poLine.Price ?? 0,
                    DiscountPct = poLine.DiscountPct ?? 0,
                    Tolerance = poLine.Tolerance ?? 0,
                    DiscountValue = poLine.DiscountValue ?? 0,
                    GrossValue = poLine.GrossValue ?? 0,
                    TaxValue = poLine.TaxValue ?? 0,
                    NetValue = poLine.NetValue ?? 0,
                    UnitCost = productQty.UnitCost ?? 0,
                    CreationDate = DateTime.Now,
                    CreatedUserId = modifiedUserId
                };

                #region Add GRN Line Details
                if (appSettings.IsAutoLoadGrnlineDetails.HasValue && appSettings.IsAutoLoadGrnlineDetails.Value)
                {
                    grnLine.GoodsReceiveNoteLineDetails = new List<GoodsReceiveNoteLineDetail>();

                    var product = await _productRepository.FindByIdAsync(grnLine.ProductId.Value);
                    if (product.DefaultUnitOfMeasureId == default)
                        throw new Exception($"Default warehouse not found for {product.ProductDescription}");

                    var grnLineDetails = new GoodsReceiveNoteLineDetail
                    {
                        WarehouseId = product.DefaultWarehouseId,
                        Quantity = grnLine.Quantity,
                        CreatedUserId = modifiedUserId,
                        CreationDate = DateTime.Now
                    };

                    grnLine.GoodsReceiveNoteLineDetails.Add(grnLineDetails);
                    grnLine.ReceivedQuantity = grnLine.GoodsReceiveNoteLineDetails.Sum(p => p.Quantity);
                }
                #endregion

                grn.GoodsReceiveNoteLines.Add(grnLine);
            }

            _context.GoodsReceiveNotes.Add(grn);
            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.DocNumber
                        , Domain.Entities.Administration.Module.DocumentType.PurchaseOrder
                        , Domain.Entities.Common.AuditLog.CONVERT
                        , record.CompanyId.Value
                        , modifiedUserId);

            transactionScope.Complete();

            return grn.GoodsReceiveNoteId;
        }

        public async Task ReverseAsync(int purchaseOrderId, int? modifiedUserId)
        {
            PurchaseOrder purchaseOrder = await _context.PurchaseOrders.FirstAsync(po => po.PurchaseOrderId == purchaseOrderId);

            var serviceInvoice = await _context.ServiceInvoices.FirstOrDefaultAsync(p => p.ServiceOrderId == purchaseOrderId
                                && p.StatusEnum != (byte)Domain.Entities.Procurement.ServiceInvoice.Status.Cancelled
                                && p.StatusEnum != (byte)Domain.Entities.Procurement.ServiceInvoice.Status.Reversed);

            if (serviceInvoice != null)
                throw new Exception("Service Invoice already created, cannot reverse.");

            var activeGrns = await _context.GoodsReceiveNotes.FirstOrDefaultAsync(p => p.RefDocNumber == purchaseOrder.DocNumber
                                && p.CompanyId == purchaseOrder.CompanyId
                                && (p.StatusEnum != (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.Cancelled
                                && p.StatusEnum != (byte)Domain.Entities.Inventory.GoodsReceiveNote.Status.Reversed));

            if (activeGrns != null)
                throw new Exception("Active GRN/s already exists, cannot reverse.");

            purchaseOrder.SubmittedDate = null;
            purchaseOrder.StatusEnum = (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Reversed;
            purchaseOrder.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(purchaseOrder.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.PurchaseOrder
                       , Domain.Entities.Common.AuditLog.REVERSED
                       , purchaseOrder.CompanyId.Value
                       , modifiedUserId.Value);
        }

        public async Task SendForApprovalAsync(int purchaseOrderId, int companyId, int userId, byte typeEnum)
        {
            if (typeEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Type.Normal)
            {
                await SendPurchaseOrderForApprovalAsync(purchaseOrderId, companyId, userId);
            }
            else
            {
                await SendServiceOrderForApprovalAsync(purchaseOrderId, companyId, userId);
            }
        }

        public async Task UpdateWorkFlowStatusAsync(int id, int txnWorkFlowId, int txnWorkFlowLineId, Domain.Entities.Common.TxnWorkFlow.Status status, int userId)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var dbPurchaseOrder = await _context.PurchaseOrders.FindAsync(id);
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

                            dbPurchaseOrder.StatusEnum = (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Approved;
                            dbPurchaseOrder.ModifiedUserId = userId;

                            await _auditLogRepository.SaveAsync(dbPurchaseOrder.DocNumber
                               , dbPurchaseOrder.TypeEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Type.Normal ? Domain.Entities.Administration.Module.DocumentType.PurchaseOrder : Domain.Entities.Administration.Module.DocumentType.ServiceOrder
                               , Domain.Entities.Common.AuditLog.APPROVED
                               , dbPurchaseOrder.CompanyId.Value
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

                        dbPurchaseOrder.StatusEnum = (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Approved;
                        dbPurchaseOrder.ModifiedUserId = userId;

                        await _auditLogRepository.SaveAsync(dbPurchaseOrder.DocNumber
                           , dbPurchaseOrder.TypeEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Type.Normal ? Domain.Entities.Administration.Module.DocumentType.PurchaseOrder : Domain.Entities.Administration.Module.DocumentType.ServiceOrder
                           , Domain.Entities.Common.AuditLog.APPROVED
                           , dbPurchaseOrder.CompanyId.Value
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

                dbPurchaseOrder.StatusEnum = (byte)Domain.Entities.Procurement.PurchaseOrder.Status.Rejected;
                dbPurchaseOrder.ModifiedUserId = userId;

                await _auditLogRepository.SaveAsync(dbPurchaseOrder.DocNumber
                       , dbPurchaseOrder.TypeEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Type.Normal ? Domain.Entities.Administration.Module.DocumentType.PurchaseOrder : Domain.Entities.Administration.Module.DocumentType.ServiceOrder
                       , Domain.Entities.Common.AuditLog.REJECTED
                       , dbPurchaseOrder.CompanyId.Value
                       , userId);
            }

            await _context.SaveChangesAsync();

            transactionScope.Complete();
        }

        public async Task<IEnumerable<Domain.Entities.Procurement.PurchaseOrder>> GetForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate, int typeEnum)
        {
            if (typeEnum == (byte)Domain.Entities.Procurement.PurchaseOrder.Type.Normal)
            {
                return await GetPurchaseOrdersForApprovalAsync(companyId, userId, startDate, endDate);
            }
            else
            {
                return await GetServiceOrdersForApprovalAsync(companyId, userId, startDate, endDate);
            }
        }

        #region Private Methods
        private async Task SendPurchaseOrderForApprovalAsync(int purchaseOrderId, int companyId, int userId)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var workFlows = _context.WorkFlows.Include(p => p.WorkFlowLines)
                    .Where(p => p.DocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.PurchaseOrder
                        && p.DocStatusEnum == (byte)Domain.Entities.Common.WorkFlow.TxnStatus.Submitted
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

            var purchaseOrder = await _context.PurchaseOrders.FindAsync(purchaseOrderId);
            purchaseOrder.TxnWorkFlow = txnWorkFlow;
            purchaseOrder.ModifiedUserId = userId;
            purchaseOrder.StatusEnum = (byte)Domain.Entities.Procurement.PurchaseOrder.Status.PendingApproval;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(purchaseOrder.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.PurchaseOrder
                       , Domain.Entities.Common.AuditLog.PENDING_APPROVAL
                       , purchaseOrder.CompanyId.Value
                       , userId);

            transactionScope.Complete();
        }

        private async Task SendServiceOrderForApprovalAsync(int purchaseOrderId, int companyId, int userId)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var workFlows = _context.WorkFlows.Include(p => p.WorkFlowLines)
                    .Where(p => p.DocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.ServiceOrder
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

            var purchaseOrder = await _context.PurchaseOrders.FindAsync(purchaseOrderId);
            purchaseOrder.TxnWorkFlow = txnWorkFlow;
            purchaseOrder.ModifiedUserId = userId;
            purchaseOrder.StatusEnum = (byte)Domain.Entities.Procurement.PurchaseOrder.Status.PendingApproval;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(purchaseOrder.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.ServiceOrder
                       , Domain.Entities.Common.AuditLog.PENDING_APPROVAL
                       , purchaseOrder.CompanyId.Value
                       , userId);

            transactionScope.Complete();
        }

        private async Task<IEnumerable<Domain.Entities.Procurement.PurchaseOrder>> GetPurchaseOrdersForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            using (SqlConnection connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
            {
                var result = await connection.QueryAsync<Domain.Entities.Procurement.PurchaseOrder>("GetPurchaseOrdersForApproval",
                        new { CompanyId = companyId, UserId = userId, StartDate = startDate, EndDate = endDate },
                        commandType: CommandType.StoredProcedure);

                return result;
            }
        }

        private async Task<IEnumerable<Domain.Entities.Procurement.PurchaseOrder>> GetServiceOrdersForApprovalAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            using (SqlConnection connection = new SqlConnection(_context.Database.GetDbConnection().ConnectionString))
            {
                var result = await connection.QueryAsync<Domain.Entities.Procurement.PurchaseOrder>("GetServiceOrdersForApproval",
                        new { CompanyId = companyId, UserId = userId, StartDate = startDate, EndDate = endDate },
                        commandType: CommandType.StoredProcedure);

                return result;
            }
        }
        #endregion
    }
}