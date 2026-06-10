using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Retail.ERP.Channel.Sql.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Manufacturing;
using Retail.ERP.Channel.Sql.Repositories.Contracts.Inventory;

namespace Retail.ERP.Channel.Sql.Repositories.Manufacturing
{
    public class SemiFinishedGoodsProductionPlansRepository : ISemiFinishedGoodsProductionPlansRepository
    {
        private readonly IBillOfMaterialsRepository _billOfMaterialsRepository;
        private readonly IBillOfOperationsRepository _billOfOperationsRepository;
        private readonly IBillOfMaterialLinesRepository _billOfMaterialLinesRepository;
        private readonly IMaterialRequisitionPlansRepository _materialRequisitionPlansRepository;
        private readonly IProductRepository _productRepository;
        private readonly MarangoniERPContext _context;

        public SemiFinishedGoodsProductionPlansRepository(IBillOfOperationsRepository billOfOperationsRepository
            , IBillOfMaterialLinesRepository billOfMaterialLinesRepository
            , IMaterialRequisitionPlansRepository materialRequisitionPlansRepository
            , IBillOfMaterialsRepository billOfMaterialsRepository
            , IProductRepository productRepository
            , MarangoniERPContext context)
        {
            _billOfOperationsRepository = billOfOperationsRepository;
            _billOfMaterialsRepository = billOfMaterialsRepository;
            _billOfMaterialLinesRepository = billOfMaterialLinesRepository;
            _materialRequisitionPlansRepository = materialRequisitionPlansRepository;
            _productRepository = productRepository;
            _context = context;
        }

