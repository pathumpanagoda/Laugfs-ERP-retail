using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Domain.Services.Inventory;

namespace Retail.ERP.Channel.Sql.Repositories.Inventory
{
    public class InternalReturnRepository : IInternalReturnRepository
    {
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly IProductRepository _productRepository;
        private readonly ITxnLineHistoryRepository _txnLineHistoryRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IUsersRepository _usersRepository;
        private readonly IProductUnitOfMeasuresRepository _productUnitOfMeasuresRepository;

        private readonly MarangoniERPContext _context;

        public InternalReturnRepository(MarangoniERPContext context
            , ICompanyRepository companyRepository
            , IDocCodeConfigRepository docCodeConfigRepository
            , IProductRepository productRepository
            , ITxnLineHistoryRepository txnLineHistoryRepository
            , IAuditLogRepository auditLogRepository
            , IUsersRepository usersRepository
            , IProductUnitOfMeasuresRepository productUnitOfMeasuresRepository)
        {
            _companyRepository = companyRepository;
            _docCodeConfigRepository = docCodeConfigRepository;
            _productRepository = productRepository;
            _txnLineHistoryRepository = txnLineHistoryRepository;
            _auditLogRepository = auditLogRepository;
            _context = context;
            _usersRepository = usersRepository;
            _productUnitOfMeasuresRepository = productUnitOfMeasuresRepository;
        }

        public async Task<InternalReturn> FindByIdAsync(int id)
        {
            return await _context.InternalReturns.Include(io => io.InternalReturnLines).ThenInclude(irl => irl.Product).FirstOrDefaultAsync(c => c.InternalReturnId == id);
        }

        public async Task<IEnumerable<Domain.Entities.Inventory.InternalReturn>> GetAllAsync(int companyId, int userId, DateTime startDate, DateTime endDate)
        {
            var user = await _usersRepository.GetIsDepartmentFilterByUserIdAsync(userId);
            List<int?> departmentIds = user.UserDepartments.Where(p => p.ExpiryDate == null).Select(p => (int?)p.DepartmentId).ToList();

            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            var result = from q in _context.InternalReturns
                         join e in _context.Employees on q.EmployeeId equals e.EmployeeId
                         join d in _context.Departments on q.DepartmentId equals d.DepartmentId
                         join rr in _context.SupportDatas on q.RequestReasonId equals rr.SupportDataId
                         where q.CompanyId == companyId
                            && q.DocDate >= startDate
                            && q.DocDate < endDate
                            && (user.IsFilteredByDepartment == false || (user.IsFilteredByDepartment == true && departmentIds.Contains(q.DepartmentId)))
                         select new Domain.Entities.Inventory.InternalReturn
                         {
                             InternalReturnId = q.InternalReturnId,
                             DocNumber = q.DocNumber,
                             RefDocNumber = q.RefDocNumber,
                             DocDate = q.DocDate,
                             TypeEnum = q.TypeEnum,
                             StatusEnum = q.StatusEnum,
                             StatusName = q.StatusEnum == (byte)Domain.Entities.Inventory.InternalOrder.Status.New ? "New"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.InternalOrder.Status.Submitted ? "Submitted"
                                : q.StatusEnum == (byte)Domain.Entities.Inventory.InternalOrder.Status.Cancelled ? "Cancelled" : "-",
                             EmployeeName = e.FullName,
                             DepartmentName = d.DepartmentName,
                             Remarks = q.Remarks,
                             RequestReasonName = rr.SupportDataDescription,
                             SubmittedDate = q.SubmittedDate,
                             ExpiryDate = q.ExpiryDate
                         };

            await _auditLogRepository.SaveAsync(String.Empty
                        , Domain.Entities.Administration.Module.DocumentType.InternalReturn
                        , Domain.Entities.Common.AuditLog.VIEW
                        , companyId
                        , userId);

            return await result.OrderByDescending(p => p.DocDate).ThenByDescending(p => p.InternalReturnId).ToListAsync();
        }

