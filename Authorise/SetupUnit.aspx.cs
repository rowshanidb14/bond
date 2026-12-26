using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_SetupUnit : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadData();
        }
    }
    protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
    {
        int usl = 0;
        for (int i = 0; i <= GridView1.Rows.Count - 1; i++)
        {
            GridViewRow row = GridView1.Rows[i];
            CheckBox Chbox = (CheckBox)row.FindControl("CheckBox1");
            if (Chbox.Checked == true)
            {
                //this is for read grdview.
                for (int j = 1; j < GridView1.Rows[i].Cells.Count; j++)
                {
                    if (j == 2) usl = Convert.ToInt32(GridView1.Rows[i].Cells[j].Text);
                    //if (j == 8) woitemid = Convert.ToInt32(GridView1.Rows[i].Cells[j].Text);
                }
                Label1.Text = usl.ToString();
                var st = (from s in db.UnitInfoTabs where s.UnitSL == int.Parse(Label1.Text) select s).First();
                TextBox1.Text = st.UnitName;
            }
        }


    }
    BondSoftDataContext db = new BondSoftDataContext();
    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            var st = new UnitInfoTab
            {
                UnitName = TextBox1.Text,
            };
            db.UnitInfoTabs.InsertOnSubmit(st);
            db.SubmitChanges();
            LoadData();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('CONTACT WITH DEVELOPER" + ex.Message.ToString() + "');", true);
        }
    }
    void LoadData()
    {
        var stsear = from s in db.UnitInfoTabs select s;
        GridView1.DataSource = stsear;
        GridView1.DataBind();
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        try
        {
            var st = (from s in db.UnitInfoTabs where s.UnitSL == int.Parse(Label1.Text) select s).First();
            st.UnitName = TextBox1.Text;
            db.SubmitChanges();
            LoadData();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('CONTACT WITH DEVELOPER" + ex.Message.ToString() + "');", true);
        }
    }
}