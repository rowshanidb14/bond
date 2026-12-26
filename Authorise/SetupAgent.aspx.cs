using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_SetupAgent : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if ((string)Session["id"] != null)
            {
                var stas = from s in db.UserPermissionTabs where s.UserName == (string)Session["id"] && s.AspxName == "Import" select s;
                if (stas.Count() > 0)
                {
                    var st = (from s in db.UserPermissionTabs where s.UserName == (string)Session["id"] && s.AspxName == "Import" select s).First();
                    if (st.Insert == true)
                    {
                        LoadData();
                    }
                    else if (st.Insert == false)
                    {
                        Response.Redirect("NOT_Permitted.aspx");
                    }
                }
                else
                {
                    Response.Redirect("NOT_Permitted.aspx");
                }
            }
            else
            {
                Response.Redirect("Login_Form.aspx");
            }
            //int wono = (int)Session["woid"];
        }
     
    }
    BondSoftDataContext db = new BondSoftDataContext();
    protected void Button1_Click(object sender, EventArgs e)
    {
        var st = new AgentInfoTab {AgentName=TextBox1.Text,AgentAddress=TextBox2.Text, };
        db.AgentInfoTabs.InsertOnSubmit(st);
        db.SubmitChanges();
        LoadData();
    }
    void LoadData()
    {
        var st = from s in db.AgentInfoTabs select s;
        GridView1.DataSource = st;
        GridView1.DataBind();
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        var st = (from s in db.AgentInfoTabs where s.AgentID==int.Parse(Label1.Text) select s).First();
        st.AgentName = TextBox1.Text; st.AgentAddress = TextBox2.Text;
        db.SubmitChanges();
        LoadData();
    }
    protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            int sl = 0;
            for (int i = 0; i <= GridView1.Rows.Count - 1; i++)
            {
                GridViewRow row = GridView1.Rows[i];
                CheckBox Chbox = (CheckBox)row.FindControl("CheckBox1");
                if (Chbox.Checked == true)
                {
                    //this is for read grdview.
                    for (int j = 0; j < GridView1.Rows[i].Cells.Count; j++)
                    {
                        if (j == 1) sl = Convert.ToInt32(GridView1.Rows[i].Cells[j].Text);
                        //if (j == 8) woitemid = Convert.ToInt32(GridView1.Rows[i].Cells[j].Text);
                    }
                    Label1.Text = sl.ToString();
                    var st = (from s in db.AgentInfoTabs where s.AgentID == int.Parse(Label1.Text) select s).First();
                    TextBox1.Text = st.AgentName;
                    TextBox2.Text = st.AgentAddress;
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('CONTACT WITH DEVELOPER" + ex.Message.ToString() + "');", true);
        }
    }
    protected void Button3_Click(object sender, EventArgs e)
    {
        var st = from s in db.AgentInfoTabs where s.AgentName.StartsWith(TextBox1.Text) select s;
        GridView1.DataSource = st;
        GridView1.DataBind();
    }
}