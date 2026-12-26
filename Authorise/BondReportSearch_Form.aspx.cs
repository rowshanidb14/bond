using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_BondReportSearch_Form : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static List<string> Searchinv(string prefixText, int count)
    {
        DateTime d = DateTime.Now.Date;
        count = Convert.ToInt32(HttpContext.Current.Session["factid"]);
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BondDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "select top 15 InvNo from ImportInfoTab where DATEADD(day,365,InvDate) >= '" + d + "' and FactID = '"
                    + count + "'AND InvNo like '%' + @SearchText + '%'";
                // cmd.CommandText = "select distinct s.PO from Sourcetab s join SpecSheet o on s.AccList = o.AccList where " +
                //"s.Byer = 'ASDA' AND s.PO like  @SearchText + '%'";

                cmd.Parameters.AddWithValue("@SearchText", prefixText);
                cmd.Connection = conn;
                conn.Open();
                List<string> customers = new List<string>();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        customers.Add(sdr["InvNo"].ToString());
                    }
                }
                conn.Close();
                return customers;
            }
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        Session["impinvno"] = txtinvno.Text;
        Session["fromdate"] = txtinvfromdate.Text;
        Session["todate"] = txtinvtodate.Text;

        Response.Redirect("ConsumptionWithShippingBillView.aspx");
    }

    protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(RadioButtonList1.SelectedValue=="Invoice Date")
        {
            lblinvno.Visible = false;
            txtinvno.Visible = false;
            lblto.Visible = true;
            lblfrom.Visible = true;
            txtinvfromdate.Visible = true;
            txtinvtodate.Visible = true;
        }
        else
        {
            lblinvno.Visible = true;
            txtinvno.Visible = true;
            lblto.Visible = false;
            lblfrom.Visible = false;
            txtinvfromdate.Visible = false;
            txtinvtodate.Visible = false;
        }
    }
}