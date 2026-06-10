public partial class Cheque_Sothys : DevExpress.XtraReports.UI.XtraReport
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    public Cheque_Sothys(int outboundPaymentId)
    {
        InitializeComponent();
        OutboundPaymentId.Value = outboundPaymentId;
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Cheque_Sothys));
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.xrCharacterComb3 = new DevExpress.XtraReports.UI.XRCharacterComb();
            this.xrCharacterComb2 = new DevExpress.XtraReports.UI.XRCharacterComb();
            this.xrCharacterComb1 = new DevExpress.XtraReports.UI.XRCharacterComb();
            this.xrLabel3 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel2 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel1 = new DevExpress.XtraReports.UI.XRLabel();
            this.OutboundPaymentId = new DevExpress.XtraReports.Parameters.Parameter();
            this.sqlDataSource1 = new DevExpress.DataAccess.Sql.SqlDataSource(this.components);
            this.xrControlStyle1 = new DevExpress.XtraReports.UI.XRControlStyle();
            this.Payee = new DevExpress.XtraReports.UI.CalculatedField();
            this.AmountInCaps = new DevExpress.XtraReports.UI.CalculatedField();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // TopMargin
            // 
            this.TopMargin.Dpi = 254F;
            this.TopMargin.HeightF = 0F;
            this.TopMargin.Name = "TopMargin";
            // 
            // BottomMargin
            // 
            this.BottomMargin.Dpi = 254F;
            this.BottomMargin.HeightF = 4F;
            this.BottomMargin.Name = "BottomMargin";
            this.BottomMargin.SnapLinePadding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrCharacterComb3,
            this.xrCharacterComb2,
            this.xrCharacterComb1,
            this.xrLabel3,
            this.xrLabel2,
            this.xrLabel1});
            this.Detail.Dpi = 254F;
            this.Detail.HeightF = 804.3333F;
            this.Detail.HierarchyPrintOptions.Indent = 50.8F;
            this.Detail.Name = "Detail";
            // 
            // xrCharacterComb3
            // 
            this.xrCharacterComb3.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.xrCharacterComb3.CellHeight = 63.5F;
            this.xrCharacterComb3.CellSizeMode = DevExpress.XtraPrinting.SizeMode.Custom;
            this.xrCharacterComb3.CellWidth = 70.5F;
            this.xrCharacterComb3.Dpi = 254F;
            this.xrCharacterComb3.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[ChequeDate]")});
            this.xrCharacterComb3.Font = new DevExpress.Drawing.DXFont("Arial", 13.8F, DevExpress.Drawing.DXFontStyle.Bold);
            this.xrCharacterComb3.LocationFloat = new DevExpress.Utils.PointFloat(1592.35F, 36.88016F);
            this.xrCharacterComb3.Multiline = true;
            this.xrCharacterComb3.Name = "xrCharacterComb3";
            this.xrCharacterComb3.SizeF = new System.Drawing.SizeF(175.6832F, 71.11983F);
            this.xrCharacterComb3.StylePriority.UseBorders = false;
            this.xrCharacterComb3.StylePriority.UseFont = false;
            this.xrCharacterComb3.Text = "[]";
            this.xrCharacterComb3.TextFormatString = "{0:yy}";
            // 
            // xrCharacterComb2
            // 
            this.xrCharacterComb2.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.xrCharacterComb2.CellHeight = 63.5F;
            this.xrCharacterComb2.CellSizeMode = DevExpress.XtraPrinting.SizeMode.Custom;
            this.xrCharacterComb2.CellWidth = 70.5F;
            this.xrCharacterComb2.Dpi = 254F;
            this.xrCharacterComb2.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[ChequeDate]")});
            this.xrCharacterComb2.Font = new DevExpress.Drawing.DXFont("Arial", 13.8F, DevExpress.Drawing.DXFontStyle.Bold);
            this.xrCharacterComb2.LocationFloat = new DevExpress.Utils.PointFloat(1342.733F, 36.88016F);
            this.xrCharacterComb2.Multiline = true;
            this.xrCharacterComb2.Name = "xrCharacterComb2";
            this.xrCharacterComb2.SizeF = new System.Drawing.SizeF(175.6832F, 71.11983F);
            this.xrCharacterComb2.StylePriority.UseBorders = false;
            this.xrCharacterComb2.StylePriority.UseFont = false;
            this.xrCharacterComb2.Text = "[]";
            this.xrCharacterComb2.TextFormatString = "{0:MM}";
            // 
            // xrCharacterComb1
            // 
            this.xrCharacterComb1.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.xrCharacterComb1.CellHeight = 63.5F;
            this.xrCharacterComb1.CellSizeMode = DevExpress.XtraPrinting.SizeMode.Custom;
            this.xrCharacterComb1.CellWidth = 70.5F;
            this.xrCharacterComb1.Dpi = 254F;
            this.xrCharacterComb1.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[ChequeDate]")});
            this.xrCharacterComb1.Font = new DevExpress.Drawing.DXFont("Arial", 13.8F, DevExpress.Drawing.DXFontStyle.Bold);
            this.xrCharacterComb1.LocationFloat = new DevExpress.Utils.PointFloat(1209.35F, 36.88016F);
            this.xrCharacterComb1.Name = "xrCharacterComb1";
            this.xrCharacterComb1.SizeF = new System.Drawing.SizeF(175.6832F, 71.11983F);
            this.xrCharacterComb1.StylePriority.UseBorders = false;
            this.xrCharacterComb1.StylePriority.UseFont = false;
            this.xrCharacterComb1.Text = "[]";
            this.xrCharacterComb1.TextFormatString = "{0:dd}";
            // 
            // xrLabel3
            // 
            this.xrLabel3.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.xrLabel3.Dpi = 254F;
            this.xrLabel3.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[AmountWithAstric]")});
            this.xrLabel3.Font = new DevExpress.Drawing.DXFont("Arial", 13.8F, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, new DevExpress.Drawing.DXFontAdditionalProperty[] {new DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", ((byte)(0)))});
            this.xrLabel3.LocationFloat = new DevExpress.Utils.PointFloat(1144.884F, 345.8433F);
            this.xrLabel3.Multiline = true;
            this.xrLabel3.Name = "xrLabel3";
            this.xrLabel3.Padding = new DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254F);
            this.xrLabel3.SizeF = new System.Drawing.SizeF(575.2667F, 164.2531F);
            this.xrLabel3.StylePriority.UseBorders = false;
            this.xrLabel3.StylePriority.UseFont = false;
            this.xrLabel3.StylePriority.UseTextAlignment = false;
            this.xrLabel3.Text = "xrLabel1";
            this.xrLabel3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // xrLabel2
            // 
            this.xrLabel2.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.xrLabel2.Dpi = 254F;
            this.xrLabel2.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[AmountInCaps]")});
            this.xrLabel2.Font = new DevExpress.Drawing.DXFont("Arial", 10F, DevExpress.Drawing.DXFontStyle.Bold);
            this.xrLabel2.LocationFloat = new DevExpress.Utils.PointFloat(274.52F, 287.0933F);
            this.xrLabel2.Multiline = true;
            this.xrLabel2.Name = "xrLabel2";
            this.xrLabel2.Padding = new DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254F);
            this.xrLabel2.SizeF = new System.Drawing.SizeF(869.0673F, 176.9532F);
            this.xrLabel2.StylePriority.UseBorders = false;
            this.xrLabel2.StylePriority.UseFont = false;
            this.xrLabel2.StylePriority.UseTextAlignment = false;
            this.xrLabel2.Text = "xrLabel1";
            this.xrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // xrLabel1
            // 
            this.xrLabel1.Dpi = 254F;
            this.xrLabel1.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Payee]")});
            this.xrLabel1.Font = new DevExpress.Drawing.DXFont("Arial", 10.8F, DevExpress.Drawing.DXFontStyle.Bold, DevExpress.Drawing.DXGraphicsUnit.Point, new DevExpress.Drawing.DXFontAdditionalProperty[] {new DevExpress.Drawing.DXFontAdditionalProperty("GdiCharSet", ((byte)(0)))});
            this.xrLabel1.LocationFloat = new DevExpress.Utils.PointFloat(187.2501F, 177.24F);
            this.xrLabel1.Multiline = true;
            this.xrLabel1.Name = "xrLabel1";
            this.xrLabel1.Padding = new DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254F);
            this.xrLabel1.SizeF = new System.Drawing.SizeF(1563.9F, 85.93665F);
            this.xrLabel1.StylePriority.UseFont = false;
            this.xrLabel1.StylePriority.UseTextAlignment = false;
            this.xrLabel1.Text = "xrLabel1";
            this.xrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // OutboundPaymentId
            // 
            this.OutboundPaymentId.Description = "OutboundPaymentId";
            this.OutboundPaymentId.Name = "OutboundPaymentId";
            this.OutboundPaymentId.Type = typeof(int);
            this.OutboundPaymentId.ValueInfo = "3";
            this.OutboundPaymentId.Visible = false;
            // 
            // sqlDataSource1
            // 
            this.sqlDataSource1.ConnectionName = "MarangoniERPConnectionString";
            this.sqlDataSource1.Name = "sqlDataSource1";
            storedProcQuery1.Name = "OutboundChequePrint";
            queryParameter1.Name = "@OutboundPaymentId";
            queryParameter1.Type = typeof(DevExpress.DataAccess.Expression);
            queryParameter1.Value = new DevExpress.DataAccess.Expression("?OutboundPaymentId", typeof(int));
            storedProcQuery1.Parameters.Add(queryParameter1);
            storedProcQuery1.StoredProcName = "OutboundChequePrint";
            this.sqlDataSource1.Queries.AddRange(new DevExpress.DataAccess.Sql.SqlQuery[] {
            storedProcQuery1});
            this.sqlDataSource1.ResultSchemaSerializable = resources.GetString("sqlDataSource1.ResultSchemaSerializable");
            // 
            // xrControlStyle1
            // 
            this.xrControlStyle1.Name = "xrControlStyle1";
            this.xrControlStyle1.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254F);
            // 
            // Payee
            // 
            this.Payee.DataMember = "OutboundChequePrint";
            this.Payee.Expression = "Upper([PayeeName])";
            this.Payee.FieldType = DevExpress.XtraReports.UI.FieldType.String;
            this.Payee.Name = "Payee";
            // 
            // AmountInCaps
            // 
            this.AmountInCaps.DataMember = "OutboundChequePrint";
            this.AmountInCaps.Expression = "Replace(Upper([AmountInWords]), \'ONLY\', \'\')";
            this.AmountInCaps.FieldType = DevExpress.XtraReports.UI.FieldType.String;
            this.AmountInCaps.Name = "AmountInCaps";
            // 
            // Cheque_Sothys
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.TopMargin,
            this.BottomMargin,
            this.Detail});
            this.CalculatedFields.AddRange(new DevExpress.XtraReports.UI.CalculatedField[] {
            this.Payee,
            this.AmountInCaps});
            this.ComponentStorage.AddRange(new System.ComponentModel.IComponent[] {
            this.sqlDataSource1});
            this.DataMember = "OutboundChequePrint";
            this.DataSource = this.sqlDataSource1;
            this.Dpi = 254F;
            this.Font = new DevExpress.Drawing.DXFont("Arial", 9.75F);
            this.Margins = new DevExpress.Drawing.DXMargins(0, 0, 0, 4);
            this.PageHeight = 2794;
            this.PageWidth = 2159;
            this.Parameters.AddRange(new DevExpress.XtraReports.Parameters.Parameter[] {
            this.OutboundPaymentId});
            this.ReportUnit = DevExpress.XtraReports.UI.ReportUnit.TenthsOfAMillimeter;
            this.SnapGridSize = 25F;
            this.StyleSheet.AddRange(new DevExpress.XtraReports.UI.XRControlStyle[] {
            this.xrControlStyle1});
            this.Version = "19.1";
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

    }

    #endregion

    private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
    private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
    private DevExpress.XtraReports.UI.DetailBand Detail;
    private DevExpress.XtraReports.Parameters.Parameter OutboundPaymentId;
    private DevExpress.DataAccess.Sql.SqlDataSource sqlDataSource1;
    private DevExpress.XtraReports.UI.XRLabel xrLabel1;
    private DevExpress.XtraReports.UI.XRControlStyle xrControlStyle1;
    private DevExpress.XtraReports.UI.CalculatedField Payee;
    private DevExpress.XtraReports.UI.XRLabel xrLabel2;
    private DevExpress.XtraReports.UI.CalculatedField AmountInCaps;
    private DevExpress.XtraReports.UI.XRLabel xrLabel3;
    private DevExpress.XtraReports.UI.XRCharacterComb xrCharacterComb1;
    private DevExpress.XtraReports.UI.XRCharacterComb xrCharacterComb3;
    private DevExpress.XtraReports.UI.XRCharacterComb xrCharacterComb2;
}