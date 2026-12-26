using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_NOT_Permitted : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if ((string)Session["id"] != null)
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "Blink", "CallBlink('" + this.Label2.ClientID + "');", true);
            }
            else
            {
                Response.Redirect("Login_Form.aspx");
            }
        }
    }
    protected void Timer1_Tick(object sender, EventArgs e)
    {
        Response.Redirect("MainPage.aspx");
    }
}