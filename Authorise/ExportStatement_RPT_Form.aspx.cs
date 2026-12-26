using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Report_ExportStatement_RPT_Form : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        Session["project"] = (string)Session["factname"];
        Session["type"] = dropimptype.SelectedValue;
        Session["fromdate"] = txtexpfromdate.Text;
        Session["todate"] = txtexptomdate.Text;

        Response.Redirect("ExportStatementRpt_View.aspx");
    }
}