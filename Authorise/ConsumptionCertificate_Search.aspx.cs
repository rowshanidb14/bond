using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;

public partial class Report_ConsumptionCertificate_Search : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            txtinvfromdate.Visible = false;
            txtinvtodate.Visible = false;
            txtyear.Text = DateTime.Now.Year.ToString();
        }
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
                cmd.CommandText = "select top 15 InvNo from ExpInvoiceTab where DATEADD(day,365,InvDate) >= '" + d + "' and FactID = '"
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
        Session["materialType"] = "New";
        if (RadioButtonList2.SelectedValue == "Invoice NO")
        {
            if (txtinvno.Text != "")
            {
                Session["yyyy"] = txtyear.Text;
                Session["invno"] = txtinvno.Text;
                Response.Redirect("ConsumptionCertificate_View.aspx");
            }
            else
            {
                lblmsg.Text = "Invoice NO. can not be blank....";
            }

        }
        else if (RadioButtonList2.SelectedValue == "Date")
        {
            Session["invno"] = "";
            Session["frominvdate"] = txtinvfromdate.Text;
            Session["toinvdate"] = txtinvtodate.Text;
            Response.Redirect("ConsumptionCertificate_View.aspx");
        }
        if (RadioButtonList2.SelectedValue == "Year")
        {
            if (txtinvno.Text != "")
            {
                Session["YY"] = txtinvno.Text;
                Response.Redirect("ConsumptionCertificateAll_View.aspx");
            }
            else
            {
                lblmsg.Text = "Year can not be blank....";
            }

        }
    }
    protected void RadioButtonList2_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (RadioButtonList2.SelectedValue == "Invoice NO")
        {
            lblyear.Text = "Invoice NO";
            txtinvno.Visible = true;
            txtinvfromdate.Visible = false;
            txtinvtodate.Visible = false;
            txtyear.Visible = true;
            txtyear.Text = DateTime.Now.Year.ToString();
        }
        else if (RadioButtonList2.SelectedValue == "Date")
        {
            lblyear.Text = "From & To";
            txtinvno.Visible = false;
            txtinvfromdate.Visible = true;
            txtinvtodate.Visible = true;
            txtyear.Visible = false;
        }
        else if (RadioButtonList2.SelectedValue == "Year")
        {
            lblyear.Text = "Year";
            txtinvno.Visible = true;
            txtinvfromdate.Visible = false;
            txtinvtodate.Visible = false;
            txtyear.Visible = false;
        }
    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        Session["materialType"] = "Old";
        if (RadioButtonList2.SelectedValue == "Invoice NO")
        {
            if (txtinvno.Text != "")
            {
                Session["yyyy"] = txtyear.Text;
                Session["invno"] = txtinvno.Text;
                Response.Redirect("ConsumptionCertificate_View.aspx");
            }
            else
            {
                lblmsg.Text = "Invoice NO. can not be blank....";
            }

        }
        else if (RadioButtonList2.SelectedValue == "Date")
        {
            lblmsg.Text = "Not allowed";
        }
        if (RadioButtonList2.SelectedValue == "Year")
        {
            
                lblmsg.Text = "Not allowed";

        }
    }
}