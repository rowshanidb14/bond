using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_SearchExportForm : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            lblno.Text = "Invoice NO";
            lblfrom.Visible = false;
            lblto.Visible = false;
            txtno.Visible = true;
            txtfromdate.Visible = false;
            txttodate.Visible = false;
            Dropsupplier.Visible = false;
        }
    }
    protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (RadioButtonList1.SelectedValue == "Invoice NO")
        {
            lblno.Text = "Invoice NO";
            lblfrom.Visible = false;
            lblto.Visible = false;
            txtno.Visible = true;
            txtno.Text = "";
            txtfromdate.Visible = false;
            txttodate.Visible = false;
            Dropsupplier.Visible = false;
        }
        else if (RadioButtonList1.SelectedValue == "DOC / LC")
        {
            lblno.Text = "DOC / LC";
            lblfrom.Visible = false;
            lblto.Visible = false;
            txtno.Visible = true;
            txtno.Text = "";
            txtfromdate.Visible = false;
            txttodate.Visible = false;
            Dropsupplier.Visible = false;
        }
        else if (RadioButtonList1.SelectedValue == "Buyer")
        {
            lblno.Text = "Buyer";
            lblfrom.Visible = true;
            lblto.Visible = true;
            txtno.Visible = false;
            txtfromdate.Visible = true;
            txttodate.Visible = true;
            Dropsupplier.Visible = true;
        }
        else if (RadioButtonList1.SelectedValue == "Date")
        {
            lblno.Text = "";
            lblfrom.Visible = true;
            lblto.Visible = true;
            txtno.Visible = false;
            txtfromdate.Visible = true;
            txttodate.Visible = true;
            Dropsupplier.Visible = false;
        }
        else if (RadioButtonList1.SelectedValue == "Export Date")
        {
            lblno.Text = "Item Type";
            lblfrom.Visible = true;
            lblto.Visible = true;
            txtno.Visible = true;
            txtfromdate.Visible = true;
            txttodate.Visible = true;
            Dropsupplier.Visible = false;
        }

    }
    BondSoftDataContext db = new BondSoftDataContext();
   
    protected void Button1_Click(object sender, EventArgs e)
    {
        if (RadioButtonList1.SelectedValue == "Invoice NO")
        {
            var st = from s in db.ExpInvoiceTabs
                     join o in db.ExInvItemTabs on s.invsl equals o.invsl
                     join r in db.RecipeInfoTabs on o.RecipeSL equals r.RecipeSL
                     where s.InvNo== txtno.Text
                     orderby s.InvNo ascending
                     select new { s.InvNo, InvDate = s.InvDate.Value.ToShortDateString(), s.LC_DocType, s.LC_DocNo, s.Buyer, s.ExpNo, s.EPNo, r.RecipeSL, o.TotalQty, o.Total_PCS, o.TotalCarton };
            GridView1.DataSource = st;
            GridView1.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "DOC / LC")
        {
            var st = from s in db.ExpInvoiceTabs
                     join o in db.ExInvItemTabs on s.invsl equals o.invsl
                     join r in db.RecipeInfoTabs on o.RecipeSL equals r.RecipeSL
                     where s.LC_DocNo == txtno.Text 
                     select new { s.InvNo, InvDate = s.InvDate.Value.ToShortDateString(), s.LC_DocType, s.LC_DocNo, s.Buyer, s.ExpNo, s.EPNo, r.RecipeSL, o.TotalQty, o.Total_PCS, o.TotalCarton };
            GridView1.DataSource = st;
            GridView1.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Buyer")
        {
            var st = from s in db.ExpInvoiceTabs
                     join o in db.ExInvItemTabs on s.invsl equals o.invsl
                     join r in db.RecipeInfoTabs on o.RecipeSL equals r.RecipeSL
                     where s.Buyer == Dropsupplier.SelectedValue && s.FactID == Convert.ToInt32((string)Session["factid"]) && s.InvDate >= DateTime.Parse(txtfromdate.Text) && s.InvDate <= DateTime.Parse(txttodate.Text)
                     select new { s.InvNo, InvDate = s.InvDate.Value.ToShortDateString(), s.LC_DocType, s.LC_DocNo, s.Buyer, s.ExpNo, s.EPNo, r.RecipeSL, o.TotalQty, o.Total_PCS, o.TotalCarton };
            GridView1.DataSource = st;
            GridView1.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Date")
        {
            var st = from s in db.ExpInvoiceTabs
                     join o in db.ExInvItemTabs on s.invsl equals o.invsl
                     join r in db.RecipeInfoTabs on o.RecipeSL equals r.RecipeSL
                     where s.FactID==Convert.ToInt32((string)Session["factid"]) && s.InvDate >= DateTime.Parse(txtfromdate.Text) && s.InvDate <= DateTime.Parse(txttodate.Text)
                     orderby s.InvNo ascending
                     select new { s.InvNo, InvDate = s.InvDate.Value.ToShortDateString(), s.LC_DocType, s.LC_DocNo, s.Buyer, s.ExpNo, s.EPNo,r.RecipeSL, o.TotalQty, o.Total_PCS, o.TotalCarton };
            GridView1.DataSource = st;
            GridView1.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Export Date")
        {
            var st = from s in db.ExportStatement_Views
                     where s.ItemType== txtno.Text && s.FactID == Convert.ToInt32((string)Session["factid"]) && s.InvDate >= DateTime.Parse(txtfromdate.Text) && s.InvDate <= DateTime.Parse(txttodate.Text)
                     orderby s.InvNo ascending
                     select new { s.InvNo, InvDate = s.InvDate.Value.ToShortDateString(), s.ExpNo, s.ExpDate, s.ShipBillNO, s.ShipBillDate,  s.TotalQty,s.Amount,s.UsedQty,s.WastageQty, s.ItemType,s.EPNo,s.EPDate };
            GridView1.DataSource = st;
            GridView1.DataBind();
        }

    }
    protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
    {

        string invno = "";
        int Index = ((GridViewRow)(sender as Control).NamingContainer).RowIndex;
        if (((CheckBox)GridView1.Rows[Index].FindControl("CheckBox1")).Checked == true)
        {
            invno = GridView1.Rows[Index].Cells[1].Text;
            var st = from s in db.Consumption_Certificate_Views where s.InvNo == invno orderby s.ItemType descending select new { s.InvNo, s.BondNo, s.ItemName, s.OpeningQty, s.OpeningValue, s.UseConsumQty, s.TakenValue, s.ClosingQty, s.ClosingVal };
            GridView2.DataSource = st;
            GridView2.DataBind();
        }
        else
        {
            GridView2.DataSource = "";
            GridView2.DataBind();
        }
    }
}