        public async Task<SemiFinishedGoodsProductionPlan> FindByIdAsync(int id)
        {
            return await _context.SemiFinishedGoodsProductionPlans.FindAsync(id);
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.SemiFinishedGoodsProductionPlan>> GetActiveAllAsync(DateTime startDate, DateTime endDate, int companyId)
        {
            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            var result = from sp in _context.SemiFinishedGoodsProductionPlans
                         join p in _context.Products on sp.ProductId equals p.ProductId
                         join u in _context.UnitOfMeasures on p.DefaultUnitOfMeasureId equals u.UnitOfMeasureId into u_join
                         from u in u_join.DefaultIfEmpty()
                         where sp.CompanyId == companyId
                           && sp.StartDateTime.Value.Date >= startDate
                           && sp.StartDateTime.Value.Date < endDate
                           && sp.ExpiryDate == null
                         group new { sp, p, u } by new { startDate = sp.StartDateTime.Value.Date, sp.TypeEnum, p.ProductCode, p.ProductDescription, u.UnitOfMeasure1 } into g
                         select new Domain.Entities.Manufacturing.SemiFinishedGoodsProductionPlan
                         {
                             StartDateTime = g.Key.startDate.Date.Date,
                             ProductCode = g.Key.ProductCode,
                             ProductName = g.Key.ProductDescription,
                             TypeEnum = g.Key.TypeEnum,
                             TypeName = g.Key.TypeEnum == (byte)Domain.Entities.Manufacturing.ProductionOrder.Type.MakeToOrder ? "Make To Order"
                                        : g.Key.TypeEnum == (byte)Domain.Entities.Manufacturing.ProductionOrder.Type.MakeToStock ? "Make To Stock"
                                        : g.Key.TypeEnum == (byte)Domain.Entities.Manufacturing.ProductionOrder.Type.ReWork ? "Re-Work" : "-",
                             UnitOfMeasureName = g.Key.UnitOfMeasure1,
                             RequiredQuantity = g.Sum(p => p.sp.RequiredQuantity ?? 0),
                             ProductionQuantity = g.Sum(p => p.sp.ProductionQuantity ?? 0),
                             ProudctionBatchCount = (int)Math.Ceiling(g.Max(p => p.sp.ProductionQuantity ?? 0) / (decimal)170)
                         };
            return await result.ToListAsync();
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.SemiFinishedGoodsProductionPlan>> GetActiveAllMRPAsync(DateTime startDate, DateTime endDate, int companyId)  
        {
            try
            {
                startDate = startDate.Date;
                endDate = endDate.Date.AddDays(1);

                var result = from sp in _context.SemiFinishedGoodsProductionPlans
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
                                    OnHandQuantity = grp.Sum(p => p.OnHandQuantity ?? 0),
                                    AllocatedQuantity = grp.Sum(p => p.AllocatedQuantity ?? 0)  
                                }
                             ) on p.ProductId equals sub.ProductId into sub_join
                             from sub in sub_join.DefaultIfEmpty()
                             where sp.CompanyId == companyId                              
                               && sp.StartDateTime.Value.Date >= startDate
                               && sp.StartDateTime.Value.Date < endDate
                               && sp.ExpiryDate == null
                             group new { sp, p, u, sub } by new { startDate = sp.StartDateTime.Value.Date, p.ProductCode, p.ProductDescription, u.UnitOfMeasure1 } into g
                             select new Domain.Entities.Manufacturing.SemiFinishedGoodsProductionPlan
                             {  
                                 StartDateTime = g.Key.startDate.Date.Date,
                                 ProductCode = g.Key.ProductCode,
                                 ProductName = g.Key.ProductDescription,
                                 UnitOfMeasureName = g.Key.UnitOfMeasure1,
                                 RequiredQuantity = g.Sum(p => p.sp.RequiredQuantity ?? 0),
                                 ProductionQuantity = g.Sum(p => p.sp.ProductionQuantity ?? 0),
                                 AllocatedQuantity = g.Max(c => c.sub.AllocatedQuantity) == null ? 0 : g.Max(c => c.sub.AllocatedQuantity),
                                 OnHandQuantity = g.Max(c => c.sub.OnHandQuantity) == null ? 0 : g.Max(c => c.sub.OnHandQuantity),
                                 ReorderLevel = g.Max(c => c.p.ReorderLevel ?? 0),
                                 ReorderQuantity = g.Max(c => c.p.ReorderQuantity ?? 0),
                                 MaximumLevel = g.Max(c => c.p.MaximumLevel ?? 0),
                                 SafetyLevel = g.Max(c => c.p.SafetyLevel ?? 0),
                                 BufferStock = g.Max(c => c.p.BufferStock ?? 0),
                                 LeadDays = g.Max(c => c.p.LeadDays ?? 0),
                                 Deficit = ((g.Sum(p => p.sp.RequiredQuantity ?? 0) > (g.Max(c => c.sub.OnHandQuantity) == null ? 0 : g.Max(c => c.sub.OnHandQuantity)))
                                 ? (g.Sum(p => p.sp.RequiredQuantity ?? 0) - (g.Max(c => c.sub.OnHandQuantity) == null ? 0 : g.Max(c => c.sub.OnHandQuantity))) : 0)
                             };
                return await result.ToListAsync();
            } catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.SemiFinishedGoodsProductionPlan>> GetForProductionAsync(DateTime startDate, DateTime endDate, int companyId)
        {
            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            var result = from sp in _context.SemiFinishedGoodsProductionPlans
                         join p in _context.Products on sp.ProductId equals p.ProductId
                         join u in _context.UnitOfMeasures on p.DefaultUnitOfMeasureId equals u.UnitOfMeasureId into u_join
                         from u in u_join.DefaultIfEmpty()
                         where sp.CompanyId == companyId
                           && sp.StartDateTime.Value.Date >= startDate
                           && sp.StartDateTime.Value.Date < endDate
                           && sp.ExpiryDate == null
                         group new { sp, p, u } by new { startDate = sp.StartDateTime.Value.Date, sp.TypeEnum, p.ProductId, p.ProductCode, p.ProductDescription } into g
                         select new Domain.Entities.Manufacturing.SemiFinishedGoodsProductionPlan
                         {
                             StartDateTime = g.Key.startDate.Date.Date,
                             TypeEnum = g.Key.TypeEnum,
                             TypeName = g.Key.TypeEnum == (byte)Domain.Entities.Manufacturing.ProductionOrder.Type.MakeToOrder ? "Make To Order"
                                            : g.Key.TypeEnum == (byte)Domain.Entities.Manufacturing.ProductionOrder.Type.MakeToStock ? "Make To Stock"
                                            : g.Key.TypeEnum == (byte)Domain.Entities.Manufacturing.ProductionOrder.Type.ReWork ? "Re-Work" : "-",
                             ProductId = g.Key.ProductId,
                             ProductCode = g.Key.ProductCode,
                             ProductName = g.Key.ProductDescription,
                             RequiredQuantity = g.Sum(p => p.sp.RequiredQuantity ?? 0),
                             ProductionQuantity = (g.Sum(p => p.sp.ProductionQuantity ?? 0) / 170),
                             ProudctionBatchCount = (int)Math.Ceiling(g.Sum(p => p.sp.ProductionQuantity ?? 0) / (decimal)170)
                         };
            return await result.ToListAsync();
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.SemiFinishedGoodsProductionPlan>> GetByTypeForProductionAsync(Domain.Entities.Manufacturing.ProductionOrder.Type typeEnum
            , DateTime startDate, DateTime endDate, int companyId)
        {
            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            if (typeEnum != Domain.Entities.Manufacturing.ProductionOrder.Type.ReWork)
            {
                var result = from sp in _context.SemiFinishedGoodsProductionPlanSummaries
                             join p in _context.Products on sp.ProductId equals p.ProductId
                             join u in _context.UnitOfMeasures on p.DefaultUnitOfMeasureId equals u.UnitOfMeasureId into u_join
                             from u in u_join.DefaultIfEmpty()
                             join x in (
                                from po in _context.ProductionOrders
                                where po.CompanyId == companyId
                                    && po.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodsProductionPlanSummary
                                group new { po } by new { po.RefDocId } into g
                                select new
                                {
                                    g.Key.RefDocId,
                                    ProducedQuantity = g.Sum(p => p.po.Quantity ?? 0),
                                }
                             ) on sp.SemiFinishedGoodsProductionPlanSummaryId equals x.RefDocId into x_join
                             from x in x_join.DefaultIfEmpty()
                             where sp.CompanyId == companyId
                               && sp.StartDateTime.Value.Date >= startDate
                               && sp.StartDateTime.Value.Date < endDate
                               && sp.ExpiryDate == null
                               && sp.TypeEnum != (byte)Domain.Entities.Manufacturing.ProductionOrder.Type.ReWork
                             //group new { sp, p, u } by new { sp.SemiFinishedGoodsProductionPlanSummaryId, startDate = sp.StartDateTime.Value.Date, sp.TypeEnum, p.ProductId, p.ProductCode, p.ProductDescription } into g
                             select new Domain.Entities.Manufacturing.SemiFinishedGoodsProductionPlan
                             {
                                 SemiFinishedGoodsProductionPlanId = sp.SemiFinishedGoodsProductionPlanSummaryId,
                                 ProductionOrderIdLinkedToRework = 0,
                                 StartDateTime = sp.StartDateTime,
                                 TypeEnum = sp.TypeEnum,
                                 TypeName = sp.TypeEnum == (byte)Domain.Entities.Manufacturing.ProductionOrder.Type.MakeToOrder ? "Make To Order"
                                                : sp.TypeEnum == (byte)Domain.Entities.Manufacturing.ProductionOrder.Type.MakeToStock ? "Make To Stock" : "-",
                                 ProductId = sp.ProductId,
                                 ProductCode = p.ProductCode,
                                 ProductName = p.ProductDescription,
                                 RequiredQuantity = sp.RequiredQuantity,
                                 ProducedQuantity = x.ProducedQuantity,
                                 ProudctionBatchCount = (p.AverageWeight.HasValue && p.AverageWeight.Value > 0) ? (int)Math.Ceiling((sp.ProductionQuantity ?? 0) / p.AverageWeight.Value) : 0,
                                 BatchWeight = p.AverageWeight,
                                 Bomlevel = sp.Bomlevel
                             };

                return await result.ToListAsync();
            }
            else //rework SemiFinishedGoodsProductionPlans
            {
                var result = from sp in _context.SemiFinishedGoodsProductionPlans
                             join sfgpp in _context.SemiFinishedGoodsProductionPlanSummaries on sp.SemiFinishedGoodsProductionPlanSummaryId equals sfgpp.SemiFinishedGoodsProductionPlanSummaryId
                             join p in _context.Products on sp.ProductId equals p.ProductId
                             join u in _context.UnitOfMeasures on p.DefaultUnitOfMeasureId equals u.UnitOfMeasureId into u_join
                             from u in u_join.DefaultIfEmpty()
                             join x in (
                                from po in _context.ProductionOrders
                                where po.CompanyId == companyId
                                    && po.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodsProductionPlan
                                group new { po } by new { po.RefDocId } into g
                                select new
                                {
                                    g.Key.RefDocId,
                                    ProducedQuantity = g.Sum(p => p.po.Quantity ?? 0),
                                }
                             ) on sp.SemiFinishedGoodsProductionPlanId equals x.RefDocId into x_join
                             from x in x_join.DefaultIfEmpty()
                             where sp.CompanyId == companyId
                               && sp.StartDateTime.Value.Date >= startDate
                               && sp.StartDateTime.Value.Date < endDate
                               && sp.ExpiryDate == null
                               && sp.TypeEnum == (byte)Domain.Entities.Manufacturing.ProductionOrder.Type.ReWork
                             select new Domain.Entities.Manufacturing.SemiFinishedGoodsProductionPlan
                             {
                                 SemiFinishedGoodsProductionPlanId = sp.SemiFinishedGoodsProductionPlanId,
                                 ProductionOrderIdLinkedToRework = sp.ProductionOrderIdLinkedToRework,
                                 StartDateTime = sp.StartDateTime.Value.Date,
                                 TypeEnum = sp.TypeEnum,
                                 TypeName = "Re-Work",
                                 ProductId = sp.ProductId,
                                 ProductCode = p.ProductCode,
                                 ProductName = p.ProductDescription,
                                 RequiredQuantity = (sp.RequiredQuantity ?? 0),
                                 ProducedQuantity = x.ProducedQuantity,
                                 ProudctionBatchCount = (p.AverageWeight.HasValue && p.AverageWeight.Value > 0) ? (int)Math.Ceiling((sp.ProductionQuantity ?? 0) / p.AverageWeight.Value) : 0,
                                 BatchWeight = p.AverageWeight,
                                 Bomlevel = sp.Bomlevel
                             };

                return await result.ToListAsync();
            }
        }

        public async Task<IEnumerable<Domain.Entities.Manufacturing.SemiFinishedGoodsProductionPlanSummary>> GetProductionPlanSummaryAsync(DateTime startDate, DateTime endDate, int companyId)  
        {
            startDate = startDate.Date;
            endDate = endDate.Date.AddDays(1);

            var result = from sp in _context.SemiFinishedGoodsProductionPlanSummaries
                         join p in _context.Products on sp.ProductId equals p.ProductId
                         join u in _context.UnitOfMeasures on p.DefaultUnitOfMeasureId equals u.UnitOfMeasureId into u_join
                         from u in u_join.DefaultIfEmpty()
                         join x in (
                            from po in _context.ProductionOrders
                            where po.StartDateTime >= startDate
                                && po.StartDateTime < endDate
                                && po.ActualEndDateTime != null
                                && (po.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodsProductionPlan
                                    || po.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.SemiFinishedGoodsProductionPlanSummary)
                                && po.CompanyId == companyId
                            group po by new { po.ProductId, po.TypeEnum } into grp
                            select new
                            {
                                grp.Key.ProductId,
                                grp.Key.TypeEnum,
                                ProducedQty = grp.Sum(p => p.Quantity)
                            }
                         ) on new { A = sp.TypeEnum, B = sp.ProductId } equals new { A = x.TypeEnum, B = x.ProductId } into x_join
                         from x in x_join.DefaultIfEmpty()
                         where sp.CompanyId == companyId
                           && sp.StartDateTime.Value.Date >= startDate
                           && sp.StartDateTime.Value.Date < endDate
                           && sp.ExpiryDate == null
                         select new Domain.Entities.Manufacturing.SemiFinishedGoodsProductionPlanSummary
                         {
                             Id = sp.SemiFinishedGoodsProductionPlanSummaryId,
                             StartDateTime = sp.StartDateTime,
                             ProductId = p.ProductId,
                             ProductCode = p.ProductCode,
                             ProductName = p.ProductDescription,
                             TypeEnum = sp.TypeEnum,
                             TypeName = sp.TypeEnum == (byte)Domain.Entities.Manufacturing.ProductionOrder.Type.MakeToOrder ? "Make To Order"
                                        : sp.TypeEnum == (byte)Domain.Entities.Manufacturing.ProductionOrder.Type.MakeToStock ? "Make To Stock"
                                        : sp.TypeEnum == (byte)Domain.Entities.Manufacturing.ProductionOrder.Type.ReWork ? "Re-Work" : "-",
                             UnitOfMeasureName = u.UnitOfMeasure1,
                             RequiredQuantity = sp.RequiredQuantity ?? 0,
                             ProductionQuantity = sp.ProductionQuantity ?? 0,
                             ProductionBatchCount = p.AverageWeight.HasValue ? (int)Math.Ceiling((sp.ProductionQuantity ?? 0) / p.AverageWeight.Value) : 0,
                             ProducedQuantity = x.ProducedQty ?? 0,
                             ProducedBatchCount = p.AverageWeight.HasValue ? (int)Math.Ceiling((x.ProducedQty ?? 0) / p.AverageWeight.Value) : 0,
                         };

            return await result.ToListAsync();
        }

        public async Task<SemiFinishedGoodsProductionPlan> SaveAsync(SemiFinishedGoodsProductionPlan semiFinishedGoodsProductionPlan)
        {
            #region SemiFinishedGoodsProductionPlanSummary

            var summary = await _context.SemiFinishedGoodsProductionPlanSummaries.FirstOrDefaultAsync(p => p.ProductId == semiFinishedGoodsProductionPlan.ProductId 
                            && p.CompanyId == semiFinishedGoodsProductionPlan.CompanyId 
                            && p.Bomlevel == semiFinishedGoodsProductionPlan.Bomlevel
                            && p.StartDateTime.Value.Date == semiFinishedGoodsProductionPlan.StartDateTime.Value.Date 
                            && p.TypeEnum == semiFinishedGoodsProductionPlan.TypeEnum);

            if (summary != null)
            {
                semiFinishedGoodsProductionPlan.SemiFinishedGoodsProductionPlanSummaryId = summary.SemiFinishedGoodsProductionPlanSummaryId;

                summary.RequiredQuantity += semiFinishedGoodsProductionPlan.RequiredQuantity;
                summary.ProductionQuantity += semiFinishedGoodsProductionPlan.ProductionQuantity;
                
            }
            else
            {
                summary = new SemiFinishedGoodsProductionPlanSummary
                {
                    CompanyId = semiFinishedGoodsProductionPlan.CompanyId,
                    StartDateTime = semiFinishedGoodsProductionPlan.StartDateTime.Value.Date,
                    EndDateTime = semiFinishedGoodsProductionPlan.EndDateTime.Value.Date,
                    TypeEnum = semiFinishedGoodsProductionPlan.TypeEnum,
                    StatusEnum = 1,
                    ProductId = semiFinishedGoodsProductionPlan.ProductId,
                    RequiredQuantity = semiFinishedGoodsProductionPlan.RequiredQuantity,
                    ProductionQuantity = semiFinishedGoodsProductionPlan.ProductionQuantity,
                    Bomlevel = semiFinishedGoodsProductionPlan.Bomlevel,
                    CreationDate = DateTime.Now,
                    CreatedUserId = semiFinishedGoodsProductionPlan.CreatedUserId.Value

                };

                summary.SemiFinishedGoodsProductionPlans.Add(semiFinishedGoodsProductionPlan);
                _context.SemiFinishedGoodsProductionPlanSummaries.Add(summary);
            }
            #endregion

            _context.SemiFinishedGoodsProductionPlans.Add(semiFinishedGoodsProductionPlan);
            await _context.SaveChangesAsync();

            return semiFinishedGoodsProductionPlan;
        }

        public async Task DeleteAsync(int productionPlanLineId)  
        {
            var productionPlanLine = await _context.ProductionPlanLines.FirstOrDefaultAsync(p => p.ProductionPlanLineId == productionPlanLineId);
            {
                var semiFinishedGoodsProductionPlans = await _context.SemiFinishedGoodsProductionPlans.Where(p => p.RefDocLineId == productionPlanLineId
                        && p.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.ProductionPlanLine).ToListAsync();

                foreach (var line in semiFinishedGoodsProductionPlans)
                {
                    var boo = await _billOfOperationsRepository.FindByProductIdAsync(line.ProductId.Value);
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

                    //var productionOrder = await _context.ProductionOrders.Include(p => p.ProductionOrderLines).ThenInclude(p => p.ProductionOrderLineDetails).FirstOrDefaultAsync(p => p.RefDocId == line.SemiFinishedGoodsProductionPlanId
                    //                && p.RefDocTypeEnum == 0);

                    //if (productionOrder != null)
                    //{
                    //    #region Delete production plan line details and material requisition plans of the semi finished product
                    //    var productionOrderLines = productionOrder.ProductionOrderLines;
                    //    foreach (var productionOrderLine in productionOrderLines)
                    //    {
                    //        var productionOrderLineDetails = productionOrderLine.ProductionOrderLineDetails;
                    //        foreach (var productionOrderLineDetail in productionOrderLineDetails)
                    //        {
                    //            var mrp = await _materialRequisitionPlansRepository.FindByDateAndProductAsync(productionOrder.StartDateTime.Value, productionOrderLineDetail.ProductId.Value, productionOrder.TypeEnum.Value, productionOrder.CompanyId);

                    //            //var mrpLine = await _context.MaterialRequisitionPlanLines.Where(p => p.RefDocLineId == productionOrderLineDetail.ProductionOrderLineDetailId
                    //            //    && p.RefDocTypeEnum == (byte)Domain.Entities.Administration.Module.DocumentType.ProductionOrder).FirstOrDefaultAsync();

                    //            if (mrp != null)
                    //            {
                    //                //_context.MaterialRequisitionPlanLines.Remove(mrpLine);

                    //                //var mrp = await _context.MaterialRequisitionPlans.FindAsync(mrpLine.MaterialRequisitionPlanId);
                    //                //mrp.RequiredQuantity -= mrpLine.RequiredQuantity;

                    //                mrp.RequiredQuantity -= productionOrderLineDetail.Quantity;

                    //                if (mrp.RequiredQuantity == 0)
                    //                    _context.MaterialRequisitionPlans.Remove(mrp);
                    //            }
                    //        }

                    //        _context.ProductionOrderLineDetails.RemoveRange(productionOrderLineDetails);
                    //    } 
                    //    #endregion

                    //    _context.ProductionOrderLines.RemoveRange(productionOrderLines);
                    //    _context.ProductionOrders.Remove(productionOrder);
                    //}

                    var summary = await _context.SemiFinishedGoodsProductionPlanSummaries.FirstOrDefaultAsync(p => p.ProductId == line.ProductId && p.CompanyId == line.CompanyId && p.StartDateTime.Value.Date == line.StartDateTime.Value.Date);
                    if (summary != null)
                    {
                        summary.RequiredQuantity -= line.RequiredQuantity;
                        summary.ProductionQuantity -= line.ProductionQuantity;
                    }
                    _context.SemiFinishedGoodsProductionPlans.Remove(line);
                }

                await _context.SaveChangesAsync();
            }
                
        }

        public async Task UpdateProductionQuantity(int id, string date, int qty)
        {
            DateTime startDate = Convert.ToDateTime(date).Date;  
            DateTime endDate = Convert.ToDateTime(date).Date.AddDays(1);

            SemiFinishedGoodsProductionPlanSummary summary = await _context.SemiFinishedGoodsProductionPlanSummaries.FirstAsync(p => p.SemiFinishedGoodsProductionPlanSummaryId == id);

            var previousQty = summary.ProductionQuantity;
            summary.ProductionQuantity = qty;

            _context.SemiFinishedGoodsProductionPlanSummaries.Attach(summary);
            var entry = _context.Entry(summary);
            entry.Property(p => p.ProductionQuantity).IsModified = true;

            await _context.SaveChangesAsync();

        }
    }
}
