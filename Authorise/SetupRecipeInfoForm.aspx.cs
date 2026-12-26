using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_SetupRecipeInfoForm : System.Web.UI.Page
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
                        if ((string)Session["factid"] != null)
                        {
                            //var st = from s in db.ItemInfos select s;
                            //Gridview2.DataSource = st;
                            //Gridview2.DataBind();

                            //DropDownList2.DataSource = st;
                            //DropDownList2.DataBind();
                            LoadRecipeSL();
                        }
                        else
                        {
                            Response.Redirect("Login_Form.aspx");
                        }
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
    void LoadRecipeSL()
    {
        
        var strecipe = from s in db.RecipeInfoTabs where s.FactID == Convert.ToInt32((string)Session["factid"]) select new { s.RecipeSL, s.RecipeName,s.RecipeStatus };
        GridView2.DataSource = strecipe;
        GridView2.DataBind();
    }

    protected void Button1_Click(object sender, EventArgs e)
    {


        if (lblsl.Text != "")
        {

            var stexist = from s in db.RecipeInfoTabs where s.RecipeSL == int.Parse(lblsl.Text) select s.RecipeName;
            if (stexist.Count() > 0)
            {
                var stupdate = (from s in db.RecipeInfoTabs where s.RecipeSL == int.Parse(lblsl.Text) select s).First();
                if (chkapprv.Checked == true) { stupdate.RecipeStatus = true; }
                else if (chkapprv.Checked == false) { stupdate.RecipeStatus = false; }

                //var st = new RecipeInfoTab
                //{
                //    RecipeName = TextBox4.Text,
                //    Color = TextBox2.Text,
                //    Weight = TextBox3.Text,
                //    FactID=1,
                //};
                //db.RecipeInfoTabs.InsertOnSubmit(st);
                db.SubmitChanges();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Successfully Updated.....');", true);
            }
            else if (stexist.Count() < 1)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Recipe already exist.....');", true);
            }
        }
    }
 
    protected void ChbUpdate_CheckedChanged(object sender, EventArgs e)
    {
        int rowIndex = ((GridViewRow)((sender as Control)).NamingContainer).RowIndex;
        if (((CheckBox)GridView2.Rows[rowIndex].FindControl("ChbUpdate")).Checked == true)
        {
            lblsl.Text = GridView2.Rows[rowIndex].Cells[1].Text;

            var stupdate = (from s in db.RecipeInfoTabs where s.RecipeSL == int.Parse(lblsl.Text) select s).First();
            if (stupdate.RecipeStatus == true) { chkapprv.Checked = true; }
            else if (stupdate.RecipeStatus == false) { chkapprv.Checked = false; }
            TextBox4.Text = stupdate.RecipeName;
            TextBox2.Text = stupdate.Color;
            TextBox3.Text = stupdate.Weight;

            var stitem = from s in db.RecipeInfoTabs join o in db.RecipeItemTabs on s.RecipeSL equals o.RecipeSL where s.FactID == Convert.ToInt32((string)Session["factid"]) && s.RecipeSL == int.Parse(lblsl.Text) orderby o.ItemType descending select new { s.RecipeName, s.Color, s.Weight, o.ItemType, o.ItemName, o.Use_, o.Wastage_ };
            GridView1.DataSource = stitem;
            GridView1.DataBind();
        }
        else
        {
            chkapprv.Checked = false;
            lblsl.Text = "";
            TextBox4.Text = "";
            TextBox2.Text = "";
            TextBox3.Text = "";
            GridView1.DataSource = "";
            GridView1.DataBind();
        }
    }
}