using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Login_Form : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            var st = from s in db.FactoryInfoTabs select s.FactName;
            DropDownList1.DataSource = st;
            DropDownList1.DataBind();
            DropDownList1.SelectedValue = "Premier 1888 Ltd.";
            var stfact = (from s in db.FactoryInfoTabs where s.FactName == DropDownList1.SelectedValue select s).First();
            Label1.Text = stfact.FactSL.ToString();
            Label2.Text = stfact.FactAddress1;
            TextBox1.Focus();
        }
    }
    BondSoftDataContext db = new BondSoftDataContext();

    protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
    {
        Session["factname"] = DropDownList1.SelectedValue;
        Session["factid"] = Label1.Text;
        Session["id"] = TextBox1.Text;
        Session["factaddress"] = Label2.Text;
        var st = (from s in db.UserInfoTabs where s.UserName == TextBox1.Text select s).First();

        if (st.Password == TextBox4.Text & st.FactID == int.Parse(Label1.Text))
        {
            Response.Redirect("~/Authorise/MainPage.aspx");
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Username or password is incorrect. Try again...');", true);
        }
    }



    protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        var stfact = (from s in db.FactoryInfoTabs where s.FactName == DropDownList1.SelectedValue select s).First();
        Label1.Text = stfact.FactSL.ToString();
        Label2.Text = stfact.FactAddress1;
        TextBox1.Focus();
    }

  
}