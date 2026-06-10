using AutoMapper;
using Retail.ERP.Domain.Entities.Administration;
using Retail.ERP.Domain.Entities.Auth;
using Retail.ERP.Domain.Entities.Common;
using System.Linq;
using Retail.ERP.Domain.Entities;
using Retail.ERP.Domain.Entities.Inventory;
using Retail.ERP.Domain.Entities.Procurement;
using Retail.ERP.Domain.Entities.Manufacturing;
using System;

namespace Retail.ERP.Channel.Sql
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            #region Administration
            CreateMap<Model.Currency, Currency>()
                .ForMember(d => d.CurrencyRate, opts => opts.MapFrom(s => s.BuyingRate));

            CreateMap<Currency, Model.Currency>();

            CreateMap<Model.Currency, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.CurrencyId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.CurrencyCode + " - " + s.CurrencyName));

            CreateMap<Model.DateFormat, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.DateFormatId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.Format));

            CreateMap<Model.HierarchyTemplate, HierarchyTemplate>();

            CreateMap<Model.AgingBucket, AgingBucket>().ReverseMap();

            CreateMap<Model.EmailTemplate, EmailTemplate>().ReverseMap();

            CreateMap<Model.EmailTemplateLine, EmailTemplateLine>().ReverseMap();

            CreateMap<Model.Notification, Notification>().ReverseMap();

            CreateMap<Model.Token, Token>();
            CreateMap<Model.Login, Login>();
            CreateMap<Login, Model.Login>();

            CreateMap<Model.User, User>()
                .ForMember(d => d.Title, opts => opts.MapFrom(s => s.Title.SupportDataDescription));
            CreateMap<Model.User, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.UserId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.Fullname));

            CreateMap<User, Model.User>();

            CreateMap<Model.Holding, OrganizationUnit>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.HoldingId))
                .ForMember(d => d.Code, opts => opts.MapFrom(s => s.HoldingCode))
                .ForMember(d => d.Name, opts => opts.MapFrom(s => s.HoldingName))
                .ForMember(d => d.Type, opts => opts.MapFrom(s => 1)).ReverseMap();
            CreateMap<Model.Holding, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.HoldingId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.HoldingName));

            CreateMap<Model.SubGroup, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.SubGroupId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.SubGroupName));
            CreateMap<Model.SubGroup, OrganizationUnit>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.SubGroupId))
                .ForMember(d => d.ParentId, opts => opts.MapFrom(s => s.HoldingId))
                .ForMember(d => d.Code, opts => opts.MapFrom(s => s.SubGroupCode))
                .ForMember(d => d.Name, opts => opts.MapFrom(s => s.SubGroupName))
                .ForMember(d => d.Type, opts => opts.MapFrom(s => 2)).ReverseMap();

            CreateMap<Model.Company, Retail.ERP.Domain.Entities.Administration.Company>().ReverseMap();
            CreateMap<Model.Company, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.CompanyId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.CompanyName));
            CreateMap<Model.Company, OrganizationUnit>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.CompanyId))
                .ForMember(d => d.ParentId, opts => opts.MapFrom(s => s.SubGroupId))
                .ForMember(d => d.Code, opts => opts.MapFrom(s => s.CompanyCode))
                .ForMember(d => d.Name, opts => opts.MapFrom(s => s.CompanyName))
                .ForMember(d => d.FilePath1, opts => opts.MapFrom(s => s.FilePath1))
                .ForMember(d => d.FilePath2, opts => opts.MapFrom(s => s.FilePath2))
                .ForMember(d => d.FilePath3, opts => opts.MapFrom(s => s.FilePath3))
                .ForMember(d => d.Type, opts => opts.MapFrom(s => 3)).ReverseMap();


            CreateMap<Model.Department, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.DepartmentId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.DepartmentName));
            CreateMap<Model.Department, OrganizationUnit>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.DepartmentId))
                .ForMember(d => d.ParentId, opts => opts.MapFrom(s => s.CompanyId))
                .ForMember(d => d.Code, opts => opts.MapFrom(s => s.DepaortmentCode))
                .ForMember(d => d.Name, opts => opts.MapFrom(s => s.DepartmentName))
                .ForMember(d => d.WarehouseId, opts => opts.MapFrom(s => s.WarehouseId))
                .ForMember(d => d.OperationTypeEnum, opts => opts.MapFrom(s => s.OperationType))
                .ForMember(d => d.Type, opts => opts.MapFrom(s => 4)).ReverseMap();
            CreateMap<Model.Department, Department>();

            CreateMap<Model.Division, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.DivisionId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.DivisionName));
            CreateMap<Model.Division, OrganizationUnit>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.DivisionId))
                .ForMember(d => d.ParentId, opts => opts.MapFrom(s => s.DepartmentId))
                .ForMember(d => d.Code, opts => opts.MapFrom(s => s.DivisionCode))
                .ForMember(d => d.Name, opts => opts.MapFrom(s => s.DivisionName))
                .ForMember(d => d.OperationTypeEnum, opts => opts.MapFrom(s => s.OperationType))
                .ForMember(d => d.WarehouseId, opts => opts.MapFrom(s => s.WarehouseId))
                .ForMember(d => d.Type, opts => opts.MapFrom(s => 5)).ReverseMap();

            CreateMap<Model.Division, Division>();
            CreateMap<Division, Model.Division>();

            CreateMap<Model.Designation, Designation>().ReverseMap();
            CreateMap<Model.Designation, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.DesignationId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.DesignationName));

            CreateMap<Model.UserCompany, UserCompany>()
               .ForMember(d => d.ComapnyName, opts => opts.MapFrom(s => s.Company.CompanyName))
               .ForMember(d => d.DesignationName, opts => opts.MapFrom(s => s.Designation.DesignationName));

            CreateMap<UserCompany, Model.UserCompany>();

            CreateMap<Model.UserDepartment, UserDepartment>()
               .ForMember(d => d.DepartmentName, opts => opts.MapFrom(s => s.Department.DepartmentName))
               .ForMember(d => d.CompanyName, opts => opts.MapFrom(s => s.Department.Company.CompanyName));
            CreateMap<UserDepartment, Model.UserDepartment>();

            CreateMap<Model.UserDivision, UserDivision>()
               .ForMember(d => d.DivisionName, opts => opts.MapFrom(s => s.Division.DivisionName))
               .ForMember(d => d.DepartmentName, opts => opts.MapFrom(s => s.Division.Department.DepartmentName))
               .ForMember(d => d.CompanyName, opts => opts.MapFrom(s => s.Division.Department.Company.CompanyName));
            CreateMap<UserDivision, Model.UserDivision>();

            CreateMap<UserSupervisor, Model.UserSupervisor>().ReverseMap();

            CreateMap<DocCodeConfig, Model.DocCodeConfig>().ReverseMap();

            CreateMap<Role, Model.Role>().ReverseMap();
            CreateMap<Model.Role, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.RoleId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.RoleName));

            CreateMap<Group, Model.Group>().ReverseMap();
            CreateMap<Model.Group, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.GroupId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.GroupName));

            CreateMap<GroupRole, Model.GroupRole>();
            CreateMap<Model.GroupRole, GroupRole>()
                .ForMember(d => d.GroupName, opts => opts.MapFrom(s => s.Group.GroupName))
                .ForMember(d => d.RoleName, opts => opts.MapFrom(s => s.Role.RoleName));

            CreateMap<UserGroup, Model.UserGroup>();
            CreateMap<Model.UserGroup, UserGroup>()
                .ForMember(d => d.GroupName, opts => opts.MapFrom(s => s.Group.GroupName))
                .ForMember(d => d.UserName, opts => opts.MapFrom(s => s.User.Fullname));

            CreateMap<UserRole, Model.UserRole>();
            CreateMap<Model.UserRole, UserRole>()
                .ForMember(d => d.RoleName, opts => opts.MapFrom(s => s.Role.RoleName))
                .ForMember(d => d.UserName, opts => opts.MapFrom(s => s.User.Fullname));

            CreateMap<Model.Module, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.ModuleId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.ModuleName));

            CreateMap<Model.Resource, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.ResourceId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.ResourceName));

            CreateMap<Permission, Model.Permission>();
            CreateMap<Model.Permission, Permission>()
                .ForMember(d => d.RoleName, opts => opts.MapFrom(s => s.Role.RoleName))
                .ForMember(d => d.ModuleName, opts => opts.MapFrom(s => s.Module.ModuleName))
                .ForMember(d => d.ResourceName, opts => opts.MapFrom(s => s.Resource.ResourceName));

            CreateMap<PasswordPolicy, Model.PasswordPolicy>().ReverseMap();

            CreateMap<Model.AppSetting, AppSetting>().ReverseMap();
            #endregion

            #region Common

            CreateMap<Model.SupportData, SupportData>();

            CreateMap<SupportData, Model.SupportData>();

            CreateMap<Model.SupportData, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.SupportDataId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.SupportDataCode + " - " + s.SupportDataDescription));

            CreateMap<Model.Contact, Contact>().ReverseMap();

            CreateMap<WorkFlow, Model.WorkFlow>();
            CreateMap<Model.WorkFlow, WorkFlow>()
                .ForMember(d => d.DocType, opts => opts.MapFrom(s => s.DocTypeEnum == (byte)Module.DocumentType.PurchaseOrder ? "Purchase Order" :
                                                                     s.DocTypeEnum == (byte)Module.DocumentType.ServiceOrder ? "Service Order" :
                                                                     s.DocTypeEnum == (byte)Module.DocumentType.Quotation ? "Quotation" :
                                                                     s.DocTypeEnum == (byte)Module.DocumentType.ServiceQuotation ? "Service Quotation" :
                                                                     s.DocTypeEnum == (byte)Module.DocumentType.StockAdjustment ? "Stock Adjustment" :
                                                                     s.DocTypeEnum == (byte)Module.DocumentType.StockTake ? "Stock Take" :
                                                                     s.DocTypeEnum == (byte)Module.DocumentType.ExchangeOrder ? "Exchange Order" :
                                                                     s.DocTypeEnum == (byte)Module.DocumentType.SalesServiceOrder ? "Sales Service Order" :
                                                                     s.DocTypeEnum == (byte)Module.DocumentType.GRN ? "Goods Receive Notes" :
                                                                     s.DocTypeEnum == (byte)Module.DocumentType.InternalDispatch ? "Internal Dispatch" :
                                                                     s.DocTypeEnum == (byte)Module.DocumentType.GoodsDispatchNotes ? "Goods Dispatch Notes" :
                                                                     s.DocTypeEnum == (byte)Module.DocumentType.SalesOrder ? "Sales Order" : "-"))
                .ForMember(d => d.DocStatus, opts => opts.MapFrom(s => s.DocStatusEnum == 1 ? "New" :
                                                                       s.DocStatusEnum == 2 ? "Submitted" :
                                                                       s.DocStatusEnum == 3 ? "Reversed" : "-"))
                .ForMember(d => d.Designation, opts => opts.MapFrom(s => s.Designation.DesignationName));

            CreateMap<WorkFlowLine, Model.WorkFlowLine>();
            CreateMap<Model.WorkFlowLine, WorkFlowLine>()
                .ForMember(d => d.GeneratedId, opts => opts.MapFrom(s => s.WorkFlowLineId))
                .ForMember(d => d.DesignationName, opts => opts.MapFrom(s => s.Designation.DesignationName))
                .ForMember(d => d.UserName, opts => opts.MapFrom(s => s.User.Fullname))
                .ForMember(d => d.CombinationName, opts => opts.MapFrom(s => s.CombinationEnum == 0 ? "N/A" :
                                                                       s.CombinationEnum == 1 ? "AND" :
                                                                       s.CombinationEnum == 2 ? "OR" : "-"));
            #endregion

            #region Inventory

            CreateMap<Model.Warehous, Warehouse>()
                .ForMember(d => d.AllowToDeactivate, opts => opts.MapFrom(s => !s.WarehouseProducts.Any()))
                .ForMember(d => d.TypeName, opts => opts.MapFrom(s => s.TypeEnum == (byte)Warehouse.WarehouseType.Physical ? "Physical" :
                                                                      s.TypeEnum == (byte)Warehouse.WarehouseType.Quarantine ? "Quarantine" :
                                                                      s.TypeEnum == (byte)Warehouse.WarehouseType.Virtual ? "Virtual" :
                                                                      s.TypeEnum == (byte)Warehouse.WarehouseType.WIP ? "WIP" : string.Empty))
                .ForMember(d => d.NatureName, opts => opts.MapFrom(s => s.NatureEnum == (byte)Warehouse.WarehouseNature.SemiFinishedGoods ? "Semi Finished Goods" :
                                                                      s.NatureEnum == (byte)Warehouse.WarehouseNature.SemiFinishedGoodManufacturing ? "Semi Finished Good Manufacturing" :
                                                                      s.NatureEnum == (byte)Warehouse.WarehouseNature.FinishedGoodManufacturing ? "Finished Good Manufacturing" :
                                                                      s.NatureEnum == (byte)Warehouse.WarehouseNature.FinishedGoods ? "Finished Goods" : string.Empty));
            CreateMap<Warehouse, Model.Warehous>();
            CreateMap<Model.Warehous, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.WarehouseId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.WarehouseName));

            CreateMap<Model.ProductHierarchy, ProductHierarchy>().ReverseMap();
            CreateMap<Model.ProductHierarchy, ShortList>()
               .ForMember(d => d.Id, opts => opts.MapFrom(s => s.ProductHierarchyId))
               .ForMember(d => d.Description, opts => opts.MapFrom(s => s.Description));


            CreateMap<Model.Product, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.ProductId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.ProductCode + " - " + s.ProductDescription));


            CreateMap<Model.UnitOfMeasure, UnitOfMeasure>().ReverseMap();
            CreateMap<Model.UnitOfMeasure, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.UnitOfMeasureId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.UnitOfMeasure1));
            CreateMap<Model.UnitOfMeasure, UnitOfMeasure>();


            CreateMap<Domain.Entities.Inventory.ProductUnitOfMeasure, Model.ProductUnitOfMeasure>();
            CreateMap<Model.ProductUnitOfMeasure, ProductUnitOfMeasure>()
                 .ForMember(d => d.Description, opt => opt.MapFrom(s => s.UnitOfMeasure.UnitOfMeasure1));
            CreateMap<Model.ProductUnitOfMeasure, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.UnitOfMeasure.UnitOfMeasureId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.UnitOfMeasure.UnitOfMeasure1));

            CreateMap<Product, Model.Product>()
                .ForMember(d => d.CategoryEnum, opts => opts.MapFrom(s => s.CategoryId))
                .ForMember(d => d.CreationDate, opts => opts.MapFrom(s => s.CreationDate.HasValue ? s.CreationDate : System.DateTime.Now));

            CreateMap<Model.Product, Product>()
                .ForMember(d => d.Brand, opts => opts.MapFrom(s => s.Brand.SupportDataDescription))
                .ForMember(d => d.ProductType, opts => opts.MapFrom(s => s.ProductType.SupportDataDescription))
                .ForMember(d => d.DefaultUOM, opts => opts.MapFrom(s => s.DefaultUnitOfMeasure.UnitOfMeasure1))
                .ForMember(d => d.DefaultWarehouse, opts => opts.MapFrom(s => s.DefaultWarehouse.WarehouseName))
                .ForMember(d => d.CategoryId, opts => opts.MapFrom(s => s.CategoryEnum))
                .ForMember(d => d.CategoryName, opts => opts.MapFrom(s => s.CategoryEnum == (byte)Product.Category.Consumables ? "Consumables" :
                                                                          s.CategoryEnum == (byte)Product.Category.FinishedGoods ? "Finished Goods" :
                                                                          s.CategoryEnum == (byte)Product.Category.Other ? "Other" :
                                                                          s.CategoryEnum == (byte)Product.Category.Scrap ? "Scrap" :
                                                                          s.CategoryEnum == (byte)Product.Category.SemiFinishedGoods ? "Semi Finished Goods" :
                                                                          s.CategoryEnum == (byte)Product.Category.Service ? "Service" :
                                                                          s.CategoryEnum == (byte)Product.Category.Component ? "Component" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairBoiler ? "Repair - Boiler" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairmaintenanceMixing ? "Repair & maintenance - Mixing" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairMoulds ? "Repair - Moulds" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairPressLine1 ? "Repair - Press Line 1" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairPressLine2 ? "Repair - Press Line 2" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairPressLine3 ? "Repair - Press Line 3" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairPressLine4 ? "Repair - Press Line 4" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairPress5 ? "Repair - Press 5" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairPress6 ? "Repair - Press 6" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairPress7 ? "Repair - Press 7" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairConsumables ? "Repair - Consumables" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairForklift ? "Repair - Forklift" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairLabEquipment ? "Repair - Lab Equipment" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairServices ? "Repair - Services" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairTyre ? "Repair - Tyre" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairMaintenanceBuilding ? "Repair & Maintenance - Building" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairMaintenanceOffice ? "Repair & Maintenance - Office" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairMaintenanceMotorV ? "Repair & Maintenance - Motor V" :
                                                                          s.CategoryEnum == (byte)Product.Category.Welfare ? "Welfare" :
                                                                          s.CategoryEnum == (byte)Product.Category.ConsultationFees ? "Consultation Fees" :
                                                                          s.CategoryEnum == (byte)Product.Category.TravellingLocal ? "Travelling - Local" :
                                                                          s.CategoryEnum == (byte)Product.Category.CourierCharges ? "Courier Charges" :
                                                                          s.CategoryEnum == (byte)Product.Category.TransportForkliftHiring ? "Transport (Forklift Hiring)" :
                                                                          s.CategoryEnum == (byte)Product.Category.TransportVehicleHiring ? "Transport (Vehicle Hiring)" :
                                                                          s.CategoryEnum == (byte)Product.Category.ContractLabourCharges ? "Contract Labour charges" :
                                                                          s.CategoryEnum == (byte)Product.Category.FactoryMaintenance ? "Factory Maintenance" :
                                                                          s.CategoryEnum == (byte)Product.Category.PackingMaterial ? "Packing Material" :
                                                                          s.CategoryEnum == (byte)Product.Category.EngineeringItemStock ? "Engineering Item - Stock" :
                                                                          s.CategoryEnum == (byte)Product.Category.GeneralItemsStocks ? "General Items - Stocks" :
                                                                          s.CategoryEnum == (byte)Product.Category.LubricantsOthers ? "Lubricants & Others" :
                                                                          s.CategoryEnum == (byte)Product.Category.RawMaterials ? "Raw Materials" :
                                                                          s.CategoryEnum == (byte)Product.Category.MarketingExpenses ? "Marketing Expenses" :
                                                                          s.CategoryEnum == (byte)Product.Category.ProductionConsumables ? "Production Consumables" :
                                                                          s.CategoryEnum == (byte)Product.Category.FinishedGoodsPVC ? "Finished Goods PVC" :
                                                                          s.CategoryEnum == (byte)Product.Category.FinishedGoodsAgroHorse ? "Finished Goods Agro Horse" :
                                                                          s.CategoryEnum == (byte)Product.Category.FinishedGoodsWaterTank ? "Finished Goods Water Tank" :
                                                                          s.CategoryEnum == (byte)Product.Category.FinishedGoodsNet ? "Finished Goods Net" :
                                                                          s.CategoryEnum == (byte)Product.Category.FinishedGoodsSkimCoat ? "Finished Goods Skim Coat" :
                                                                          s.CategoryEnum == (byte)Product.Category.FinishedGoodsClearHorse ? "Finished Goods Clear Horse" :
                                                                          s.CategoryEnum == (byte)Product.Category.VehicleTyres ? "Vehicle Tyres" :
                                                                          s.CategoryEnum == (byte)Product.Category.FinishedGoodsFittings ? "Finished Goods Fittings" :
                                                                          s.CategoryEnum == (byte)Product.Category.FinishedGoodsBraidedHose ? "Finished Goods Braided Hose" :
                                                                          s.CategoryEnum == (byte)Product.Category.ConveyorBelt ? "Conveyor Belt" :
                                                                          s.CategoryEnum == (byte)Product.Category.Electrical ? "Electrical" :
                                                                          s.CategoryEnum == (byte)Product.Category.ElectricalBrush ? "Electrical - Brush" :
                                                                          s.CategoryEnum == (byte)Product.Category.ElectricalBulbs ? "Electrical - Bulbs" :
                                                                          s.CategoryEnum == (byte)Product.Category.ElectricalCable ? "Electrical - Cable" :
                                                                          s.CategoryEnum == (byte)Product.Category.ElectricalContactor ? "Electrical - Contactor" :
                                                                          s.CategoryEnum == (byte)Product.Category.ElectricalFerrule ? "Electrical - Ferrule" :
                                                                          s.CategoryEnum == (byte)Product.Category.ElectricalFuse ? "Electrical - Fuse" :
                                                                          s.CategoryEnum == (byte)Product.Category.ElectricalLug ? "Electrical - Lug" :
                                                                          s.CategoryEnum == (byte)Product.Category.ElectricalPowerSupply ? "Electrical - PowerSupply" :
                                                                          s.CategoryEnum == (byte)Product.Category.ElectricalRelay ? "Electrical - Relay" :
                                                                          s.CategoryEnum == (byte)Product.Category.ElectricalSensors ? "Electrical - Sensors" :
                                                                          s.CategoryEnum == (byte)Product.Category.ElectricalSleave ? "Electrical - Sleave" :
                                                                          s.CategoryEnum == (byte)Product.Category.ElectricalSwitches ? "Electrical - Switches" :
                                                                          s.CategoryEnum == (byte)Product.Category.ElectronicComputerParts ? "Electronic - Computer Parts" :
                                                                          s.CategoryEnum == (byte)Product.Category.ElectronicPlc ? "Electronic - Plc" :
                                                                          s.CategoryEnum == (byte)Product.Category.Hydraulic ? "Hydraulic" :
                                                                          s.CategoryEnum == (byte)Product.Category.HydraulicNipel ? "Hydraulic - Nipel" :
                                                                          s.CategoryEnum == (byte)Product.Category.HydraulicSeal ? "Hydraulic - Seal" :
                                                                          s.CategoryEnum == (byte)Product.Category.HydraulicValve ? "Hydraulic - Valve" :
                                                                          s.CategoryEnum == (byte)Product.Category.Lubricants ? "Lubricants" :
                                                                          s.CategoryEnum == (byte)Product.Category.LubricantsRubberLogs ? "Lubricants - Rubber Logs" :
                                                                          s.CategoryEnum == (byte)Product.Category.MechanicalBearing ? "Mechanical - Bearing" :
                                                                          s.CategoryEnum == (byte)Product.Category.MechanicalGI ? "Mechanical - GI" :
                                                                          s.CategoryEnum == (byte)Product.Category.MechanicalPVC ? "Mechanical - PVC" :
                                                                          s.CategoryEnum == (byte)Product.Category.MechanicalSteam ? "Mechanical - Steam" :
                                                                          s.CategoryEnum == (byte)Product.Category.MechanicalWelded ? "Mechanical - Welded" :
                                                                          s.CategoryEnum == (byte)Product.Category.NutAndBolt ? "Nut & Bolt" :
                                                                          s.CategoryEnum == (byte)Product.Category.Pneumatic ? "Pneumatic" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairPressLine5 ? "Repair - Press Line 5" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairPressLine6 ? "Repair - Press Line 6" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairPressLine7 ? "Repair - Press Line 7" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairMixingDept ? "Repair - Mixing Dept" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairOfficeEquipment ? "Repair - Office Equipment" :
                                                                          s.CategoryEnum == (byte)Product.Category.Stationery ? "Stationery" :
                                                                          s.CategoryEnum == (byte)Product.Category.Travelling ? "Travelling" :
                                                                          s.CategoryEnum == (byte)Product.Category.VehicleRepair ? "Vehicle Repair" :
                                                                          s.CategoryEnum == (byte)Product.Category.Building ? "Building" :
                                                                          s.CategoryEnum == (byte)Product.Category.Furniture ? "Furniture" :
                                                                          s.CategoryEnum == (byte)Product.Category.OfficeEquipment ? "Office Equipment" :
                                                                          s.CategoryEnum == (byte)Product.Category.Computer ? "Computer" :
                                                                          s.CategoryEnum == (byte)Product.Category.MotorVehicle ? "Motor Vehicle" :
                                                                          s.CategoryEnum == (byte)Product.Category.WarehouseBuilding ? "Warehouse Building" :
                                                                          s.CategoryEnum == (byte)Product.Category.PlantMachinery ? "Plant & Machinery" :
                                                                          s.CategoryEnum == (byte)Product.Category.ToolsEquipment ? "Tools & Equipment" :
                                                                          s.CategoryEnum == (byte)Product.Category.OtherFactoryMaintenance ? "Other-Factory Maintenance" :
                                                                          s.CategoryEnum == (byte)Product.Category.OtherMachineryMaintenance ? "Other-Machinery Maintenance" :
                                                                          s.CategoryEnum == (byte)Product.Category.OtherVehicleMaintenance ? "Other-Vehicle Maintenance" :
                                                                          s.CategoryEnum == (byte)Product.Category.OtherOfficeComputerMaintenance ? "Other-Office/Computer Maintenance" :
                                                                          s.CategoryEnum == (byte)Product.Category.EngineeringConsumables ? "Engineering Consumables" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairExtruderMachine1 ? "Repair - Extruder Machine-1" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairExtruderMachine2 ? "Repair - Extruder Machine-2" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairExtruderMachine3 ? "Repair - Extruder Machine-3" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairExtruderMachine4 ? "Repair - Extruder Machine-4" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairExtruderMachine5 ? "Repair - Extruder Machine-5" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairExtruderMachine6 ? "Repair - Extruder Machine-6" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairExtruderMachine7 ? "Repair - Extruder Machine-7" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairExtruderMachine8 ? "Repair - Extruder Machine-8" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairExtruderMachine9 ? "Repair - Extruder Machine-9" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairExtruderMachine10 ? "Repair - Extruder Machine-10" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairExtruderMachine11 ? "Repair - Extruder Machine-11" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairExtruderMachine12 ? "Repair - Extruder Machine-12" :
                                                                          s.CategoryEnum == (byte)Product.Category.PrintingStationary ? "Printing and Stationary (Non-Inventory)" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairMaintananceServiceMotorVehicle ? "Repair, Maintanance and Service-Motor Vehicle (Non-Inventory)" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairMaintananceServiceMachinary ? "Repair, Maintanance and Service-Machinary (Non-Inventory)" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairMaintananceBuilding ? "Repair and Maintanance-Building (Non-Inventory)" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairMaintananceOffice ? "Repair and Maintanance-Office (Non-Inventory)" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairMaintananceElectrical ? "Repair and Maintanance-Electrical (Non-Inventory)" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairMaintananceOther ? "Repair and Maintanance-Other (Non-Inventory)" :
                                                                          s.CategoryEnum == (byte)Product.Category.PackingMaterials ? "Packing Materials (Non-Inventory)" :
                                                                          s.CategoryEnum == (byte)Product.Category.FuelLubOilMotorVehicle ? "Fuel & Lub Oil- Motor Vehicle (Non-Inventory)" :
                                                                          s.CategoryEnum == (byte)Product.Category.OtherConsumableItems ? "Other Consumable Items  (Non-Inventory)" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairExtruderMachine1_NonInventory ? "Repair - Extruder Machine-1  (Non-Inventory)" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairExtruderMachine2_NonInventory ? "Repair - Extruder Machine-2  (Non-Inventory)" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairExtruderMachine3_NonInventory ? "Repair - Extruder Machine-3  (Non-Inventory)" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairExtruderMachine4_NonInventory ? "Repair - Extruder Machine-4  (Non-Inventory)" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairExtruderMachine5_NonInventory ? "Repair - Extruder Machine-5  (Non-Inventory)" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairExtruderMachine6_NonInventory ? "Repair - Extruder Machine-6  (Non-Inventory)" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairExtruderMachine7_NonInventory ? "Repair - Extruder Machine-7  (Non-Inventory)" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairExtruderMachine8_NonInventory ? "Repair - Extruder Machine-8  (Non-Inventory)" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairExtruderMachine9_NonInventory ? "Repair - Extruder Machine-9  (Non-Inventory)" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairExtruderMachine10_NonInventory ? "Repair - Extruder Machine-10 (Non-Inventory)" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairExtruderMachine11_NonInventory ? "Repair - Extruder Machine-11 (Non-Inventory)" :
                                                                          s.CategoryEnum == (byte)Product.Category.RepairExtruderMachine12_NonInventory ? "Repair - Extruder Machine-12 (Non-Inventory)" :
                                                                          s.CategoryEnum == (byte)Product.Category.FuelLubOilGenerator ? "Fuel & Lub Oil- Generator (Non-Inventory)" :
                                                                          s.CategoryEnum == (byte)Product.Category.Wellfare_NonInventory ? "Welfare (Non-Inventory)" :
                                                                          s.CategoryEnum == (byte)Product.Category.FinishedGoods_Compounds ? "Finished Goods - Compounds" :
                                                                          s.CategoryEnum == (byte)Product.Category.FactoryMaintenance_Inventory ? "Factory Maintenance - Inventory" :
                                                                          s.CategoryEnum == (byte)Product.Category.LabEquipment ? "Lab Equipment (Asset)" :
                                                                          s.CategoryEnum == (byte)Product.Category.LabExpenses_Inventory ? "LabExpenses (Inventory)":
                                                                          s.CategoryEnum == (byte)Product.Category.LabExpenses_NonInventory ? "LabExpenses (NonInventory)" :
                                                                          s.CategoryEnum == (byte)Product.Category.FinishedGoodsSolventCement ? "Finished Goods Solvent Cement" :
                                                                          s.CategoryEnum == (byte)Product.Category.SolvantFillingMachine ? "Solvant Filling Machine" :
                                                                          s.CategoryEnum == (byte)Product.Category.PVCThreadCuttingMachine ? "PVC Thread Cutting Machine" :
                                                                          s.CategoryEnum == (byte)Product.Category.Voucher ? "Voucher" : string.Empty))
                .ForMember(d => d.CostingMethodName, opts => opts.MapFrom(s => s.CostingMethodEnum == (byte)Product.CostingMethod.FIFO ? "FIFO" :
                                                                               s.CostingMethodEnum == (byte)Product.CostingMethod.LIFO ? "LIFO" :
                                                                               s.CostingMethodEnum == (byte)Product.CostingMethod.WeightedAverage ? "Weighted Average" : string.Empty))
                .ForMember(d => d.MovementMethodName, opts => opts.MapFrom(s => s.MovementMethodEnum == (byte)Product.MovementMethod.FEFO ? "FEFO" :
                                                                                s.MovementMethodEnum == (byte)Product.MovementMethod.LIFO ? "LIFO" :
                                                                                s.MovementMethodEnum == (byte)Product.MovementMethod.FIFO ? "FIFO" :
                                                                                s.MovementMethodEnum == (byte)Product.MovementMethod.Specific ? "Specific" : string.Empty))
                .ForMember(d => d.StockManagementMethodName, opts => opts.MapFrom(s => s.StockManagementMethodEnum == (byte)Product.StockManagementMethod.General ? "General" :
                                                                                       s.StockManagementMethodEnum == (byte)Product.StockManagementMethod.Lot ? "Lot" : string.Empty))
                .ForMember(d => d.SerialBatchCheckName, opts => opts.MapFrom(s => s.SerialBatchCheckEnum == (byte)Product.SerialBatchCheck.DispatchOnly ? "Dispatch Only" :
                                                                                  s.SerialBatchCheckEnum == (byte)Product.SerialBatchCheck.ReceiptAndDispatch ? "Receipt And Dispatch" : string.Empty))
                .ForMember(d => d.ProductNature, opts => opts.MapFrom(s => s.NatureEnum == (byte)Product.Nature.Batch ? "Batch" :
                                                                           s.NatureEnum == (byte)Product.Nature.General ? "General" :
                                                                           s.NatureEnum == (byte)Product.Nature.Serial ? "Serial" : string.Empty));

            CreateMap<ProductPackingMethod, Model.ProductPackingMethod>();
            CreateMap<Model.ProductPackingMethod, ProductPackingMethod>()
                .ForMember(d => d.PackingMethodName, opts => opts.MapFrom(s => s.ShipmentPackingMethod.SupportDataDescription));

            CreateMap<SupplierProduct, Model.SupplierProduct>()
                .ForMember(d => d.CreationDate, opts => opts.MapFrom(s => System.DateTime.Now))
                .ReverseMap();

            CreateMap<Model.GoodsReceiveNote, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.GoodsReceiveNoteId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.DocNumber));

            CreateMap<Model.GoodsReceiveNote, GoodsReceiveNote>()
                .ForMember(d => d.SupplierName, opts => opts.MapFrom(s => s.Supplier.SupplierName))
                .ForMember(d => d.CustomerName, opts => opts.MapFrom(s => s.Customer.CustomerName))
                .ForMember(d => d.SupplementaryManufacturerName, opts => opts.MapFrom(s => s.SupplementaryManufacturer.SupplementaryManufacturerDescription));
            CreateMap<GoodsReceiveNote, Model.GoodsReceiveNote>();

            CreateMap<Model.GoodsReceiveNoteLine, GoodsReceiveNoteLine>()
                .ForMember(d => d.GeneratedId, opts => opts.MapFrom(s => s.GoodsReceiveNoteLineId))
                .ForMember(d => d.ProductCode, opts => opts.MapFrom(s => s.Product.ProductCode))
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
                .ForMember(d => d.ProductNatureEnum, opts => opts.MapFrom(s => s.Product.NatureEnum))
                .ForMember(d => d.BaseUnitOfMeasureName, opts => opts.MapFrom(s => s.BaseUnitOfMeasure.UnitOfMeasure1))
                .ForMember(d => d.DocUnitOfMeasureName, opts => opts.MapFrom(s => s.DocUnitOfMeasure.UnitOfMeasure1))
                .ForMember(d => d.TaxGroupName, opts => opts.MapFrom(s => s.TaxGroup.TaxGroupName));
            CreateMap<GoodsReceiveNoteLine, Model.GoodsReceiveNoteLine>();

            CreateMap<Model.InternalOrder, InternalOrder>()
                .ForMember(d => d.EmployeeName, opts => opts.MapFrom(s => s.Employee.FullName))
                .ForMember(d => d.DepartmentName, opts => opts.MapFrom(s => s.Department.DepartmentName));
            CreateMap<InternalOrder, Model.InternalOrder>();

            CreateMap<Model.InternalOrderLine, InternalOrderLine>()
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
                .ForMember(d => d.WarehouseName, opts => opts.MapFrom(s => s.Warehouse.WarehouseName))
                .ForMember(d => d.BaseUnitOfMeasureName, opts => opts.MapFrom(s => s.BaseUnitOfMeasure.UnitOfMeasure1))
                .ForMember(d => d.DocUnitOfMeasureName, opts => opts.MapFrom(s => s.DocUnitOfMeasure.UnitOfMeasure1))
                .ForMember(d => d.BillOfMaterialName, opts => opts.MapFrom(s => $"{s.BillOfMaterial.Bomcode} - {s.BillOfMaterial.Bomdescription}"));
            CreateMap<InternalOrderLine, Model.InternalOrderLine>();

            CreateMap<Model.InternalReturn, InternalReturn>()
                .ForMember(d => d.EmployeeName, opts => opts.MapFrom(s => s.Employee.FullName))
                .ForMember(d => d.DepartmentName, opts => opts.MapFrom(s => s.Department.DepartmentName));
            CreateMap<InternalReturn, Model.InternalReturn>();

            CreateMap<Model.InternalReturnLine, InternalReturnLine>()
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
                .ForMember(d => d.WarehouseName, opts => opts.MapFrom(s => s.Warehouse.WarehouseName))
                .ForMember(d => d.BaseUnitOfMeasureName, opts => opts.MapFrom(s => s.BaseUnitOfMeasure.UnitOfMeasure1))
                .ForMember(d => d.DocUnitOfMeasureName, opts => opts.MapFrom(s => s.DocUnitOfMeasure.UnitOfMeasure1));
            CreateMap<InternalReturnLine, Model.InternalReturnLine>();

            CreateMap<Model.GoodsReceiveNoteLineDetail, GoodsReceiveNoteLineDetail>()
                .ForMember(d => d.WarehouseName, opts => opts.MapFrom(s => s.Warehouse.WarehouseName));
            CreateMap<GoodsReceiveNoteLineDetail, Model.GoodsReceiveNoteLineDetail>();

            CreateMap<Model.ShipmentQualityControl, ShipmentQualityControl>()
                .ForMember(d => d.SupplierCode, opts => opts.MapFrom(s => s.Supplier.SupplierCode))
                .ForMember(d => d.SupplierName, opts => opts.MapFrom(s => s.Supplier.SupplierName))
                .ForMember(d => d.CustomerName, opts => opts.MapFrom(s => s.Customer.CustomerName));
            CreateMap<ShipmentQualityControl, Model.ShipmentQualityControl>();

            CreateMap<Model.ShipmentQualityControlLine, ShipmentQualityControlLine>()
                .ForMember(d => d.ProductCode, opts => opts.MapFrom(s => s.Product.ProductCode))
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
                .ForMember(d => d.BaseUnitOfMeasureName, opts => opts.MapFrom(s => s.BaseUnitOfMeasure.UnitOfMeasure1))
                .ForMember(d => d.DocUnitOfMeasureName, opts => opts.MapFrom(s => s.DocUnitOfMeasure.UnitOfMeasure1))
                .ForMember(d => d.RejectReasonName, opts => opts.MapFrom(s => s.RejectReason.SupportDataDescription));

            CreateMap<ShipmentQualityControlLine, Model.ShipmentQualityControlLine>();

            CreateMap<Model.ShipmentQualityControlReturn, ShipmentQualityControlReturn>()
                .ForMember(d => d.SupplierCode, opts => opts.MapFrom(s => s.Supplier.SupplierCode))
                .ForMember(d => d.SupplierName, opts => opts.MapFrom(s => s.Supplier.SupplierName))
                .ForMember(d => d.DeliveryAddress, opts => opts.MapFrom(s => s.Supplier.ShippingAddress))
                .ForMember(d => d.SupplierAddress, opts => opts.MapFrom(s => s.Supplier.BillingAddress))
                .ForMember(d => d.CustomerName, opts => opts.MapFrom(s => s.Customer.CustomerName));

            CreateMap<Model.ShipmentQualityControlReturnLine, ShipmentQualityControlReturnLine>()
                .ForMember(d => d.ProductCode, opts => opts.MapFrom(s => s.Product.ProductCode))
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
                .ForMember(d => d.BaseUnitOfMeasureName, opts => opts.MapFrom(s => s.BaseUnitOfMeasure.UnitOfMeasure1))
                .ForMember(d => d.DocUnitOfMeasureName, opts => opts.MapFrom(s => s.DocUnitOfMeasure.UnitOfMeasure1));

            CreateMap<ShipmentQualityControlReturnLine, Model.ShipmentQualityControlReturnLine>();

            CreateMap<Model.WarehouseProduct, WarehouseProduct>()
               .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
               .ForMember(d => d.WarehouseName, opts => opts.MapFrom(s => s.Warehouse.WarehouseName))
               .ForMember(d => d.UnitOfMeasure1, opts => opts.MapFrom(s => s.UnitOfMeasure.UnitOfMeasure1))
               .ForMember(d => d.ProductCode, opts => opts.MapFrom(s => s.Product.ProductCode))
               .ForMember(d => d.NatureEnum, opts => opts.MapFrom(s => s.Product.NatureEnum))
               .ForMember(d => d.ProductBrand, opts => opts.MapFrom(s => s.Product.Brand.SupportDataDescription))
               .ForMember(d => d.ProductBrandId, opts => opts.MapFrom(s => s.Product.BrandId));

            CreateMap<WarehouseProduct, Model.WarehouseProduct>();

            CreateMap<Model.IWarehouseProduct, IWarehouseProduct>();

            CreateMap<Model.StockTransfer, StockTransfer>().ReverseMap();
            CreateMap<Model.StockTransferLine, StockTransferLine>()
                .ForMember(d => d.ProductCode, opts => opts.MapFrom(s => s.Product.ProductCode))
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
                .ForMember(d => d.UnitOfMeasureName, opts => opts.MapFrom(s => s.BaseUnitOfMeasure.UnitOfMeasure1));

            CreateMap<Model.ConsignmentStockTransfer, ConsignmentStockTransfer>().ReverseMap();
            CreateMap<Model.ConsignmentStockTransferLine, ConsignmentStockTransferLine>()
                .ForMember(d => d.ProductCode, opts => opts.MapFrom(s => s.Product.ProductCode))
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
                .ForMember(d => d.UnitOfMeasureName, opts => opts.MapFrom(s => s.BaseUnitOfMeasure.UnitOfMeasure1));

            CreateMap<Model.HoreturnStockTransfer, HOReturnStockTransfer>().ReverseMap();
            CreateMap<Model.HoreturnStockTransferLine, HOReturnStockTransferLine>()
                .ForMember(d => d.ProductCode, opts => opts.MapFrom(s => s.Product.ProductCode))
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
                .ForMember(d => d.UnitOfMeasureName, opts => opts.MapFrom(s => s.BaseUnitOfMeasure.UnitOfMeasure1));

            CreateMap<Model.StockTransferReceipt, StockTransferReceipt>().ReverseMap();
            CreateMap<Model.StockTransferReceiptLine, StockTransferReceiptLine>()
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
                .ForMember(d => d.BaseUnitOfMeasureName, opts => opts.MapFrom(s => s.BaseUnitOfMeasure.UnitOfMeasure1));
            CreateMap<Model.StockTransfer, Model.StockTransferReceipt>();
            CreateMap<Model.StockTransferLine, Model.StockTransferReceiptLine>()
                .ForMember(d => d.UnitCost, opts => opts.MapFrom(s => s.UnitCost ?? 0));

            CreateMap<Model.StockTakeLine, StockTakeLine>();

            CreateMap<Model.StockTake, StockTake>().ReverseMap();

            CreateMap<Model.RawMaterialPlanning, RawMaterialPlanning>().ReverseMap();

            CreateMap<Model.Product, RawMaterialPlanning>()
                .ForMember(d => d.ProductCode, opts => opts.MapFrom(s => s.ProductCode))
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.ProductDescription));


            CreateMap<Model.TyreSpecification, TyreSpecification>()
                .ForMember(d => d.ProductCode, opts => opts.MapFrom(s => s.Product.ProductCode))
                .ForMember(d => d.ProductDescription, opts => opts.MapFrom(s => s.Product.ProductDescription));

            CreateMap<TyreSpecification, Model.TyreSpecification>();

            CreateMap<Model.MaterialRequisitionNote, MaterialRequisitionNote>();
            CreateMap<MaterialRequisitionNote, Model.MaterialRequisitionNote>();

            CreateMap<Model.MaterialRequisitionNoteLine, MaterialRequisitionNoteLine>()
               .ForMember(d => d.GeneratedId, opts => opts.MapFrom(s => s.MaterialRequisitionNoteLineId))
               .ForMember(d => d.ProductCode, opts => opts.MapFrom(s => s.Product.ProductCode))
               .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
               .ForMember(d => d.BaseUnitOfMeasureName, opts => opts.MapFrom(s => s.BaseUnitOfMeasure.UnitOfMeasure1))
               .ForMember(d => d.DocUnitOfMeasureName, opts => opts.MapFrom(s => s.DocUnitOfMeasure.UnitOfMeasure1))
               .ForMember(d => d.DeliveryWarehouseName, opts => opts.MapFrom(s => s.DeliveryWarehouse.WarehouseName));
            CreateMap<MaterialRequisitionNoteLine, Model.MaterialRequisitionNoteLine>();

            CreateMap<Model.MaterialRequisitionNote, ShortList>()
               .ForMember(d => d.Id, opts => opts.MapFrom(s => s.MaterialRequisitionNoteId))
               .ForMember(d => d.Description, opts => opts.MapFrom(s => s.DocNumber));

            CreateMap<Model.SalesInvoice, Model.GoodsDispatchNote>()
               .ForMember(d => d.RefDocNumber, opts => opts.MapFrom(s => s.DocNumber))
               .ForMember(d => d.RefTypeEnum, opts => opts.MapFrom(s => s.TypeEnum))
               .ForMember(d => d.RefDocTypeEnum, opts => opts.MapFrom(s => (byte)Module.DocumentType.SalesInvoice))
               .ForMember(d => d.CustomerReference, opts => opts.MapFrom(s => s.CustomerReferenceNo));
            CreateMap<Model.SalesInvoiceLine, Model.GoodsDispatchNoteLine>()
                .ForMember(d => d.BaseUnitOfMeasureId, opts => opts.MapFrom(s => s.Product.DefaultUnitOfMeasureId))
                .ForMember(d => d.WarehouseId, opts => opts.MapFrom(s => s.DispatchWarehouseId));

            CreateMap<Model.SalesOrder, Model.GoodsDispatchNote>()
                .ForMember(d => d.RefDocNumber, opts => opts.MapFrom(s => s.DocNumber))
                 .ForMember(d => d.RefTypeEnum, opts => opts.MapFrom(s => s.TypeEnum))
                .ForMember(d => d.RefDocTypeEnum, opts => opts.MapFrom(s => (byte)Module.DocumentType.SalesOrder));
            CreateMap<Model.SalesOrderLine, Model.GoodsDispatchNoteLine>();

            CreateMap<Model.PurchaseReturn, Model.GoodsDispatchNote>()
                .ForMember(d => d.RefDocNumber, opts => opts.MapFrom(s => s.DocNumber))
                .ForMember(d => d.RefDocTypeEnum, opts => opts.MapFrom(s => (byte)Module.DocumentType.PurchaseReturn))
                .ForMember(d => d.GrossValueTotal, opts => opts.MapFrom(s => s.GrossValue));
            CreateMap<Model.PurchaseReturnLine, Model.GoodsDispatchNoteLine>();

            CreateMap<Model.LoanOrder, Model.GoodsDispatchNote>()
                .ForMember(d => d.RefDocNumber, opts => opts.MapFrom(s => s.DocNumber))
                .ForMember(d => d.RefDocTypeEnum, opts => opts.MapFrom(s => (byte)Module.DocumentType.OutboundLoanRequest))
                .ForMember(d => d.SupplierId, opts => opts.MapFrom(s => s.SupplementaryManufacturerId));
            CreateMap<Model.LoanOrderLine, Model.GoodsDispatchNoteLine>();

            CreateMap<Model.SubContractOrder, Model.GoodsDispatchNote>()
                .ForMember(d => d.RefDocNumber, opts => opts.MapFrom(s => s.DocNumber))
                .ForMember(d => d.RefDocTypeEnum, opts => opts.MapFrom(s => (byte)Module.DocumentType.OutboundSubContractOrder));
            CreateMap<Model.SubContractOrderLine, Model.GoodsDispatchNoteLine>();

            CreateMap<Model.ExchangeOrder, Model.GoodsDispatchNote>()
                .ForMember(d => d.RefDocNumber, opts => opts.MapFrom(s => s.DocNumber))
                .ForMember(d => d.RefDocTypeEnum, opts => opts.MapFrom(s => (byte)Module.DocumentType.ExchangeOrder));
            CreateMap<Model.ExchangeOrderLine, Model.GoodsDispatchNoteLine>();

            CreateMap<Model.ShipmentQualityControl, Model.GoodsDispatchNote>()
                .ForMember(d => d.RefDocNumber, opts => opts.MapFrom(s => s.DocNumber))
                .ForMember(d => d.RefDocTypeEnum, opts => opts.MapFrom(s => (byte)Module.DocumentType.ShipmentQC))
                .ForMember(d => d.CurrencyId, opts => opts.MapFrom(s => s.GoodsReceiveNote.CurrencyId))
                .ForMember(d => d.LoanOrderId, opts => opts.MapFrom(s => s.GoodsReceiveNote.LoanOrderId))
                .ForMember(d => d.ExchangeRate, opts => opts.MapFrom(s => s.GoodsReceiveNote.ExchangeRate));
            CreateMap<Model.ShipmentQualityControlLine, Model.GoodsDispatchNoteLine>()
                .ForMember(d => d.Quantity, opts => opts.MapFrom(s => s.Quantity ?? 0 - s.RejectedQuantity ?? 0));

            CreateMap<Model.GoodsDispatchNote, GoodsDispatchNote>()
                .ForMember(d => d.CurrencyName, opts => opts.MapFrom(s => s.Currency.CurrencyName))
                .ForMember(d => d.CustomerName, opts => opts.MapFrom(s => s.Customer.CustomerName))
                 .ForMember(d => d.SalesInvoiceId, opts => opts.MapFrom(s => s.SalesInvoice.SalesInvoiceId))
                 .ForMember(d => d.SalesInvoiceDepartmentId, opts => opts.MapFrom(s => s.SalesInvoice.DepartmentId))
                .ForMember(d => d.PaymentTermName, opts => opts.MapFrom(s => s.PaymentTerm.SupportDataDescription))
                .ForMember(d => d.ShipmentPackingMethodName, opts => opts.MapFrom(s => s.ShipmentPackingMethod.SupportDataDescription))
                .ForMember(d => d.ShippingTermName, opts => opts.MapFrom(s => s.ShippingTermId.HasValue ? ((Supplier.ShippingTerm)s.ShippingTermId).ToString() : string.Empty))
                .ForMember(d => d.SupplierName, opts => opts.MapFrom(s => s.Supplier.SupplierName))
                .ForMember(d => d.TaxGroupName, opts => opts.MapFrom(s => s.TaxGroup.TaxGroupName))
                .ForMember(d => d.SupplementaryManufacturerName, opts => opts.MapFrom(s => s.LoanOrder.SupplementaryManufacturer.SupplementaryManufacturerDescription))
                .ForMember(d => d.StatusName, opts => opts.MapFrom(s => s.StatusEnum == (byte)GoodsDispatchNote.Status.Cancelled ? "Cancelled" :
                                                                        s.StatusEnum == (byte)GoodsDispatchNote.Status.ConvertToGRN ? "Converted to GRN" :
                                                                        s.StatusEnum == (byte)GoodsDispatchNote.Status.ConvertToInvoice ? "Converted to Invoice" :
                                                                        s.StatusEnum == (byte)GoodsDispatchNote.Status.New ? "New" :
                                                                        s.StatusEnum == (byte)GoodsDispatchNote.Status.Reversed ? "Reversed" :
                                                                        s.StatusEnum == (byte)GoodsDispatchNote.Status.Submitted ? "Submitted" : string.Empty));
            CreateMap<GoodsDispatchNote, Model.GoodsDispatchNote>();
            CreateMap<Model.GoodsDispatchNote, CalculatedValues>();

            CreateMap<Model.GoodsDispatchNoteLine, GoodsDispatchNoteLine>()
                .ForMember(d => d.BaseUnitOfMeasureName, opts => opts.MapFrom(s => s.BaseUnitOfMeasure.UnitOfMeasure1))
                .ForMember(d => d.DocUnitOfMeasureName, opts => opts.MapFrom(s => s.DocUnitOfMeasure.UnitOfMeasure1))
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
                 .ForMember(d => d.ProductNatureEnum, opts => opts.MapFrom(s => s.Product.NatureEnum))
                .ForMember(d => d.TaxGroupName, opts => opts.MapFrom(s => s.TaxGroup.TaxGroupName));

            CreateMap<GoodsDispatchNoteLineDetail, Model.GoodsDispatchNoteLineDetail>();
            CreateMap<Model.GoodsDispatchNoteLineDetail, GoodsDispatchNoteLineDetail>()
                 .ForMember(d => d.WarehouseName, opts => opts.MapFrom(s => s.Warehouse.WarehouseName));

            CreateMap<Model.StockTransfer, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.StockTransferId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.DocNumber));

            CreateMap<Model.ConsignmentStockTransfer, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.ConsignmentStockTransferId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.DocNumber));

            CreateMap<Model.HoreturnStockTransfer, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.HoreturnStockTransferId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.DocNumber));

            CreateMap<Model.StockAdjustment, StockAdjustment>()
                .ForMember(d => d.WarehouseName, opts => opts.MapFrom(s => s.Warehouse.WarehouseName));
            CreateMap<StockAdjustment, Model.StockAdjustment>();

            CreateMap<Model.StockAdjustmentLine, StockAdjustmentLine>()
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
                .ForMember(d => d.natureNumber, opts => opts.MapFrom(s => s.SerialNumber.Length > 0 ? s.SerialNumber : s.BatchNumber))
                .ForMember(d => d.UnitOfMeasureName, opts => opts.MapFrom(s => s.UnitOfMeasure.UnitOfMeasure1));
            CreateMap<StockAdjustmentLine, Model.StockAdjustmentLine>();
            CreateMap<GoodsDispatchNoteLine, Model.GoodsDispatchNoteLine>();

            CreateMap<Model.MaterialRequisitionNote, Model.InternalDispatch>()
                .ForMember(d => d.DocDate, opts => opts.MapFrom(s => System.DateTime.Now))
                .ForMember(d => d.RequestedDate, opts => opts.MapFrom(s => s.DocDate))
                .ForMember(d => d.RefDocNumber, opts => opts.MapFrom(s => s.DocNumber))
                .ForMember(d => d.DeliveryWarehouseId, opts => opts.MapFrom(s => s.DeliveryWarehouseId));

            CreateMap<Model.MaterialRequisitionNoteLine, Model.InternalDispatchLine>()
                .ForMember(d => d.DeliveryWarehouseId, opts => opts.MapFrom(s => s.DeliveryWarehouseId))
                .ForMember(d => d.RequestedQuantity, opts => opts.MapFrom(s => s.Quantity))
                .ForMember(d => d.Quantity, opts => opts.MapFrom(s => 0))
                .ForMember(d => d.CreatedUserId, opts => opts.MapFrom(s => s.MaterialRequisitionNote.ModifiedUserId))
                .ForMember(d => d.ModifiedUserId, opts => opts.MapFrom(s => s.MaterialRequisitionNote.ModifiedUserId))
                .ForMember(d => d.CreationDate, opts => opts.MapFrom(s => System.DateTime.Now));

            CreateMap<Model.InternalDispatch, InternalDispatch>()
                .ForMember(d => d.DeliveryWarehouseName, opts => opts.MapFrom(s => s.DeliveryWarehouse.WarehouseName))
                .ForMember(d => d.DepartmentName, opts => opts.MapFrom(s => s.Department.DepartmentName))
                .ForMember(d => d.ReasonName, opts => opts.MapFrom(s => s.RequestReason.SupportDataDescription))
                .ForMember(d => d.EmployeeName, opts => opts.MapFrom(s => s.Employee.NameWithInitials))
                .ForMember(d => d.StatusName, opts => opts.MapFrom(s => s.StatusEnum == (byte)InternalDispatch.Status.New ? "New" :
                                                                        s.StatusEnum == (byte)InternalDispatch.Status.Submitted ? "Submitted" :
                                                                        s.StatusEnum == (byte)InternalDispatch.Status.Cancelled ? "Cancelled" : string.Empty));
            CreateMap<InternalDispatch, Model.InternalDispatch>();

            CreateMap<Model.InternalDispatchLine, InternalDispatchLine>()
                .ForMember(d => d.DeliveryWarehouseName, opts => opts.MapFrom(s => s.DeliveryWarehouse.WarehouseName))
                .ForMember(d => d.DestinationWarehouseName, opts => opts.MapFrom(s => s.DestinationWarehouse.WarehouseName))
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
                .ForMember(d => d.ProductCode, opts => opts.MapFrom(s => s.Product.ProductCode))
                .ForMember(d => d.BaseUnitOfMeasureName, opts => opts.MapFrom(s => s.BaseUnitOfMeasure.UnitOfMeasure1))
                .ForMember(d => d.DocUnitOfMeasureName, opts => opts.MapFrom(s => s.DocUnitOfMeasure.UnitOfMeasure1))
                .ForMember(d => d.ProductNatureEnum, opts => opts.MapFrom(s => s.Product.NatureEnum));
            CreateMap<InternalDispatchLine, Model.InternalDispatchLine>();

            CreateMap<InternalDispatchLineDetail, Model.InternalDispatchLineDetail>().ReverseMap();

            CreateMap<StockAllocation, Model.StockAllocation>();
            CreateMap<Model.InternalDispatch, InternalDispatchSummary>()
                 .ForMember(d => d.Id, opts => opts.MapFrom(s => s.InternalDispatchId));

            CreateMap<Model.Qcparameter, Qcparameter>().ReverseMap();

            CreateMap<Model.Qcparameter, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.ParameterId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.ParameterDescription));

            CreateMap<Model.QcparameterMapping, QcparameterMapping>()
                .ForMember(d => d.ProductCode, opts => opts.MapFrom(s => s.Product.ProductCode))
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
                .ForMember(d => d.ParameterDescription, opts => opts.MapFrom(s => s.Parameter.ParameterDescription))
                .ForMember(d => d.UnitOfMeasure, opts => opts.MapFrom(s => s.Parameter.UnitOfMeasure));


            CreateMap<QcparameterMapping, Model.QcparameterMapping>();

            CreateMap<Model.QcparameterMapping, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.ParameterId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.Parameter.ParameterDescription));

            CreateMap<Model.WarehousePallet, WarehousePallet>();

            CreateMap<ProductLicenceRegistration, Model.ProductLicenceRegistration>();
            CreateMap<Model.ProductLicenceRegistration, ProductLicenceRegistration>()
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription));

            CreateMap<Model.SemiFinishedGoodsQcscanning, SemiFinishedGoodsQCScanning>()
                .ForMember(d => d.ProductCode, opts => opts.MapFrom(s => s.Product.ProductCode))
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
                .ForMember(d => d.QcengineerName, opts => opts.MapFrom(s => s.QcengineerUser.DisplayName))
                .ForMember(d => d.WarehouseName, opts => opts.MapFrom(s => s.Warehouse.WarehouseName));

            CreateMap<SemiFinishedGoodsQCScanning, Model.SemiFinishedGoodsQcscanning>();

            CreateMap<Model.SemiFinishedGoodsQcscanningLine, SemiFinishedGoodsQCScanningLine>()
                .ForMember(d => d.GeneratedId, opts => opts.MapFrom(s => s.SemiFinishedGoodsQcscanningLineId))
                .ForMember(d => d.ParameterName, opts => opts.MapFrom(s => s.Parameter.ParameterDescription))
                .ForMember(d => d.UnitOfMesureName, opts => opts.MapFrom(s => s.Parameter.UnitOfMeasure));

            CreateMap<SemiFinishedGoodsQCScanningLine, Model.SemiFinishedGoodsQcscanningLine>();

            CreateMap<BundleProduct, Model.BundleProduct>()
                .ForMember(d => d.CreatedUserId, opts => opts.MapFrom(s => s.ModifiedUserId))
                .ForMember(d => d.CreationDate, opts => opts.MapFrom(s => DateTime.Now));

            CreateMap<Model.BundleProduct, BundleProduct>()
                .ForMember(d => d.DocUnitOfMeasureName, opts => opts.MapFrom(s => s.DocUnitOfMeasure.UnitOfMeasure1))
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
                .ForMember(d => d.WarehouseName, opts => opts.MapFrom(s => s.Warehouse.WarehouseName))
                .ForMember(d => d.StatusName, opts => opts.MapFrom(s => s.StatusEnum == (byte)BundleProduct.Status.New ? "New" :
                                                                        s.StatusEnum == (byte)BundleProduct.Status.Submitted ? "Submitted" :
                                                                        s.StatusEnum == (byte)BundleProduct.Status.Cancelled ? "Cancelled" : ""));

            CreateMap<BundleProductLine, Model.BundleProductLine>()
                .ForMember(d => d.CreatedUserId, opts => opts.MapFrom(s => s.ModifiedUserId))
                .ForMember(d => d.CreationDate, opts => opts.MapFrom(s => DateTime.Now));

            CreateMap<Model.BundleProductLine, BundleProductLine>()
                .ForMember(d => d.DocUnitOfMeasureName, opts => opts.MapFrom(s => s.DocUnitOfMeasure.UnitOfMeasure1))
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription));

            CreateMap<StockCountSheet, Retail.ERP.Channel.Sql.Model.StockCountSheet>().ReverseMap();
            CreateMap<StockCountSheetLine, Retail.ERP.Channel.Sql.Model.StockCountSheetLine>().ReverseMap();

            #endregion

            #region Procurement
            CreateMap<PurchaseRequisitionNote, Model.PurchaseRequisitionNote>();
            CreateMap<Model.PurchaseRequisitionNote, PurchaseRequisitionNote>();

            CreateMap<PurchaseRequisitionNoteLine, Model.PurchaseRequisitionNoteLine>();
            CreateMap<Model.PurchaseRequisitionNoteLine, PurchaseRequisitionNoteLine>()
                .ForMember(d => d.GeneratedId, opts => opts.MapFrom(s => s.PurchaseRequisitionNoteLineId))
                .ForMember(d => d.ProductCode, opts => opts.MapFrom(s => s.Product.ProductCode))
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
                .ForMember(d => d.BaseUnitOfMeasureName, opts => opts.MapFrom(s => s.BaseUnitOfMeasure.UnitOfMeasure1))
                .ForMember(d => d.DocUnitOfMeasureName, opts => opts.MapFrom(s => s.DocUnitOfMeasure.UnitOfMeasure1))
                .ForMember(d => d.WarehouseName, opts => opts.MapFrom(s => s.Warehouse.WarehouseName))
                .ForMember(d => d.DocNumber, opts => opts.MapFrom(s => s.PurchaseRequisitionNote.DocNumber))
                .ForMember(d => d.DocDate, opts => opts.MapFrom(s => s.PurchaseRequisitionNote.DocDate))
                .ForMember(d => d.SubmittedDate, opts => opts.MapFrom(s => s.PurchaseRequisitionNote.SubmittedDate))
                .ForMember(d => d.StatusEnum, opts => opts.MapFrom(s => s.PurchaseOrderLines.FirstOrDefault().PurchaseOrder.StatusEnum))
                .ForMember(d => d.ProductCategory, opts => opts.MapFrom(s => s.Product.CategoryEnum == (byte)Product.Category.Consumables ? "Consumables" :
                                                                          s.Product.CategoryEnum == (byte)Product.Category.FinishedGoods ? "Finished Goods" :
                                                                          s.Product.CategoryEnum == (byte)Product.Category.Other ? "Other" :
                                                                          s.Product.CategoryEnum == (byte)Product.Category.Scrap ? "Scrap" :
                                                                          s.Product.CategoryEnum == (byte)Product.Category.SemiFinishedGoods ? "Semi Finished Goods" :
                                                                          s.Product.CategoryEnum == (byte)Product.Category.Service ? "Service" : string.Empty));

            CreateMap<PurchaseOrder, Model.PurchaseOrder>();

            CreateMap<Model.PurchaseOrder, PurchaseOrder>();

            CreateMap<Model.PurchaseOrder, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.PurchaseOrderId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.DocNumber));


            CreateMap<Model.SupplementaryManufacturer, SupplementaryManufacturer>()
                .ForMember(d => d.CategoryName, opts => opts.MapFrom(s => s.Category.SupportDataDescription));
            CreateMap<SupplementaryManufacturer, Model.SupplementaryManufacturer>();
            CreateMap<Model.SupplementaryManufacturer, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.SupplementaryManufacturerId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.SupplementaryManufacturerCode + " - " + s.SupplementaryManufacturerDescription));

            CreateMap<Model.SupplementaryManufacturerContact, SupplementaryManufacturerContact>().ReverseMap();

            CreateMap<Model.Supplier, Supplier>()
                .ForMember(d => d.DeliveryModeEnum, opts => opts.MapFrom(s => s.ShippingModeEnum))
                .ForMember(d => d.DeliveryTermEnum, opts => opts.MapFrom(s => s.ShippingTermEnum))
                .ForMember(d => d.Category, opts => opts.MapFrom(s => s.CategoryEnum == (byte)Supplier.CategoryType.Qualified ? "Qualified" :
                                                                    s.CategoryEnum == (byte)Supplier.CategoryType.General ? "General" :
                                                                    s.CategoryEnum == (byte)Supplier.CategoryType.SubContractors ? "Sub Contractors" : "-"));

            CreateMap<Domain.Entities.Procurement.Supplier, Model.Supplier>()
                .ForMember(d => d.ShippingModeEnum, opts => opts.MapFrom(s => s.DeliveryModeEnum))
                .ForMember(d => d.ShippingTermEnum, opts => opts.MapFrom(s => s.DeliveryTermEnum));

            CreateMap<Model.SupplierContact, Domain.Entities.Procurement.SupplierContact>().ReverseMap();

            CreateMap<Model.Supplier, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.SupplierId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.SupplierCode + " - " + s.SupplierName));

            CreateMap<Quotation, Model.Quotation>().ReverseMap();
            CreateMap<QuotationHeader, Model.Quotation>().ReverseMap();
            CreateMap<QuotationLine, Model.QuotationLine>();
            CreateMap<Model.QuotationLine, QuotationLine>()
                .ForMember(d => d.ProductCode, opts => opts.MapFrom(s => s.Product.ProductCode))
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
                .ForMember(d => d.BaseUnitOfMeasureName, opts => opts.MapFrom(s => s.BaseUnitOfMeasure.UnitOfMeasure1))
                .ForMember(d => d.DocUnitOfMeasureName, opts => opts.MapFrom(s => s.DocUnitOfMeasure.UnitOfMeasure1))
                .ForMember(d => d.QuotationHeader, opts => opts.MapFrom(s => s.Quotation))
                .ForMember(d => d.TargetRateGrossValue, opts => opts.MapFrom(s => (s.TargetRate ?? 0) * s.Quantity.Value))
                .ForMember(d => d.ReferenceDocNumber, opts => opts.MapFrom(s => s.PurchaseRequisitionNoteLine.PurchaseRequisitionNote.DocNumber));

            CreateMap<PurchaseOrder, Model.PurchaseOrder>();
            CreateMap<PurchaseOrderLine, Model.PurchaseOrderLine>();
            CreateMap<Model.PurchaseOrderLine, PurchaseOrderLine>()
                .ForMember(d => d.GeneratedId, opts => opts.MapFrom(s => s.PurchaseOrderLineId))
                .ForMember(d => d.ProductCode, opts => opts.MapFrom(s => s.Product.ProductCode))
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
                .ForMember(d => d.BaseUnitOfMeasureName, opts => opts.MapFrom(s => s.BaseUnitOfMeasure.UnitOfMeasure1))
                .ForMember(d => d.DocUnitOfMeasureName, opts => opts.MapFrom(s => s.DocUnitOfMeasure.UnitOfMeasure1))
                .ForMember(d => d.SupplierCode, opts => opts.MapFrom(s => s.PurchaseOrder.Supplier.SupplierCode))
                .ForMember(d => d.SupplierName, opts => opts.MapFrom(s => s.PurchaseOrder.Supplier.SupplierName))
                .ForMember(d => d.SubmittedDate, opts => opts.MapFrom(s => s.PurchaseOrder.SubmittedDate));
            //.ForMember(d => d.TaxGroupName, opts => opts.MapFrom(s => s.TaxGroup.TaxGroupId));

            CreateMap<Model.PurchaseOrderLineDetail, PurchaseOrderLineDetail>()
                .ForMember(d => d.GeneratedId, opts => opts.MapFrom(s => s.PurchaseOrderLineDetailId))
                .ForMember(d => d.PurchaseOrderLineGeneratedId, opts => opts.MapFrom(s => s.PurchaseOrderLineId))
                .ForMember(d => d.FixedAssetCode, opts => opts.MapFrom(s => s.FixedAsset.FixedAssetCode))
                .ForMember(d => d.FixedAssetName, opts => opts.MapFrom(s => s.FixedAsset.FixedAssetName));

            CreateMap<InternalServiceInvoice, Model.InternalServiceInvoice>()
                .ForMember(d => d.InternalServiceInvoiceLines, opts => opts.MapFrom(s => s.InternalServiceInvoiceLines));
            CreateMap<Model.InternalServiceInvoice, InternalServiceInvoice>();

            CreateMap<InternalServiceInvoiceLine, Model.InternalServiceInvoiceLine>()
                 .ForMember(d => d.InternalServiceInvoiceLineDetails, opts => opts.MapFrom(s => s.InternalServiceInvoiceLineDetails));
            CreateMap<Model.InternalServiceInvoiceLine, InternalServiceInvoiceLine>()
                .ForMember(d => d.GeneratedId, opts => opts.MapFrom(s => s.InternalServiceInvoiceLineId))
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
                .ForMember(d => d.ProductCode, opts => opts.MapFrom(s => s.Product.ProductCode));

            CreateMap<InternalServiceInvoiceLineDetail, Model.InternalServiceInvoiceLineDetail>();
            //.ForMember(d => d.UnitOfMeasure, opts => opts.MapFrom(s => s.UnitOfMeasure));

            CreateMap<Model.InternalServiceInvoiceLineDetail, InternalServiceInvoiceLineDetail>()
                .ForMember(d => d.GeneratedId, opts => opts.MapFrom(s => s.InternalServiceInvoiceLineDetailId))
                .ForMember(d => d.InternalServiceInvoiceLineGeneratedId, opts => opts.MapFrom(s => s.InternalServiceInvoiceLineId))
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
                .ForMember(d => d.UnitOfMeasure, opts => opts.MapFrom(s => s.UnitOfMeasure.UnitOfMeasure1));

            CreateMap<ServiceInvoiceLine, Model.ServiceInvoiceLine>();
            CreateMap<Model.ServiceInvoiceLine, ServiceInvoiceLine>()
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
                .ForMember(d => d.ProductCode, opts => opts.MapFrom(s => s.Product.ProductCode))
                .ForMember(d => d.TaxGroupName, opts => opts.MapFrom(s => s.TaxGroup.TaxGroupName));

            CreateMap<ServiceInvoice, Model.ServiceInvoice>()
                .ForMember(d => d.FinalValue, opts => opts.MapFrom(s => s.FinalValue ?? s.NetValue));

            CreateMap<Model.ServiceInvoice, ServiceInvoice>()
                .ForMember(d => d.GRNDocNumber, opts => opts.MapFrom(s => s.GoodsReceiveNote.DocNumber))
                .ForMember(d => d.SupplierName, opts => opts.MapFrom(s => s.Supplier.SupplierName))
                .ForMember(d => d.CurrencyName, opts => opts.MapFrom(s => s.Currency.CurrencyName));
            CreateMap<Model.SubContractOrder, SubContractOrder>()
                .ForMember(d => d.SupplierName, opts => opts.MapFrom(s => s.Supplier.SupplierName))
                .ForMember(d => d.CustomerName, opts => opts.MapFrom(s => s.Customer.CustomerName));
            CreateMap<SubContractOrder, Model.SubContractOrder>()
                .ForMember(d => d.CreationDate, opts => opts.MapFrom(s => System.DateTime.Now));

            CreateMap<Model.SubContractOrderLine, SubContractOrderLine>()
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
                .ForMember(d => d.BaseUnitOfMesureName, opts => opts.MapFrom(s => s.Product.DefaultUnitOfMeasure.UnitOfMeasure1))
                .ForMember(d => d.DocUnitOfMesureName, opts => opts.MapFrom(s => s.DocUnitOfMeasure.UnitOfMeasure1))
                .ForMember(d => d.RefDocNumber, opts => opts.MapFrom(s => s.SalesOrderLine.DocNumber));
            CreateMap<SubContractOrderLine, Model.SubContractOrderLine>()
                .ForMember(d => d.CreationDate, opts => opts.MapFrom(s => System.DateTime.Now));

            CreateMap<Model.ExchangeOrder, ExchangeOrder>()
                 .ForMember(d => d.SupplierName, opts => opts.MapFrom(s => s.Supplier.SupplierName))
                 .ForMember(d => d.ShipmentPackingMethodName, opts => opts.MapFrom(s => s.ShipmentPackingMethod.SupportDataDescription))
                 .ForMember(d => d.GoodsReceiveNoteDocNumber, opts => opts.MapFrom(s => s.GoodsReceiveNote.DocNumber))
                 .ForMember(d => d.ShippingTermName, opts => opts.MapFrom(s => s.ShippingTermEnum == (byte)Supplier.ShippingTerm.CIF ? "CIF" :
                                                                             s.ShippingTermEnum == (byte)Supplier.ShippingTerm.CNF ? "CNF" :
                                                                              s.ShippingTermEnum == (byte)Supplier.ShippingTerm.FOB ? "FOB" : "-"));
            CreateMap<ExchangeOrder, Model.ExchangeOrder>()
                .ForMember(d => d.CreationDate, opts => opts.MapFrom(s => System.DateTime.Now));

            CreateMap<Model.ExchangeOrderLine, ExchangeOrderLine>()
                 .ForMember(d => d.BaseUnitOfMesureName, opts => opts.MapFrom(s => s.BaseUnitOfMeasure.UnitOfMeasure1))
                 .ForMember(d => d.ReasonName, opts => opts.MapFrom(s => s.Reason.SupportDataDescription))
                 .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
                 .ForMember(d => d.DocUnitOfMesureName, opts => opts.MapFrom(s => s.DocUnitOfMeasure.UnitOfMeasure1));
            CreateMap<ExchangeOrderLine, Model.ExchangeOrderLine>()
                .ForMember(d => d.CreationDate, opts => opts.MapFrom(s => System.DateTime.Now))
                .ForMember(d => d.BaseUnitOfMeasureId, opts => opts.MapFrom(s => s.BaseUnitOfMeasureId));

            CreateMap<LoanOrder, Model.LoanOrder>();
            CreateMap<Model.LoanOrder, LoanOrder>()
                 .ForMember(d => d.SupplementaryManufacturerDescription, opts => opts.MapFrom(s => s.SupplementaryManufacturer.SupplementaryManufacturerDescription));

            CreateMap<LoanOrderLine, Model.LoanOrderLine>();
            CreateMap<Model.LoanOrderLine, LoanOrderLine>()
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
                .ForMember(d => d.DocUnitOfMesureName, opts => opts.MapFrom(s => s.DocUnitOfMeasure.UnitOfMeasure1))
                .ForMember(d => d.BaseUOMName, opts => opts.MapFrom(s => s.BaseUnitOfMeasure.UnitOfMeasure1))
                .ForMember(d => d.GeneratedId, opts => opts.MapFrom(s => s.LoanOrderLineId))
                .ForMember(d => d.ReasonName, opts => opts.MapFrom(s => s.Reason.SupportDataDescription));

            CreateMap<PurchaseReturn, Model.PurchaseReturn>();
            CreateMap<Model.PurchaseReturn, PurchaseReturn>()
                .ForMember(d => d.CurrencyName, opts => opts.MapFrom(s => s.Currency.CurrencyName))
                .ForMember(d => d.GrnName, opts => opts.MapFrom(s => s.GoodsReceiveNote.DocNumber))
                .ForMember(d => d.SupplierName, opts => opts.MapFrom(s => s.Supplier.SupplierName));

            CreateMap<PurchaseReturnLine, Model.PurchaseReturnLine>()
                .ForMember(d => d.GrossValue, opts => opts.MapFrom(s => s.Quantity * s.Price))
                .ForMember(d => d.NetValue, opts => opts.MapFrom(s => (s.Quantity * s.Price) - (s.SupplierDiscount + s.AdditionalCharges)));
            CreateMap<Model.PurchaseReturnLine, PurchaseReturnLine>()
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
                .ForMember(d => d.ProductCode, opts => opts.MapFrom(s => s.Product.ProductCode))
                .ForMember(d => d.BaseUOMName, opts => opts.MapFrom(s => s.BaseUnitOfMeasure.UnitOfMeasure1))
                .ForMember(d => d.DocUOMName, opts => opts.MapFrom(s => s.DocUnitOfMeasure.UnitOfMeasure1))
                .ForMember(d => d.WarehouseName, opts => opts.MapFrom(s => s.Warehouse.WarehouseName))
                .ForMember(d => d.ReasonName, opts => opts.MapFrom(s => s.ReturnReason.SupportDataDescription))
                .ForMember(d => d.TaxGroupName, opts => opts.MapFrom(s => s.TaxGroup.TaxGroupName));


            CreateMap<ServiceInvoiceMatarialRequestNote, Model.ServiceInvoiceMatarialRequestNote>().ReverseMap();

            CreateMap<Model.TransactionDocument, TransactionDocuments>();
            //.ForMember(d => d.TransactionDocumentId, opts => opts.MapFrom(s => s.TransactionDocumentId))
            //.ForMember(d => d.TransactionId, opts => opts.MapFrom(s => s.TransactionId))
            //.ForMember(d => d.FileName, opts => opts.MapFrom(s => s.FileName))
            //.ForMember(d => d.CompanyId, opts => opts.MapFrom(s => s.CompanyId))
            //.ForMember(d => d.CreationDate, opts => opts.MapFrom(s => System.DateTime.Now))
            //.ForMember(d => d.CreatedUserId, opts => opts.MapFrom(s => s.CreatedUserId));

            CreateMap<ShipmentCost, Model.ShipmentCost>();
            CreateMap<ShipmentCostLine, Model.ShipmentCostLine>();
            CreateMap<CostingWarehouse, Model.CostingWarehous>();
            CreateMap<Model.ShipmentCost, ShipmentCost>()
                .ForMember(d => d.GRNDocNumber, opts => opts.MapFrom(s => s.ShipmentQualityControl.GoodsReceiveNote.DocNumber))
                .ForMember(d => d.OriginatorName, opts => opts.MapFrom(s => s.ShipmentQualityControl.Supplier != null ? s.ShipmentQualityControl.Supplier.SupplierName
                                : s.ShipmentQualityControl.SupplementaryManufacturer.SupplementaryManufacturerDescription))
                .ForMember(d => d.GrnId, opts => opts.MapFrom(s => s.ShipmentQualityControl.GoodsReceiveNote.GoodsReceiveNoteId))
                .ForMember(d => d.ApportionmentName, opts => opts.MapFrom(s => s.ApportionmentEnum == (byte)ShipmentCost.Apportionment.NetValueBased ? "Net Value Of Each Line Item" :
                                                                                 s.ApportionmentEnum == (byte)ShipmentCost.Apportionment.QuantityBased ? "Quantity Of Each Line Item" :
                                                                                 s.ApportionmentEnum == (byte)ShipmentCost.Apportionment.ManualPercentageBased ? "Manual – Percentage based" :
                                                                                 s.ApportionmentEnum == (byte)ShipmentCost.Apportionment.ManualValueBased ? "Manual – Value Based" : string.Empty))
                .ForMember(d => d.StatusName, opts => opts.MapFrom(s => s.StatusEnum == (byte)ShipmentCost.Status.New ? "New" :
                                                                        s.StatusEnum == (byte)ShipmentCost.Status.Submitted ? "Submitted" :
                                                                        s.StatusEnum == (byte)ShipmentCost.Status.Reversed ? "Reversed" :
                                                                        s.StatusEnum == (byte)ShipmentCost.Status.Cancelled ? "Cancelled" : string.Empty));
            CreateMap<Model.CostingWarehous, CostingWarehouse>()
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
                .ForMember(d => d.ProductCode, opts => opts.MapFrom(s => s.Product.ProductCode))
                .ForMember(d => d.FinalValue, opts => opts.MapFrom(s => s.FinalValue.HasValue ? s.FinalValue : s.NetValue));
            CreateMap<Model.ShipmentCostLine, ShipmentCostLine>()
                .ForMember(d => d.ChargeGroupName, opts => opts.MapFrom(s => s.ChargeGroup.SupportDataDescription))
                .ForMember(d => d.PaymentAdviceDocNumber, opts => opts.MapFrom(s => s.PaymentAdviceLines.Count() > 0 ? s.PaymentAdviceLines.First().PaymentAdvice.DocNumber : ""))
                .ForMember(d => d.PaymentAdviceLineAmount, opts => opts.MapFrom(s => s.PaymentAdviceLines.Count() > 0 ? s.PaymentAdviceLines.First().Amount : 0))
                .ForMember(d => d.CurrencyName, opts => opts.MapFrom(s => s.Currency.CurrencyName))
                .ForMember(d => d.NatureName, opts => opts.MapFrom(s => s.NatureEnum == (byte)ShipmentCostLine.Nature.Actual ? "Actual" :
                                                                        s.NatureEnum == (byte)ShipmentCostLine.Nature.Provision ? "Provision" : string.Empty));

            CreateMap<ServiceInvoiceSalesInvoice, Model.ServiceInvoiceSalesInvoice>()
                .ForMember(d => d.CreationDate, opts => opts.MapFrom(s => System.DateTime.Now))
                .ReverseMap();

            CreateMap<PurchaseOrderSalesInvoice, Model.PurchaseOrderSalesInvoice>()
                .ForMember(d => d.CreationDate, opts => opts.MapFrom(s => System.DateTime.Now))
                .ReverseMap();

            CreateMap<ServiceInvoiceSalesInvoice, Model.ServiceInvoiceSalesInvoice>()
                .ForMember(d => d.CreationDate, opts => opts.MapFrom(s => System.DateTime.Now))
                .ReverseMap();

            CreateMap<PurchaseOrderAdditionalCharge, Model.PurchaseOrderAdditionalCharge>()
                .ForMember(d => d.CreationDate, opts => opts.MapFrom(s => DateTime.Now));
            CreateMap<Model.PurchaseOrderAdditionalCharge, PurchaseOrderAdditionalCharge>();

            CreateMap<PurchaseOrderAdditionalChargeLine, Model.PurchaseOrderAdditionalChargeLine>()
                .ForMember(d => d.CreationDate, opts => opts.MapFrom(s => DateTime.Now));
            CreateMap<Model.PurchaseOrderAdditionalChargeLine, PurchaseOrderAdditionalChargeLine>()
                .ForMember(d => d.ChargeGroupName, opts => opts.MapFrom(s => s.ChargeGroup.SupportDataDescription));

            #endregion

            #region Manufacturing
            CreateMap<Model.Machine, ShortList>()
               .ForMember(d => d.Id, opts => opts.MapFrom(s => s.MachineId))
               .ForMember(d => d.Description, opts => opts.MapFrom(s => s.MachineName));

            CreateMap<Model.Machine, Machine>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.MachineId))
                .ForMember(d => d.Text, opts => opts.MapFrom(s => s.MachineName));
            CreateMap<Machine, Model.Machine>();

            CreateMap<Model.Mould, ShortList>()
               .ForMember(d => d.Id, opts => opts.MapFrom(s => s.MouldId))
               .ForMember(d => d.Description, opts => opts.MapFrom(s => s.MouldCode + "-" + s.Category.SupportDataDescription + "-" + s.MouldMeasure));

            CreateMap<Mould, Model.Mould>();
            CreateMap<Model.Mould, Mould>()
                .ForMember(d => d.CategoryName, opts => opts.MapFrom(s => s.Category.SupportDataDescription));

            CreateMap<Model.MouldCavity, MouldCavity>().ReverseMap();
            CreateMap<Model.MouldCavity, ShortList>()
                .ForMember(d => d.Id, opts => opts.MapFrom(s => s.CavityId))
                .ForMember(d => d.Description, opts => opts.MapFrom(s => s.CavityCode));

            CreateMap<MachineLine, Model.MachineLine>();

            CreateMap<MachineProductComponent, Model.MachineProductComponent>();

            CreateMap<Model.MachineProductComponent, MachineProductComponent>()
                .ForMember(d => d.GeneratedId, opts => opts.MapFrom(s => s.MachineProductComponentId));


            CreateMap<Model.MachineLine, MachineLine>()
                .ForMember(d => d.OverheadInformationName, opts => opts.MapFrom(s => s.OverheadInformation.SupportDataDescription))
                .ForMember(d => d.GeneratedId, opts => opts.MapFrom(s => s.MachineLineId));

            CreateMap<Model.MouldProduct, MouldProduct>().ReverseMap();

            CreateMap<MachineMould, Model.MachineMould>();

            CreateMap<Model.MachineMould, MachineMould>()
                .ForMember(m => m.MachineCode, opts => opts.MapFrom(s => s.Machine.MachineCode))
                .ForMember(m => m.MachineName, opts => opts.MapFrom(s => s.Machine.MachineName))
                .ForMember(m => m.MouldCode, opts => opts.MapFrom(s => s.Mould.MouldCode))
                .ForMember(m => m.MouldName, opts => opts.MapFrom(s => string.IsNullOrEmpty(s.Mould.MouldMeasure) || string.IsNullOrWhiteSpace(s.Mould.MouldMeasure) ? "N/A" : s.Mould.MouldMeasure));

            CreateMap<Model.BillOfMaterial, BillOfMaterial>().ReverseMap();

            CreateMap<Model.BillOfMaterialLine, BillOfMaterialLine>().ReverseMap();

            CreateMap<Model.BillOfMaterial, ShortList>()
               .ForMember(d => d.Id, opts => opts.MapFrom(s => s.BillOfMaterialId))
               .ForMember(d => d.Description, opts => opts.MapFrom(s => s.Bomcode + " - " + s.Bomdescription));

            CreateMap<Model.BillOfOperation, BillOfOperation>()
                .ForMember(d => d.ProductCode, opts => opts.MapFrom(s => s.Product.ProductCode))
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription));

            CreateMap<BillOfOperation, Model.BillOfOperation>();

            CreateMap<Model.BillOfOperationLine, BillOfOperationLine>()
                .ForMember(d => d.GeneratedId, opts => opts.MapFrom(s => s.BillOfOperationLineId))
                .ForMember(d => d.MachineCode, opts => opts.MapFrom(s => s.Machine.MachineCode))
                .ForMember(d => d.MachineName, opts => opts.MapFrom(s => s.Machine.MachineName))
                .ForMember(d => d.StandardRate, opts => opts.MapFrom(s => s.Machine.StandardRate))
                .ForMember(d => d.LabourRate, opts => opts.MapFrom(s => s.Machine.LabourRate));

            CreateMap<BillOfOperationLine, Model.BillOfOperationLine>();

            CreateMap<Model.BillOfOperationLineDetail, BillOfOperationLineDetail>()
                .ForMember(d => d.GeneratedId, opts => opts.MapFrom(s => s.BillOfOperationLineDetailId))
                .ForMember(d => d.BillOfOperationLineGeneratedId, opts => opts.MapFrom(s => s.BillOfOperationLineId))
                .ForMember(d => d.ProductCode, opts => opts.MapFrom(s => s.Product.ProductCode))
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription));

            CreateMap<BillOfOperationLineDetail, Model.BillOfOperationLineDetail>();

            CreateMap<Model.BillOfOperationLineOverhead, BillOfOperationLineOverhead>()
                .ForMember(d => d.OverheadName, opts => opts.MapFrom(s => s.SupportData.SupportDataDescription));

            CreateMap<BillOfOperationLineOverhead, Model.BillOfOperationLineOverhead>();

            CreateMap<Model.MachineVisualPlanLine, MachineVisualPlanLine>()
                .ForMember(d => d.StartDate, opts => opts.MapFrom(s => s.StartDateTime))
                .ForMember(d => d.EndDate, opts => opts.MapFrom(s => s.EndDateTime))
                .ForMember(d => d.MachineName, opts => opts.MapFrom(s => $"{s.Machine.MachineCode} - {s.Machine.MachineName}"));

            CreateMap<MachineVisualPlanLine, Model.MachineVisualPlanLine>();

            CreateMap<Model.PressLine, PressLine>().ReverseMap();

            CreateMap<Model.PressLine, ShortList>()
               .ForMember(d => d.Id, opts => opts.MapFrom(s => s.PressLineId));

            CreateMap<Model.SemiFinishedGoodsProductionPlan, SemiFinishedGoodsProductionPlan>();

            CreateMap<SemiFinishedGoodsProductionPlan, Model.SemiFinishedGoodsProductionPlan>();

            CreateMap<Model.ProductionOrderLine, ProductionOrderLine>()
                .ForMember(d => d.EmployeeName, opts => opts.MapFrom(s => s.Employee.FullName))
                .ForMember(d => d.MachineCode, opts => opts.MapFrom(s => s.Machine.MachineCode))
                .ForMember(d => d.MachineName, opts => opts.MapFrom(s => s.Machine.MachineName))
                .ForMember(d => d.MachineType, opts => opts.MapFrom(s => s.Machine.TypeEnum))
                .ForMember(d => d.CavityCode, opts => opts.MapFrom(s => s.Cavity.CavityCode));

            CreateMap<Model.ProductionOrderLineDetail, ProductionOrderLineDetail>()
                .ForMember(d => d.ProductCode, opts => opts.MapFrom(s => s.Product.ProductCode))
                .ForMember(d => d.ProductDescription, opts => opts.MapFrom(s => s.Product.ProductDescription))
                .ForMember(d => d.UnitOfMeasure, opts => opts.MapFrom(s => s.Product.DefaultUnitOfMeasure.UnitOfMeasure1));

            CreateMap<ProductionOrder, Model.ProductionOrder>();
            CreateMap<ProductionOrderLine, Model.ProductionOrderLine>();
            CreateMap<ProductionOrderLineDetail, Model.ProductionOrderLineDetail>();

            CreateMap<Model.ProductionOrderLineDetail, MachineOverhead>()
                .ForMember(d => d.OverheadName, opts => opts.MapFrom(s => s.OverheadInformation.SupportDataDescription))
                .ForMember(d => d.ActualOverheadCost, opts => opts.MapFrom(s => s.OverheadCost));

            CreateMap<Model.ProductDy, ProductDy>()
                .ForMember(d => d.ProductName, opts => opts.MapFrom(s => s.Product.ProductDescription))
                .ForMember(d => d.ProductCode, opts => opts.MapFrom(s => s.Product.ProductCode))
                .ForMember(d => d.DieName, opts => opts.MapFrom(s => s.Die.SupportDataDescription));

            CreateMap<ProfileBuildingWarehouseProduct, Model.ProfileBuildingWarehouseProduct>();
            #endregion

            #region Sales

            CreateMap<Model.PriceListHead, ShortList>()
           .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.PriceListId))
           .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description));
            #endregion
        }
    }
}
