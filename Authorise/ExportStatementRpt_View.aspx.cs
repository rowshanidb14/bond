using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Data;

public partial class Report_ExportStatementRpt_View : System.Web.UI.Page
{
    ReportDocument crystalReport = new ReportDocument();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            int fid = Convert.ToInt32((string)Session["factid"]);
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BondDBConnectionString"].ToString();

            conn.Open();
            //string id = (string)Session["invno"];
            //Load crystal report made in design view
            crystalReport.Load(Server.MapPath("ExportStatementReport.rpt"));

            ParameterFields paramFields = new ParameterFields();

            ParameterField From = new ParameterField();
            From.Name = "FromDate";
            ParameterDiscreteValue Fromvalue = new ParameterDiscreteValue();
            Fromvalue.Value = (string)Session["fromdate"];
            From.CurrentValues.Add(Fromvalue);
            paramFields.Add(From);

            ParameterField To = new ParameterField();
            To.Name = "ToDate";
            ParameterDiscreteValue Tovalue = new ParameterDiscreteValue();
            Tovalue.Value = (string)Session["todate"];
            To.CurrentValues.Add(Tovalue);
            paramFields.Add(To);
            CrystalReportViewer1.ParameterFieldInfo = paramFields;

            //Set DataBase Login Info
            //crystalReport.SetDatabaseLogon
            //    ("amitjain", "password", @"AMITJAIN\SQL", "Northwind");
            //Provide parameter values
            string sqlstring = "select * from  ExportStatement_View  where ExpNo <> '' and ItemType ='" + (string)Session["type"] + "' and InvDate >= '" + (string)Session["fromdate"] + "' and InvDate <= '" + (string)Session["todate"] + "' AND FactID = '" + fid + "' order by ShipBillDate ASC";
            SqlCommand comm = new SqlCommand(sqlstring, conn);
            DataSet ds = new DataSet();
            SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);
            adapter.Fill(ds, "ExportStatement_View");
            DataTable dt = ds.Tables["ExportStatement_View"];
            crystalReport.SetDataSource(dt);
            //crystalReport.SetParameterValue("WONo", id);
            CrystalReportViewer1.ReportSource = crystalReport;
            CrystalReportViewer1.DataBind();
            //CrystalReportViewer1.RefreshReport();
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