using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using CrystalDecisions.CrystalReports.Engine;
using System.Configuration;
using System.Data;
using CrystalDecisions.Shared;

public partial class Report_ConsumptionCertificate_View : System.Web.UI.Page
{
    ReportDocument crystalReport = new ReportDocument();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            string materialType= (string)Session["materialType"];
            if (materialType == "New")
            {
                SqlConnection conn = new SqlConnection();
                conn.ConnectionString = ConfigurationManager.ConnectionStrings["BondDBConnectionString"].ToString();

                conn.Open();
                string id = (string)Session["invno"];
                int fid = Convert.ToInt32((string)Session["factid"]);
                crystalReport.Load(Server.MapPath("ConsumptionCertificate_Report.rpt"));
                if (id != "")
                {
                    //Load crystal report made in design view
                    //Set DataBase Login Info
                    //crystalReport.SetDatabaseLogon
                    //    ("amitjain", "password", @"AMITJAIN\SQL", "Northwind");
                    //Provide parameter values
                    string sqlstring = "select * from Consumption_Certificate_View where InvNo='" + id + "' and DATEPART(yyyy,InvDate) = '" + Convert.ToInt32((string)Session["yyyy"]) + "'";
                    SqlCommand comm = new SqlCommand(sqlstring, conn);
                    DataSet ds = new DataSet();
                    SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);
                    adapter.Fill(ds, "Consumption_Certificate_View");
                    DataTable dt = ds.Tables["Consumption_Certificate_View"];
                    crystalReport.SetDataSource(dt);
                    //crystalReport.SetParameterValue("WONo", id);
                    CrystalReportViewer1.ReportSource = crystalReport;
                    CrystalReportViewer1.DataBind();
                }
                else if (id == "")
                {

                    DateTime toinvdate = DateTime.Parse((string)Session["toinvdate"]);
                    DateTime fdate = DateTime.Parse((string)Session["frominvdate"]);
                    //Load crystal report made in design view
                    //Set DataBase Login Info
                    //crystalReport.SetDatabaseLogon
                    //    ("amitjain", "password", @"AMITJAIN\SQL", "Northwind");
                    //Provide parameter values

                    //                string sqlstring = "SELECT DISTINCT  TOP (100) PERCENT dbo.ExpInvoiceTab.InvNo, dbo.ExpInvoiceTab.InvDate, dbo.ExpInvoiceTab.LC_DocNo, dbo.ExpInvoiceTab.LC_DocDate, dbo.ExpInvoiceTab.LC_DocType, dbo.ExpInvoiceTab.Buyer,  dbo.ExpInvoiceTab.EPNo, dbo.ExpInvoiceTab.EPDate, dbo.ExpInvoiceTab.ShipBillNO, dbo.ExpInvoiceTab.ShipBillDate, dbo.ExpInvoiceTab.FactID, dbo.ExInvItemTab.Total_PCS, dbo.ExInvItemTab.TotalQty, dbo.ExInvItemTab.Rate, dbo.ExInvItemTab.Amount, dbo.ExInvItemTab.TotalCarton,  dbo.ExpMeterialUsedTab.UsePercent, dbo.ExpMeterialUsedTab.UsedQty, dbo.ExpMeterialUsedTab.WastagePercent, dbo.ExpMeterialUsedTab.WastageQty,  dbo.ExpMeterialUsedTab.TotalUPQty, dbo.ExpMeterialUsedTab.TakenQty, dbo.ImportItemTab.ItemName, dbo.ImportItemTab.Quantity, dbo.ImportItemTab.AfterUseQty, dbo.ImportItemTab.Unit, dbo.ImportItemTab.Price, dbo.ImportItemTab.Total, dbo.ExpMetConsumptionTab.OpeningQty, dbo.ExpMetConsumptionTab.OpeningValue, dbo.ExpMetConsumptionTab.ClosingQty, dbo.ExpMetConsumptionTab.ClosingVal, dbo.ImportInfoTab.BillEntryDate, dbo.ItemInfo.ItemType, dbo.ExpMetConsumptionTab.UseConsumQty, dbo.ExpMetConsumptionTab.UseConsumQty * dbo.ImportItemTab.Price AS TakenValue,  dbo.ExInvItemTab.CartonType, dbo.ExpInvoiceTab.DocSL, dbo.ImportInfoTab.FileNo,dbo.ImportInfoTab.BillEntryNo, dbo.ImportInfoTab.BondNo"+
                    //"FROM  dbo.ExpInvoiceTab INNER JOIN dbo.ExInvItemTab ON dbo.ExpInvoiceTab.InvNo = dbo.ExInvItemTab.InvoiceNo INNER JOIN dbo.ExpMeterialUsedTab ON dbo.ExInvItemTab.RecipeinvSL = dbo.ExpMeterialUsedTab.RecipeinvSL INNER JOIN dbo.ExpMetConsumptionTab ON dbo.ExpMeterialUsedTab.expmetSL = dbo.ExpMetConsumptionTab.expmetSL INNER JOIN dbo.ImportItemTab ON dbo.ExpMetConsumptionTab.ImpItemSL = dbo.ImportItemTab.ImpItemSL INNER JOIN dbo.ImportInfoTab ON dbo.ImportItemTab.BillEntryNo = dbo.ImportInfoTab.BillEntryNo INNER JOIN dbo.ItemInfo ON dbo.ImportItemTab.ItemName = dbo.ItemInfo.ItemName INNER JOIN dbo.FactoryInfoTab ON dbo.ExpInvoiceTab.FactID = dbo.FactoryInfoTab.FactSL ORDER BY dbo.ExpInvoiceTab.DocSL";
                    string sqlstring = "select * from Consumption_Certificate_View where InvDate >= '" + fdate + "' and InvDate <= '" + toinvdate + "' and FactID='" + fid + "'";
                    SqlCommand comm = new SqlCommand(sqlstring, conn);
                    DataSet ds = new DataSet();
                    SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);
                    adapter.Fill(ds, "Consumption_Certificate_View");
                    DataTable dt = ds.Tables["Consumption_Certificate_View"];
                    crystalReport.SetDataSource(dt);
                    //crystalReport.SetParameterValue("WONo", id);
                    CrystalReportViewer1.ReportSource = crystalReport;
                    CrystalReportViewer1.DataBind();

                }
            }
            else
            {
                SqlConnection conn = new SqlConnection();
                conn.ConnectionString = ConfigurationManager.ConnectionStrings["BondDBConnectionString"].ToString();

                conn.Open();
                string id = (string)Session["invno"];
                int fid = Convert.ToInt32((string)Session["factid"]);
                crystalReport.Load(Server.MapPath("ConsumptionCertificate_Report.rpt"));
                if (id != "")
                {
                    //Load crystal report made in design view
                    //Set DataBase Login Info
                    //crystalReport.SetDatabaseLogon
                    //    ("amitjain", "password", @"AMITJAIN\SQL", "Northwind");
                    //Provide parameter values
                    string sqlstring = "select * from Consumption_Certificate_View where InvNo='" + id + "' and DATEPART(yyyy,InvDate) = '" + Convert.ToInt32((string)Session["yyyy"]) + "'";
                    SqlCommand comm = new SqlCommand(sqlstring, conn);
                    DataSet ds = new DataSet();
                    SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);
                    adapter.Fill(ds, "Consumption_Certificate_View");
                    DataTable dt = ds.Tables["Consumption_Certificate_View"];
                    crystalReport.SetDataSource(dt);
                    //crystalReport.SetParameterValue("WONo", id);
                    CrystalReportViewer1.ReportSource = crystalReport;
                    CrystalReportViewer1.DataBind();
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Error : Reload again. " + ex.Message + "');", true);
        }
    }
    protected void CrystalReportViewer1_Unload(object sender, EventArgs e)
    {
        crystalReport.Close();
        crystalReport.Dispose();
    }
}