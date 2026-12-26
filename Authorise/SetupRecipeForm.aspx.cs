using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Authorise_SetupRecipeForm : System.Web.UI.Page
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
                    var st1 = (from s in db.UserPermissionTabs where s.UserName == (string)Session["id"] && s.AspxName == "Import" select s).First();
                    if (st1.Insert == true)
                    {
                        if ((string)Session["factid"] != null)
                        {
                            //var st = from s in db.ItemInfos select s;
                            //Gridview2.DataSource = st;
                            //Gridview2.DataBind();
                            var st = from s in db.RecipeInfoTabs where s.FactID == Convert.ToInt32((string)Session["factid"]) select s.RecipeName;
                            Droprecipename.DataSource = st;
                            Droprecipename.DataBind();
                            //DropDownList2.DataSource = st;
                            //DropDownList2.DataBind();
                            LoadRecipeSL();
                        }
                        else
                        {
                            Response.Redirect("Login_Form.aspx");
                        }
                    }
                    else if (st1.Insert == false)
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
    //void LoadItem()
    //{
    //    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BondDBConnectionString"].ToString());
    //    //SqlCommand cmd = new SqlCommand("SELECT distinct source1+'--'+CONVERT(NVARCHAR(10), OrderDate, 101) as descrip ,source1 ,OrderDate  FROM Sourcetab where Mode='Y' order by source1, OrderDate DESC", con);
    //    SqlCommand cmd = new SqlCommand("SELECT distinct s.ItemSL, s.ItemName from ItemInfo s", con);
    //    SqlDataAdapter da = new SqlDataAdapter(cmd);
    //    DataTable dt = new DataTable();
    //    da.Fill(dt);
    //    if (dt.Rows.Count > 0)
    //    {
    //        DropDownList2.DataSource = dt;
    //        DropDownList2.DataTextField = "ItemName";
    //        DropDownList2.DataValueField = "ItemSL";
    //        DropDownList2.DataBind();
    //    }
    //    con.Close();
    //}
    private void SetInitialRow()
    {
        DataTable dt = new DataTable();
        DataRow dr = null;
        //dt.Columns.Add(new DataColumn("Column0", typeof(string)));
        dt.Columns.Add(new DataColumn("ItemName", typeof(string)));
        dt.Columns.Add(new DataColumn("Use_", typeof(string)));
        dt.Columns.Add(new DataColumn("MaterialType", typeof(string)));
        dt.Columns.Add(new DataColumn("Wastage_", typeof(string)));
        dt.Columns.Add(new DataColumn("RecItemSL", typeof(string)));
        dt.Columns.Add(new DataColumn("ItemSL", typeof(string)));
        var stexi = from s in db.RecipeItemTabs where s.ItemType == Droptype.SelectedValue && s.RecipeSL == int.Parse(Label1.Text) select s.ItemName;
        if (stexi.Count() > 0)
        {
            var st = from s in db.RecipeItemTabs where s.ItemType == Droptype.SelectedValue && s.RecipeSL == int.Parse(Label1.Text) select s;
            dt.Clear();
            foreach (var item in st)
            {
                //s.AmmandNO, s.LCNo, s.Qty_Type, ammandDate = s.ammandDate.Value.ToShortDateString(), Expiritydat = s.Expiritydat.Value.ToShortDateString(), LastShipmentDate = s.LastShipmentdat.Value.ToShortDateString() };
                dr = dt.NewRow();
                dr["ItemName"] = item.ItemName;
                dr["Use_"] = item.Use_;
                dr["MaterialType"] = item.MaterialType;
                dr["Wastage_"] = item.Wastage_;
                dr["RecItemSL"] = item.RecItemSL;
                dr["ItemSL"] = item.ItemSL;
                dt.Rows.Add(dr);
            }

            //dr = dt.NewRow();
            //dr["Column0"] = string.Empty;
            //dr["Column1"] = string.Empty;
            //dr["Column2"] = string.Empty;
            //dr["Column3"] = string.Empty;
            //dt.Rows.Add(dr);

            //Store the DataTable in ViewState
            ViewState["CurrentTable"] = dt;

            GridView1.DataSource = dt;
            GridView1.DataBind();
            int sl = 0;
            for (int i = 0; i <= GridView1.Rows.Count - 1; i++)
            {
                sl = Convert.ToInt32(((Label)GridView1.Rows[i].FindControl("lblsl")).Text);

                var stitem = (from s in db.RecipeItemTabs where s.RecItemSL == sl select s).First();
                ((DropDownList)GridView1.Rows[i].FindControl("DropDownList2")).SelectedValue = stitem.ItemName;
                ((Label)GridView1.Rows[i].FindControl("lblitemsl")).Text = stitem.ItemSL.ToString();
            }
        }
        else
        {
            dr = dt.NewRow();
            //dr["ItemName"] = string.Empty;
            //dr["Use_"] = string.Empty;
            //dr["Wastage_"] = string.Empty;
            dt.Rows.Add(dr);
            ViewState["CurrentTable"] = dt;
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
    }
    private void AddNewRowToGrid()
    {
        int rowIndex = 0;

        if (ViewState["CurrentTable"] != null)
        {
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
            DataRow drCurrentRow = null;
            if (dtCurrentTable.Rows.Count > 0)
            {
                for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
                {
                    //extract the TextBox values
                    CheckBox box0 = (CheckBox)GridView1.Rows[rowIndex].Cells[1].FindControl("CheckBox1");
                    DropDownList box1 = (DropDownList)GridView1.Rows[rowIndex].Cells[2].FindControl("DropDownList2");
                    DropDownList box2 = (DropDownList)GridView1.Rows[rowIndex].Cells[3].FindControl("DropMaterialType");
                    TextBox box3 = (TextBox)GridView1.Rows[rowIndex].Cells[4].FindControl("TextBox2");
                    TextBox box4 = (TextBox)GridView1.Rows[rowIndex].Cells[5].FindControl("TextBox3");
                    Label box5 = (Label)GridView1.Rows[rowIndex].Cells[6].FindControl("lblsl");
                    Label box6 = (Label)GridView1.Rows[rowIndex].Cells[7].FindControl("lblitemsl");
                    //Label box7 = (Label)GridView1.Rows[rowIndex].Cells[8].FindControl("lblstatus");


                    drCurrentRow = dtCurrentTable.NewRow();
                    //drCurrentRow["RowNumber"] = i + 1;

                    //dtCurrentTable.Rows[i - 1]["Column0"] = box0.Text;
                    dtCurrentTable.Rows[i - 1]["ItemName"] = box1.Text;
                    dtCurrentTable.Rows[i - 1]["MaterialType"] = box2.Text;
                    dtCurrentTable.Rows[i - 1]["Use_"] = box3.Text;
                    dtCurrentTable.Rows[i - 1]["Wastage_"] = box4.Text;
                    dtCurrentTable.Rows[i - 1]["RecItemSL"] = box5.Text;
                    //dtCurrentTable.Rows[i - 1]["status"] = box6.Text;
                    dtCurrentTable.Rows[i - 1]["ItemSL"] = box6.Text;

                    rowIndex++;
                }
               
                dtCurrentTable.Rows.Add(drCurrentRow);
                ViewState["CurrentTable"] = dtCurrentTable;
               
                GridView1.DataSource = dtCurrentTable;
                GridView1.DataBind();
               
            }
        }
        else
        {
         
        }

        //Set Previous Data on Postbacks
        //SetPreviousData();
    }
    protected void ButtonAdd_Click(object sender, EventArgs e)
    {
        AddNewRowToGrid();
    }
    int select;
    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {

            string itemtype = "", itemname = "",materialtype=""; double use = 0, wasta = 0; int recipesl = 0, itemsl=0;
            for (int i = 0; i <= GridView1.Rows.Count - 1; i++)
            {
                GridViewRow row = GridView1.Rows[i];
                CheckBox Chbox = (CheckBox)row.FindControl("CheckBox2");
                if (Chbox.Checked == true)
                {
                    select++; //This is for find selected checkbox.

                }
            }
            // if u load this grid by page_load its show this messsage and its one kinds of error dont do ot in page_load.
            if (select == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('select checkbox for insert)');", true);
                return;
            }

            for (int i = 0; i <= GridView1.Rows.Count -1; i++)
            {
                GridViewRow row = GridView1.Rows[i];
                CheckBox Chbox = (CheckBox)row.FindControl("CheckBox2");
                if (Chbox.Checked == true)
                {
                    //this is for read grdview.
                    itemtype = Droptype.SelectedValue;
                    recipesl = int.Parse(Label1.Text);
                    itemname = ((DropDownList)GridView1.Rows[i].FindControl("DropDownList2")).Text;
                    itemsl= Convert.ToInt32(((Label)GridView1.Rows[i].FindControl("lblitemsl")).Text);
                    materialtype = ((DropDownList)GridView1.Rows[i].FindControl("DropMaterialType")).Text;
                    use = Convert.ToDouble(((TextBox)GridView1.Rows[i].FindControl("TextBox2")).Text);
                    wasta = Convert.ToDouble(((TextBox)GridView1.Rows[i].FindControl("TextBox3")).Text);

                    var stexist = from s in db.RecipeItemTabs where s.RecipeSL == recipesl && s.ItemName == itemname select s.ItemName;

                    if (stexist.Count() > 0)
                    {
                        ((Label)GridView1.Rows[i].FindControl("lblstatus")).Text = "Failed";
                    }
                    else
                    {
                        var st = new RecipeItemTab
                        {
                            ItemType = itemtype,
                            RecipeSL = recipesl,
                            ItemName = itemname,
                            MaterialType=materialtype,
                            Use_ = use,
                            Wastage_ = wasta,
                            SubmitDate=DateTime.Now,
                            ItemSL=itemsl,
                        };
                        db.RecipeItemTabs.InsertOnSubmit(st);
                        db.SubmitChanges();
                        ((Label)GridView1.Rows[i].FindControl("lblstatus")).Text = "Success";
                    }
                }
            }
            LoadRecipeSL();
            //btnSubmit.Visible = false;
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Error :" + ex.Message.ToString() + "');", true);
        }

    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        try
        {

            string itemtype = "", itemname = "", materialtype=""; double use = 0, wasta = 0; int recipesl = 0, itemsl=0,recipeitemsl=0;
            for (int i = 0; i <= GridView1.Rows.Count - 1; i++)
            {
                GridViewRow row = GridView1.Rows[i];
                CheckBox Chbox = (CheckBox)row.FindControl("CheckBox2");
                if (Chbox.Checked == true)
                {
                    select++; //This is for find selected checkbox.

                }
            }
            // if u load this grid by page_load its show this messsage and its one kinds of error dont do ot in page_load.
            if (select == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('select checkbox for update)');", true);
                return;
            }

            for (int i = 0; i <= GridView1.Rows.Count - 1; i++)
            {
                GridViewRow row = GridView1.Rows[i];
                CheckBox Chbox = (CheckBox)row.FindControl("CheckBox2");
                if (Chbox.Checked == true)
                {
                    //this is for read grdview.
                    itemtype = Droptype.SelectedValue;
                    recipesl = int.Parse(Label1.Text);
                    itemname = ((DropDownList)GridView1.Rows[i].FindControl("DropDownList2")).Text;
                    itemsl = Convert.ToInt32(((Label)GridView1.Rows[i].FindControl("lblitemsl")).Text);
                    materialtype = ((DropDownList)GridView1.Rows[i].FindControl("DropMaterialType")).Text;
                    use = Convert.ToDouble(((TextBox)GridView1.Rows[i].FindControl("TextBox2")).Text);
                    wasta = Convert.ToDouble(((TextBox)GridView1.Rows[i].FindControl("TextBox3")).Text);
                    recipeitemsl = Convert.ToInt32(((Label)GridView1.Rows[i].FindControl("lblsl")).Text);

                    if (recipeitemsl <1)
                    {
                        ((Label)GridView1.Rows[i].FindControl("lblstatus")).Text = "Failed";
                    }
                    else if (recipeitemsl >0)
                    {
                        var st = (from s in db.RecipeItemTabs where s.RecItemSL == recipeitemsl select s).First();
                        st.ItemName = itemname;
                        st.Use_ = use;
                        st.Wastage_ = wasta;
                        st.SubmitDate = DateTime.Now;
                        st.ItemSL = itemsl;
                        db.SubmitChanges();
                        ((Label)GridView1.Rows[i].FindControl("lblstatus")).Text = "SuccessU";
                    }
                }
            }
            //btnSubmit.Visible = false;
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Error :" + ex.Message.ToString() + "');", true);
        }
    }

    protected void Droptype_SelectedIndexChanged(object sender, EventArgs e)
    {
        LoadRecipeSL();
    }
    void LoadRecipeSL()
    {
        var st = (from s in db.RecipeInfoTabs where s.RecipeName == Droprecipename.SelectedValue select s).First();
        Label1.Text = st.RecipeSL.ToString();
        TextBox2.Text = st.Color;
        TextBox3.Text = st.Weight;
        SetInitialRow();
    }

    protected void Droprecipename_SelectedIndexChanged(object sender, EventArgs e)
    {
        LoadRecipeSL();
    }
    protected void Button3_Click(object sender, EventArgs e)
    {
        try
        {

             int recipeitemsl = 0;
            for (int i = 0; i <= GridView1.Rows.Count - 1; i++)
            {
                GridViewRow row = GridView1.Rows[i];
                CheckBox Chbox = (CheckBox)row.FindControl("CheckBox2");
                if (Chbox.Checked == true)
                {
                    select++; //This is for find selected checkbox.
                }
            }
            // if u load this grid by page_load its show this messsage and its one kinds of error dont do ot in page_load.
            if (select == 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('select checkbox for insert)');", true);
                return;
            }

            for (int i = 0; i <= GridView1.Rows.Count - 1; i++)
            {
                GridViewRow row = GridView1.Rows[i];
                CheckBox Chbox = (CheckBox)row.FindControl("CheckBox2");
                if (Chbox.Checked == true)
                {
                    //this is for read grdview.
                    recipeitemsl = Convert.ToInt32(((Label)GridView1.Rows[i].FindControl("lblsl")).Text);

                    if (recipeitemsl < 1)
                    {
                        ((Label)GridView1.Rows[i].FindControl("lblstatus")).Text = "Failed";
                    }
                    else if (recipeitemsl > 0)
                    {
                        var st = (from s in db.RecipeItemTabs where s.RecItemSL == recipeitemsl select s).First();
                        db.RecipeItemTabs.DeleteOnSubmit(st);
                        db.SubmitChanges();
                    }
                }
            }
            LoadRecipeSL();

            //btnSubmit.Visible = false;
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Error :" + ex.Message.ToString() + "');", true);
        }
    }
    protected void Button4_Click(object sender, EventArgs e)
    {
        LoadRecipeSL();
    }

    protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
    {
        int rowIndex = ((GridViewRow)((sender as Control)).NamingContainer).RowIndex;
        string itemname = ((DropDownList)GridView1.Rows[rowIndex].FindControl("DropDownList2")).SelectedValue;
        var st = (from s in db.ItemInfos where s.ItemName == itemname select s).First();
        ((Label)GridView1.Rows[rowIndex].FindControl("lblitemsl")).Text= st.ItemSL.ToString();

    }
}