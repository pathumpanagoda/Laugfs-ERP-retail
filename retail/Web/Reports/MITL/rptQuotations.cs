using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

/// <summary>
/// Summary description for rptQuotations
/// </summary>
public class rptQuotations : DevExpress.XtraReports.UI.XtraReport
{
    private DevExpress.DataAccess.Sql.SqlDataSource sqlDataSource1;
    private XRControlStyle Title;
    private XRControlStyle DetailCaption1;
    private XRControlStyle DetailData1;
    private XRControlStyle DetailData3_Odd;
    private XRControlStyle PageInfo;
    private TopMarginBand TopMargin;
    private BottomMarginBand BottomMargin;
    private XRPageInfo pageInfo1;
    private XRPageInfo pageInfo2;
    private ReportHeaderBand ReportHeader;
    private XRLabel label1;
    private DetailBand Detail;
    private DevExpress.XtraReports.Parameters.Parameter StartDate;
    private DevExpress.XtraReports.Parameters.Parameter EndDate;
    private DevExpress.XtraReports.Parameters.Parameter ProductIdList;
    private XRPivotGrid xrPivotGrid1;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldDeliveryTerm;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldLocalAgent;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldPaymentTerm;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldPrice;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldPRNCode;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldProductDescription;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldQuantity;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldSupplierName;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldMonthlyConsumption;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldLastPurchasePrice;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldCurrencyCode;
    private DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField fieldUnitOfMeasure;

    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    public rptQuotations()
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
            DevExpress.DataAccess.Sql.QueryParameter queryParameter3 = new DevExpress.DataAccess.Sql.QueryParameter();
            DevExpress.DataAccess.Sql.StoredProcQuery storedProcQuery2 = new DevExpress.DataAccess.Sql.StoredProcQuery();
            DevExpress.DataAccess.Sql.QueryParameter queryParameter4 = new DevExpress.DataAccess.Sql.QueryParameter();
            DevExpress.DataAccess.Sql.QueryParameter queryParameter5 = new DevExpress.DataAccess.Sql.QueryParameter();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(rptQuotations));
            DevExpress.XtraReports.Parameters.DynamicListLookUpSettings dynamicListLookUpSettings1 = new DevExpress.XtraReports.Parameters.DynamicListLookUpSettings();
            this.sqlDataSource1 = new DevExpress.DataAccess.Sql.SqlDataSource(this.components);
            this.Title = new DevExpress.XtraReports.UI.XRControlStyle();
            this.DetailCaption1 = new DevExpress.XtraReports.UI.XRControlStyle();
            this.DetailData1 = new DevExpress.XtraReports.UI.XRControlStyle();
            this.DetailData3_Odd = new DevExpress.XtraReports.UI.XRControlStyle();
            this.PageInfo = new DevExpress.XtraReports.UI.XRControlStyle();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.pageInfo1 = new DevExpress.XtraReports.UI.XRPageInfo();
            this.pageInfo2 = new DevExpress.XtraReports.UI.XRPageInfo();
            this.ReportHeader = new DevExpress.XtraReports.UI.ReportHeaderBand();
            this.xrPivotGrid1 = new DevExpress.XtraReports.UI.XRPivotGrid();
            this.fieldDeliveryTerm = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.fieldLocalAgent = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.fieldPaymentTerm = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.fieldPrice = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.fieldPRNCode = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.fieldProductDescription = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.fieldQuantity = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.fieldSupplierName = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.fieldMonthlyConsumption = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.fieldLastPurchasePrice = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.fieldCurrencyCode = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.fieldUnitOfMeasure = new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField();
            this.label1 = new DevExpress.XtraReports.UI.XRLabel();
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.StartDate = new DevExpress.XtraReports.Parameters.Parameter();
            this.EndDate = new DevExpress.XtraReports.Parameters.Parameter();
            this.ProductIdList = new DevExpress.XtraReports.Parameters.Parameter();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // sqlDataSource1
            // 
            this.sqlDataSource1.ConnectionName = "MarangoniERP";
            this.sqlDataSource1.Name = "sqlDataSource1";
            storedProcQuery1.Name = "rptQuotations";
            queryParameter1.Name = "@StartDate";
            queryParameter1.Type = typeof(DevExpress.DataAccess.Expression);
            queryParameter1.Value = new DevExpress.DataAccess.Expression("?StartDate", typeof(System.DateTime));
            queryParameter2.Name = "@EndDate";
            queryParameter2.Type = typeof(DevExpress.DataAccess.Expression);
            queryParameter2.Value = new DevExpress.DataAccess.Expression("?EndDate", typeof(System.DateTime));
            queryParameter3.Name = "@ProductIdList";
            queryParameter3.Type = typeof(DevExpress.DataAccess.Expression);
            queryParameter3.Value = new DevExpress.DataAccess.Expression("?ProductIdList", typeof(string));
            storedProcQuery1.Parameters.Add(queryParameter1);
            storedProcQuery1.Parameters.Add(queryParameter2);
            storedProcQuery1.Parameters.Add(queryParameter3);
            storedProcQuery1.StoredProcName = "rptQuotations";
            storedProcQuery2.Name = "GetProducts";
            queryParameter4.Name = "@CategoryEnumList";
            queryParameter4.Type = typeof(string);
            queryParameter4.ValueInfo = "0";
            queryParameter5.Name = "@IsAllSupported";
            queryParameter5.Type = typeof(bool);
            queryParameter5.ValueInfo = "True";
            storedProcQuery2.Parameters.Add(queryParameter4);
            storedProcQuery2.Parameters.Add(queryParameter5);
            storedProcQuery2.StoredProcName = "GetProducts";
            this.sqlDataSource1.Queries.AddRange(new DevExpress.DataAccess.Sql.SqlQuery[] {
            storedProcQuery1,
            storedProcQuery2});
            this.sqlDataSource1.ResultSchemaSerializable = resources.GetString("sqlDataSource1.ResultSchemaSerializable");
            // 
            // Title
            // 
            this.Title.BackColor = System.Drawing.Color.Transparent;
            this.Title.BorderColor = System.Drawing.Color.Black;
            this.Title.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.Title.BorderWidth = 1F;
            this.Title.Font = new DevExpress.Drawing.DXFont("Arial", 14.25F);
            this.Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.Title.Name = "Title";
            // 
            // DetailCaption1
            // 
            this.DetailCaption1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.DetailCaption1.BorderColor = System.Drawing.Color.White;
            this.DetailCaption1.Borders = DevExpress.XtraPrinting.BorderSide.Left;
            this.DetailCaption1.BorderWidth = 2F;
            this.DetailCaption1.Font = new DevExpress.Drawing.DXFont("Arial", 8.25F, DevExpress.Drawing.DXFontStyle.Bold);
            this.DetailCaption1.ForeColor = System.Drawing.Color.White;
            this.DetailCaption1.Name = "DetailCaption1";
            this.DetailCaption1.Padding = new DevExpress.XtraPrinting.PaddingInfo(6, 6, 0, 0, 100F);
            this.DetailCaption1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // DetailData1
            // 
            this.DetailData1.BorderColor = System.Drawing.Color.Transparent;
            this.DetailData1.Borders = DevExpress.XtraPrinting.BorderSide.Left;
            this.DetailData1.BorderWidth = 2F;
            this.DetailData1.Font = new DevExpress.Drawing.DXFont("Arial", 8.25F);
            this.DetailData1.ForeColor = System.Drawing.Color.Black;
            this.DetailData1.Name = "DetailData1";
            this.DetailData1.Padding = new DevExpress.XtraPrinting.PaddingInfo(6, 6, 0, 0, 100F);
            this.DetailData1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // DetailData3_Odd
            // 
            this.DetailData3_Odd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(231)))), ((int)(((byte)(231)))));
            this.DetailData3_Odd.BorderColor = System.Drawing.Color.Transparent;
            this.DetailData3_Odd.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.DetailData3_Odd.BorderWidth = 1F;
            this.DetailData3_Odd.Font = new DevExpress.Drawing.DXFont("Arial", 8.25F);
            this.DetailData3_Odd.ForeColor = System.Drawing.Color.Black;
            this.DetailData3_Odd.Name = "DetailData3_Odd";
            this.DetailData3_Odd.Padding = new DevExpress.XtraPrinting.PaddingInfo(6, 6, 0, 0, 100F);
            this.DetailData3_Odd.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // PageInfo
            // 
            this.PageInfo.Font = new DevExpress.Drawing.DXFont("Arial", 8.25F, DevExpress.Drawing.DXFontStyle.Bold);
            this.PageInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
            this.PageInfo.Name = "PageInfo";
            this.PageInfo.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            // 
            // TopMargin
            // 
            this.TopMargin.HeightF = 26F;
            this.TopMargin.Name = "TopMargin";
            // 
            // BottomMargin
            // 
            this.BottomMargin.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.pageInfo1,
            this.pageInfo2});
            this.BottomMargin.HeightF = 52F;
            this.BottomMargin.Name = "BottomMargin";
            // 
            // pageInfo1
            // 
            this.pageInfo1.LocationFloat = new DevExpress.Utils.PointFloat(6.00001F, 6.00001F);
            this.pageInfo1.Name = "pageInfo1";
            this.pageInfo1.PageInfo = DevExpress.XtraPrinting.PageInfo.DateTime;
            this.pageInfo1.SizeF = new System.Drawing.SizeF(94.20834F, 23F);
            this.pageInfo1.StyleName = "PageInfo";
            // 
            // pageInfo2
            // 
            this.pageInfo2.LocationFloat = new DevExpress.Utils.PointFloat(110.6667F, 6.00001F);
            this.pageInfo2.Name = "pageInfo2";
            this.pageInfo2.SizeF = new System.Drawing.SizeF(77.54163F, 23F);
            this.pageInfo2.StyleName = "PageInfo";
            this.pageInfo2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            this.pageInfo2.TextFormatString = "Page {0} of {1}";
            // 
            // ReportHeader
            // 
            this.ReportHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrPivotGrid1,
            this.label1});
            this.ReportHeader.HeightF = 160F;
            this.ReportHeader.Name = "ReportHeader";
            // 
            // xrPivotGrid1
            // 
            this.xrPivotGrid1.Appearance.Cell.Font = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            this.xrPivotGrid1.Appearance.CustomTotalCell.Font = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            this.xrPivotGrid1.Appearance.FieldHeader.Font = new DevExpress.Drawing.DXFont("Tahoma", 8.25F, DevExpress.Drawing.DXFontStyle.Bold);
            this.xrPivotGrid1.Appearance.FieldValue.Font = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            this.xrPivotGrid1.Appearance.FieldValueGrandTotal.Font = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            this.xrPivotGrid1.Appearance.FieldValueTotal.Font = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            this.xrPivotGrid1.Appearance.GrandTotalCell.Font = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            this.xrPivotGrid1.Appearance.Lines.Font = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            this.xrPivotGrid1.Appearance.TotalCell.Font = new DevExpress.Drawing.DXFont("Tahoma", 8.25F);
            this.xrPivotGrid1.DataMember = "rptQuotations";
            this.xrPivotGrid1.DataSource = this.sqlDataSource1;
            this.xrPivotGrid1.Fields.AddRange(new DevExpress.XtraReports.UI.PivotGrid.XRPivotGridField[] {
            this.fieldDeliveryTerm,
            this.fieldLocalAgent,
            this.fieldPaymentTerm,
            this.fieldPrice,
            this.fieldPRNCode,
            this.fieldProductDescription,
            this.fieldQuantity,
            this.fieldSupplierName,
            this.fieldMonthlyConsumption,
            this.fieldLastPurchasePrice,
            this.fieldCurrencyCode,
            this.fieldUnitOfMeasure});
            this.xrPivotGrid1.LocationFloat = new DevExpress.Utils.PointFloat(6.00001F, 67.70837F);
            this.xrPivotGrid1.Name = "xrPivotGrid1";
            this.xrPivotGrid1.OptionsPrint.FilterSeparatorBarPadding = 3;
            this.xrPivotGrid1.OptionsPrint.PrintFilterHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.xrPivotGrid1.OptionsView.ShowColumnGrandTotalHeader = false;
            this.xrPivotGrid1.OptionsView.ShowColumnGrandTotals = false;
            this.xrPivotGrid1.OptionsView.ShowColumnTotals = false;
            this.xrPivotGrid1.OptionsView.ShowDataHeaders = false;
            this.xrPivotGrid1.OptionsView.ShowFilterHeaders = false;
            this.xrPivotGrid1.OptionsView.ShowRowGrandTotalHeader = false;
            this.xrPivotGrid1.OptionsView.ShowRowGrandTotals = false;
            this.xrPivotGrid1.OptionsView.ShowRowTotals = false;
            this.xrPivotGrid1.SizeF = new System.Drawing.SizeF(921.125F, 88.54165F);
            this.xrPivotGrid1.CustomSummary += new System.EventHandler<DevExpress.XtraReports.UI.PivotGrid.PivotGridCustomSummaryEventArgs>(this.xrPivotGrid1_CustomSummary);
            // 
            // fieldDeliveryTerm
            // 
            this.fieldDeliveryTerm.Appearance.FieldHeader.WordWrap = true;
            this.fieldDeliveryTerm.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            this.fieldDeliveryTerm.AreaIndex = 3;
            this.fieldDeliveryTerm.FieldName = "DeliveryTerm";
            this.fieldDeliveryTerm.Name = "fieldDeliveryTerm";
            this.fieldDeliveryTerm.SummaryType = DevExpress.Data.PivotGrid.PivotSummaryType.Max;
            this.fieldDeliveryTerm.TotalsVisibility = DevExpress.XtraPivotGrid.PivotTotalsVisibility.None;
            this.fieldDeliveryTerm.ValueFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.fieldDeliveryTerm.Width = 80;
            // 
            // fieldLocalAgent
            // 
            this.fieldLocalAgent.Appearance.FieldValue.WordWrap = true;
            this.fieldLocalAgent.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            this.fieldLocalAgent.AreaIndex = 0;
            this.fieldLocalAgent.FieldName = "LocalAgent";
            this.fieldLocalAgent.Name = "fieldLocalAgent";
            this.fieldLocalAgent.SortBySummaryInfo.SummaryType = DevExpress.Data.PivotGrid.PivotSummaryType.Min;
            this.fieldLocalAgent.SummaryType = DevExpress.Data.PivotGrid.PivotSummaryType.Max;
            this.fieldLocalAgent.TotalsVisibility = DevExpress.XtraPivotGrid.PivotTotalsVisibility.None;
            this.fieldLocalAgent.Width = 200;
            // 
            // fieldPaymentTerm
            // 
            this.fieldPaymentTerm.Appearance.FieldHeader.WordWrap = true;
            this.fieldPaymentTerm.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            this.fieldPaymentTerm.AreaIndex = 4;
            this.fieldPaymentTerm.FieldName = "PaymentTerm";
            this.fieldPaymentTerm.Name = "fieldPaymentTerm";
            this.fieldPaymentTerm.SortBySummaryInfo.SummaryType = DevExpress.Data.PivotGrid.PivotSummaryType.Min;
            this.fieldPaymentTerm.SummaryType = DevExpress.Data.PivotGrid.PivotSummaryType.Max;
            this.fieldPaymentTerm.Width = 80;
            // 
            // fieldPrice
            // 
            this.fieldPrice.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            this.fieldPrice.AreaIndex = 2;
            this.fieldPrice.CellFormat.FormatString = "#,##0.00";
            this.fieldPrice.CellFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.fieldPrice.FieldName = "Price";
            this.fieldPrice.Name = "fieldPrice";
            this.fieldPrice.ValueFormat.FormatString = "#,##0.00";
            this.fieldPrice.ValueFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.fieldPrice.Width = 50;
            // 
            // fieldPRNCode
            // 
            this.fieldPRNCode.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldPRNCode.AreaIndex = 0;
            this.fieldPRNCode.FieldName = "PRNCode";
            this.fieldPRNCode.Name = "fieldPRNCode";
            this.fieldPRNCode.Width = 80;
            // 
            // fieldProductDescription
            // 
            this.fieldProductDescription.Appearance.FieldValue.WordWrap = true;
            this.fieldProductDescription.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldProductDescription.AreaIndex = 1;
            this.fieldProductDescription.FieldName = "ProductDescription";
            this.fieldProductDescription.Name = "fieldProductDescription";
            this.fieldProductDescription.Width = 300;
            // 
            // fieldQuantity
            // 
            this.fieldQuantity.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            this.fieldQuantity.AreaIndex = 6;
            this.fieldQuantity.CellFormat.FormatString = "#,##0";
            this.fieldQuantity.CellFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.fieldQuantity.FieldName = "Quantity";
            this.fieldQuantity.Name = "fieldQuantity";
            this.fieldQuantity.Width = 50;
            // 
            // fieldSupplierName
            // 
            this.fieldSupplierName.Area = DevExpress.XtraPivotGrid.PivotArea.ColumnArea;
            this.fieldSupplierName.AreaIndex = 0;
            this.fieldSupplierName.FieldName = "SupplierName";
            this.fieldSupplierName.Name = "fieldSupplierName";
            // 
            // fieldMonthlyConsumption
            // 
            this.fieldMonthlyConsumption.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldMonthlyConsumption.AreaIndex = 2;
            this.fieldMonthlyConsumption.FieldName = "MonthlyConsumption";
            this.fieldMonthlyConsumption.Name = "fieldMonthlyConsumption";
            // 
            // fieldLastPurchasePrice
            // 
            this.fieldLastPurchasePrice.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldLastPurchasePrice.AreaIndex = 3;
            this.fieldLastPurchasePrice.FieldName = "LastPurchasePrice";
            this.fieldLastPurchasePrice.Name = "fieldLastPurchasePrice";
            // 
            // fieldCurrencyCode
            // 
            this.fieldCurrencyCode.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            this.fieldCurrencyCode.AreaIndex = 1;
            this.fieldCurrencyCode.Caption = "Currency";
            this.fieldCurrencyCode.FieldName = "CurrencyCode";
            this.fieldCurrencyCode.Name = "fieldCurrencyCode";
            this.fieldCurrencyCode.SummaryType = DevExpress.Data.PivotGrid.PivotSummaryType.Max;
            this.fieldCurrencyCode.Width = 70;
            // 
            // fieldUnitOfMeasure
            // 
            this.fieldUnitOfMeasure.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            this.fieldUnitOfMeasure.AreaIndex = 5;
            this.fieldUnitOfMeasure.Caption = "UOM";
            this.fieldUnitOfMeasure.FieldName = "UnitOfMeasure";
            this.fieldUnitOfMeasure.Name = "fieldUnitOfMeasure";
            this.fieldUnitOfMeasure.SummaryType = DevExpress.Data.PivotGrid.PivotSummaryType.Max;
            this.fieldUnitOfMeasure.Width = 60;
            // 
            // label1
            // 
            this.label1.LocationFloat = new DevExpress.Utils.PointFloat(6F, 6F);
            this.label1.Name = "label1";
            this.label1.SizeF = new System.Drawing.SizeF(665F, 24.19433F);
            this.label1.StyleName = "Title";
            this.label1.Text = "Quotations";
            // 
            // Detail
            // 
            this.Detail.HeightF = 0.8749962F;
            this.Detail.Name = "Detail";
            // 
            // StartDate
            // 
            this.StartDate.AllowNull = true;
            this.StartDate.Description = "StartDate";
            this.StartDate.Name = "StartDate";
            this.StartDate.Type = typeof(System.DateTime);
            // 
            // EndDate
            // 
            this.EndDate.AllowNull = true;
            this.EndDate.Description = "EndDate";
            this.EndDate.Name = "EndDate";
            this.EndDate.Type = typeof(System.DateTime);
            // 
            // ProductIdList
            // 
            this.ProductIdList.Description = "Product";
            dynamicListLookUpSettings1.DataMember = "GetProducts";
            dynamicListLookUpSettings1.DataSource = this.sqlDataSource1;
            dynamicListLookUpSettings1.DisplayMember = "Description";
            dynamicListLookUpSettings1.ValueMember = "Id";
            this.ProductIdList.LookUpSettings = dynamicListLookUpSettings1;
            this.ProductIdList.Name = "ProductIdList";
            // 
            // rptQuotations
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.TopMargin,
            this.BottomMargin,
            this.ReportHeader,
            this.Detail});
            this.ComponentStorage.AddRange(new System.ComponentModel.IComponent[] {
            this.sqlDataSource1});
            this.DataMember = "rptQuotations";
            this.DataSource = this.sqlDataSource1;
            this.Font = new DevExpress.Drawing.DXFont("Arial", 9.75F);
            this.Margins = new DevExpress.Drawing.DXMargins(20, 20, 26, 52);
            this.PageWidth = 4200;
            this.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
            this.Parameters.AddRange(new DevExpress.XtraReports.Parameters.Parameter[] {
            this.StartDate,
            this.EndDate,
            this.ProductIdList});
            this.StyleSheet.AddRange(new DevExpress.XtraReports.UI.XRControlStyle[] {
            this.Title,
            this.DetailCaption1,
            this.DetailData1,
            this.DetailData3_Odd,
            this.PageInfo});
            this.Version = "19.1";
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

    }

    #endregion

    private void xrPivotGrid1_CustomSummary(object sender, DevExpress.XtraReports.UI.PivotGrid.PivotGridCustomSummaryEventArgs e)
    {
        if(e.FieldName.Equals("LocalAgent"))
        {
            e.CustomValue = e.ColumnFieldValue;
        }
        //if (e.FieldName.Equals("PaymentTerm"))
        //{
        //    e.CustomValue = e.ColumnFieldValue;
        //}
        //if (e.FieldName.Equals("DeliveryTerm"))
        //{
        //    e.CustomValue = e.ColumnFieldValue;
        //}
    }
}
