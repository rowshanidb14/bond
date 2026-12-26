using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_Tutorial : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            
        }
    }
    BondSoftDataContext db = new BondSoftDataContext();

    protected void Button1_Click(object sender, EventArgs e)
    {
        var st = from s in db.ImportInfoTabs select s.InvNo;
        DropDownList1.DataSource = st;
        DropDownList1.DataBind();
    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        var st = from s in db.ImportInfoTabs select s.File_No;
        DropDownList1.DataSource = st;
        DropDownList1.DataBind();
    }
}