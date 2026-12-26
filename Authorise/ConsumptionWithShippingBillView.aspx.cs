using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using CrystalDecisions.CrystalReports.Engine;
using System.Configuration;
using CrystalDecisions.Shared;
using System.Data;

public partial class Report_ConsumptionWithShippingBillView : System.Web.UI.Page
{
    ReportDocument crystalReport = new ReportDocument();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            string impinvno = (string)Session["impinvno"];
            if (impinvno != "")
            {
                SqlConnection conn = new SqlConnection();
                conn.ConnectionString = ConfigurationManager.ConnectionStrings["BondDBConnectionString"].ToString();

                conn.Open();
                //string id = (string)Session["invno"];
                //Load crystal report made in design view
                crystalReport.Load(Server.MapPath("Consumption_Import_Export_Item_Report.rpt"));

                /*ParameterFields paramFields = new ParameterFields();

                ParameterField Project = new ParameterField();
                Project.Name = "Project";
                ParameterDiscreteValue Projectvalue = new ParameterDiscreteValue();
                Projectvalue.Value = (string)Session["Project"];
                Project.CurrentValues.Add(Projectvalue);
                paramFields.Add(Project);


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
                string sqlstring = "select * from Consumption_Import_Export where  BillEntryDate >= '" + (string)Session["fromdate"] + "' and BillEntryDate <= '" + (string)Session["todate"] + "'";
                SqlCommand comm = new SqlCommand(sqlstring, conn);
                DataSet ds = new DataSet();
                SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);
                adapter.Fill(ds, "Consumption_Import_Export");
                DataTable dt = ds.Tables["Consumption_Import_Export"];
                crystalReport.SetDataSource(dt);
                //crystalReport.SetParameterValue("WONo", id);
                CrystalReportViewer1.ReportSource = crystalReport;
                CrystalReportViewer1.DataBind();
            }
            else
            {
                SqlConnection conn = new SqlConnection();
                conn.ConnectionString = ConfigurationManager.ConnectionStrings["BondDBConnectionString"].ToString();

                conn.Open();
                //string id = (string)Session["invno"];
                //Load crystal report made in design view
                crystalReport.Load(Server.MapPath("Consumption_Import_Export_Item_Report.rpt"));

                /*ParameterFields paramFields = new ParameterFields();

                ParameterField Project = new ParameterField();
                Project.Name = "Project";
                ParameterDiscreteValue Projectvalue = new ParameterDiscreteValue();
                Projectvalue.Value = (string)Session["Project"];
                Project.CurrentValues.Add(Projectvalue);
                paramFields.Add(Project);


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
                string sqlstring = "select * from Consumption_Import_Export where  BillEntryDate >= '" + (string)Session["fromdate"] + "' and BillEntryDate <= '" + (string)Session["todate"] + "'";
                SqlCommand comm = new SqlCommand(sqlstring, conn);
                DataSet ds = new DataSet();
                SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);
                adapter.Fill(ds, "Consumption_Import_Export");
                DataTable dt = ds.Tables["Consumption_Import_Export"];
                crystalReport.SetDataSource(dt);
                //crystalReport.SetParameterValue("WONo", id);
                CrystalReportViewer1.ReportSource = crystalReport;
                CrystalReportViewer1.DataBind();
            }

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Error : Reload again. " + ex.Message + "');", true);
        }
    }
}