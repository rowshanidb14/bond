using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Report_ImportStatement_RPT_Form : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
        }
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        Session["project"] = (string)Session["factname"];
        Session["type"] = dropimptype.SelectedValue;
        Session["fromdate"] = txtimpfromdate.Text;
        Session["todate"] = txtimptomdate.Text;
        if (RadioButtonList1.SelectedValue == "Import")
        {
            Response.Redirect("ImportStatementView.aspx");
        }
        else if (RadioButtonList1.SelectedValue == "Consumption (Shipping Bill)")
        {
            Response.Redirect("ConsumptionWithShippingBillView.aspx");
        }
    }

    protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (RadioButtonList1.SelectedValue == "Import")
        {
            dropimptype.Visible = true;
        }
        else if (RadioButtonList1.SelectedValue == "Consumption (Shipping Bill)")
        {
            dropimptype.Visible = false;
        }
    }
}