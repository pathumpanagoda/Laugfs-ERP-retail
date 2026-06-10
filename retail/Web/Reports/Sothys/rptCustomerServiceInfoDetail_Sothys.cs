using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

/// <summary>
/// Summary description for rptCustomerBirthdayDetail_Sothys
/// </summary>
public class rptCustomerServiceInfoDetail_Sothys : DevExpress.XtraReports.UI.XtraReport
{
    private TopMarginBand TopMargin;
    private BottomMarginBand BottomMargin;
    private DetailBand Detail;
    private ReportHeaderBand ReportHeader;
    private XRLabel label1;
    private XRLabel xrLabel14;
    private GroupFooterBand GroupFooter1;
    private XRPageInfo xrPageInfo1;
    private XRPivotGrid xrPivotGrid1;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldCustomerCode1;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldCustomerName1;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldGender1;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldContactNumber1;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldSalesServiceOrder1;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldNetValue1;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldProductsUsed1;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldQuantity1;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldTreatment1;
    private DevExpress.DataAccess.Sql.SqlDataSource sqlDataSource1;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldVisitDate1;
    private DevExpress.XtraReports.Parameters.Parameter StartDate;
    private DevExpress.XtraReports.Parameters.Parameter EndDate;

    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    public rptCustomerServiceInfoDetail_Sothys()
    {
        InitializeComponent();
        //
        // TODO: Add constructor logic here
        //
    }

