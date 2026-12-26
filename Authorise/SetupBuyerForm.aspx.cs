using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_SetupBuyerForm : System.Web.UI.Page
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
        var stsear = from s in db.BuyerInfoTabs where s.BuyerName.StartsWith(TextBox1.Text) orderby s.BuyerName ascending select s;
        GridView1.DataSource = stsear;
        GridView1.DataBind();
    }
    BondSoftDataContext db = new BondSoftDataContext();
    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            var st = new BuyerInfoTab
            {
                BuyerName = TextBox1.Text,
                BuyerAddress1 = TextBox2.Text,
                BuyerAddress2 = TextBox3.Text,
                BuyerPhone = TextBox4.Text,
                Remarks = TextBox5.Text,

            };
            db.BuyerInfoTabs.InsertOnSubmit(st);
            db.SubmitChanges(); LoadData();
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
            var st = (from s in db.BuyerInfoTabs where s.BuyerSL == int.Parse(Label1.Text) select s).First();
            st.BuyerName = TextBox1.Text;
                st.BuyerAddress1 = TextBox2.Text;
                st.BuyerAddress2 = TextBox3.Text;
                st.BuyerPhone = TextBox4.Text;
                st.Remarks = TextBox5.Text;
                db.SubmitChanges();
                LoadData();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('CONTACT WITH DEVELOPER" + ex.Message.ToString() + "');", true);
        }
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
                    for (int j = 5; j < GridView1.Rows[i].Cells.Count; j++)
                    {
                        if (j == 6) sl = Convert.ToInt32(GridView1.Rows[i].Cells[j].Text);
                        //if (j == 8) woitemid = Convert.ToInt32(GridView1.Rows[i].Cells[j].Text);
                    }
                    Label1.Text = sl.ToString();
                    var st = (from s in db.BuyerInfoTabs where s.BuyerSL== int.Parse(Label1.Text) select s).First();
                    TextBox1.Text = st.BuyerName;
                    TextBox2.Text = st.BuyerAddress1;
                    TextBox3.Text = st.BuyerAddress2;
                    TextBox4.Text = st.BuyerPhone;
                    TextBox5.Text = st.Remarks;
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
        var stsear = from s in db.BuyerInfoTabs where s.BuyerName.StartsWith(TextBox6.Text) select s;
        GridView1.DataSource = stsear;
        GridView1.DataBind();
    }
}