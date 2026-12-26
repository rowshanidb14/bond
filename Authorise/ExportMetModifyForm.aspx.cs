using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;
using System.Drawing;

public partial class Authorise_ExportMetModifyForm : System.Web.UI.Page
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
    protected void Button1_Click(object sender, EventArgs e)
    {
        var stexist = from s in db.ExpInvoiceTabs
                      join o in db.ExInvItemTabs on s.invsl equals o.invsl
                      join m in db.ExpMeterialUsedTabs on o.RecipeinvSL equals m.RecipeinvSL
                      join mc in db.ExpMetConsumptionTabs on m.expmetSL equals mc.expmetSL
                      select s.InvNo;
        if (stexist.Count() > 0)
        {
            lblmsg.Text = "You can delete any item before consumption...";
        }
        else
        {
            lblmsg.Text = "";
            LoadData();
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
                cmd.CommandText = "select top 10 InvNo from ExpInvoiceTab where " +
                "DATEADD(day,27,InsertDate) >= '" + d + "'and FactID = '" + count + "' AND InvNo like  @SearchText + '%'";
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

    void LoadData()
    {
        var st = from s in db.ExpInvoiceTabs join p in db.ExInvItemTabs on s.invsl equals p.invsl
                 join o in db.ExpMeterialUsedTabs on p.RecipeinvSL equals o.RecipeinvSL
                 join itm in db.ItemInfos on o.ItemName equals itm.ItemName
                 join t in db.ImportItemTabs on itm.ItemName equals t.ItemName into g
                 from t in g.DefaultIfEmpty()
                 where s.InvNo == txtinvno.Text && s.InvDate.Value.Year == DateTime.Now.Year && o.FactID == Convert.ToInt32((string)Session["factid"])
                 orderby itm.ItemType descending //&& s.ItemType != "ACCESSORIES"
                 select new { s.InvNo, itm.ItemType, itm.ItemName, o.UsedQty, o.WastageQty, o.TotalUPQty, o.TakenQty, t.BillEntryNo, OpeningQty = t.AfterUseQty, o.expmetSL };
        GridView1.DataSource = st;
        GridView1.DataBind();
    }
    protected void txtinvno_TextChanged(object sender, EventArgs e)
    {
        var stexist = from s in db.ExpInvoiceTabs
                      join o in db.ExInvItemTabs on s.invsl equals o.invsl
                      join m in db.ExpMeterialUsedTabs on o.RecipeinvSL equals m.RecipeinvSL
                      join mc in db.ExpMetConsumptionTabs on m.expmetSL equals mc.expmetSL
                      select s.InvNo;
        if (stexist.Count() > 0)
        {
            lblmsg.Text = "You can delete any item before consumption...";
        }
        else
        {
            lblmsg.Text = "";
            LoadData();
        }
    }
    int select;
    protected void Button2_Click(object sender, EventArgs e)
    {
        try
        {

            int metsl = 0;
            for (int i = 0; i <= GridView1.Rows.Count - 1; i++)
            {
                GridViewRow row = GridView1.Rows[i];
                CheckBox Chbox = (CheckBox)row.FindControl("CheckBox2");
                if (Chbox.Checked == true)
                {
                    select++; //This is for find selected checkbox.
                }
            }
            // if u load this grid by page_load its show this messsage and its one kinds of error dont do ot in page_load.
            if (select == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('select checkbox for insert)');", true);
                return;
            }

            for (int i = 0; i <= GridView1.Rows.Count - 1; i++)
            {
                GridViewRow row = GridView1.Rows[i];
                CheckBox Chbox = (CheckBox)row.FindControl("CheckBox2");
                if (Chbox.Checked == true)
                {
                    //this is for read grdview.
                    metsl = Convert.ToInt32(GridView1.Rows[i].Cells[10].Text);

                  
                        var st = (from s in db.ExpMeterialUsedTabs where s.expmetSL == metsl select s).First();
                        db.ExpMeterialUsedTabs.DeleteOnSubmit(st);
                        db.SubmitChanges();
                    
                }
            }
            LoadData();

            //btnSubmit.Visible = false;
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Error :" + ex.Message.ToString() + "');", true);
        }
    }
    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        for (int i = 0; i < GridView1.Rows.Count; i++)
        {
            if (Convert.ToDouble(GridView1.Rows[i].Cells[9].Text) == 0)
            {
                GridView1.Rows[i].BackColor = Color.Orange;
            }
        }
    }
}