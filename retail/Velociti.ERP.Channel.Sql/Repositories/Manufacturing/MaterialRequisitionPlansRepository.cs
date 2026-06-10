using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Administration;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Common;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;

namespace Retail.ERP.Channel.Sql.Repositories.Manufacturing
{
    public class MaterialRequisitionPlansRepository : IMaterialRequisitionPlansRepository
    {
        private readonly IBillOfMaterialsRepository _billOfMaterialsRepository;
        private readonly IBillOfMaterialLinesRepository _billOfMaterialLinesRepository;
        private readonly IProductRepository _productRepository;
        private readonly IBillOfOperationsRepository _billOfOperationsRepository;
        private readonly IDocCodeConfigRepository _docCodeConfigRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly MarangoniERPContext _context;

        public MaterialRequisitionPlansRepository(MarangoniERPContext context
            , IDocCodeConfigRepository docCodeConfigRepository
            , IAuditLogRepository auditLogRepository
            , IBillOfMaterialsRepository billOfMaterialsRepository
            , IBillOfMaterialLinesRepository billOfMaterialLinesRepository
            , IBillOfOperationsRepository billOfOperationsRepository
            , IProductRepository productRepository)
        {
            _billOfMaterialsRepository = billOfMaterialsRepository;
            _billOfMaterialLinesRepository = billOfMaterialLinesRepository;
            _productRepository = productRepository;
            _billOfOperationsRepository = billOfOperationsRepository;
            _docCodeConfigRepository = docCodeConfigRepository;
            _auditLogRepository = auditLogRepository;
            _context = context;
        }