        public async Task<IEnumerable<InternalReturn>> GetAllByInternalDispatchAsync(string refDocNumber)  
        {
            return await _context.InternalReturns.AsNoTracking().Where(ir => ir.RefDocNumber == refDocNumber 
                                                                    && (ir.StatusEnum == (byte)Domain.Entities.Inventory.InternalReturn.Status.New
                                                                    || ir.StatusEnum == (byte)Domain.Entities.Inventory.InternalReturn.Status.Submitted))
                                                                      .ToListAsync();
        }
        public async Task SaveAsync(InternalReturn internalReturn)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            try
            {
                if (internalReturn.InternalReturnId == default)
                {
                    internalReturn.DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(_context, Domain.Entities.Administration.Module.DocumentType.InternalReturn, internalReturn.CompanyId.Value);
                    internalReturn.StatusEnum = (byte)Domain.Entities.Inventory.InternalOrder.Status.New;
                    internalReturn.CreatedUserId = internalReturn.ModifiedUserId;
                    internalReturn.CreationDate = DateTime.Now;

                    var lines = internalReturn.InternalReturnLines;
                    foreach (var line in lines)
                    {
                        line.CreatedUserId = internalReturn.ModifiedUserId;
                        line.CreationDate = DateTime.Now;
                    }

                    await _context.InternalReturns.AddAsync(internalReturn);

                    await _auditLogRepository.SaveAsync(internalReturn.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.InternalReturn
                       , Domain.Entities.Common.AuditLog.CREATE
                       , internalReturn.CompanyId.Value
                       , internalReturn.ModifiedUserId.Value);
                }
                else
                {
                    var newLines = internalReturn.InternalReturnLines.Where(p => p.InternalReturnId == 0);
                    foreach (var line in newLines)
                    {
                        line.CreatedUserId = internalReturn.ModifiedUserId;
                        line.CreationDate = DateTime.Now;
                    }

                    var existingLines = internalReturn.InternalReturnLines.Where(p => p.InternalReturnLineId != 0);
                    foreach (var line in existingLines)
                    {
                        line.ModifiedUserId = internalReturn.ModifiedUserId;

                        _context.InternalReturnLines.Attach(line);
                        _context.Entry(line).State = EntityState.Modified;
                    }

                    var currentLineIds = internalReturn.InternalReturnLines.Where(p => p.InternalReturnLineId != 0).Select(p => p.InternalReturnLineId).ToList();
                    var removedLines = _context.InternalReturnLines.Where(p => p.InternalReturnId == internalReturn.InternalReturnId && !currentLineIds.Contains(p.InternalReturnLineId));
                    _context.InternalReturnLines.RemoveRange(removedLines);

                    _context.InternalReturns.Attach(internalReturn);
                    _context.Entry(internalReturn).State = EntityState.Modified;

                    await _auditLogRepository.SaveAsync(internalReturn.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.InternalReturn
                       , Domain.Entities.Common.AuditLog.UPDATE
                       , internalReturn.CompanyId.Value
                       , internalReturn.ModifiedUserId.Value);
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            transactionScope.Complete();

        }
        public async Task CancelAsync(int internalReturnId, int modifiedUserId)
        {
            var record = await _context.InternalReturns.FirstAsync(c => c.InternalReturnId == internalReturnId);

            record.StatusEnum = (byte)Domain.Entities.Inventory.InternalOrder.Status.Cancelled;
            record.ExpiryDate = DateTime.Now;
            record.ModifiedUserId = modifiedUserId;

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.InternalReturn
                       , Domain.Entities.Common.AuditLog.CANCEL
                       , record.CompanyId.Value
                       , record.ModifiedUserId.Value);
        }

