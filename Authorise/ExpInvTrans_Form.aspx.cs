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
            lblno.Text = "Doc No";
            lblno.Visible = true;
            txtrcvuser.Visible = false;
            txtno.Visible = true;
            txtbuyer.Visible = false;
            lblfrom.Visible = false;
            txtfromdate.Visible = false;
            lblto.Visible = false;
            txttodate.Visible = false;

        }
    }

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
                "DATEpart(yyyy,ExpInvStatusDate) = '" + dy + "'and FactID = '" + count + "' AND ExInvStatus = 'Running' AND InvNo like '%' + @SearchText + '%'";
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

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static List<string> SearchUser(string prefixText, int count)
    {
        DateTime d = DateTime.Now.Date;
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["PeonBookDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "select top 15 UserBoothNO from UserInfo_CatalogView where UserBoothNO like  @SearchText + '%'";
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
                        customers.Add(sdr["UserBoothNO"].ToString());
                    }
                }
                conn.Close();
                return customers;
            }
        }
    }
    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static List<string> Searcsupplier(string prefixText, int count)
    {
        DateTime d = DateTime.Now.Date;
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["PeonBookDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "select top 15 SupName from SupplierInfo_CatalogView where SupName like  @SearchText + '%'";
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
                        customers.Add(sdr["SupName"].ToString());
                    }
                }
                conn.Close();
                return customers;
            }
        }
    }
    BondSoftDataContext db = new BondSoftDataContext();
    protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (RadioButtonList1.SelectedValue == "INV")
        {
            lblno.Text = "INV NO";
            lblno.Visible = true;
            txtinvno.Visible = true;
            txtrcvuser.Visible = false;
            txtno.Visible = true;
            txtbuyer.Visible = false;
            lblfrom.Visible = false;
            txtfromdate.Visible = false;
            lblto.Visible = false;
            txttodate.Visible = false;
        }

        else if (RadioButtonList1.SelectedValue == "Buyer")
        {
            lblno.Text = "Supplier";
            lblno.Visible = true;
            txtinvno.Visible = false;
            txtrcvuser.Visible = false;
            txtno.Visible = false;
            txtbuyer.Visible = true;
            lblfrom.Visible = true;
            txtfromdate.Visible = true;
            lblto.Visible = true;
            txttodate.Visible = true;
        }
        
        else if (RadioButtonList1.SelectedValue == "Date")
        {
            lblno.Text = "";
            lblno.Visible = false;
            txtinvno.Visible = false;
            txtrcvuser.Visible = false;
            txtno.Visible = false;
            txtbuyer.Visible = false;
            lblfrom.Visible = true;
            txtfromdate.Visible = true;
            lblto.Visible = true;
            txttodate.Visible = true;
        }
        else if (RadioButtonList1.SelectedValue == "Waiting for Receive")
        {
            lblno.Text = "";
            lblno.Visible = false;
            txtinvno.Visible = false;
            txtrcvuser.Visible = false;
            txtno.Visible = false;
            txtbuyer.Visible = false;
            lblfrom.Visible = false;
            txtfromdate.Visible = false;
            lblto.Visible = false;
            txttodate.Visible = false;
        }
        else if (RadioButtonList1.SelectedValue == "Pending")
        {
            lblno.Text = "";
            lblno.Visible = false;
            txtinvno.Visible = false;
            txtrcvuser.Visible = false;
            txtno.Visible = false;
            txtbuyer.Visible = false;
            lblfrom.Visible = false;
            txtfromdate.Visible = false;
            lblto.Visible = false;
            txttodate.Visible = false;
        }
        else if (RadioButtonList1.SelectedValue == "My Store")
        {
            lblno.Text = "";
            lblno.Visible = false;
            txtinvno.Visible = false;
            txtrcvuser.Visible = false;
            txtno.Visible = false;
            txtbuyer.Visible = false;
            lblfrom.Visible = false;
            txtfromdate.Visible = false;
            lblto.Visible = false;
            txttodate.Visible = false;
        }
       
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        DateTime dfrom, dto;
        if (RadioButtonList1.SelectedValue == "Buyer")
        {
            string buyr = txtbuyer.Text;
            dfrom = DateTime.Parse(txtfromdate.Text); dto = DateTime.Parse(txttodate.Text);
            var st = from s in db.Bill_In_Custody_Views
                     where s.Buyer == buyr && s.InvDate.Value.Date >= dfrom && s.InvDate.Value.Date <= dto && s.ExInvStatus== "Running"
                     select new { s.InvNo, s.InvDate, s.DocSL, s.Buyer, s.Send_By, s.Received_By };
            GridMainView.DataSource = st;
            GridMainView.DataBind();
        }
        
        else if (RadioButtonList1.SelectedValue == "Pending")
        {
            var st = from s in db.Bill_In_Custody_Views
                     where  s.ExInvStatus == "Running"
                     select new { s.InvNo, s.InvDate, s.DocSL, s.Buyer, s.Send_By, s.Received_By };
            GridMainView.DataSource = st;
            GridMainView.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "My Store")
        {
            var st = from s in db.Bill_In_Custody_Views
                     where s.Received_By == (string)Session["id"]
                     select new { s.InvNo, s.InvDate, s.DocSL, s.Buyer, s.Send_By, s.Received_By };
            GridMainView.DataSource = st;
            GridMainView.DataBind();

        }
        else if (RadioButtonList1.SelectedValue == "Waiting for Receive")
        {
            var st = from s in db.Bill_In_Custody_Views
                     where s.Received_By == "Nill"
                     select new { s.InvNo, s.InvDate, s.DocSL, s.Buyer, s.Send_By, s.Received_By };
            GridMainView.DataSource = st;
            GridMainView.DataBind();

        }
        else if (RadioButtonList1.SelectedValue == "Date")
        {
            dfrom = DateTime.Parse(txtfromdate.Text); dto = DateTime.Parse(txttodate.Text);
            var st = from s in db.Bill_In_Custody_Views
                     where s.InvDate.Value.Date >= dfrom && s.InvDate.Value.Date <= dto
                     select new { s.InvNo, s.InvDate, s.DocSL, s.Buyer, s.Send_By, s.Received_By };
            GridMainView.DataSource = st;
            GridMainView.DataBind();
        }

    }

    protected void chksend_CheckedChanged(object sender, EventArgs e)
    {
        int rowIndex = ((GridViewRow)((sender as Control)).NamingContainer).RowIndex;
        CheckBox chk = ((CheckBox)GridMainView.Rows[rowIndex].FindControl("chksend"));
        if (chk.Checked == true)
        {
            string invno = GridMainView.Rows[rowIndex].Cells[0].Text;
            var st = (from s in db.Exp_Invoice_Sum_Views where s.InvNo == invno select s).First();
            //new { s.InvNo, s.InvDate, s.DocSL, s.Buyer, s.Send_By, s.Received_By
            int invsl = st.invsl;
            lblsuppname.Text = st.Buyer;
            lblgrnno.Text = st.DocSL.ToString();
            lblgrndate.Text = st.InvDate.ToString();
            lblinsertuser.Text = st.ExInvStatus;
            lblinsertdate.Text = st.ExInvStatusDate.ToString();
            lblsl.Text = invsl.ToString();
            lbltotqty.Text = st.TotalQty.ToString();
            lbltotval.Text = st.Amount.ToString();
            lbltotcarton.Text = st.TotalCarton.ToString();
            LoadBillTransaction(invsl);
            var sttran = (from s in db.Invoice_Transaction_Tabs where s.invsl == invsl select s.RcvSL).Max();
            var sttranmax = (from s in db.Invoice_Transaction_Tabs where s.RcvSL == sttran select s).First();
            if (sttranmax.Received_By == (string)Session["id"])
            {
                btnsenditem.Visible = true;
            }
            else
            {
                btnsenditem.Visible = false;
            }
            mpe.Show();
        }
    }
    void LoadBillTransaction(int invsl)
    {
        var st = from s in db.Invoice_Transaction_Tabs
                 where s.invsl == invsl
                 select new { s.RcvSL, s.Send_By, s.Sending_Date, s.Send_Remarks, s.Received_By, s.Received_Date, s.Rcv_Remarks, s.Concern_Dept };
        GridbillsendView.DataSource = st;
        GridbillsendView.DataBind();
    }

    protected void btnsenditem_Click(object sender, EventArgs e)
    {
        try
        {
            int sl = int.Parse(lblsl.Text);
            var st = new Invoice_Transaction_Tab
            {
                invsl = sl,
                Send_By = (string)Session["id"],
                Sending_Date = DateTime.Now,
                Concern_Dept = Dropdept.SelectedValue,
                Send_Remarks = txtuserremarks.Text,
                Received_By = "Nill",
            };
            db.Invoice_Transaction_Tabs.InsertOnSubmit(st);
            db.SubmitChanges();
            LoadBillTransaction(sl);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('" + ex.Message + " ');", true);
        }
        mpe.Show();
    }
    protected void lkbtntempdelete_Click(object sender, EventArgs e)
    {
        int rowIndex = ((GridViewRow)((sender as Control)).NamingContainer).RowIndex;
        int rsl = int.Parse(GridbillsendView.Rows[rowIndex].Cells[0].Text);
        var stexist = from s in db.Invoice_Transaction_Tabs where s.RcvSL == rsl && s.Send_By == (string)Session["id"] && s.Received_By == "Nill" select s.Send_By;
        if (stexist.Count() > 0)
        {
            var stdeltemp = (from s in db.Invoice_Transaction_Tabs where s.RcvSL == rsl select s).First();
            db.Invoice_Transaction_Tabs.DeleteOnSubmit(stdeltemp);
            db.SubmitChanges();
            LoadBillTransaction(int.Parse(lblsl.Text));
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Can not be deleted after received.');", true);
        }
        mpe.Show();
    }

    protected void LinkButton5_Click(object sender, EventArgs e)
    {

    }
}