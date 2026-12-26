using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_SearchGRNForm : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            lblno.Text = "BOE NO";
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
        if (RadioButtonList1.SelectedValue == "BILL ENTRY NO")
        {
            lbldescription.Text = "Import Info.";
            lblno.Text = "BOE NO";
            lblfrom.Visible = false;
            lblto.Visible = false;
            txtno.Visible = true;
            txtfromdate.Visible = false;
            txttodate.Visible = false;
            Dropsupplier.Visible = false;
        }
        else if (RadioButtonList1.SelectedValue == "FILE NO")
        {
            lbldescription.Text = "Import Info.";
            lblno.Text = "FILE NO";
            lblfrom.Visible = false;
            lblto.Visible = false;
            txtno.Visible = true;
            txtfromdate.Visible = false;
            txttodate.Visible = false;
            Dropsupplier.Visible = false;
        }
        else if (RadioButtonList1.SelectedValue == "Invoice No")
        {
            lbldescription.Text = "Import Info.";
            lblno.Text = "Invoice No";
            lblfrom.Visible = false;
            lblto.Visible = false;
            txtno.Visible = true;
            txtfromdate.Visible = false;
            txttodate.Visible = false;
            Dropsupplier.Visible = false;
        }
        else if (RadioButtonList1.SelectedValue == "Supplier")
        {
            lbldescription.Text = "Import Info.";
            lblno.Text = "Supplier";
            lblfrom.Visible = true;
            lblto.Visible = true;
            txtno.Visible = false;
            txtfromdate.Visible = true;
            txttodate.Visible = true;
            Dropsupplier.Visible = true;
        }
        else if (RadioButtonList1.SelectedValue == "GRN NO")
        {
            lbldescription.Text = "Import Info.";
            lblno.Text = "GRN NO";
            lblfrom.Visible = false;
            lblto.Visible = false;
            txtno.Visible = true;
            txtfromdate.Visible = false;
            txttodate.Visible = false;
            Dropsupplier.Visible = false;
        }
        else if (RadioButtonList1.SelectedValue == "Entry Date")
        {
            lbldescription.Text = "Import Info.";
            lblno.Text = "";
            lblfrom.Visible = true;
            lblto.Visible = true;
            txtno.Visible = false;
            txtfromdate.Visible = true;
            txttodate.Visible = true;
            Dropsupplier.Visible = false;
        }
        else if (RadioButtonList1.SelectedValue == "Item")
        {
            lbldescription.Text = "Import Info.";
            lblno.Text = "Item Name";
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
        if (RadioButtonList1.SelectedValue == "BILL ENTRY NO")
        {
            var st = from s in db.ItemInfos
                     join o in db.LCItem_Tabs on s.ItemName equals o.ItemName
                     join im in db.ImportItemTabs on o.LCItemSL equals im.LCItemSL
                     join gr in db.ImportInvGRNItem_Tabs on im.ImpItemSL equals gr.ImpItemSL
                     join inv in db.ImportInfoTabs on im.DocNo equals inv.DocNo
                     join grinfo in db.ImportInvGRN_Tabs on gr.GRSL equals grinfo.GRSL
                     where inv.BillEntryNo == txtno.Text
                     select new { inv.InvNo, inv.InvDate,inv.BillEntryNo, inv.SuppName, grinfo.File_No, grinfo.GRNNO, grinfo.GRN_Date, s.ItemName, gr.GrnQty, };
            GridView1.DataSource = st;
            GridView1.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "FILE NO")
        {
            var st = from s in db.ItemInfos
                     join o in db.LCItem_Tabs on s.ItemName equals o.ItemName
                     join im in db.ImportItemTabs on o.LCItemSL equals im.LCItemSL
                     join gr in db.ImportInvGRNItem_Tabs on im.ImpItemSL equals gr.ImpItemSL
                     join inv in db.ImportInfoTabs on im.DocNo equals inv.DocNo
                     join grinfo in db.ImportInvGRN_Tabs on gr.GRSL equals grinfo.GRSL
                     where inv.File_No == txtno.Text
                     select new { inv.InvNo, inv.InvDate, inv.BillEntryNo, inv.SuppName, grinfo.File_No, grinfo.GRNNO, grinfo.GRN_Date, s.ItemName, gr.GrnQty, };
            GridView1.DataSource = st;
            GridView1.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Invoice No")
        {
            var st = from s in db.ItemInfos
                     join o in db.LCItem_Tabs on s.ItemName equals o.ItemName
                     join im in db.ImportItemTabs on o.LCItemSL equals im.LCItemSL
                     join gr in db.ImportInvGRNItem_Tabs on im.ImpItemSL equals gr.ImpItemSL
                     join inv in db.ImportInfoTabs on im.DocNo equals inv.DocNo
                     join grinfo in db.ImportInvGRN_Tabs on gr.GRSL equals grinfo.GRSL
                     where inv.InvNo == txtno.Text
                     select new { inv.InvNo, inv.InvDate, inv.BillEntryNo, inv.SuppName, grinfo.File_No, grinfo.GRNNO, grinfo.GRN_Date, s.ItemName, gr.GrnQty, };
            GridView1.DataSource = st;
            GridView1.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Supplier")
        {
            var st = from s in db.ItemInfos
                     join o in db.LCItem_Tabs on s.ItemName equals o.ItemName
                     join im in db.ImportItemTabs on o.LCItemSL equals im.LCItemSL
                     join gr in db.ImportInvGRNItem_Tabs on im.ImpItemSL equals gr.ImpItemSL
                     join inv in db.ImportInfoTabs on im.DocNo equals inv.DocNo
                     join grinfo in db.ImportInvGRN_Tabs on gr.GRSL equals grinfo.GRSL
                     where inv.SuppName == Dropsupplier.SelectedValue && grinfo.GRN_Date.Value.Date >= DateTime.Parse(txtfromdate.Text) && grinfo.GRN_Date.Value.Date <= DateTime.Parse(txttodate.Text)
                     select new { inv.InvNo, inv.InvDate, inv.BillEntryNo, inv.SuppName, grinfo.File_No, grinfo.GRNNO, grinfo.GRN_Date, s.ItemName, gr.GrnQty, };
            GridView1.DataSource = st;
            GridView1.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "GRN NO")
        {
            var st = from s in db.ItemInfos
                     join o in db.LCItem_Tabs on s.ItemName equals o.ItemName
                     join im in db.ImportItemTabs on o.LCItemSL equals im.LCItemSL
                     join gr in db.ImportInvGRNItem_Tabs on im.ImpItemSL equals gr.ImpItemSL
                     join inv in db.ImportInfoTabs on im.DocNo equals inv.DocNo
                     join grinfo in db.ImportInvGRN_Tabs on gr.GRSL equals grinfo.GRSL
                     where grinfo.GRNNO == txtno.Text
                     select new { inv.InvNo, inv.InvDate, inv.BillEntryNo, inv.SuppName, grinfo.File_No, grinfo.GRNNO, grinfo.GRN_Date, s.ItemName, gr.GrnQty, };
            GridView1.DataSource = st;
            GridView1.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Entry Date")
        {
            var st = from s in db.ItemInfos
                     join o in db.LCItem_Tabs on s.ItemName equals o.ItemName
                     join im in db.ImportItemTabs on o.LCItemSL equals im.LCItemSL
                     join gr in db.ImportInvGRNItem_Tabs on im.ImpItemSL equals gr.ImpItemSL
                     join inv in db.ImportInfoTabs on im.DocNo equals inv.DocNo
                     join grinfo in db.ImportInvGRN_Tabs on gr.GRSL equals grinfo.GRSL
                     where grinfo.GRN_Date.Value.Date >= DateTime.Parse(txtfromdate.Text) && grinfo.GRN_Date.Value.Date <= DateTime.Parse(txttodate.Text)
                     select new { inv.InvNo, inv.InvDate, inv.BillEntryNo, inv.SuppName, grinfo.File_No, grinfo.GRNNO, grinfo.GRN_Date, s.ItemName, gr.GrnQty, };
            GridView1.DataSource = st;
            GridView1.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Item")
        {
            var st = from s in db.ItemInfos
                     join o in db.LCItem_Tabs on s.ItemName equals o.ItemName
                     join im in db.ImportItemTabs on o.LCItemSL equals im.LCItemSL
                     join gr in db.ImportInvGRNItem_Tabs on im.ImpItemSL equals gr.ImpItemSL
                     join inv in db.ImportInfoTabs on im.DocNo equals inv.DocNo
                     join grinfo in db.ImportInvGRN_Tabs on gr.GRSL equals grinfo.GRSL
                     where s.ItemName == txtno.Text && grinfo.GRN_Date.Value.Date >= DateTime.Parse(txtfromdate.Text) && grinfo.GRN_Date.Value.Date <= DateTime.Parse(txttodate.Text)
                     select new { inv.InvNo, inv.InvDate, inv.BillEntryNo,inv.SuppName, grinfo.File_No, grinfo.GRNNO, grinfo.GRN_Date, s.ItemName, gr.GrnQty, };
            GridView1.DataSource = st;
            GridView1.DataBind();
        }
        
    }

    protected void LinkButton5_Click(object sender, EventArgs e)
    {

    }
}