        public async Task SubmitAsync(InternalReturn internalReturn)
        {
            internalReturn.StatusEnum = (byte)Domain.Entities.Inventory.InternalOrder.Status.Submitted;
            internalReturn.SubmittedDate = DateTime.Now;

            var lineList = internalReturn.InternalReturnLines.ToList();
            foreach (var line in lineList)
            {
                var product = await _context.Products.FindAsync(line.ProductId);
                ProductUnitOfMeasure productUOM = await _productUnitOfMeasuresRepository.GetAsync(line.ProductId.Value
                                                                                                     , (int)(line.DocUnitOfMeasureId ?? line.BaseUnitOfMeasureId));

                long qty = Convert.ToInt64(line.ReturnQuantity * productUOM.Conversion.Value);

                var stockLines = from wp in _context.WarehouseProducts
                                 where wp.WarehouseId == line.FromWarehouseId
                                     && wp.ProductId == line.ProductId
                                     && wp.OnHandQuantity > 0
                                 select wp;

                if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.General)
                {
                    var warehouseProduct = _context.WarehouseProducts.Where(c => c.WarehouseId == line.WarehouseId 
                                                && c.ProductId == line.ProductId 
                                                && c.UnitCost == line.UnitCost
                                                && c.UnitOfMeasureId == line.BaseUnitOfMeasureId).FirstOrDefault();
                    if (warehouseProduct != null)
                    {
                        warehouseProduct.OnHandQuantity += qty;
                        warehouseProduct.PhysicalQuantity += qty;
                        warehouseProduct.ModifiedUserId = internalReturn.ModifiedUserId;
                    }
                    else
                    {
                        warehouseProduct = new WarehouseProduct
                        {
                            CompanyId = internalReturn.CompanyId,
                            WarehouseId = line.WarehouseId.Value,
                            ProductId = line.ProductId.Value,
                            UnitCost = line.UnitCost,
                            UnitOfMeasureId = line.BaseUnitOfMeasureId.Value,
                            AllocatedQuantity = 0,
                            OnHandQuantity = qty,
                            PhysicalQuantity = qty,
                            CreationDate = DateTime.Now,
                            ModifiedUserId = internalReturn.ModifiedUserId
                        };
                    }

                    #region Insert stock transaction to TxnLineHistory
                    var txnLineHistory = new TxnLineHistory
                    {
                        CompanyId = warehouseProduct.CompanyId,
                        RefDocId = internalReturn.InternalReturnId,
                        RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.InternalReturn,
                        RefDocNumber = internalReturn.DocNumber,
                        SrcWarehouseId = line.FromWarehouseId,
                        DstWarehouseId = line.WarehouseId,
                        ProductId = warehouseProduct.ProductId,
                        LotNumber = warehouseProduct.LotNumber,
                        BatchNumber = warehouseProduct.BatchNumber,
                        SerialNumber = warehouseProduct.SerialNumber,
                        UnitCost = warehouseProduct.UnitCost,
                        UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
                        Quantity = qty,
                        CreatedUserId = internalReturn.ModifiedUserId
                    };

                    await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                    #endregion
                }
                else if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Serial)
                {
                    stockLines = stockLines.Where(p => p.SerialNumber == line.SerialNumber);
                    var warehouseProduct = _context.WarehouseProducts.Where(c => c.WarehouseId == line.WarehouseId && c.ProductId == line.ProductId && c.SerialNumber == line.SerialNumber).FirstOrDefault();
                    if (warehouseProduct != null)
                    {
                        throw new Exception($"Serial number already exists - {line.SerialNumber}");
                    }
                    else
                    {
                        warehouseProduct = new WarehouseProduct
                        {
                            CompanyId = internalReturn.CompanyId,
                            WarehouseId = line.WarehouseId.Value,
                            ProductId = line.ProductId.Value,
                            SerialNumber = line.SerialNumber,
                            UnitOfMeasureId = line.BaseUnitOfMeasureId.Value,
                            UnitCost = line.UnitCost,
                            AllocatedQuantity = 0,
                            OnHandQuantity = qty,
                            PhysicalQuantity = qty,
                            CreationDate = DateTime.Now,
                            ModifiedUserId = internalReturn.ModifiedUserId
                        };
                    }

                    #region Insert stock transaction to TxnLineHistory
                    var txnLineHistory = new TxnLineHistory
                    {
                        CompanyId = warehouseProduct.CompanyId,
                        RefDocId = internalReturn.InternalReturnId,
                        RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.InternalReturn,
                        RefDocNumber = internalReturn.DocNumber,
                        SrcWarehouseId = line.FromWarehouseId,
                        DstWarehouseId = line.WarehouseId,
                        ProductId = warehouseProduct.ProductId,
                        LotNumber = warehouseProduct.LotNumber,
                        BatchNumber = warehouseProduct.BatchNumber,
                        SerialNumber = warehouseProduct.SerialNumber,
                        UnitCost = warehouseProduct.UnitCost,
                        UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
                        Quantity = qty,
                        CreatedUserId = internalReturn.ModifiedUserId
                    };

                    await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                    #endregion
                }
                else if (product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Batch)
                {
                    stockLines = stockLines.Where(p => p.BatchNumber == line.BatchNumber);
                    var warehouseProduct = _context.WarehouseProducts.Where(c => c.WarehouseId == line.WarehouseId 
                                                && c.ProductId == line.ProductId 
                                                && c.BatchNumber == line.BatchNumber
                                                && c.UnitCost == line.UnitCost
                                                && c.UnitOfMeasureId == line.BaseUnitOfMeasureId).FirstOrDefault();

                    if (warehouseProduct != null)
                    {
                        warehouseProduct.OnHandQuantity += qty;
                        warehouseProduct.PhysicalQuantity += qty;
                        warehouseProduct.ModifiedUserId = internalReturn.ModifiedUserId;
                    }
                    else
                    {
                        warehouseProduct = new WarehouseProduct
                        {
                            CompanyId = internalReturn.CompanyId,
                            WarehouseId = line.WarehouseId.Value,
                            ProductId = line.ProductId.Value,
                            BatchNumber = line.BatchNumber,
                            UnitOfMeasureId = line.BaseUnitOfMeasureId.Value,
                            UnitCost = line.UnitCost,
                            AllocatedQuantity = 0,
                            OnHandQuantity = qty,
                            PhysicalQuantity = qty,
                            CreationDate = DateTime.Now,
                            ModifiedUserId = internalReturn.ModifiedUserId
                        };
                    }

                    #region Insert stock transaction to TxnLineHistory
                    var txnLineHistory = new TxnLineHistory
                    {
                        CompanyId = warehouseProduct.CompanyId,
                        RefDocId = internalReturn.InternalReturnId,
                        RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.InternalReturn,
                        RefDocNumber = internalReturn.DocNumber,
                        SrcWarehouseId = line.FromWarehouseId,
                        DstWarehouseId = line.WarehouseId,
                        ProductId = warehouseProduct.ProductId,
                        LotNumber = warehouseProduct.LotNumber,
                        BatchNumber = warehouseProduct.BatchNumber,
                        SerialNumber = warehouseProduct.SerialNumber,
                        UnitCost = warehouseProduct.UnitCost,
                        UnitOfMeasureId = warehouseProduct.UnitOfMeasureId,
                        Quantity = qty,
                        CreatedUserId = internalReturn.ModifiedUserId
                    };

                    await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                    #endregion
                }

