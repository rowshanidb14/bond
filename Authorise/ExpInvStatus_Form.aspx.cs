using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_ExpInvTrans_Form : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if ((string)Session["id"] != null)
            {
                var stas = from s in db.UserPermissionTabs where s.UserName == (string)Session["id"] && s.AspxName == "Export" select s;
                if (stas.Count() > 0)
                {
                    var st = (from s in db.UserPermissionTabs where s.UserName == (string)Session["id"] && s.AspxName == "Export" select s).First();
                    if (st.Insert == true)
                    {
                        Button1.Enabled = true;
                    }
                    else if (st.Insert == false)
                    {
                        Response.Redirect("NOT_Permitted.aspx");
                    }
                }
                else
                {
                    Response.Redirect("NOT_Permitted.aspx");
                }
            }
            else
            {
                Response.Redirect("Login_Form.aspx");
            }
            //int wono = (int)Session["woid"];
        }
    }
    BondSoftDataContext db = new BondSoftDataContext();
    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static List<string> Searchinv(string prefixText, int count)
    {
        int dy = Convert.ToInt32(HttpContext.Current.Session["yy"]);
        count = Convert.ToInt32(HttpContext.Current.Session["factid"]);
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BondDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "select top 15 InvNo from ExpInvoiceTab where " +
                "DATEpart(yyyy,InvDate) = '" + dy + "'and FactID = '" + count + "' AND ExInvStatus = 'Pending' AND InvNo like '%' + @SearchText + '%'";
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
    protected void txtinvno_TextChanged(object sender, EventArgs e)
    {

        int yy = int.Parse(Dropyear.SelectedValue);
        var stexist = from s in db.Exp_Invoice_Sum_Views
                      where s.InvNo == txtinvno.Text && s.InvDate.Value.Year == yy && s.ExInvStatus=="Pending"
                      select s.InvNo;
        if (stexist.Count() > 0)
        {
            var st = from s in db.Exp_Invoice_Sum_Views
                     where s.InvNo == txtinvno.Text && s.InvDate.Value.Year == yy && s.ExInvStatus == "Pending"
                     select new { s.InvNo, s.InvDate, s.Buyer, s.TotalQty, s.Amount, s.TotalCarton,s.ExInvStatus, s.invsl };
            GriddetailsView.DataSource = st;
            GriddetailsView.DataBind();
            var sts = st.FirstOrDefault();
            lblinvsl.Text = sts.invsl.ToString();
        }
        else
        {
            lblinvsl.Text = "0";
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        int invsl = int.Parse(lblinvsl.Text);
        var stupdate = (from s in db.ExpInvoiceTabs where s.invsl == invsl select s).First();
        stupdate.ExInvStatus= dropinvstatus.SelectedValue;
        stupdate.ExInvStatusDate = DateTime.Now.Date;
        stupdate.ExInvStatusUser = (string)Session["id"];
        var st = new Invoice_Transaction_Tab
        {
            invsl = invsl,
            Send_By = (string)Session["id"],
            Sending_Date = DateTime.Now,
            Concern_Dept = "Bank",
            Send_Remarks = txtremarks.Text,
            Received_By = "Nill",
        };
        db.Invoice_Transaction_Tabs.InsertOnSubmit(st);
        db.SubmitChanges();
        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Success');", true);
    }

    protected void Dropyear_SelectedIndexChanged(object sender, EventArgs e)
    {
        Session["yy"] = Dropyear.SelectedValue;
    }
}