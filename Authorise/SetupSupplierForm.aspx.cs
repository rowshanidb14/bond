using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_SetupSupplierForm : System.Web.UI.Page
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

    private void LoadData()
    {
        var stsear = from s in db.SupplierInfoTabs where s.SupplierName.StartsWith(TextBox1.Text) select s;
        GridView1.DataSource = stsear;
        GridView1.DataBind();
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
                   
                        sl = Convert.ToInt32(GridView1.Rows[i].Cells[6].Text);
                        //if (j == 8) woitemid = Convert.ToInt32(GridView1.Rows[i].Cells[j].Text);
                   
                    Label1.Text = sl.ToString();
                    var st = (from s in db.SupplierInfoTabs where s.supsl == int.Parse(Label1.Text) select s).First();
                    TextBox1.Text = st.SupplierName;
                    TextBox2.Text = st.SupAddress1;
                    TextBox3.Text = st.SupAddress2;
                    TextBox4.Text = st.SupPhone;
                    TextBox5.Text = st.SupRemarks;
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('CONTACT WITH DEVELOPER" + ex.Message.ToString() + "');", true);
        }
    }
    BondSoftDataContext db = new BondSoftDataContext();
    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            var st = new SupplierInfoTab
            {
                SupplierName = TextBox1.Text,
                SupAddress1 = TextBox2.Text,
                SupAddress2 = TextBox3.Text,
                SupPhone = TextBox4.Text,
                SupRemarks = TextBox5.Text,

            };
            db.SupplierInfoTabs.InsertOnSubmit(st);
            db.SubmitChanges();
            LoadData();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('CONTACT WITH DEVELOPER" + ex.Message.ToString() + "');", true);
        }
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        try
        {
            var st = (from s in db.SupplierInfoTabs where s.supsl == int.Parse(Label1.Text) select s).First();
            st.SupplierName = TextBox1.Text;
                st.SupAddress1 = TextBox2.Text;
                st.SupAddress2 = TextBox3.Text;
                st.SupPhone = TextBox4.Text;
                st.SupRemarks = TextBox5.Text;
                db.SubmitChanges(); 
            LoadData();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('CONTACT WITH DEVELOPER" + ex.Message.ToString() + "');", true);
        }
    }
    protected void Button3_Click(object sender, EventArgs e)
    {
        var stsear = from s in db.SupplierInfoTabs where s.SupplierName.StartsWith(TextBox6.Text) select s;
        GridView1.DataSource = stsear;
        GridView1.DataBind();
    }
}