                // Reduce Stock
                if(line.FromWarehouseId.HasValue) //For general products, the from warehouse is not there. they are just consumables
                {
                    long reqQty = qty;
                    foreach (var stockLine in stockLines)
                    {
                        long transferQty = 0;
                        if (stockLine.OnHandQuantity > reqQty)
                        {
                            stockLine.OnHandQuantity -= reqQty;
                            transferQty = reqQty;
                            reqQty = 0;
                        }
                        else
                        {
                            transferQty = stockLine.OnHandQuantity.Value;
                            reqQty -= stockLine.OnHandQuantity.Value;
                            stockLine.OnHandQuantity = 0;

                            _context.Remove(stockLine);
                        }

                        if (stockLine.OnHandQuantity < 0)
                            throw new Exception("Stock cannot be minus");

                        if (reqQty == 0)
                            break;
                    }

                    if (reqQty > 0)
                        throw new Exception("Not enough stock for " + product.ProductDescription);
                }
                
            }

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(internalReturn.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.InternalReturn
                       , Domain.Entities.Common.AuditLog.SUBMIT
                       , internalReturn.CompanyId.Value
                       , internalReturn.ModifiedUserId.Value);
        }

        public async Task ReverseAsync(int internalReturnId, int modifiedUserId)
        {
            var record = await _context.InternalReturns.Include(p => p.InternalReturnLines).ThenInclude(p => p.Product).FirstAsync(c => c.InternalReturnId == internalReturnId);

            record.StatusEnum = (byte)Domain.Entities.Inventory.InternalOrder.Status.Reversed;
            record.SubmittedDate = DateTime.Now;
            record.ModifiedUserId = modifiedUserId;

            foreach (var line in record.InternalReturnLines)
            {
                if (line.Product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.General)
                {
                    var warehouseProducts = _context.WarehouseProducts.Where(c => c.WarehouseId == line.WarehouseId && c.ProductId == line.ProductId).FirstOrDefault();
                    warehouseProducts.PhysicalQuantity -= line.ReturnQuantity;
                    warehouseProducts.ModifiedUserId = modifiedUserId;

                    #region Insert stock transaction to TxnLineHistory
                    var txnLineHistory = new TxnLineHistory
                    {
                        CompanyId = warehouseProducts.CompanyId,
                        RefDocId = record.InternalReturnId,
                        RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.InternalReturnReversal,
                        RefDocNumber = record.DocNumber,
                        SrcWarehouseId = warehouseProducts.WarehouseId,
                        ProductId = warehouseProducts.ProductId,
                        LotNumber = warehouseProducts.LotNumber,
                        BatchNumber = warehouseProducts.BatchNumber,
                        SerialNumber = warehouseProducts.SerialNumber,
                        UnitCost = warehouseProducts.UnitCost,
                        UnitOfMeasureId = warehouseProducts.UnitOfMeasureId,
                        Quantity = -line.ReturnQuantity,
                        CreatedUserId = modifiedUserId
                    };

                    await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                    #endregion
                }
                else if (line.Product.NatureEnum == (byte)Domain.Entities.Inventory.Product.Nature.Serial)
                {
                    var warehouseProducts = _context.WarehouseProducts.Where(c => c.WarehouseId == line.WarehouseId && c.ProductId == line.ProductId && c.SerialNumber == line.SerialNumber).FirstOrDefault();
                    warehouseProducts.PhysicalQuantity -= line.ReturnQuantity;
                    warehouseProducts.ModifiedUserId = modifiedUserId;

                    #region Insert stock transaction to TxnLineHistory
                    var txnLineHistory = new TxnLineHistory
                    {
                        CompanyId = warehouseProducts.CompanyId,
                        RefDocId = record.InternalReturnId,
                        RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.InternalReturnReversal,
                        RefDocNumber = record.DocNumber,
                        SrcWarehouseId = warehouseProducts.WarehouseId,
                        ProductId = warehouseProducts.ProductId,
                        LotNumber = warehouseProducts.LotNumber,
                        BatchNumber = warehouseProducts.BatchNumber,
                        SerialNumber = warehouseProducts.SerialNumber,
                        UnitCost = warehouseProducts.UnitCost,
                        UnitOfMeasureId = warehouseProducts.UnitOfMeasureId,
                        Quantity = -line.ReturnQuantity,
                        CreatedUserId = modifiedUserId
                    };

                    await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                    #endregion
                }
                else
                {
                    var warehouseProducts = _context.WarehouseProducts.Where(c => c.WarehouseId == line.WarehouseId && c.ProductId == line.ProductId && c.BatchNumber == line.BatchNumber).FirstOrDefault();
                    warehouseProducts.PhysicalQuantity -= line.ReturnQuantity;
                    warehouseProducts.ModifiedUserId = modifiedUserId;

                    #region Insert stock transaction to TxnLineHistory
                    var txnLineHistory = new TxnLineHistory
                    {
                        CompanyId = warehouseProducts.CompanyId,
                        RefDocId = record.InternalReturnId,
                        RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.InternalReturnReversal,
                        RefDocNumber = record.DocNumber,
                        SrcWarehouseId = warehouseProducts.WarehouseId,
                        ProductId = warehouseProducts.ProductId,
                        LotNumber = warehouseProducts.LotNumber,
                        BatchNumber = warehouseProducts.BatchNumber,
                        SerialNumber = warehouseProducts.SerialNumber,
                        UnitCost = warehouseProducts.UnitCost,
                        UnitOfMeasureId = warehouseProducts.UnitOfMeasureId,
                        Quantity = -line.ReturnQuantity,
                        CreatedUserId = modifiedUserId
                    };

                    await _txnLineHistoryRepository.SaveAsync(txnLineHistory);
                    #endregion
                }

            }

            await _context.SaveChangesAsync();

            await _auditLogRepository.SaveAsync(record.DocNumber
                       , Domain.Entities.Administration.Module.DocumentType.InternalReturn
                       , Domain.Entities.Common.AuditLog.REVERSED
                       , record.CompanyId.Value
                       , record.ModifiedUserId.Value);
        }
    }
}
