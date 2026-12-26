using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;

public partial class Authorise_ExportDocBackForm : System.Web.UI.Page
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
    
    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static List<string> Searchinv(string prefixText, int count)
    {
        count = Convert.ToInt32(HttpContext.Current.Session["factid"]);
        DateTime d = DateTime.Now;
        int dy = 2023;
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BondDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "select top 15 InvNo from ExpInvoiceTab where " +
                "DATEPART(yyyy, InvDate) = '" + dy + "' and FactID = '" + count + "' AND InvNo like '%' + @SearchText + '%'";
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
    public static List<string> Searchexp(string prefixText, int count)
    {
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BondDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "select top 10 ExpNo from ExpInvoiceTab where ExpNo like  @SearchText + '%'";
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
                        customers.Add(sdr["ExpNo"].ToString());
                    }
                }
                conn.Close();
                return customers;
            }
        }
    }
    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static List<string> Searchep(string prefixText, int count)
    {
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BondDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "select top 10 EPNo from ExpInvoiceTab where EPNo like  @SearchText + '%'";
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
                        customers.Add(sdr["EPNo"].ToString());
                    }
                }
                conn.Close();
                return customers;
            }
        }
    }
    BondSoftDataContext db = new BondSoftDataContext();
    protected void Button2_Click(object sender, EventArgs e)
    {
        try
        {
            if ((string)Session["id"] != null)
            {
                if (txtexpno.Text != "" && txtepno.Text != "")
                {
                    var st = (from s in db.ExpInvoiceTabs where s.InvNo == txtinvno.Text && s.InvDate.Value.Year == 2023 select s).First();
                    st.ExpNo = txtexpno.Text;
                    st.EPNo = txtepno.Text;
                    st.ExpDate = DateTime.Parse(txtexpdate.Text);
                    st.EPDate = DateTime.Parse(txtepdate.Text);
                    st.ShipBillNO = txtshipbillno.Text;
                    st.ShipBillDate = DateTime.Parse(txtshipbilldate.Text);
                    st.RealizeAmt = double.Parse(txtrealizedamt.Text);
                    st.Agent = DropDownList1.SelectedValue;
                    st.DocReturnDate = DateTime.Now;
                    st.ReturnUser = (string)Session["id"];
                    db.SubmitChanges();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Successfully Saved..');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Expno and EPNo can not be null..');", true);
                }
            }
            else
            {
                Response.Redirect("Login_Form.aspx");
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Date can not be blank. " + ex.Message + "');", true);
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            var stnext = (from s in db.ExpInvoiceTabs where s.InvNo == txtinvno.Text select s).First();
            int factid = stnext.FactID.Value, docsl = stnext.DocSL.Value + 1;
            var st = (from s in db.ExpInvoiceTabs where s.FactID == factid && s.DocSL == docsl && s.InvDate.Value.Year == 2023 select s).First();
            lbldocsl.Text = st.DocSL.ToString();
            lblinvdate.Text = st.InvDate.Value.ToShortDateString();
            txtinvno.Text = st.InvNo;
            txtexpno.Text = st.ExpNo;
            txtepno.Text = st.EPNo;
            txtexpdate.Text = st.ExpDate.ToString();
            txtepdate.Text = st.EPDate.ToString();
            txtshipbillno.Text = st.ShipBillNO;
            txtshipbilldate.Text = st.ShipBillDate.ToString();
            DropDownList1.SelectedValue = st.Agent;
            txtrealizedamt.Text = st.RealizeAmt.ToString();
            LoadTakenQty();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Date can not be blank. " + ex.Message + "');", true);
        }
    }
    void LoadTakenQty()//Load data in gridview including taken quantity.
    {
        var stconsumptionexist = from s in db.ExpInvoiceTabs join p in db.ExInvItemTabs on s.invsl equals p.invsl
                                 join o in db.ExpMeterialUsedTabs on p.RecipeinvSL equals o.RecipeinvSL
                                 join r in db.ExpMetConsumptionTabs on o.expmetSL equals r.expmetSL
                                 where s.InvNo == txtinvno.Text && s.InvDate.Value.Year == 2023 && o.FactID == Convert.ToInt32((string)Session["factid"])
                                 select s.InvNo;
        if (stconsumptionexist.Count() > 0)
        {
            DataTable dt = new DataTable();
            DataRow dr = null;
            ////dt.Columns.Add(new DataColumn("Column0", typeof(string)));
            dt.Columns.Add(new DataColumn("ItemName", typeof(string)));
            dt.Columns.Add(new DataColumn("UsePercent", typeof(string)));
            dt.Columns.Add(new DataColumn("UseQty", typeof(string)));
            dt.Columns.Add(new DataColumn("WastagePercent", typeof(string)));
            dt.Columns.Add(new DataColumn("WastageQty", typeof(string)));
            dt.Columns.Add(new DataColumn("TotalUPQty", typeof(string)));
            dt.Columns.Add(new DataColumn("TakenQty", typeof(string)));
            dt.Columns.Add(new DataColumn("OpeningQty", typeof(string)));
            dt.Columns.Add(new DataColumn("OpeningVal", typeof(string)));
            dt.Columns.Add(new DataColumn("ClosingQty", typeof(string)));
            dt.Columns.Add(new DataColumn("ClosingVal", typeof(string)));
            dt.Columns.Add(new DataColumn("expmetSL", typeof(string)));
            var st = from inv in db.ExpInvoiceTabs join p in db.ExInvItemTabs on inv.invsl equals p.invsl
                     join s in db.ExpMeterialUsedTabs on p.RecipeinvSL equals s.RecipeinvSL
                     join o in db.ExpMetConsumptionTabs on s.expmetSL equals o.expmetSL
                     where inv.InvNo == txtinvno.Text && inv.InvDate.Value.Year ==2023
                     //orderby s.ItemType descending //&& s.ItemType != "ACCESSORIES"
                     select new { s.ItemName, s.UsePercent, s.UsedQty, s.WastagePercent, s.WastageQty, s.TotalUPQty, s.TakenQty, OpeningQty = o.OpeningQty, OpeningVal = o.OpeningValue, ClosingQty = o.ClosingQty, ClosingVal = o.ClosingVal, s.expmetSL };
            dt.Clear();
            foreach (var item in st)
            {
                dr = dt.NewRow();
                dr["ItemName"] = item.ItemName;
                dr["UsePercent"] = item.UsePercent;
                dr["UseQty"] = item.UsedQty;
                dr["WastagePercent"] = item.WastagePercent;
                dr["WastageQty"] = item.WastageQty;
                dr["TotalUPQty"] = item.TotalUPQty;
                dr["TakenQty"] = item.TakenQty;
                dr["OpeningQty"] = item.OpeningQty;
                dr["OpeningVal"] = item.OpeningVal;
                dr["ClosingQty"] = item.ClosingQty;
                dr["ClosingVal"] = item.ClosingVal;
                dr["expmetSL"] = item.expmetSL;
                dt.Rows.Add(dr);
            }

            ViewState["CurrentTable"] = dt;
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Invoice on the selected factory is not exist...');", true);
        }
    }
    protected void txtinvno_TextChanged(object sender, EventArgs e)
    {
        try{
        var st = (from s in db.ExpInvoiceTabs where s.InvNo == txtinvno.Text && s.InvDate.Value.Year ==2023 select s).First();
        lbldocsl.Text = st.DocSL.ToString();
        lblinvdate.Text = st.InvDate.Value.ToShortDateString();
        txtexpno.Text = st.ExpNo;
        txtepno.Text = st.EPNo;
        txtexpdate.Text = st.ExpDate.ToString();
        txtepdate.Text = st.EPDate.ToString();
        txtshipbillno.Text = st.ShipBillNO;
        txtshipbilldate.Text = st.ShipBillDate.ToString();
        DropDownList1.SelectedValue = st.Agent;
        txtrealizedamt.Text = st.RealizeAmt.ToString();
        LoadTakenQty();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Date can not be blank. " + ex.Message + "');", true);
        }
    }
    protected void btnpre_Click(object sender, EventArgs e)
    {
        try
        {
            var stnext = (from s in db.ExpInvoiceTabs where s.InvNo == txtinvno.Text && s.InvDate.Value.Year ==2023 select s).First();
            int factid = stnext.FactID.Value, docsl = stnext.DocSL.Value - 1;
            var st = (from s in db.ExpInvoiceTabs where s.FactID == factid && s.DocSL == docsl && s.InvDate.Value.Year ==2023 select s).First();
            lblinvdate.Text = st.InvDate.Value.ToShortDateString();
            lbldocsl.Text = st.DocSL.ToString();
            txtinvno.Text = st.InvNo;
            txtexpno.Text = st.ExpNo;
            txtepno.Text = st.EPNo;
            txtexpdate.Text = st.ExpDate.ToString();
            txtepdate.Text = st.EPDate.ToString();
            txtshipbillno.Text = st.ShipBillNO;
            txtshipbilldate.Text = st.ShipBillDate.ToString();
            DropDownList1.SelectedValue = st.Agent;
            txtrealizedamt.Text = st.RealizeAmt.ToString();
            LoadTakenQty();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Date can not be blank. " + ex.Message + "');", true);
        }
    }
}