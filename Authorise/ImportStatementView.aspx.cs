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

public partial class Report_ImportStatementView : System.Web.UI.Page
{
    ReportDocument crystalReport = new ReportDocument();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            

            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BondDBConnectionString"].ToString();

            conn.Open();
            //string id = (string)Session["invno"];
            //Load crystal report made in design view
            crystalReport.Load(Server.MapPath("ImportStatementReport.rpt"));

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
            string sqlstring = "select * from ImportStatementView where ItemType ='" + (string)Session["type"] + "' and BillEntryDate >= '" + (string)Session["fromdate"] + "' and BillEntryDate <= '" + (string)Session["todate"] + "' and FactID = '" + Convert.ToInt32((string)Session["factid"]) + "' Order by BillEntryDate";
            SqlCommand comm = new SqlCommand(sqlstring, conn);
            DataSet ds = new DataSet();
            SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);
            adapter.Fill(ds, "ImportStatementView");
            DataTable dt = ds.Tables["ImportStatementView"];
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
    protected void CrystalReportViewer1_Unload(object sender, EventArgs e)
    {
        crystalReport.Close();
        crystalReport.Dispose();
    }
}