        public async Task<MaterialRequisitionPlan> FindByDateAndProductAsync(DateTime date, int productId, byte typeEnum, int companyId)
        {
            date = date.Date;
            var mrp = await _context.MaterialRequisitionPlans.Include(p => p.MaterialRequisitionPlanLines).FirstOrDefaultAsync(p => p.CompanyId == companyId 
                        && p.DocDate == date && p.ProductId == productId && p.TypeEnum == typeEnum);

            return mrp;
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.MaterialRequisitionPlan>> GetAllAsync(DateTime startDate, DateTime endDate, int companyId)
        {
            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            var result = from sp in _context.MaterialRequisitionPlans
                         join p in _context.Products on sp.ProductId equals p.ProductId
                         join u in _context.UnitOfMeasures on p.DefaultUnitOfMeasureId equals u.UnitOfMeasureId into u_join
                         from u in u_join.DefaultIfEmpty()
                         join sub in (
                            from a in _context.WarehouseProducts
                            where a.ExpiryDate == null
                            group a by a.ProductId into grp
                            select new
                            {
                                ProductId = grp.Key,
                                OnHandQuantity = grp.Sum(p => Convert.ToInt64(p.OnHandQuantity ?? 0)),
                                AllocatedQuantity = grp.Sum(p => p.AllocatedQuantity ?? 0)
                            }
                         ) on p.ProductId equals sub.ProductId into sub_join
                         from sub in sub_join.DefaultIfEmpty()
                         where sp.CompanyId == companyId
                           && sp.DocDate >= startDate
                           && sp.DocDate < endDate
                           && sp.ExpiryDate == null
                         //group new { sp, p, u, sub } by new { startDate = sp.DocDate, sp.TypeEnum, p.ProductCode, p.ProductDescription, u.UnitOfMeasure1 } into g
                         select new Domain.Entities.Manufacturing.MaterialRequisitionPlan
                         {
                             StartDateTime = sp.DocDate, //g.Key.startDate.Date.Date,
                             TypeEnum = sp.TypeEnum,
                             ProductCode = p.ProductCode, //g.Key.ProductCode,
                             ProductName = p.ProductDescription, //g.Key.ProductDescription,
                             UnitOfMeasureName = u.UnitOfMeasure1, //g.Key.UnitOfMeasure1,
                             RequiredQuantity = sp.RequiredQuantity,// g.Sum(p => p.sp.RequiredQuantity ?? 0),
                             ProductionQuantity = sp.ProductionQuantity,// g.Sum(p => p.sp.ProductionQuantity ?? 0),
                             AllocatedQuantity = sub.AllocatedQuantity,
                             OnHandQuantity = sub.OnHandQuantity,
                             ReorderLevel = p.ReorderLevel,
                             ReorderQuantity = p.ReorderQuantity,
                             MaximumLevel = p.MaximumLevel,
                             SafetyLevel = p.SafetyLevel,
                             BufferStock = p.BufferStock,
                             LeadDays = p.LeadDays,
                             Deficit = sp.RequiredQuantity > sub.OnHandQuantity ? (sp.RequiredQuantity - (long)sub.OnHandQuantity) : 0
                         };

            return await result.ToListAsync();
        }

        public async Task CreateFromSemifinishedGoodsProductionPlanAsync(SemiFinishedGoodsProductionPlan semiFinishedGoodsProductionPlan)
        {
            if(semiFinishedGoodsProductionPlan.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.InternalOrder)
            {
                //getting the type from internal order
                var internalOrder = await _context.InternalOrderLines.Include(p => p.InternalOrder)
                                    .Where(p => p.InternalOrderLineId == semiFinishedGoodsProductionPlan.RefDocLineId).Select(p => p.InternalOrder).FirstAsync();

                var internalOrderLine = await _context.InternalOrderLines.FindAsync(semiFinishedGoodsProductionPlan.RefDocLineId);

                BillOfMaterial bom = null;
                    bom = await _billOfMaterialsRepository.FindByIdAsync(internalOrderLine.BillOfMaterialId.Value);
                
                var bomLines = await _billOfMaterialLinesRepository.GetAsync(bom.BillOfMaterialId);

                foreach (var bomLine in bomLines)
                {
                    var product = await _productRepository.FindByIdAsync(bomLine.ProductId.Value);
                    if (product.CategoryEnum == (byte)Domain.Entities.Inventory.Product.Category.RawMaterials)
                    {
                        long requiredQty = bomLine.Quantity.Value;
                        
                        
                        var mrp = await this.FindByDateAndProductAsync(semiFinishedGoodsProductionPlan.StartDateTime.Value.Date, product.ProductId, internalOrder.TypeEnum.Value, semiFinishedGoodsProductionPlan.CompanyId.Value);
                        if (mrp == null)
                        {
                            mrp = new MaterialRequisitionPlan
                            {
                                CompanyId = semiFinishedGoodsProductionPlan.CompanyId,
                                TypeEnum = internalOrder.TypeEnum,
                                DocDate = semiFinishedGoodsProductionPlan.StartDateTime.Value.Date,
                                DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(Domain.Entities.Administration.Module.DocumentType.MaterialRequisitionPlan, semiFinishedGoodsProductionPlan.CompanyId.Value),
                                ProductId = product.ProductId,
                                RequiredQuantity = requiredQty,
                                ProductionQuantity = requiredQty,
                                CreationDate = DateTime.Now,
                                CreatedUserId = semiFinishedGoodsProductionPlan.CreatedUserId
                            };

                            //var mrpLine = new MaterialRequisitionPlanLine
                            //{
                            //    RefDocLineId = semiFinishedGoodsProductionPlan.SemiFinishedGoodsProductionPlanId,
                            //    ProductId = semiFinishedGoodsProductionPlan.ProductId,
                            //    RequiredQuantity = Convert.ToInt32(multiplyFactor * semiFinishedGoodsProductionPlan.RequiredQuantity),
                            //    RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodsProductionPlan
                            //};

                            //mrp.MaterialRequisitionPlanLines.Add(mrpLine);

                            _context.MaterialRequisitionPlans.Add(mrp);
                        }
                        else
                        {
                            //var mrpLine = await _context.MaterialRequisitionPlanLines.SingleOrDefaultAsync(p => p.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodsProductionPlan
                            //                    && p.RefDocLineId == semiFinishedGoodsProductionPlan.SemiFinishedGoodsProductionPlanId);

                            //if (mrpLine == null)
                            //{
                            //    mrpLine = new MaterialRequisitionPlanLine
                            //    {
                            //        MaterialRequisitionPlanId = mrp.MaterialRequisitionPlanId,
                            //        RefDocLineId = semiFinishedGoodsProductionPlan.SemiFinishedGoodsProductionPlanId,
                            //        ProductId = semiFinishedGoodsProductionPlan.ProductId,
                            //        RequiredQuantity = Convert.ToInt32(multiplyFactor * semiFinishedGoodsProductionPlan.RequiredQuantity),
                            //        RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodsProductionPlan
                            //    };

                            //    _context.MaterialRequisitionPlanLines.Add(mrpLine);

                            //    mrp.RequiredQuantity += mrpLine.RequiredQuantity;
                            //}
                            //else
                            //{
                            //mrp.RequiredQuantity -= mrpLine.RequiredQuantity;
                            //mrpLine.RequiredQuantity = Convert.ToInt32(multiplyFactor * semiFinishedGoodsProductionPlan.RequiredQuantity);
                            //mrp.RequiredQuantity += mrpLine.RequiredQuantity;

                            mrp.RequiredQuantity += requiredQty;
                            //}
                        }
                    }
                }
            }
            else if(semiFinishedGoodsProductionPlan.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.ProductionPlanLine)
            {
                var boo = await _billOfOperationsRepository.FindByProductIdAsync(semiFinishedGoodsProductionPlan.ProductId.Value);
                var bom = await _billOfMaterialsRepository.FindByIdAsync(boo.BillOfMaterialId.Value);
                var bomLines = await _billOfMaterialLinesRepository.GetAsync(bom.BillOfMaterialId);

                foreach (var bomLine in bomLines)
                {
                    var product = await _productRepository.FindByIdAsync(bomLine.ProductId.Value);
                    if (product.CategoryEnum == (byte)Domain.Entities.Inventory.Product.Category.RawMaterials)
                    {
                        var multiplyFactor = bomLine.Quantity / (decimal)bom.Quantity;
                    }
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task CreateFromProductionOrderAsync(ProductionOrder productionOrder)
        {
            foreach (var line in productionOrder.ProductionOrderLines)
            {
                var lineDetails = line.ProductionOrderLineDetails;
                foreach (var lineDetail in lineDetails)
                {
                    var product = await _productRepository.FindByIdAsync(lineDetail.ProductId.Value);
                    if (product.CategoryEnum == (byte)Domain.Entities.Inventory.Product.Category.RawMaterials)
                    {
                        var mrp = await FindByDateAndProductAsync(productionOrder.StartDateTime.Value, product.ProductId, productionOrder.TypeEnum.Value, productionOrder.CompanyId);
                        if (mrp == null)
                        {
                            mrp = new MaterialRequisitionPlan
                            {
                                CompanyId = productionOrder.CompanyId,
                                DocDate = productionOrder.StartDateTime.Value.Date,
                                DocNumber = await _docCodeConfigRepository.GetNextSequenceNumberAsync(Domain.Entities.Administration.Module.DocumentType.MaterialRequisitionPlan, productionOrder.CompanyId),
                                ProductId = product.ProductId,
                                RequiredQuantity = lineDetail.Quantity,
                                ProductionQuantity = lineDetail.Quantity,
                                CreationDate = DateTime.Now,
                                CreatedUserId = productionOrder.CreatedUserId
                            };

                            //var mrpLine = new MaterialRequisitionPlanLine
                            //{
                            //    RefDocLineId = lineDetail.ProductionOrderLineDetailId,
                            //    ProductId = lineDetail.ProductId,
                            //    RequiredQuantity = lineDetail.Quantity,
                            //    RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ProductionOrder
                            //};

                            //mrp.MaterialRequisitionPlanLines.Add(mrpLine);

                            _context.MaterialRequisitionPlans.Add(mrp);
                        }
                        else
                        {
                            //var mrpLine = await _context.MaterialRequisitionPlanLines.SingleOrDefaultAsync(p => p.RefDocLineId == lineDetail.ProductionOrderLineDetailId);
                            //if (mrpLine == null)
                            //{
                            //    mrpLine = new MaterialRequisitionPlanLine
                            //    {
                            //        MaterialRequisitionPlanId = mrp.MaterialRequisitionPlanId,
                            //        RefDocLineId = lineDetail.ProductionOrderLineDetailId,
                            //        ProductId = lineDetail.ProductId,
                            //        RequiredQuantity = lineDetail.Quantity,
                            //        RefDocTypeEnum = (byte)Domain.Entities.Administration.Module.DocumentType.ProductionOrder
                            //    };

                            //    _context.MaterialRequisitionPlanLines.Add(mrpLine);

                            //    mrp.RequiredQuantity += mrpLine.RequiredQuantity;
                            //}
                            //else
                            //{
                                //mrp.RequiredQuantity -= lineDetail.RequiredQuantity;
                                //mrpLine.RequiredQuantity = lineDetail.Quantity;
                                mrp.RequiredQuantity += lineDetail.Quantity;
                            //}
                        }
                    }
                }

            }

            await _context.SaveChangesAsync();
        }
    }
}
