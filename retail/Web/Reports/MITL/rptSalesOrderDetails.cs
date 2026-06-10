using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

/// <summary>
/// Summary description for rptSalesOrderDetails
/// </summary>
public class rptSalesOrderDetails : DevExpress.XtraReports.UI.XtraReport
{
    private TopMarginBand TopMargin;
    private BottomMarginBand BottomMargin;
    private DetailBand Detail;
    private XRPivotGrid xrPivotGrid1;
    private DevExpress.DataAccess.Sql.SqlDataSource sqlDataSource1;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldDocDate;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldCustomerCode;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldCustomerName;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldReferenceNumber;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldProductCode;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldProductDescription;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldQuantity;
    private DevExpress.XtraReports.Parameters.Parameter StartDate;
    private DevExpress.XtraReports.Parameters.Parameter EndDate;
    private ReportHeaderBand ReportHeader;
    private XRLabel label1;
    private PageFooterBand PageFooter;
    private XRPageInfo pageInfo1;
    private XRPageInfo pageInfo2;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldGrossWeight;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldNetWeight;

    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    public rptSalesOrderDetails()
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(rptSalesOrderDetails));
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.xrPivotGrid1 = new DevExpress.XtraReports.UI.XRPivotGrid();
            this.sqlDataSource1 = new DevExpress.DataAccess.Sql.SqlDataSource(this.components);
            this.fieldDocDate = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.fieldCustomerCode = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.fieldCustomerName = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.fieldReferenceNumber = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.fieldProductCode = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.fieldProductDescription = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.fieldQuantity = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.fieldGrossWeight = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.StartDate = new DevExpress.XtraReports.Parameters.Parameter();
            this.EndDate = new DevExpress.XtraReports.Parameters.Parameter();
            this.ReportHeader = new DevExpress.XtraReports.UI.ReportHeaderBand();
            this.label1 = new DevExpress.XtraReports.UI.XRLabel();
            this.PageFooter = new DevExpress.XtraReports.UI.PageFooterBand();
            this.pageInfo1 = new DevExpress.XtraReports.UI.XRPageInfo();
            this.pageInfo2 = new DevExpress.XtraReports.UI.XRPageInfo();
            this.fieldNetWeight = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // TopMargin
            // 
            this.TopMargin.HeightF = 40.625F;
            this.TopMargin.Name = "TopMargin";
            // 
            // BottomMargin
            // 
            this.BottomMargin.HeightF = 41.66667F;
            this.BottomMargin.Name = "BottomMargin";
            // 
            // Detail
            // 
            this.Detail.HeightF = 0F;
            this.Detail.Name = "Detail";
            // 
            // xrPivotGrid1
            // 
            this.xrPivotGrid1.Appearance.Cell.Font = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            this.xrPivotGrid1.Appearance.Cell.WordWrap = true;
            this.xrPivotGrid1.Appearance.CustomTotalCell.Font = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            this.xrPivotGrid1.Appearance.FieldHeader.Font = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            this.xrPivotGrid1.Appearance.FieldHeader.WordWrap = true;
            this.xrPivotGrid1.Appearance.FieldValue.Font = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            this.xrPivotGrid1.Appearance.FieldValueGrandTotal.Font = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            this.xrPivotGrid1.Appearance.FieldValueTotal.Font = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            this.xrPivotGrid1.Appearance.GrandTotalCell.Font = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            this.xrPivotGrid1.Appearance.GrandTotalCell.WordWrap = true;
            this.xrPivotGrid1.Appearance.Lines.Font = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            this.xrPivotGrid1.Appearance.TotalCell.Font = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            this.xrPivotGrid1.DataMember = "rptSalesOrderDetailed";
            this.xrPivotGrid1.DataSource = this.sqlDataSource1;
            this.xrPivotGrid1.Fields.AddRange(new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField[] {
            this.fieldDocDate,
            this.fieldCustomerCode,
            this.fieldCustomerName,
            this.fieldReferenceNumber,
            this.fieldProductCode,
            this.fieldProductDescription,
            this.fieldQuantity,
            this.fieldNetWeight,
            this.fieldGrossWeight});
            this.xrPivotGrid1.LocationFloat = new DevExpress.Utils.PointFloat(9.999974F, 77.70834F);
            this.xrPivotGrid1.Name = "xrPivotGrid1";
            this.xrPivotGrid1.OptionsPrint.FilterSeparatorBarPadding = 3;
            this.xrPivotGrid1.OptionsPrint.PrintColumnHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.xrPivotGrid1.OptionsPrint.PrintDataHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.xrPivotGrid1.OptionsPrint.PrintFilterHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.xrPivotGrid1.OptionsView.ShowColumnTotals = false;
            this.xrPivotGrid1.SizeF = new System.Drawing.SizeF(809.1667F, 79.99997F);
            // 
            // sqlDataSource1
            // 
            this.sqlDataSource1.ConnectionName = "MarangoniERPConnectionString";
            this.sqlDataSource1.Name = "sqlDataSource1";
            storedProcQuery1.Name = "rptSalesOrderDetailed";
            queryParameter1.Name = "@StartDate";
            queryParameter1.Type = typeof(DevExpress.DataAccess.Expression);
            queryParameter1.Value = new DevExpress.DataAccess.Expression("?StartDate", typeof(System.DateTime));
            queryParameter2.Name = "@EndDate";
            queryParameter2.Type = typeof(DevExpress.DataAccess.Expression);
            queryParameter2.Value = new DevExpress.DataAccess.Expression("?EndDate", typeof(System.DateTime));
            storedProcQuery1.Parameters.Add(queryParameter1);
            storedProcQuery1.Parameters.Add(queryParameter2);
            storedProcQuery1.StoredProcName = "rptSalesOrderDetailed";
            this.sqlDataSource1.Queries.AddRange(new DevExpress.DataAccess.Sql.SqlQuery[] {
            storedProcQuery1});
            this.sqlDataSource1.ResultSchemaSerializable = resources.GetString("sqlDataSource1.ResultSchemaSerializable");
            // 
            // fieldDocDate
            // 
            this.fieldDocDate.Area = DevExpress.XtraPivotGrid.PivotArea.ColumnArea;
            this.fieldDocDate.AreaIndex = 0;
            this.fieldDocDate.CellFormat.FormatString = "yyyyMMdd";
            this.fieldDocDate.CellFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.fieldDocDate.FieldName = "DocDate";
            this.fieldDocDate.Name = "fieldDocDate";
            this.fieldDocDate.ValueFormat.FormatString = "yyyy-MM-dd";
            this.fieldDocDate.ValueFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            // 
            // fieldCustomerCode
            // 
            this.fieldCustomerCode.Area = DevExpress.XtraPivotGrid.PivotArea.ColumnArea;
            this.fieldCustomerCode.AreaIndex = 1;
            this.fieldCustomerCode.FieldName = "CustomerCode";
            this.fieldCustomerCode.Name = "fieldCustomerCode";
            // 
            // fieldCustomerName
            // 
            this.fieldCustomerName.Area = DevExpress.XtraPivotGrid.PivotArea.ColumnArea;
            this.fieldCustomerName.AreaIndex = 2;
            this.fieldCustomerName.FieldName = "CustomerName";
            this.fieldCustomerName.Name = "fieldCustomerName";
            this.fieldCustomerName.Width = 200;
            // 
            // fieldReferenceNumber
            // 
            this.fieldReferenceNumber.Area = DevExpress.XtraPivotGrid.PivotArea.ColumnArea;
            this.fieldReferenceNumber.AreaIndex = 3;
            this.fieldReferenceNumber.FieldName = "ReferenceNumber";
            this.fieldReferenceNumber.Name = "fieldReferenceNumber";
            // 
            // fieldProductCode
            // 
            this.fieldProductCode.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldProductCode.AreaIndex = 0;
            this.fieldProductCode.FieldName = "ProductCode";
            this.fieldProductCode.Name = "fieldProductCode";
            // 
            // fieldProductDescription
            // 
            this.fieldProductDescription.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldProductDescription.AreaIndex = 1;
            this.fieldProductDescription.FieldName = "ProductDescription";
            this.fieldProductDescription.Name = "fieldProductDescription";
            this.fieldProductDescription.Width = 300;
            // 
            // fieldQuantity
            // 
            this.fieldQuantity.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            this.fieldQuantity.AreaIndex = 0;
            this.fieldQuantity.CellFormat.FormatString = "#,##0";
            this.fieldQuantity.CellFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.fieldQuantity.FieldName = "Quantity";
            this.fieldQuantity.Name = "fieldQuantity";
            this.fieldQuantity.ValueFormat.FormatString = "#,##0";
            this.fieldQuantity.ValueFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.fieldQuantity.Width = 70;
            // 
            // fieldGrossWeight
            // 
            this.fieldGrossWeight.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            this.fieldGrossWeight.AreaIndex = 2;
            this.fieldGrossWeight.CellFormat.FormatString = "#,##0.00";
            this.fieldGrossWeight.CellFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.fieldGrossWeight.FieldName = "GrossWeight";
            this.fieldGrossWeight.Name = "fieldGrossWeight";
            this.fieldGrossWeight.ValueFormat.FormatString = "#,##0.00";
            this.fieldGrossWeight.ValueFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.fieldGrossWeight.Width = 70;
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
            // ReportHeader
            // 
            this.ReportHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrPivotGrid1,
            this.label1});
            this.ReportHeader.HeightF = 173.9583F;
            this.ReportHeader.Name = "ReportHeader";
            // 
            // label1
            // 
            this.label1.Font = new DevExpress.Drawing.DXFont("Arial", 24F);
            this.label1.LocationFloat = new DevExpress.Utils.PointFloat(6.00001F, 6.00001F);
            this.label1.Name = "label1";
            this.label1.SizeF = new System.Drawing.SizeF(408.75F, 42.33332F);
            this.label1.StylePriority.UseFont = false;
            this.label1.Text = "Sales Order Detail Report";
            // 
            // PageFooter
            // 
            this.PageFooter.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.pageInfo1,
            this.pageInfo2});
            this.PageFooter.HeightF = 43.75F;
            this.PageFooter.Name = "PageFooter";
            // 
            // pageInfo1
            // 
            this.pageInfo1.Font = new DevExpress.Drawing.DXFont("Arial", 8F);
            this.pageInfo1.LocationFloat = new DevExpress.Utils.PointFloat(9.999974F, 10.00001F);
            this.pageInfo1.Name = "pageInfo1";
            this.pageInfo1.PageInfo = DevExpress.XtraPrinting.PageInfo.DateTime;
            this.pageInfo1.SizeF = new System.Drawing.SizeF(105.875F, 23F);
            this.pageInfo1.StylePriority.UseFont = false;
            // 
            // pageInfo2
            // 
            this.pageInfo2.Font = new DevExpress.Drawing.DXFont("Arial", 8F);
            this.pageInfo2.LocationFloat = new DevExpress.Utils.PointFloat(115.875F, 10.00001F);
            this.pageInfo2.Name = "pageInfo2";
            this.pageInfo2.SizeF = new System.Drawing.SizeF(77.54163F, 23F);
            this.pageInfo2.StylePriority.UseFont = false;
            this.pageInfo2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            this.pageInfo2.TextFormatString = "Page {0} of {1}";
            // 
            // fieldNetWeight
            // 
            this.fieldNetWeight.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            this.fieldNetWeight.AreaIndex = 1;
            this.fieldNetWeight.CellFormat.FormatString = "#,##0.00";
            this.fieldNetWeight.CellFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.fieldNetWeight.FieldName = "NetWeight";
            this.fieldNetWeight.Name = "fieldNetWeight";
            this.fieldNetWeight.ValueFormat.FormatString = "#,##0.00";
            this.fieldNetWeight.ValueFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.fieldNetWeight.Width = 70;
            // 
            // rptSalesOrderDetails
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.TopMargin,
            this.BottomMargin,
            this.Detail,
            this.ReportHeader,
            this.PageFooter});
            this.ComponentStorage.AddRange(new System.ComponentModel.IComponent[] {
            this.sqlDataSource1});
            this.DataMember = "rptSalesOrderDetailed";
            this.DataSource = this.sqlDataSource1;
            this.Font = new DevExpress.Drawing.DXFont("Arial", 9.75F);
            this.Landscape = true;
            this.Margins = new DevExpress.Drawing.DXMargins(100, 100, 41, 42);
            this.PageHeight = 850;
            this.PageWidth = 3000;
            this.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
            this.Parameters.AddRange(new DevExpress.XtraReports.Parameters.Parameter[] {
            this.StartDate,
            this.EndDate});
            this.Version = "19.1";
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

    }

    #endregion
}
