using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Retail.ERP.Domain.Entities.Inventory
{
    public class Product
    {
        public enum Category
        {
            FinishedGoods = 1,
            SemiFinishedGoods = 2,
            Consumables = 3,
            Scrap = 4,
            Other = 5,
            Service = 6,
            Component = 7,
            RawMaterials = 8,
            RepairBoiler = 9,
            RepairmaintenanceMixing = 10,
            RepairMoulds = 11,
            RepairPressLine1 = 12,
            RepairPressLine2 = 13,
            RepairPressLine3 = 14,
            RepairPressLine4 = 15,
            RepairPress5 = 16,
            RepairPress6 = 17,
            RepairPress7 = 18,
            RepairConsumables = 19,
            RepairForklift = 20,
            RepairLabEquipment = 21,
            RepairServices = 22,
            RepairTyre = 23,
            RepairMaintenanceBuilding = 24,
            RepairMaintenanceOffice = 25,
            RepairMaintenanceMotorV = 26,
            Welfare = 27,
            ConsultationFees = 28,
            TravellingLocal = 29,
            CourierCharges = 30,
            TransportForkliftHiring = 31,
            TransportVehicleHiring = 32,
            ContractLabourCharges = 33,
            FactoryMaintenance = 34,
            PackingMaterial = 35,
            EngineeringItemStock = 36,
            GeneralItemsStocks = 37,
            LubricantsOthers = 38,
            MarketingExpenses = 39,
            ProductionConsumables = 40,
            VehicleTyres = 41,
            //Nemsu specific categories
            FinishedGoodsPVC = 42,
            FinishedGoodsAgroHorse = 43,
            FinishedGoodsWaterTank = 44,
            FinishedGoodsNet = 45,
            FinishedGoodsSkimCoat = 46,
            FinishedGoodsClearHorse = 47,
            FinishedGoodsFittings = 48,
            FinishedGoodsBraidedHose = 49,
            FinishedGoodsSolventCement = 50,
            //----------------------------------
            ConveyorBelt = 51,
            Electrical = 52,
            ElectricalBrush = 53,
            ElectricalBulbs = 54,
            ElectricalCable = 55,
            ElectricalContactor = 56,
            ElectricalFerrule = 57,
            ElectricalFuse = 58,
            ElectricalLug = 59,
            ElectricalPowerSupply = 60,
            ElectricalRelay = 61,
            ElectricalSensors = 62,
            ElectricalSleave = 63,
            ElectricalSwitches = 64,
            ElectronicComputerParts = 65,
            ElectronicPlc = 66,
            Hydraulic = 67,
            HydraulicNipel = 68,
            HydraulicSeal = 69,
            HydraulicValve = 70,
            Lubricants = 71,
            LubricantsRubberLogs = 72,
            MechanicalBearing = 73,
            MechanicalGI = 74,
            MechanicalPVC = 75,
            MechanicalSteam = 76,
            MechanicalWelded = 77,
            NutAndBolt = 78,
            Pneumatic = 79,
            RepairPressLine5 = 80,
            RepairPressLine6 = 81,
            RepairPressLine7 = 82,
            RepairMixingDept = 83,
            RepairOfficeEquipment = 84,
            Stationery = 85,
            Travelling = 86,
            VehicleRepair = 87,
            Building = 88,
            Furniture = 89,
            OfficeEquipment = 90,
            Computer = 91,
            MotorVehicle = 92,
            WarehouseBuilding = 93,
            PlantMachinery = 94,
            ToolsEquipment = 95,
            OtherFactoryMaintenance = 96,
            OtherMachineryMaintenance = 97,
            OtherVehicleMaintenance = 98,
            OtherOfficeComputerMaintenance = 99,
            EngineeringConsumables = 100,
            RepairExtruderMachine1 = 101,
            RepairExtruderMachine2 = 102,
            RepairExtruderMachine3 = 103,
            RepairExtruderMachine4 = 104,
            RepairExtruderMachine5 = 105,
            RepairExtruderMachine6 = 106,
            RepairExtruderMachine7 = 107,
            RepairExtruderMachine8 = 108,
            RepairExtruderMachine9 = 109,
            RepairExtruderMachine10 = 110,
            RepairExtruderMachine11 = 111,
            RepairExtruderMachine12 = 112,
            PrintingStationary = 113,
            RepairMaintananceServiceMotorVehicle = 114,
            RepairMaintananceServiceMachinary = 115,
            RepairMaintananceBuilding = 116,
            RepairMaintananceOffice = 117,
            RepairMaintananceElectrical= 118,
            RepairMaintananceOther = 119,
            PackingMaterials = 120,
            FuelLubOilMotorVehicle = 121,
            OtherConsumableItems = 122,
            RepairExtruderMachine1_NonInventory = 123,
            RepairExtruderMachine2_NonInventory = 124,
            RepairExtruderMachine3_NonInventory = 125,
            RepairExtruderMachine4_NonInventory = 126,
            RepairExtruderMachine5_NonInventory = 127,
            RepairExtruderMachine6_NonInventory = 128,
            RepairExtruderMachine7_NonInventory = 129,
            RepairExtruderMachine8_NonInventory = 130,
            RepairExtruderMachine9_NonInventory = 131,
            RepairExtruderMachine10_NonInventory = 132,
            RepairExtruderMachine11_NonInventory = 133,
            RepairExtruderMachine12_NonInventory = 134,
            FuelLubOilGenerator = 135,
            Wellfare_NonInventory = 136,
            FinishedGoods_Compounds = 137,
            FactoryMaintenance_Inventory = 138,
            LabEquipment = 139,
            LabExpenses_Inventory = 140,
            LabExpenses_NonInventory = 141,
            Voucher = 142,
            SolvantFillingMachine = 143,
            PVCThreadCuttingMachine = 144
        }

        public enum CostingMethod
        {
            FIFO = 1,
            LIFO = 2,
            WeightedAverage = 3
        }

        public enum MovementMethod
        {
            FIFO = 1,
            FEFO = 2,
            LIFO = 3,
            Specific = 4
        }

        public enum StockManagementMethod
        {
            General = 1,
            Lot = 2
        }

        public enum SerialBatchCheck
        {
            DispatchOnly = 1,
            ReceiptAndDispatch = 2
        }

        public enum Nature
        {
            General = 1,
            Batch = 2,
            Serial = 3
        }

        public enum LicenseType
        {
            Licence = 1,
            Registered = 2,
            NonLicence = 3,
            LicenceAndRegistered = 4
        }

        [JsonIgnore]
        public static IEnumerable<int> ServiceProductCategories
        {
            get
            {
                return new List<int>() 
                {
                    (int)Category.Service,
                    (int)Category.RepairBoiler,
                    (int)Category.RepairmaintenanceMixing,
                    (int)Category.RepairMoulds,
                    (int)Category.RepairPressLine1,
                    (int)Category.RepairPressLine2,
                    (int)Category.RepairPressLine3,
                    (int)Category.RepairPressLine4,
                    (int)Category.RepairPress5,
                    (int)Category.RepairPress6,
                    (int)Category.RepairPress7,
                    (int)Category.RepairConsumables,
                    (int)Category.RepairForklift,
                    (int)Category.RepairLabEquipment,
                    (int)Category.RepairServices,
                    (int)Category.RepairTyre,
                    (int)Category.RepairMaintenanceBuilding,
                    (int)Category.RepairMaintenanceOffice,
                    (int)Category.RepairMaintenanceMotorV,
                    (int)Category.ConsultationFees,
                    (int)Category.TravellingLocal,
                    (int)Category.CourierCharges,
                    (int)Category.TransportForkliftHiring,
                    (int)Category.TransportVehicleHiring,
                    (int)Category.ContractLabourCharges,
                    (int)Category.FactoryMaintenance,
                    (int)Category.PrintingStationary,
                    (int)Category.RepairMaintananceServiceMotorVehicle,
                    (int)Category.RepairMaintananceServiceMachinary,
                    (int)Category.RepairMaintananceBuilding,
                    (int)Category.RepairMaintananceOffice,
                    (int)Category.RepairMaintananceElectrical,
                    (int)Category.RepairMaintananceOther,
                    (int)Category.PackingMaterials,
                    (int)Category.FuelLubOilMotorVehicle,
                    (int)Category.OtherConsumableItems,
                    (int)Category.RepairExtruderMachine1_NonInventory,
                    (int)Category.RepairExtruderMachine2_NonInventory,
                    (int)Category.RepairExtruderMachine3_NonInventory,
                    (int)Category.RepairExtruderMachine4_NonInventory,
                    (int)Category.RepairExtruderMachine5_NonInventory,
                    (int)Category.RepairExtruderMachine6_NonInventory,
                    (int)Category.RepairExtruderMachine7_NonInventory,
                    (int)Category.RepairExtruderMachine8_NonInventory,
                    (int)Category.RepairExtruderMachine9_NonInventory,
                    (int)Category.RepairExtruderMachine10_NonInventory,
                    (int)Category.RepairExtruderMachine11_NonInventory,
                    (int)Category.RepairExtruderMachine12_NonInventory,
                    (int)Category.FuelLubOilGenerator,
                    (int)Category.Wellfare_NonInventory,
                    (int)Category.LabExpenses_NonInventory
                };
            }
        }

        public int ProductId { get; set; }
        public int? CompanyId { get; set; }
        public string ProductCode { get; set; }
        public string ProductDescription { get; set; }
        public int? DefaultUnitOfMeasureId { get; set; }
        public int? CategoryId { get; set; }
        public int? LicenseTypeEnum { get; set; }
        public int? ProductHierarchyId1 { get; set; }
        public int? ProductHierarchyId2 { get; set; }
        public int? ProductHierarchyId3 { get; set; }
        public int? ProductHierarchyId4 { get; set; }
        public int? ProductHierarchyId5 { get; set; }
        public int? ProductHierarchyId6 { get; set; }
        public int? BrandId { get; set; }
        public int? ProductTypeId { get; set; }
        public bool IsManufacturedProduct { get; set; }
        public byte? CategoryEnum { get; set; }
        public byte? CostingMethodEnum { get; set; }
        public byte? MovementMethodEnum { get; set; }
        public byte? SerialBatchCheckEnum { get; set; }
        public byte? StockManagementMethodEnum { get; set; }
        public byte? NatureEnum { get; set; }
        public int? DefaultWarehouseId { get; set; }
        public int? MaximumLevel { get; set; }
        public int? SafetyLevel { get; set; }
        public int? ReorderLevel { get; set; }
        public int? ReorderQuantity { get; set; }
        public int? BufferStock { get; set; }
        public int? LeadDays { get; set; }
        public decimal? Tolerance { get; set; }
        public string Hscode { get; set; }
        public bool IsGrnquality { get; set; }
        public string ExtendedDescription { get; set; }
        public string RegistrationName { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? CreatedUserId { get; set; }
        public int? ModifiedUserId { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public IEnumerable<SupplierProduct> SupplierProducts { get; set; }

        public string Brand { get; set; }
        public string ProductType { get; set; }
        public string DefaultUOM { get; set; }
        public string DefaultWarehouse { get; set; }
        public string CategoryName { get; set; }
        public string CostingMethodName { get; set; }
        public string MovementMethodName { get; set; }
        public string StockManagementMethodName { get; set; }
        public string SerialBatchCheckName { get; set; }
        public int? TransferQuantity { get; set; }
        public int? BalanceQuantity { get; set; }
        public string ProductNature { get; set; }
        public string ERPCode { get; set; }
        public decimal? LastPurchasePrice { get; set; }
        public decimal? AverageWeight { get; set; }
    }
}
