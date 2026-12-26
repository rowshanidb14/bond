using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;
using CrystalDecisions.CrystalReports.Engine;
using System.Data;
using CrystalDecisions.Shared;

public partial class Report_StockStatementView : System.Web.UI.Page
{
    ReportDocument crystalReport = new ReportDocument();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BondDBConnectionString"].ToString();

            conn.Open();
            string type = (string)Session["type"];
            //Load crystal report made in design view
            crystalReport.Load(Server.MapPath("MaterialStockWithBondReport.rpt"));

            //probably it would be necessery to add date parameter.
           /* ParameterFields paramFields = new ParameterFields();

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
            CrystalReportViewer1.ParameterFieldInfo = paramFields;*/

            //Set DataBase Login Info
            //crystalReport.SetDatabaseLogon
            //    ("amitjain", "password", @"AMITJAIN\SQL", "Northwind");
            //Provide parameter values
            string sqlstring = "select * from Stock_Info_View where FactID ='" + Convert.ToInt32((string)Session["factid"]) + "' and ItemType ='" + type + "' and BillEntryDate >= '" + (string)Session["fromdatest"] + "' and BillEntryDate <= '" + (string)Session["todatest"] + "' order by FileNo";
            SqlCommand comm = new SqlCommand(sqlstring, conn);
            DataSet ds = new DataSet();
            SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);
            adapter.Fill(ds, "Stock_Info_View");
            DataTable dt = ds.Tables["Stock_Info_View"];
            crystalReport.SetDataSource(dt);
            //crystalReport.SetParameterValue("WONo", id);
            CrystalReportViewer1.ReportSource = crystalReport;
            CrystalReportViewer1.DataBind();

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Error : Reload again. " + ex.Message + "');", true);
        }
    }
}