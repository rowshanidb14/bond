using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_SearchConsumption : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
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
            }
        }
    }
    BondSoftDataContext db = new BondSoftDataContext();
    protected void Button1_Click(object sender, EventArgs e)
    {
        if (RadioButtonList1.SelectedValue == "Invoice NO")
        {
            var st = from s in db.ExpInvoiceTabs
                     join o in db.ExInvItemTabs on s.invsl equals o.invsl
                     join r in db.ExpMeterialUsedTabs on o.RecipeinvSL equals r.RecipeinvSL
                     join c in db.ExpMetConsumptionTabs on r.expmetSL equals c.expmetSL
                     join im in db.ImportItemTabs on c.ImpItemSL equals im.ImpItemSL
                     join imp in db.ImportInfoTabs on im.DocNo equals imp.DocNo
                     where s.InvNo == txtno.Text
                     select new { imp.BillEntryNo, im.ItemName, s.InvNo, o.TotalQty, o.Total_PCS, o.TotalCarton, r.TotalUPQty, r.TakenQty, c.OpeningQty, c.UseConsumQty, c.ClosingQty,s.UserName };
            GridView1.DataSource = st;
            GridView1.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "DOC / LC")
        {
            var st = from s in db.ExpInvoiceTabs
                     join o in db.ExInvItemTabs on s.invsl equals o.invsl
                     join r in db.ExpMeterialUsedTabs on o.RecipeinvSL equals r.RecipeinvSL
                     join c in db.ExpMetConsumptionTabs on r.expmetSL equals c.expmetSL
                     join im in db.ImportItemTabs on c.ImpItemSL equals im.ImpItemSL
                     join imp in db.ImportInfoTabs on im.DocNo equals imp.DocNo
                     where s.LC_DocNo == txtno.Text
                     select new { imp.BillEntryNo, im.ItemName, s.InvNo, o.TotalQty, o.Total_PCS, o.TotalCarton, r.TotalUPQty, r.TakenQty, c.OpeningQty, c.UseConsumQty, c.ClosingQty, s.UserName };
            GridView1.DataSource = st;
            GridView1.DataBind();
        }
       
        else if (RadioButtonList1.SelectedValue == "Date")
        {
            var st = from s in db.ExpInvoiceTabs
                     join o in db.ExInvItemTabs on s.invsl equals o.invsl
                     join r in db.ExpMeterialUsedTabs on o.RecipeinvSL equals r.RecipeinvSL
                     join c in db.ExpMetConsumptionTabs on r.expmetSL equals c.expmetSL
                     join im in db.ImportItemTabs on c.ImpItemSL equals im.ImpItemSL
                     join imp in db.ImportInfoTabs on im.DocNo equals imp.DocNo
                     where r.FactID == Convert.ToInt32((string)Session["factid"]) && s.InvDate >= DateTime.Parse(txtfromdate.Text) && s.InvDate <= DateTime.Parse(txttodate.Text)
                     orderby imp.BillEntryNo ascending
                     select new { imp.BillEntryNo, im.ItemName, s.InvNo, o.TotalQty, o.Total_PCS, o.TotalCarton, r.TotalUPQty, r.TakenQty, c.OpeningQty, c.UseConsumQty, c.ClosingQty, s.UserName };
            GridView1.DataSource = st;
            GridView1.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Bill Entry No")
        {
            var st = from s in db.ExpInvoiceTabs
                     join o in db.ExInvItemTabs on s.invsl equals o.invsl
                     join r in db.ExpMeterialUsedTabs on o.RecipeinvSL equals r.RecipeinvSL
                     join c in db.ExpMetConsumptionTabs on r.expmetSL equals c.expmetSL
                     join im in db.ImportItemTabs on c.ImpItemSL equals im.ImpItemSL
                     join imp in db.ImportInfoTabs on im.DocNo equals imp.DocNo
                     where imp.BillEntryNo == txtno.Text
                     select new { imp.BillEntryNo, im.ItemName, s.InvNo, o.TotalQty, o.Total_PCS, o.TotalCarton, r.TotalUPQty, r.TakenQty, c.OpeningQty, c.UseConsumQty, c.ClosingQty, s.UserName };
            GridView1.DataSource = st;
            GridView1.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Item Name")
        {
            if (txtno.Text != "" && txtfromdate.Text != "" && txttodate.Text != "")
            {
                var st = from s in db.ExpInvoiceTabs
                         join o in db.ExInvItemTabs on s.invsl equals o.invsl
                         join r in db.ExpMeterialUsedTabs on o.RecipeinvSL equals r.RecipeinvSL
                         join c in db.ExpMetConsumptionTabs on r.expmetSL equals c.expmetSL
                         join im in db.ImportItemTabs on c.ImpItemSL equals im.ImpItemSL
                         join imp in db.ImportInfoTabs on im.DocNo equals imp.DocNo
                         where im.ItemName== txtno.Text && r.FactID == Convert.ToInt32((string)Session["factid"]) && s.InvDate >= DateTime.Parse(txtfromdate.Text) && s.InvDate <= DateTime.Parse(txttodate.Text)
                         orderby s.InvNo ascending
                         select new { imp.BillEntryNo, im.ItemName, s.InvNo, o.TotalQty, o.Total_PCS, o.TotalCarton, r.TotalUPQty, r.TakenQty, c.OpeningQty, c.UseConsumQty, c.ClosingQty, s.UserName };
                GridView1.DataSource = st;
                GridView1.DataBind();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Text box cannot be null...');", true);
            }
        }
        else if (RadioButtonList1.SelectedValue == "Item Type")
        {
            if (txtno.Text != "" && txtfromdate.Text != "" && txttodate.Text != "")
            {
                var st = from s in db.ExpInvoiceTabs
                         join o in db.ExInvItemTabs on s.invsl equals o.invsl
                         join r in db.ExpMeterialUsedTabs on o.RecipeinvSL equals r.RecipeinvSL
                         join c in db.ExpMetConsumptionTabs on r.expmetSL equals c.expmetSL
                         join im in db.ImportItemTabs on c.ImpItemSL equals im.ImpItemSL
                         join imp in db.ImportInfoTabs on im.DocNo equals imp.DocNo
                         join item in db.ItemInfos on c.ItemName equals item.ItemName
                         where item.ItemType== txtno.Text && r.FactID == Convert.ToInt32((string)Session["factid"]) && s.InvDate >= DateTime.Parse(txtfromdate.Text) && s.InvDate <= DateTime.Parse(txttodate.Text) 
                         orderby s.InvNo ascending
                         select new { imp.BillEntryNo, im.ItemName, s.InvNo, o.TotalQty, o.Total_PCS, o.TotalCarton, r.TotalUPQty, r.TakenQty, c.OpeningQty, c.UseConsumQty, c.ClosingQty, s.UserName };
                GridView1.DataSource = st;
                GridView1.DataBind();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Text box cannot be null...');", true);
            }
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
        }
      
        else if (RadioButtonList1.SelectedValue == "Date")
        {
            lblno.Text = "";
            lblfrom.Visible = true;
            lblto.Visible = true;
            txtno.Visible = false;
            txtfromdate.Visible = true;
            txttodate.Visible = true;
        }
        else if (RadioButtonList1.SelectedValue == "Bill Entry No")
        {
            lblno.Text = "Bill Entry No";
            lblfrom.Visible = false;
            lblto.Visible = false;
            txtno.Visible = true;
            txtfromdate.Visible = false;
            txttodate.Visible = false;
        }
        else if (RadioButtonList1.SelectedValue == "Item Name")
        {
            lblno.Text = "Item Name";
            lblfrom.Visible = true;
            lblto.Visible = true;
            txtno.Visible = true;
            txtfromdate.Visible = true;
            txttodate.Visible = true;
        }
        else if (RadioButtonList1.SelectedValue == "Item Type")
        {
            lblno.Text = "Item Type";
            lblfrom.Visible = true;
            lblto.Visible = true;
            txtno.Visible = true;
            txtfromdate.Visible = true;
            txttodate.Visible = true;
        }
    }

    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        Response.Clear();
        Response.AddHeader("content-disposition", "attachment;filename=FileName.xls");
        Response.Charset = "";
        Response.ContentType = "application/vnd.xls";
        System.IO.StringWriter stringWrite = new System.IO.StringWriter();
        System.Web.UI.HtmlTextWriter htmlWrite =
        new HtmlTextWriter(stringWrite);
        GridView1.RenderControl(htmlWrite);
        Response.Write(stringWrite.ToString());
        Response.End();
    }

    public override void VerifyRenderingInServerForm(Control control)
    {

    }
}