    /// <summary> 
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
            this.components = new System.ComponentModel.Container();
            DevExpress.DataAccess.Sql.StoredProcQuery storedProcQuery1 = new DevExpress.DataAccess.Sql.StoredProcQuery();
            DevExpress.DataAccess.Sql.QueryParameter queryParameter1 = new DevExpress.DataAccess.Sql.QueryParameter();
            DevExpress.DataAccess.Sql.QueryParameter queryParameter2 = new DevExpress.DataAccess.Sql.QueryParameter();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(rptCustomerServiceInfoDetail_Sothys));
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.xrPivotGrid1 = new DevExpress.XtraReports.UI.XRPivotGrid();
            this.sqlDataSource1 = new DevExpress.DataAccess.Sql.SqlDataSource(this.components);
            this.fieldCustomerCode1 = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.fieldCustomerName1 = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.fieldGender1 = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.fieldContactNumber1 = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.fieldSalesServiceOrder1 = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.fieldNetValue1 = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.fieldVisitDate1 = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.fieldProductsUsed1 = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.fieldQuantity1 = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.fieldTreatment1 = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.xrPageInfo1 = new DevExpress.XtraReports.UI.XRPageInfo();
            this.ReportHeader = new DevExpress.XtraReports.UI.ReportHeaderBand();
            this.label1 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel14 = new DevExpress.XtraReports.UI.XRLabel();
            this.GroupFooter1 = new DevExpress.XtraReports.UI.GroupFooterBand();
            this.StartDate = new DevExpress.XtraReports.Parameters.Parameter();
            this.EndDate = new DevExpress.XtraReports.Parameters.Parameter();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // TopMargin
            // 
            this.TopMargin.HeightF = 29F;
            this.TopMargin.Name = "TopMargin";
            // 
            // BottomMargin
            // 
            this.BottomMargin.HeightF = 30F;
            this.BottomMargin.Name = "BottomMargin";
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrPivotGrid1,
            this.xrPageInfo1});
            this.Detail.HeightF = 100.0406F;
            this.Detail.Name = "Detail";
            // 
            // xrPivotGrid1
            // 
            this.xrPivotGrid1.Appearance.Cell.Font = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            this.xrPivotGrid1.Appearance.CustomTotalCell.Font = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            this.xrPivotGrid1.Appearance.FieldHeader.BackColor = System.Drawing.Color.White;
            this.xrPivotGrid1.Appearance.FieldHeader.Font = new DevExpress.Drawing.DXFont("Tahoma", 10F, DevExpress.Drawing.DXFontStyle.Bold);
            this.xrPivotGrid1.Appearance.FieldHeader.TextHorizontalAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.xrPivotGrid1.Appearance.FieldValue.BackColor = System.Drawing.Color.White;
            this.xrPivotGrid1.Appearance.FieldValue.Font = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            this.xrPivotGrid1.Appearance.FieldValue.TextHorizontalAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.xrPivotGrid1.Appearance.FieldValueGrandTotal.Font = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            this.xrPivotGrid1.Appearance.FieldValueGrandTotal.TextHorizontalAlignment = DevExpress.Utils.HorzAlignment.Near;
            this.xrPivotGrid1.Appearance.FieldValueTotal.Font = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            this.xrPivotGrid1.Appearance.FieldValueTotal.TextHorizontalAlignment = DevExpress.Utils.HorzAlignment.Near;
            this.xrPivotGrid1.Appearance.GrandTotalCell.Font = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            this.xrPivotGrid1.Appearance.GrandTotalCell.TextHorizontalAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.xrPivotGrid1.Appearance.Lines.Font = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            this.xrPivotGrid1.Appearance.TotalCell.Font = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            this.xrPivotGrid1.DataMember = "rptCustomerServiceInfoDetail_Sothys";
            this.xrPivotGrid1.DataSource = this.sqlDataSource1;
            this.xrPivotGrid1.Fields.AddRange(new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField[] {
            this.fieldCustomerCode1,
            this.fieldCustomerName1,
            this.fieldGender1,
            this.fieldContactNumber1,
            this.fieldSalesServiceOrder1,
            this.fieldNetValue1,
            this.fieldVisitDate1,
            this.fieldProductsUsed1,
            this.fieldQuantity1,
            this.fieldTreatment1});
            this.xrPivotGrid1.LocationFloat = new DevExpress.Utils.PointFloat(6.00001F, 18.65969F);
            this.xrPivotGrid1.Name = "xrPivotGrid1";
            this.xrPivotGrid1.OptionsPrint.FilterSeparatorBarPadding = 3;
            this.xrPivotGrid1.OptionsPrint.PrintColumnHeaders = DevExpress.Utils.DefaultBoolean.True;
            this.xrPivotGrid1.OptionsPrint.PrintDataHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.xrPivotGrid1.OptionsPrint.PrintFilterHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.xrPivotGrid1.SizeF = new System.Drawing.SizeF(1636F, 71.38094F);
            // 
            // sqlDataSource1
            // 
            this.sqlDataSource1.ConnectionName = "MarangoniERP";
            this.sqlDataSource1.Name = "sqlDataSource1";
            storedProcQuery1.Name = "rptCustomerServiceInfoDetail_Sothys";
            queryParameter1.Name = "@StartDate";
            queryParameter1.Type = typeof(DevExpress.DataAccess.Expression);
            queryParameter1.Value = new DevExpress.DataAccess.Expression("?StartDate", typeof(System.DateTime));
            queryParameter2.Name = "@EndDate";
            queryParameter2.Type = typeof(DevExpress.DataAccess.Expression);
            queryParameter2.Value = new DevExpress.DataAccess.Expression("?EndDate", typeof(System.DateTime));
            storedProcQuery1.Parameters.Add(queryParameter1);
            storedProcQuery1.Parameters.Add(queryParameter2);
            storedProcQuery1.StoredProcName = "rptCustomerServiceInfoDetail_Sothys";
            this.sqlDataSource1.Queries.AddRange(new DevExpress.DataAccess.Sql.SqlQuery[] {
            storedProcQuery1});
            this.sqlDataSource1.ResultSchemaSerializable = resources.GetString("sqlDataSource1.ResultSchemaSerializable");
            // 
            // fieldCustomerCode1
            // 
            this.fieldCustomerCode1.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldCustomerCode1.AreaIndex = 0;
            this.fieldCustomerCode1.Caption = "Customer Code";
            this.fieldCustomerCode1.FieldName = "CustomerCode";
            this.fieldCustomerCode1.Name = "fieldCustomerCode1";
            this.fieldCustomerCode1.Width = 120;
            // 
            // fieldCustomerName1
            // 
            this.fieldCustomerName1.Appearance.FieldHeader.TextHorizontalAlignment = DevExpress.Utils.HorzAlignment.Near;
            this.fieldCustomerName1.Appearance.FieldValue.TextHorizontalAlignment = DevExpress.Utils.HorzAlignment.Near;
            this.fieldCustomerName1.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldCustomerName1.AreaIndex = 3;
            this.fieldCustomerName1.Caption = "Customer Name";
            this.fieldCustomerName1.FieldName = "CustomerName";
            this.fieldCustomerName1.Name = "fieldCustomerName1";
            this.fieldCustomerName1.Width = 230;
            // 
            // fieldGender1
            // 
            this.fieldGender1.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldGender1.AreaIndex = 1;
            this.fieldGender1.Caption = "Gender";
            this.fieldGender1.FieldName = "Gender";
            this.fieldGender1.Name = "fieldGender1";
            // 
            // fieldContactNumber1
            // 
            this.fieldContactNumber1.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldContactNumber1.AreaIndex = 2;
            this.fieldContactNumber1.Caption = "Contact Number";
            this.fieldContactNumber1.FieldName = "ContactNumber";
            this.fieldContactNumber1.Name = "fieldContactNumber1";
            this.fieldContactNumber1.Options.ShowCustomTotals = false;
            this.fieldContactNumber1.Options.ShowGrandTotal = false;
            this.fieldContactNumber1.Options.ShowTotals = false;
            this.fieldContactNumber1.Width = 120;
            // 
            // fieldSalesServiceOrder1
            // 
            this.fieldSalesServiceOrder1.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldSalesServiceOrder1.AreaIndex = 5;
            this.fieldSalesServiceOrder1.Caption = "Sales Service Order";
            this.fieldSalesServiceOrder1.FieldName = "SalesServiceOrder";
            this.fieldSalesServiceOrder1.Name = "fieldSalesServiceOrder1";
            this.fieldSalesServiceOrder1.Width = 150;
            // 
            // fieldNetValue1
            // 
            this.fieldNetValue1.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            this.fieldNetValue1.AreaIndex = 0;
            this.fieldNetValue1.Caption = "Net Value";
            this.fieldNetValue1.FieldName = "NetValue";
            this.fieldNetValue1.GrandTotalCellFormat.FormatString = "#,##0.00";
            this.fieldNetValue1.GrandTotalText = "Total Value (Rs)";
            this.fieldNetValue1.Name = "fieldNetValue1";
            this.fieldNetValue1.TotalCellFormat.FormatString = "#,##0.00";
            this.fieldNetValue1.TotalValueFormat.FormatString = "#,##0.00";
            this.fieldNetValue1.ValueFormat.FormatString = "#,##0.00";
            // 
            // fieldVisitDate1
            // 
            this.fieldVisitDate1.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldVisitDate1.AreaIndex = 4;
            this.fieldVisitDate1.Caption = "Visit Date";
            this.fieldVisitDate1.FieldName = "VisitDate";
            this.fieldVisitDate1.Name = "fieldVisitDate1";
            // 
            // fieldProductsUsed1
            // 
            this.fieldProductsUsed1.Appearance.FieldHeader.TextHorizontalAlignment = DevExpress.Utils.HorzAlignment.Near;
            this.fieldProductsUsed1.Appearance.FieldValue.TextHorizontalAlignment = DevExpress.Utils.HorzAlignment.Near;
            this.fieldProductsUsed1.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldProductsUsed1.AreaIndex = 6;
            this.fieldProductsUsed1.Caption = "Products Used";
            this.fieldProductsUsed1.FieldName = "ProductsUsed";
            this.fieldProductsUsed1.Name = "fieldProductsUsed1";
            this.fieldProductsUsed1.Width = 300;
            // 
            // fieldQuantity1
            // 
            this.fieldQuantity1.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldQuantity1.AreaIndex = 7;
            this.fieldQuantity1.Caption = "Quantity";
            this.fieldQuantity1.FieldName = "Quantity";
            this.fieldQuantity1.Name = "fieldQuantity1";
            // 
            // fieldTreatment1
            // 
            this.fieldTreatment1.Appearance.FieldHeader.TextHorizontalAlignment = DevExpress.Utils.HorzAlignment.Near;
            this.fieldTreatment1.Appearance.FieldValue.TextHorizontalAlignment = DevExpress.Utils.HorzAlignment.Near;
            this.fieldTreatment1.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldTreatment1.AreaIndex = 8;
            this.fieldTreatment1.Caption = "Treatment";
            this.fieldTreatment1.FieldName = "Treatment";
            this.fieldTreatment1.Name = "fieldTreatment1";
            this.fieldTreatment1.Width = 250;
            // 
            // xrPageInfo1
            // 
            this.xrPageInfo1.Font = new DevExpress.Drawing.DXFont("Calibri", 8.25F, DevExpress.Drawing.DXFontStyle.Regular, DevExpress.Drawing.DXGraphicsUnit.Point, new DevExpress.Drawing.DXFontAdditionalProperty[] {new DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", ((byte)(0)))});
            this.xrPageInfo1.LocationFloat = new DevExpress.Utils.PointFloat(1577.479F, 0F);
            this.xrPageInfo1.Name = "xrPageInfo1";
            this.xrPageInfo1.SizeF = new System.Drawing.SizeF(64.52081F, 18.6597F);
            this.xrPageInfo1.StylePriority.UseFont = false;
            this.xrPageInfo1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            this.xrPageInfo1.TextFormatString = "Page {0} of {1}";
            // 
            // ReportHeader
            // 
            this.ReportHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.label1,
            this.xrLabel14});
            this.ReportHeader.HeightF = 67.30553F;
            this.ReportHeader.Name = "ReportHeader";
            // 
            // label1
            // 
            this.label1.Font = new DevExpress.Drawing.DXFont("Georgia", 18F, DevExpress.Drawing.DXFontStyle.Bold);
            this.label1.LocationFloat = new DevExpress.Utils.PointFloat(6.00001F, 0F);
            this.label1.Name = "label1";
            this.label1.SizeF = new System.Drawing.SizeF(1636F, 42.33F);
            this.label1.StylePriority.UseFont = false;
            this.label1.StylePriority.UseTextAlignment = false;
            this.label1.Text = "Silvacos (Private) Ltd.";
            this.label1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // xrLabel14
            // 
            this.xrLabel14.Font = new DevExpress.Drawing.DXFont("Georgia", 10F);
            this.xrLabel14.LocationFloat = new DevExpress.Utils.PointFloat(6.00001F, 42.33333F);
            this.xrLabel14.Name = "xrLabel14";
            this.xrLabel14.SizeF = new System.Drawing.SizeF(1636F, 24.9722F);
            this.xrLabel14.StylePriority.UseFont = false;
            this.xrLabel14.StylePriority.UseTextAlignment = false;
            this.xrLabel14.Text = "Customer Service Information Detail Report";
            this.xrLabel14.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // GroupFooter1
            // 
            this.GroupFooter1.HeightF = 39.58333F;
            this.GroupFooter1.Name = "GroupFooter1";
            // 
            // StartDate
            // 
            this.StartDate.AllowNull = true;
            this.StartDate.Description = "Start Date";
            this.StartDate.Name = "StartDate";
            this.StartDate.Type = typeof(System.DateTime);
            // 
            // EndDate
            // 
            this.EndDate.AllowNull = true;
            this.EndDate.Description = "End Date";
            this.EndDate.Name = "EndDate";
            this.EndDate.Type = typeof(System.DateTime);
            // 
            // rptCustomerServiceInfoDetail_Sothys
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.TopMargin,
            this.BottomMargin,
            this.Detail,
            this.ReportHeader,
            this.GroupFooter1});
            this.ComponentStorage.AddRange(new System.ComponentModel.IComponent[] {
            this.sqlDataSource1});
            this.Font = new DevExpress.Drawing.DXFont("Arial", 9.75F);
            this.Landscape = true;
            this.Margins = new DevExpress.Drawing.DXMargins(1, 1, 29, 30);
            this.PageHeight = 1169;
            this.PageWidth = 1654;
            this.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.A3;
            this.Parameters.AddRange(new DevExpress.XtraReports.Parameters.Parameter[] {
            this.StartDate,
            this.EndDate});
            this.Version = "19.1";
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

    }

    #endregion
}
