using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Web.BLL
{
    public class ReportsBL
    {
        public static void GenerateLoadingPlanDetailsFile(
              DateTime startDate
            , DateTime endDate
            , string filePath)
        {
            int rowsPerSheet = 500000;
            DataTable ResultsData = new DataTable();
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["MarangoniERPConnectionString"].ConnectionString))
            {
                connection.Open();

                SqlCommand command = new SqlCommand("rptLoadingPlan", connection);
                var pstartDate = new SqlParameter("@StartDate", startDate);
                var pendDate = new SqlParameter("@EndDate", endDate);

                command.Parameters.Add(pstartDate);
                command.Parameters.Add(pendDate);

                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 300;

                SqlDataReader reader = command.ExecuteReader();
                if (!reader.HasRows)
                    throw new Exception("No records to download.");

                int c = 0;
                bool firstTime = true;

                //Get the Columns names, types, this will help
                //when we need to format the cells in the excel sheet.
                DataTable dtSchema = reader.GetSchemaTable();
                var listCols = new List<DataColumn>();
                if (dtSchema != null)
                {
                    foreach (DataRow drow in dtSchema.Rows)
                    {
                        string columnName = Convert.ToString(drow["ColumnName"]);
                        string displayText = "";
                        switch (columnName)
                        {
                            case "DocNumber": displayText = "Doc Number"; break;
                            case "DocDate": displayText = "Date"; break;
                            case "VersionNo": displayText = "Version No"; break;
                            case "GrossWeight": displayText = "Gross Weight"; break;
                            case "ShippingMode": displayText = "Shipping Mode"; break;
                            case "CustomerName": displayText = "Customer Name"; break;
                            case "PlannedShipmentDate": displayText = "Planned Shipment Date"; break;
                            case "ShippingAddress": displayText = "Ship To Name"; break;
                            case "BankAccountNumber": displayText = "Bank Account Number"; break;
                            case "BankAccountName": displayText = "Bank Account Name"; break;
                            case "BankAddress": displayText = "Bank Address"; break;
                            case "SWIFTCode": displayText = "SWIFT Code"; break;
                            case "SubmittedDate": displayText = "Submitted Date"; break;
                            case "DocStatus": displayText = "Doc Status"; break;
                            case "ProductCode": displayText = "Product Code"; break;
                            case "ProductDescription": displayText = "Product Description"; break;
                            case "Quantity": displayText = "Quantity"; break;
                            case "TotalNetWeight": displayText = "Total Net Weight"; break;
                            case "CustomerReferenceNo": displayText = "Customer Reference No"; break;
                            case "RefDocNumber": displayText = "Ref Doc Number"; break;
                            case "SerialNumber": displayText = "Serial Number"; break;
                        }

                        var column = new DataColumn(displayText, (Type)(drow["DataType"]));
                        column.Unique = (bool)drow["IsUnique"];
                        column.AllowDBNull = (bool)drow["AllowDBNull"];
                        column.AutoIncrement = (bool)drow["IsAutoIncrement"];
                        listCols.Add(column);
                        ResultsData.Columns.Add(column);
                    }
                }

                // Call Read before accessing data. 
                while (reader.Read())
                {
                    DataRow dataRow = ResultsData.NewRow();
                    for (int i = 0; i < listCols.Count; i++)
                    {
                        dataRow[(listCols[i])] = reader[i];
                    }
                    ResultsData.Rows.Add(dataRow);
                    c++;
                    if (c == rowsPerSheet)
                    {
                        c = 0;
                        UtilsBL.ExportToOxml(firstTime, filePath, ResultsData);
                        ResultsData.Clear();
                        firstTime = false;
                    }
                }

                if (ResultsData.Rows.Count > 0)
                {
                    UtilsBL.ExportToOxml(firstTime, filePath, ResultsData);
                    ResultsData.Clear();
                }
                // Call Close when done reading.
                reader.Close();
                connection.Close();
            }
        }

        public static void GenerateCommercialInvoiceDetailsFile(
              string customerIdList
            , string productBrandIdList
            , string produdctIdList
            , DateTime startDate
            , DateTime endDate
            , string filePath)
        {
            //var storageLoationIdString = string.Join(",", storageLocationIds);

            int rowsPerSheet = 500000;
            DataTable ResultsData = new DataTable();
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["MarangoniERPConnectionString"].ConnectionString))
            {
                connection.Open();

                SqlCommand command = new SqlCommand("rptCommercialInvoice", connection);
                var pcustomerIdList = new SqlParameter("@CustomerId", customerIdList);
                var pproductBrandIdList = new SqlParameter("@ProductBrandId", productBrandIdList);
                var pprodudctIdList = new SqlParameter("@ProductId", produdctIdList);
                var pstartDate = new SqlParameter("@StartDate", startDate);
                var pendDate = new SqlParameter("@EndDate", endDate);

                command.Parameters.Add(pcustomerIdList);
                command.Parameters.Add(pproductBrandIdList);
                command.Parameters.Add(pprodudctIdList);
                command.Parameters.Add(pstartDate);
                command.Parameters.Add(pendDate);

                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 300;

                SqlDataReader reader = command.ExecuteReader();
                if (!reader.HasRows)
                    throw new Exception("No records to download.");

                int c = 0;
                bool firstTime = true;

                //Get the Columns names, types, this will help
                //when we need to format the cells in the excel sheet.
                DataTable dtSchema = reader.GetSchemaTable();
                var listCols = new List<DataColumn>();
                if (dtSchema != null)
                {
                    foreach (DataRow drow in dtSchema.Rows)
                    {
                        string columnName = Convert.ToString(drow["ColumnName"]);
                        string displayText = "";
                        switch (columnName)
                        {
                            case "DocNumber": displayText = "Doc Number"; break;
                            case "DocDate": displayText = "Doc Date"; break;
                            case "RefDocNumber": displayText = "Ref Doc Number"; break;
                            case "CustomerName": displayText = "Customer Name"; break;
                            case "Measurement": displayText = "Measurement"; break;
                            case "CustomerReferenceNo": displayText = "Customer Reference No"; break;
                            case "ShippingAddress": displayText = "Shipping Address"; break;
                            case "PayingParty": displayText = "Paying Party"; break; ;
                            case "PriceList": displayText = "Price List"; break;
                            case "Remarks": displayText = "Remarks"; break;
                            case "CurrencyName": displayText = "Currency Name"; break;
                            case "ExchangeRate": displayText = "Exchange Rate"; break;
                            case "DeliveryDate": displayText = "Delivery Date"; break;
                            case "ExpectedDispatchDate": displayText = "Expected Dispatch Date"; break;
                            case "SubmittedDate": displayText = "Submitted Date"; break;
                            case "ShippingMode": displayText = "Shipping Mode"; break;
                            case "ShippingPort": displayText = "Shipping Port"; break;
                            case "DestinationPort": displayText = "Destination Port"; break;
                            case "ContainerNo": displayText = "Container No"; break;
                            case "TrailerNo": displayText = "Trailer No"; break;
                            case "ContainerReleaseOrderRefNo": displayText = "Container Release Order Ref No"; break;
                            case "SealNo": displayText = "Seal No"; break;
                            case "Consignee": displayText = "Consignee"; break;
                            case "BankAccountNumber": displayText = "Bank Account Number"; break;
                            case "BankAccountName": displayText = "Bank Account Name"; break;
                            case "ShippingTerm": displayText = "ShippingTerm"; break;
                            case "DocStatus": displayText = "Doc Status"; break;
                            case "ProductCode": displayText = "Product Code"; break;
                            case "ProductDescription": displayText = "Product Description"; break;
                            case "Quantity": displayText = "Quantity"; break;
                            case "Price": displayText = "Price"; break;
                            case "GrossValue": displayText = "GrossV alue"; break;
                            case "DiscountPct": displayText = "Discount Pct"; break;
                            case "DiscountValue": displayText = "Discount Value"; break;
                            case "NetValue": displayText = "Net Value"; break;
                            case "TaxValue": displayText = "TaxV alue"; break;
                            case "TaxGroupName": displayText = "TaxGroupName"; break;
                            case "DispatchWarehouse": displayText = "Warehous eName"; break;
                            case "GrossWeight": displayText = "Gross Weight"; break;
                            case "UnitNetWeight": displayText = "Unit Net Weight"; break;
                            case "LineNetWeight": displayText = "Line Net Weight"; break;
                            case "SalesRepEmployee": displayText = "Sales Rep"; break;
                            case "ShipmentPackingMethod": displayText = "Shipment Packing Method"; break;
                            case "PaymentTerms": displayText = "Payment Terms"; break;
                            case "VesselName": displayText = "VesselName"; break;
                        }

                        var column = new DataColumn(displayText, (Type)(drow["DataType"]));
                        column.Unique = (bool)drow["IsUnique"];
                        column.AllowDBNull = (bool)drow["AllowDBNull"];
                        column.AutoIncrement = (bool)drow["IsAutoIncrement"];
                        listCols.Add(column);
                        ResultsData.Columns.Add(column);
                    }
                }

                // Call Read before accessing data. 
                while (reader.Read())
                {
                    DataRow dataRow = ResultsData.NewRow();
                    for (int i = 0; i < listCols.Count; i++)
                    {
                        dataRow[(listCols[i])] = reader[i];
                    }
                    ResultsData.Rows.Add(dataRow);
                    c++;
                    if (c == rowsPerSheet)
                    {
                        c = 0;
                        UtilsBL.ExportToOxml(firstTime, filePath, ResultsData);
                        ResultsData.Clear();
                        firstTime = false;
                    }
                }

                if (ResultsData.Rows.Count > 0)
                {
                    UtilsBL.ExportToOxml(firstTime, filePath, ResultsData);
                    ResultsData.Clear();
                }
                // Call Close when done reading.
                reader.Close();
                connection.Close();
            }
        }

        public static void GenerateCommercialInvoiceSummaryFile(
              string customerIdList
            , string productCategoryEnumList
            , string produdctIdList
            , DateTime startDate
            , DateTime endDate
            , string filePath)
        {
            //var storageLoationIdString = string.Join(",", storageLocationIds);

            int rowsPerSheet = 500000;
            DataTable ResultsData = new DataTable();
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["MarangoniERPConnectionString"].ConnectionString))
            {
                connection.Open();

                SqlCommand command = new SqlCommand("rptCommercialInvoiceSummary", connection);
                var pcustomerIdList = new SqlParameter("@CustomerId", customerIdList);
                var pproductCategoryEnumList = new SqlParameter("@ProductCategoryId", productCategoryEnumList);
                var pprodudctIdList = new SqlParameter("@ProductId", produdctIdList);
                var pstartDate = new SqlParameter("@StartDate", startDate);
                var pendDate = new SqlParameter("@EndDate", endDate);

                command.Parameters.Add(pcustomerIdList);
                command.Parameters.Add(pproductCategoryEnumList);
                command.Parameters.Add(pprodudctIdList);
                command.Parameters.Add(pstartDate);
                command.Parameters.Add(pendDate);

                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 300;

                SqlDataReader reader = command.ExecuteReader();
                if (!reader.HasRows)
                    throw new Exception("No records to download.");

                int c = 0;
                bool firstTime = true;

                //Get the Columns names, types, this will help
                //when we need to format the cells in the excel sheet.
                DataTable dtSchema = reader.GetSchemaTable();
                var listCols = new List<DataColumn>();
                if (dtSchema != null)
                {
                    foreach (DataRow drow in dtSchema.Rows)
                    {
                        string columnName = Convert.ToString(drow["ColumnName"]);
                        string displayText = "";
                        switch (columnName)
                        {
                            case "DocNumber": displayText = "Doc Number"; break;
                            case "DocDate": displayText = "Doc Date"; break;
                            case "RefDocNumber": displayText = "Ref Doc Number"; break;
                            case "CustomerName": displayText = "Customer Name"; break;
                            case "Measurement": displayText = "Measurement"; break;
                            case "ShippingAddress": displayText = "Shipping Address"; break;
                            case "ShippingAddress_Customer": displayText = "Customer Shipping Address"; break;
                            case "PayingParty": displayText = "Paying Party"; break;
                            case "PriceList": displayText = "Price List"; break;
                            case "Remarks": displayText = "Remarks"; break;
                            case "CurrencyName": displayText = "Currency Name"; break;
                            case "ExchangeRate": displayText = "Exchange Rate"; break;
                            case "DeliveryDate": displayText = "Delivery Date"; break;
                            case "ExpectedDispatchDate": displayText = "Expected Dispatch Date"; break;
                            case "SubmittedDate": displayText = "Submitted Date"; break;
                            case "ShippingMode": displayText = "Shipping Mode"; break;
                            case "ShippingPort": displayText = "Shipping Port"; break;
                            case "DestinationPort": displayText = "Destination Port"; break;
                            case "ContainerNo": displayText = "Container No"; break;
                            case "TrailerNo": displayText = "Trailer No"; break;
                            case "ContainerReleaseOrderRefNo": displayText = "Container Release Order Ref No"; break;
                            case "SealNo": displayText = "Seal No"; break;
                            case "Consignee": displayText = "Consignee"; break;
                            case "BankAccountNumber": displayText = "Bank Account Number"; break;
                            case "BankAccountName": displayText = "Bank Account Name"; break;
                            case "ShippingTerm": displayText = "ShippingTerm"; break;
                            case "DocStatus": displayText = "Doc Status"; break;
                            case "Quantity": displayText = "Quantity"; break;
                            case "GrossValue": displayText = "GrossV alue"; break;
                            case "DiscountValue": displayText = "Discount Value"; break;
                            case "NetValue": displayText = "Net Value"; break;
                            case "TaxValue": displayText = "TaxV alue"; break;
                            case "GrossWeight": displayText = "Gross Weight"; break;
                            case "NetWeight": displayText = "Net Weight"; break;
                            case "SalesRepEmployee": displayText = "Sales Rep"; break;
                            case "ShipmentPackingMethod": displayText = "Shipment Packing Method"; break;
                            case "PaymentTerms": displayText = "Payment Terms"; break;
                            case "VesselName": displayText = "Vessel Name"; break;
                            case "BankAddress": displayText = "Bank Address"; break;
                            case "SWIFTCode": displayText = "SWIFT Code"; break;
                            case "VersionNo": displayText = "Version No"; break;
                            case "CustomerAddress": displayText = "Customer Address"; break;
                        }

                        var column = new DataColumn(displayText, (Type)(drow["DataType"]));
                        column.Unique = (bool)drow["IsUnique"];
                        column.AllowDBNull = (bool)drow["AllowDBNull"];
                        column.AutoIncrement = (bool)drow["IsAutoIncrement"];
                        listCols.Add(column);
                        ResultsData.Columns.Add(column);
                    }
                }

                // Call Read before accessing data. 
                while (reader.Read())
                {
                    DataRow dataRow = ResultsData.NewRow();
                    for (int i = 0; i < listCols.Count; i++)
                    {
                        dataRow[(listCols[i])] = reader[i];
                    }
                    ResultsData.Rows.Add(dataRow);
                    c++;
                    if (c == rowsPerSheet)
                    {
                        c = 0;
                        UtilsBL.ExportToOxml(firstTime, filePath, ResultsData);
                        ResultsData.Clear();
                        firstTime = false;
                    }
                }

                if (ResultsData.Rows.Count > 0)
                {
                    UtilsBL.ExportToOxml(firstTime, filePath, ResultsData);
                    ResultsData.Clear();
                }
                // Call Close when done reading.
                reader.Close();
                connection.Close();
            }
        }

        public static void GeneratePerformaInvoiceSummaryFile(
              string customerIdList
            , string productCategoryEnumList
            , string produdctIdList
            , DateTime startDate
            , DateTime endDate
            , string filePath)
        {
            //var storageLoationIdString = string.Join(",", storageLocationIds);

            int rowsPerSheet = 500000;
            DataTable ResultsData = new DataTable();
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["MarangoniERPConnectionString"].ConnectionString))
            {
                connection.Open();

                SqlCommand command = new SqlCommand("rptPerformaInvoiceSummary", connection);
                var pcustomerIdList = new SqlParameter("@CustomerId", customerIdList);
                var pproductCategoryEnumList = new SqlParameter("@ProductCategoryId", productCategoryEnumList);
                var pprodudctIdList = new SqlParameter("@ProductId", produdctIdList);
                var pstartDate = new SqlParameter("@StartDate", startDate);
                var pendDate = new SqlParameter("@EndDate", endDate);

                command.Parameters.Add(pcustomerIdList);
                command.Parameters.Add(pproductCategoryEnumList);
                command.Parameters.Add(pprodudctIdList);
                command.Parameters.Add(pstartDate);
                command.Parameters.Add(pendDate);

                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 300;

                SqlDataReader reader = command.ExecuteReader();
                if (!reader.HasRows)
                    throw new Exception("No records to download.");

                int c = 0;
                bool firstTime = true;

                //Get the Columns names, types, this will help
                //when we need to format the cells in the excel sheet.
                DataTable dtSchema = reader.GetSchemaTable();
                var listCols = new List<DataColumn>();
                if (dtSchema != null)
                {
                    foreach (DataRow drow in dtSchema.Rows)
                    {
                        string columnName = Convert.ToString(drow["ColumnName"]);
                        string displayText = "";
                        switch (columnName)
                        {
                            case "DocNumber": displayText = "Doc Number"; break;
                            case "DocDate": displayText = "Doc Date"; break;
                            case "RefDocNumber": displayText = "Ref Doc Number"; break;
                            case "CustomerName": displayText = "Customer Name"; break;
                            case "Measurement": displayText = "Measurement"; break;
                            case "PayingParty": displayText = "Paying Party"; break;
                            case "PriceList": displayText = "Price List"; break;
                            case "Remarks": displayText = "Remarks"; break;
                            case "CurrencyName": displayText = "Currency Name"; break;
                            case "ExchangeRate": displayText = "Exchange Rate"; break;
                            case "DeliveryDate": displayText = "Delivery Date"; break;
                            case "ExpectedDispatchDate": displayText = "Expected Dispatch Date"; break;
                            case "SubmittedDate": displayText = "Submitted Date"; break;
                            case "ShippingMode": displayText = "Shipping Mode"; break;
                            case "ShippingPort": displayText = "Shipping Port"; break;
                            case "DestinationPort": displayText = "Destination Port"; break;
                            case "ContainerNo": displayText = "Container No"; break;
                            case "TrailerNo": displayText = "Trailer No"; break;
                            case "ContainerReleaseOrderRefNo": displayText = "Container Release Order Ref No"; break;
                            case "SealNo": displayText = "Seal No"; break;
                            case "Consignee": displayText = "Consignee"; break;
                            case "BankAccountNumber": displayText = "Bank Account Number"; break;
                            case "BankAccountName": displayText = "Bank Account Name"; break;
                            case "ShippingTerm": displayText = "ShippingTerm"; break;
                            case "DocStatus": displayText = "Doc Status"; break;
                            case "Quantity": displayText = "Quantity"; break;
                            case "BalanceQuantity": displayText = "Balance Quantity"; break;
                            case "GrossValue": displayText = "GrossV alue"; break;
                            case "DiscountValue": displayText = "Discount Value"; break;
                            case "NetValue": displayText = "Net Value"; break;
                            case "TaxValue": displayText = "TaxV alue"; break;
                            case "GrossWeight": displayText = "Gross Weight"; break;
                            case "NetWeight": displayText = "Net Weight"; break;
                            case "TotalWeight": displayText = "Total Weight"; break;
                            case "SalesRepEmployee": displayText = "Sales Rep"; break;
                            case "ShipmentPackingMethod": displayText = "Shipment Packing Method"; break;
                            case "PaymentTerms": displayText = "Payment Terms"; break;
                            case "VesselName": displayText = "Vessel Name"; break;
                            case "BankAddress": displayText = "Bank Address"; break;
                            case "SWIFTCode": displayText = "SWIFT Code"; break;
                            case "VersionNo": displayText = "Version No"; break;
                            case "CustomerAddress": displayText = "Customer Address"; break;
                            case "BillingAddress": displayText = "Billing Address"; break;
                            case "CustomerReferenceNo": displayText = "Customer Reference No"; break;
                            case "WarehouseName": displayText = "Warehous eName"; break;
                        }

                        var column = new DataColumn(displayText, (Type)(drow["DataType"]));
                        column.Unique = (bool)drow["IsUnique"];
                        column.AllowDBNull = (bool)drow["AllowDBNull"];
                        column.AutoIncrement = (bool)drow["IsAutoIncrement"];
                        listCols.Add(column);
                        ResultsData.Columns.Add(column);
                    }
                }

                // Call Read before accessing data. 
                while (reader.Read())
                {
                    DataRow dataRow = ResultsData.NewRow();
                    for (int i = 0; i < listCols.Count; i++)
                    {
                        dataRow[(listCols[i])] = reader[i];
                    }
                    ResultsData.Rows.Add(dataRow);
                    c++;
                    if (c == rowsPerSheet)
                    {
                        c = 0;
                        UtilsBL.ExportToOxml(firstTime, filePath, ResultsData);
                        ResultsData.Clear();
                        firstTime = false;
                    }
                }

                if (ResultsData.Rows.Count > 0)
                {
                    UtilsBL.ExportToOxml(firstTime, filePath, ResultsData);
                    ResultsData.Clear();
                }
                // Call Close when done reading.
                reader.Close();
                connection.Close();
            }
        }

        public static void GenerateSalesInvoiceDetailsFile(
              string customerIdList
            , string productCategoryEnumList
            , string productBrandIdList
            , string produdctIdList
            , string statusEnumList
            , DateTime startDate
            , DateTime endDate
            , string filePath)
        {
            //var storageLoationIdString = string.Join(",", storageLocationIds);

            int rowsPerSheet = 500000;
            DataTable ResultsData = new DataTable();
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["MarangoniERPConnectionString"].ConnectionString))
            {
                connection.Open();

                SqlCommand command = new SqlCommand("rptSalesInvoiceDetail", connection);
                var pcustomerIdList = new SqlParameter("@CustomerId", customerIdList);
                var pproductCategoryEnumList = new SqlParameter("@ProductCategoryId", productCategoryEnumList);
                var pproductBrandIdList = new SqlParameter("@ProductBrandId", productBrandIdList);
                var pprodudctIdList = new SqlParameter("@ProductId", produdctIdList);
                var pstatusEnumList = new SqlParameter("@DocStatusId", statusEnumList);
                var pstartDate = new SqlParameter("@StartDate", startDate);
                var pendDate = new SqlParameter("@EndDate", endDate);

                command.Parameters.Add(pcustomerIdList);
                command.Parameters.Add(pproductCategoryEnumList);
                command.Parameters.Add(pproductBrandIdList);
                command.Parameters.Add(pprodudctIdList);
                command.Parameters.Add(pstatusEnumList);
                command.Parameters.Add(pstartDate);
                command.Parameters.Add(pendDate);

                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 300;

                SqlDataReader reader = command.ExecuteReader();
                if (!reader.HasRows)
                    throw new Exception("No records to download.");

                int c = 0;
                bool firstTime = true;

                //Get the Columns names, types, this will help
                //when we need to format the cells in the excel sheet.
                DataTable dtSchema = reader.GetSchemaTable();
                var listCols = new List<DataColumn>();
                if (dtSchema != null)
                {
                    foreach (DataRow drow in dtSchema.Rows)
                    {
                        string columnName = Convert.ToString(drow["ColumnName"]);
                        string displayText = "";
                        switch (columnName)
                        {
                            case "DocNumber": displayText = "Doc Number"; break;
                            case "DocDate": displayText = "Doc Date"; break;
                            case "RefDocNumber": displayText = "Ref Doc Number"; break;
                            case "CustomerName": displayText = "Customer Name"; break;
                            case "TaxRegistrationNo": displayText = "TaxRegistrationNo"; break;
                            case "Measurement": displayText = "Measurement"; break;
                            case "OrderType": displayText = "Order Type"; break;
                            case "CustomerReferenceNo": displayText = "Customer Reference No"; break;
                            case "ShippingAddress": displayText = "Shipping Address"; break;
                            case "CustomerAddress": displayText = "Customer Address"; break;
                            case "BillingAddress": displayText = "Billing Address"; break;
                            case "PayingParty": displayText = "Paying Party"; break;
                            case "SalesRep": displayText = "Sales Rep"; break;
                            case "PriceList": displayText = "Price List"; break;
                            case "PaymentTerm": displayText = "Payment Term"; break;
                            case "Remarks": displayText = "Remarks"; break;
                            case "CurrencyName": displayText = "Currency Name"; break;
                            case "ExchangeRate": displayText = "Exchange Rate"; break;
                            case "DeliveryDate": displayText = "Delivery Date"; break;
                            case "ExpectedDispatchDate": displayText = "Expected Dispatch Date"; break;
                            case "SubmittedDate": displayText = "Submitted Date"; break;
                            case "ShippingPort": displayText = "Shipping Port"; break;
                            case "DestinationPort": displayText = "Destination Port"; break;
                            case "InsuranceNo": displayText = "Insurance No"; break;
                            case "ContainerNo": displayText = "Container No"; break;
                            case "TrailerNo": displayText = "Trailer No"; break;
                            case "ContainerSize": displayText = "Container Size"; break;
                            case "ContainerReleaseOrderRefNo": displayText = "Container Release Order Ref No"; break;
                            case "SealNo": displayText = "Seal No"; break;
                            case "Consignee": displayText = "Consignee"; break;
                            case "BankAccountNumber": displayText = "Bank Account Number"; break;
                            case "AccountName": displayText = "Account Name"; break;
                            case "BankBranch": displayText = "Bank Branch"; break;
                            case "DepartmentName": displayText = "Department Name"; break;
                            case "ShippingTerm": displayText = "ShippingTerm"; break;
                            case "DocStatus": displayText = "Doc Status"; break;
                            case "ProductCode": displayText = "Product Code"; break;
                            case "ProductDescription": displayText = "Product Description"; break;
                            case "Quantity": displayText = "Quantity"; break;
                            case "Price": displayText = "Price"; break;
                            case "GrossValue": displayText = "GrossV alue"; break;
                            case "DiscountPct": displayText = "Discount Pct"; break;
                            case "DiscountValue": displayText = "Discount Value"; break;
                            case "NetValue": displayText = "Net Value"; break;
                            case "TaxValue": displayText = "TaxV alue"; break;
                            case "TaxGroupName": displayText = "TaxGroupName"; break;
                            case "LineRemark": displayText = "Line Remark"; break;
                            case "WarehouseName": displayText = "Warehous eName"; break;
                            case "NetWeight": displayText = "Unit Net Weight"; break;
                            case "TotalWeight": displayText = "Total Net Weight"; break;
                        }

                        var column = new DataColumn(displayText, (Type)(drow["DataType"]));
                        column.Unique = (bool)drow["IsUnique"];
                        column.AllowDBNull = (bool)drow["AllowDBNull"];
                        column.AutoIncrement = (bool)drow["IsAutoIncrement"];
                        listCols.Add(column);
                        ResultsData.Columns.Add(column);
                    }
                }

                // Call Read before accessing data. 
                while (reader.Read())
                {
                    DataRow dataRow = ResultsData.NewRow();
                    for (int i = 0; i < listCols.Count; i++)
                    {
                        dataRow[(listCols[i])] = reader[i];
                    }
                    ResultsData.Rows.Add(dataRow);
                    c++;
                    if (c == rowsPerSheet)
                    {
                        c = 0;
                        UtilsBL.ExportToOxml(firstTime, filePath, ResultsData);
                        ResultsData.Clear();
                        firstTime = false;
                    }
                }

                if (ResultsData.Rows.Count > 0)
                {
                    UtilsBL.ExportToOxml(firstTime, filePath, ResultsData);
                    ResultsData.Clear();
                }
                // Call Close when done reading.
                reader.Close();
                connection.Close();
            }
        }

        public static void GeneratePerformaInvoiceDetailsFile(
              string customerIdList
            , string productCategoryEnumList
            , string productBrandIdList
            , string produdctIdList
            , DateTime startDate
            , DateTime endDate
            , string filePath)
        {
            //var storageLoationIdString = string.Join(",", storageLocationIds);

            int rowsPerSheet = 500000;
            DataTable ResultsData = new DataTable();
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["MarangoniERPConnectionString"].ConnectionString))
            {
                connection.Open();

                SqlCommand command = new SqlCommand("rptPerformaInvoiceDetail", connection);
                var pcustomerIdList = new SqlParameter("@CustomerId", customerIdList);
                var pproductCategoryEnumList = new SqlParameter("@ProductCategoryId", productCategoryEnumList);
                var pproductBrandIdList = new SqlParameter("@ProductBrandId", productBrandIdList);
                var pprodudctIdList = new SqlParameter("@ProductId", produdctIdList);
                var pstartDate = new SqlParameter("@StartDate", startDate);
                var pendDate = new SqlParameter("@EndDate", endDate);

                command.Parameters.Add(pcustomerIdList);
                command.Parameters.Add(pproductCategoryEnumList);
                command.Parameters.Add(pproductBrandIdList);
                command.Parameters.Add(pprodudctIdList);
                command.Parameters.Add(pstartDate);
                command.Parameters.Add(pendDate);

                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 300;

                SqlDataReader reader = command.ExecuteReader();
                if (!reader.HasRows)
                    throw new Exception("No records to download.");

                int c = 0;
                bool firstTime = true;

                //Get the Columns names, types, this will help
                //when we need to format the cells in the excel sheet.
                DataTable dtSchema = reader.GetSchemaTable();
                var listCols = new List<DataColumn>();
                if (dtSchema != null)
                {
                    foreach (DataRow drow in dtSchema.Rows)
                    {
                        string columnName = Convert.ToString(drow["ColumnName"]);
                        string displayText = "";
                        switch (columnName)
                        {
                            case "DocNumber": displayText = "Doc Number"; break;
                            case "DocDate": displayText = "Doc Date"; break;
                            case "RefDocNumber": displayText = "Ref Doc Number"; break;
                            case "CustomerName": displayText = "Customer Name"; break;
                            case "CustomerReferenceNo": displayText = "Customer Reference No"; break;
                            case "ShippingAddress": displayText = "Shipping Address"; break;
                            case "CustomerAddress": displayText = "Customer Address"; break;
                            case "BillingAddress": displayText = "Billing Address"; break;
                            case "PayingParty": displayText = "Paying Party"; break;
                            case "SalesRep": displayText = "Sales Rep"; break;
                            case "PriceList": displayText = "Price List"; break;
                            case "PaymentTerm": displayText = "Payment Term"; break;
                            case "Remarks": displayText = "Remarks"; break;
                            case "CurrencyName": displayText = "Currency Name"; break;
                            case "ExchangeRate": displayText = "Exchange Rate"; break;
                            case "DeliveryDate": displayText = "Delivery Date"; break;
                            case "ExpectedDispatchDate": displayText = "Expected Dispatch Date"; break;
                            case "ShippingPort": displayText = "Shipping Port"; break;
                            case "DestinationPort": displayText = "Destination Port"; break;
                            case "BankAccountNumber": displayText = "Bank Account Number"; break;
                            case "AccountName": displayText = "Account Name"; break;
                            case "BankBranch": displayText = "Bank Branch"; break;
                            case "DocStatus": displayText = "Doc Status"; break; ;
                            case "ProductCode": displayText = "Product Code"; break;
                            case "ProductDescription": displayText = "Product Description"; break;
                            case "Quantity": displayText = "Quantity"; break;
                            case "Price": displayText = "Price"; break;
                            case "GrossValue": displayText = "GrossV alue"; break;
                            case "DiscountPct": displayText = "Discount Pct"; break;
                            case "DiscountValue": displayText = "Discount Value"; break;
                            case "NetValue": displayText = "Net Value"; break;
                            case "TaxValue": displayText = "TaxV alue"; break;
                            case "TaxGroupName": displayText = "TaxGroupName"; break;
                            case "LineRemark": displayText = "Line Remark"; break;
                            case "WarehouseName": displayText = "Warehous eName"; break;
                            case "QuantityInBase": displayText = "Quantity In Base"; break;
                            case "VarianceQuantity": displayText = "Variance Quantity"; break;
                            case "ReqUOM": displayText = "Req UOM"; break;
                            case "NetWeight": displayText = "Net Weight"; break;
                            case "TotalWeight": displayText = "Total Weight"; break;
                        }

                        var column = new DataColumn(displayText, (Type)(drow["DataType"]));
                        column.Unique = (bool)drow["IsUnique"];
                        column.AllowDBNull = (bool)drow["AllowDBNull"];
                        column.AutoIncrement = (bool)drow["IsAutoIncrement"];
                        listCols.Add(column);
                        ResultsData.Columns.Add(column);
                    }
                }

                // Call Read before accessing data. 
                while (reader.Read())
                {
                    DataRow dataRow = ResultsData.NewRow();
                    for (int i = 0; i < listCols.Count; i++)
                    {
                        dataRow[(listCols[i])] = reader[i];
                    }
                    ResultsData.Rows.Add(dataRow);
                    c++;
                    if (c == rowsPerSheet)
                    {
                        c = 0;
                        UtilsBL.ExportToOxml(firstTime, filePath, ResultsData);
                        ResultsData.Clear();
                        firstTime = false;
                    }
                }

                if (ResultsData.Rows.Count > 0)
                {
                    UtilsBL.ExportToOxml(firstTime, filePath, ResultsData);
                    ResultsData.Clear();
                }
                // Call Close when done reading.
                reader.Close();
                connection.Close();
            }
        }

        public static void GenerateGLDetailsFile(
              string chartOfAccountIdList
            , string supplierIdList
            , string customerIdList
            , string employeeIdList
            , string transactionTypeList
            , string transactionIDList
            , string currencyIdList
            , bool asOfDate
            , DateTime startDate
            , DateTime endDate
            , string filePath)
        {
            //var storageLoationIdString = string.Join(",", storageLocationIds);

            int rowsPerSheet = 500000;
            DataTable ResultsData = new DataTable();
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["MarangoniERPConnectionString"].ConnectionString))
            {
                connection.Open();

                SqlCommand command = new SqlCommand("rptGLDetail", connection);
                var pchartOfAccountIdList = new SqlParameter("@ChartOfAccountIdList", chartOfAccountIdList);
                var psupplierIdList = new SqlParameter("@SupplierIdList", supplierIdList);
                var pcustomerIdList = new SqlParameter("@CustomerIdList", customerIdList);
                var pemployeeIdList = new SqlParameter("@EmployeeIdList", employeeIdList);
                var ptransactionTypeList = new SqlParameter("@TransactionTypeList", transactionTypeList);
                var ptransactionIDList = new SqlParameter("@TransactionIDList", transactionIDList);
                var pcurrencyIdList = new SqlParameter("@CurrencyIdList", currencyIdList);
                var pasOfDate = new SqlParameter("@AsOfDate", asOfDate);
                var pstartDate = new SqlParameter("@StartDate", startDate);
                var pendDate = new SqlParameter("@EndDate", endDate);

                command.Parameters.Add(pchartOfAccountIdList);
                command.Parameters.Add(psupplierIdList);
                command.Parameters.Add(pcustomerIdList);
                command.Parameters.Add(pemployeeIdList);
                command.Parameters.Add(ptransactionTypeList);
                command.Parameters.Add(ptransactionIDList);
                command.Parameters.Add(pcurrencyIdList);
                command.Parameters.Add(pasOfDate);
                command.Parameters.Add(pstartDate);
                command.Parameters.Add(pendDate);

                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 300;

                SqlDataReader reader = command.ExecuteReader();
                if (!reader.HasRows)
                    throw new Exception("No records to download.");

                int c = 0;
                bool firstTime = true;

                //Get the Columns names, types, this will help
                //when we need to format the cells in the excel sheet.
                DataTable dtSchema = reader.GetSchemaTable();
                var listCols = new List<DataColumn>();
                if (dtSchema != null)
                {
                    foreach (DataRow drow in dtSchema.Rows)
                    {
                        string columnName = Convert.ToString(drow["ColumnName"]);
                        string displayText = "";
                        switch (columnName)
                        {
                            case "ChartOfAccountName": displayText = "Chart Of Account Name"; break;
                            case "Date": displayText = "Date"; break;
                            case "SupplierCode": displayText = "Supplier Code"; break;
                            case "SupplierName": displayText = "Supplier Name"; break;
                            case "CustomerCode": displayText = "Customer Code"; break;
                            case "CustomerName": displayText = "Customer Name"; break;
                            case "EmployeeCode": displayText = "Employee Code"; break;
                            case "EmployeeName": displayText = "Employee Name"; break;
                            case "TransactionType": displayText = "Transaction Type"; break;
                            case "LinkTxnDocNumber": displayText = "Doc Number"; break;
                            case "SourceDocType": displayText = "Source Doc Type"; break;
                            case "CurrencyName": displayText = "Currency"; break;
                            case "ExchangeRate": displayText = "Exchange Rate"; break;
                            case "OriginalAmountInDocCurrency": displayText = "Original Amount In Doc Currency"; break;
                            case "DebitAmount": displayText = "Debit Amount"; break;
                            case "CreditAmount": displayText = "Credit Amount"; break;
                            case "BalanceAmount": displayText = "Balance Amount"; break;
                            case "RunningBalanceAmount": displayText = "Running Balance"; break;
                            case "DueDate": displayText = "Due Date"; break;
                        }

                        var column = new DataColumn(displayText, (Type)(drow["DataType"]));
                        column.Unique = (bool)drow["IsUnique"];
                        column.AllowDBNull = (bool)drow["AllowDBNull"];
                        column.AutoIncrement = (bool)drow["IsAutoIncrement"];
                        listCols.Add(column);
                        ResultsData.Columns.Add(column);
                    }
                }

                // Call Read before accessing data. 
                while (reader.Read())
                {
                    DataRow dataRow = ResultsData.NewRow();
                    for (int i = 0; i < listCols.Count; i++)
                    {
                        dataRow[(listCols[i])] = reader[i];
                    }
                    ResultsData.Rows.Add(dataRow);
                    c++;
                    if (c == rowsPerSheet)
                    {
                        c = 0;
                        UtilsBL.ExportToOxml(firstTime, filePath, ResultsData);
                        ResultsData.Clear();
                        firstTime = false;
                    }
                }

                if (ResultsData.Rows.Count > 0)
                {
                    UtilsBL.ExportToOxml(firstTime, filePath, ResultsData);
                    ResultsData.Clear();
                }
                // Call Close when done reading.
                reader.Close();
                connection.Close();
            }
        }
    }
}