using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Report_StockStatement_RPT_Form : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void Button3_Click(object sender, EventArgs e)
    {
        Session["type"] = DropDownList1.SelectedValue;
        Session["fromdatest"] = txtstockfromdate.Text;
        Session["todatest"] = txtstoktomdate.Text;
        Response.Redirect("StockStatementView.aspx");
    }
}