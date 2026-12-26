using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_SearchStockForm : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            lblno.Text = "Item Type";
            lblfrom.Visible = true;
            lblto.Visible = true;
            txtno.Visible = true;
            txtfromdate.Visible = true;
            txttodate.Visible = true;
        }
    }
    protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
    {
    
        if (RadioButtonList1.SelectedValue == "Date")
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
        else if (RadioButtonList1.SelectedValue == "Item Type")
        {
            lblno.Text = "Item Type";
            lblfrom.Visible = true;
            lblto.Visible = true;
            txtno.Visible = true;
            txtfromdate.Visible = true;
            txttodate.Visible = true;
        }
        else if (RadioButtonList1.SelectedValue == "%Item Name%")
        {
            lblno.Text = "%Item Name%";
            lblfrom.Visible = true;
            lblto.Visible = true;
            txtno.Visible = true;
            txtfromdate.Visible = true;
            txttodate.Visible = true;
        }
        else if (RadioButtonList1.SelectedValue == "Balance")
        {
            lblno.Text = "Item Type";
            lblfrom.Visible = false;
            lblto.Visible = false;
            txtno.Visible = true;
            txtfromdate.Visible = false;
            txttodate.Visible = false;
        }
    }
    BondSoftDataContext db = new BondSoftDataContext();
    protected void Button1_Click(object sender, EventArgs e)
    {
        if (RadioButtonList1.SelectedValue == "Date")
        {
            var st = from s in db.Stock_Info_Views
                     where s.FactID == Convert.ToInt32((string)Session["factid"]) && s.InvDate >= DateTime.Parse(txtfromdate.Text) && s.InvDate <= DateTime.Parse(txttodate.Text) && s.ReadOutStatus==true
                     orderby s.ItemType,s.ItemName, s.FileNo ascending
                     select new { s.FactID, s.ItemType, s.ItemName, s.FileNo, s.BillEntryNo, s.BillEntryDate, Opening = s.Quantity, Consumption = s.UseConsumQty, Closing = s.AfterUseQty };
            GridView2.DataSource = st;
            GridView2.DataBind();
        }
        if (RadioButtonList1.SelectedValue == "Bill Entry No")
        {
            var st = from s in db.Stock_Info_Views
                     where s.BillEntryNo == txtno.Text
                     select new { s.FactID, s.ItemType, s.ItemName, s.FileNo, s.BillEntryNo, s.BillEntryDate, Opening = s.Quantity, Consumption = s.UseConsumQty, Closing = s.AfterUseQty };
            GridView2.DataSource = st;
            GridView2.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Item Type")
        {
            if (txtno.Text != "" && txtfromdate.Text != "" && txttodate.Text != "")
            {
                var st = from s in db.Stock_Info_Views
                         where s.ItemType==txtno.Text && s.FactID == Convert.ToInt32((string)Session["factid"]) && s.InvDate >= DateTime.Parse(txtfromdate.Text) && s.InvDate <= DateTime.Parse(txttodate.Text) && s.ReadOutStatus == true
                         orderby s.ItemType, s.ItemName, s.FileNo ascending
                         select new { s.FactID,s.ItemType, s.ItemName, s.FileNo, s.BillEntryNo, s.BillEntryDate, Opening = s.Quantity, Consumption = s.UseConsumQty, Closing = s.AfterUseQty };
                GridView2.DataSource = st;
                GridView2.DataBind();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Text box cannot be null...');", true);
            }
        }
        else if (RadioButtonList1.SelectedValue == "%Item Name%")
        {
            if (txtno.Text != "" && txtfromdate.Text != "" && txttodate.Text != "")
            {
                var st = from s in db.Stock_Info_Views
                         where s.ItemName.Contains(txtno.Text) && s.FactID == Convert.ToInt32((string)Session["factid"]) && s.InvDate >= DateTime.Parse(txtfromdate.Text) && s.InvDate <= DateTime.Parse(txttodate.Text) && s.ReadOutStatus == true
                         orderby s.ItemType, s.ItemName, s.FileNo ascending
                         select new { s.FactID, s.ItemType, s.ItemName, s.FileNo, s.BillEntryNo, s.BillEntryDate, Opening = s.Quantity, Consumption = s.UseConsumQty, Closing = s.AfterUseQty };
                GridView2.DataSource = st;
                GridView2.DataBind();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Text box cannot be null...');", true);
            }

        }
        else if (RadioButtonList1.SelectedValue == "Balance")
        {
            if (txtno.Text != "")
            {
                var st = from s in db.Stock_Info_Views
                         where s.ItemType == txtno.Text && s.FactID == Convert.ToInt32((string)Session["factid"]) && s.AfterUseQty > 0 && s.ReadOutStatus == true
                         orderby s.ItemType, s.ItemName, s.FileNo ascending
                         select new { s.FactID, s.ItemType, s.ItemName, s.FileNo, s.BillEntryNo, s.BillEntryDate, Opening = s.Quantity, Consumption = s.UseConsumQty, Closing = s.AfterUseQty };
                GridView2.DataSource = st;
                GridView2.DataBind();
            }
            else
            {
                var st = from s in db.Stock_Info_Views
                         where s.FactID == Convert.ToInt32((string)Session["factid"]) && s.AfterUseQty > 0 && s.ReadOutStatus == true
                         orderby s.ItemType, s.ItemName, s.FileNo ascending
                         select new { s.FactID, s.ItemType, s.ItemName, s.FileNo, s.BillEntryNo, s.BillEntryDate, Opening = s.Quantity, Consumption = s.UseConsumQty, Closing = s.AfterUseQty };
                GridView2.DataSource = st;
                GridView2.DataBind();
            }
        }
        double opening=0, consumption=0,closing = 0;
        for (int i = 0; i < GridView2.Rows.Count; ++i)
        {
            opening += Convert.ToDouble(GridView2.Rows[i].Cells[6].Text.ToString());
            consumption += Convert.ToDouble(GridView2.Rows[i].Cells[7].Text.ToString());
            closing += Convert.ToDouble(GridView2.Rows[i].Cells[8].Text.ToString());
        }
        Label3.Text = "Opening : " + opening.ToString() + " . Consumption : " + consumption.ToString() + " . Closing : " + closing.ToString() + " .";
    }
}