using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;

public partial class Authorise_Certificate : System.Web.UI.Page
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
        LoadGid();
    }
    void LoadGid()
    {
        var stinvsl = (from s in db.ExpInvoiceTabs where s.InvNo == txtinvno.Text && s.InvDate.Value.Year == DateTime.Now.Year
                       select s).First();
        int invsl = stinvsl.invsl;
        var stexist = from s in db.ExpInvoiceTabs where s.invsl > invsl select s.invsl;
        if (stexist.Count() > 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Failed to Delete due to LIPO Method.');", true);
        }
        else
        {
            var st = from im in db.Complete_ItemInfo_Views
                     join o in db.ExpMetConsumptionTabs on im.ImpItemSL equals o.ImpItemSL
                     join ep in db.ExpMeterialUsedTabs on o.expmetSL equals ep.expmetSL
                     join expinv in db.ExInvItemTabs on ep.RecipeinvSL equals expinv.RecipeinvSL
                     join inv in db.ExpInvoiceTabs on expinv.invsl equals inv.invsl
                     where inv.InvNo == txtinvno.Text && inv.InvDate.Value.Year == DateTime.Now.Year
                     select new { inv.InvNo, im.ItemName, im.BillEntryNo, im.Quantity, im.AfterUseQty, o.UseConsumQty, o.SLNO };
            GridView1.DataSource = st;
            GridView1.DataBind();
        }
    }
    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static List<string> Searchinv(string prefixText, int count)
    {
        DateTime d = DateTime.Now.Date;
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BondDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "select top 10 InvNo from ExpInvoiceTab where " + "FactID = '"
                    + count + "'AND InvNo like  @SearchText + '%'";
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
    protected void Button2_Click(object sender, EventArgs e)
    {
        try
        {
            if ((string)Session["id"] != null)
            {
                if (GridView1.Rows.Count > 0)
                {
                    int sl = 0; double qty = 0; string beno = "", itemname = "";
                    for (int i = 0; i < GridView1.Rows.Count; i++)
                    {
                        sl = Convert.ToInt32(GridView1.Rows[i].Cells[6].Text);
                        qty = Convert.ToDouble(GridView1.Rows[i].Cells[5].Text);
                        beno = GridView1.Rows[i].Cells[2].Text;
                        itemname = GridView1.Rows[i].Cells[1].Text;
                        var st = (from s in db.ExpMetConsumptionTabs where s.SLNO == sl select s).First();
                        var stupdate = (from  s in db.ImportItemTabs 
                                        join c in db.ExpMetConsumptionTabs on s.ImpItemSL equals c.ImpItemSL
                                        where c.SLNO==sl
                                        select s).First();
                        st.UseConsumQty = st.UseConsumQty - qty;
                        stupdate.AfterUseQty = stupdate.AfterUseQty + qty;
                        var stitemstockUpdate = (from s in db.ItemInfos where s.ItemName == itemname select s).First();
                        stitemstockUpdate.ItemQty = stitemstockUpdate.ItemQty + qty; //Update stock in item info
                        db.SubmitChanges();
                    }
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Successfully moved...');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Load Invoice...');", true);
                }
                
                LoadGid();
            }
            else
            {
                Response.Redirect("Login_Form.aspx");
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Error : " + ex.Message + "');", true);
        }
    }
    protected void Button3_Click(object sender, EventArgs e)
    {
        try
        {
            if ((string)Session["id"] != null)
            {
                double qtysum = 0; double qty = 0; string inv = "";
                if (GridView1.Rows.Count > 0)
                {
                    for (int i = 0; i < GridView1.Rows.Count; i++)
                    {
                        inv = GridView1.Rows[i].Cells[0].Text;
                        qty = Convert.ToDouble(GridView1.Rows[i].Cells[5].Text);
                    }
                    qtysum = qtysum + qty;
                    if (qtysum <= 0)
                    {
                        var st = (from s in db.ExpInvoiceTabs where s.InvNo == txtinvno.Text select s).First();
                        db.ExpInvoiceTabs.DeleteOnSubmit(st);
                        db.SubmitChanges();
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Successfully Delete...');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Move all quantity in bond then try...');", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Load Invoice...');", true);
                }
                LoadGid();
            }
            else
            {
                Response.Redirect("Login_Form.aspx");
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Error : "+ex.Message+ "');", true);
        }
    }
}