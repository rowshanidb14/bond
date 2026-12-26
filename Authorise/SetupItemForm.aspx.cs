using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_SetupItemForm : System.Web.UI.Page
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
                        Button2.Enabled = false;
                        LoadUnit();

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
    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static List<string> SearchItem(string prefixText, int count)
    {

        DateTime d = DateTime.Now.Date;
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BondDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                //cmd.CommandText = "select distinct top 10 percent s.PO from Sourcetab s join SpecSheetLabel o on s.AccList = o.AccListLbl where " +
                //"DATEADD(day,27,ShipmentDate) >= '" + d + "' AND s.PO like  @SearchText + '%'"; DATEADD(day,27,date) >= '" + d + "' AND
                cmd.CommandText = "select ItemName from ItemInfo where " +
               "ItemType = '" + HttpContext.Current.Session["itype"] + "' and ItemName like  '%' + @SearchText + '%'";

                cmd.Parameters.AddWithValue("@SearchText", prefixText);
                cmd.Connection = conn;
                conn.Open();
                List<string> customers = new List<string>();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        customers.Add(sdr["ItemName"].ToString());
                    }
                }
                conn.Close();
                return customers;
            }
        }
    }
    private void LoadData()
    {
        var stsear = from s in db.ItemInfos where s.ItemType == Droptype.SelectedValue select s;
        GridView1.DataSource = stsear;
        GridView1.DataBind();
    }
    private void LoadUnit()
    {
        var stsear = from s in db.UnitInfoTabs select s.UnitName;
        DropDownList1.DataSource = stsear;
        DropDownList1.DataBind();
    }
    BondSoftDataContext db = new BondSoftDataContext();
    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            var stexis = from s in db.ItemInfos where s.ItemType == Droptype.SelectedValue && s.ItemName == TextBox2.Text select s.ItemName;
            if (stexis.Count() > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Item Name already exist. See below...');", true);
            }
            else
            {
                var st = new ItemInfo
                {
                    ItemType = Droptype.SelectedValue,
                    ItemName = TextBox2.Text,
                    ItemQty = double.Parse(TextBox3.Text),
                    Price = double.Parse(TextBox4.Text),
                    Unit=DropDownList1.SelectedValue,
                    FactID = 1,
                };
                db.ItemInfos.InsertOnSubmit(st);
                db.SubmitChanges();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Successfully Saved..');", true);
                var stsear = from s in db.ItemInfos where s.ItemType == Droptype.SelectedValue select s;
                GridView1.DataSource = stsear;
                GridView1.DataBind();
            }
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
            var st = (from s in db.ItemInfos where s.ItemSL == int.Parse(Label1.Text)  select s).First();
            st.ItemType = Droptype.SelectedValue;
            st.ItemName = TextBox2.Text;
            st.ItemQty = double.Parse(TextBox3.Text);
            st.Price = double.Parse(TextBox4.Text);
            st.Unit = DropDownList1.SelectedValue;
            //st.FactID = Convert.ToInt32((string)Session["factid"]);
            //db.SubmitChanges();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Successfully Updated..');", true);
            var stsear = from s in db.ItemInfos where s.FactID == Convert.ToInt32((string)Session["factid"]) && s.ItemType == Droptype.SelectedValue select s;
            GridView1.DataSource = stsear;
            GridView1.DataBind();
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
                    for (int j = 6; j < GridView1.Rows[i].Cells.Count; j++)
                    {
                        if (j == 7) sl = Convert.ToInt32(GridView1.Rows[i].Cells[j].Text);
                        //if (j == 8) woitemid = Convert.ToInt32(GridView1.Rows[i].Cells[j].Text);
                    }
                    Label1.Text = sl.ToString();
                    var st = (from s in db.ItemInfos where s.ItemSL == int.Parse(Label1.Text) select s).First();
                    Droptype.SelectedValue = st.ItemType;
                    TextBox2.Text = st.ItemName;
                    TextBox3.Text = st.ItemQty.ToString();
                    TextBox4.Text = st.Price.ToString();
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('CONTACT WITH DEVELOPER" + ex.Message.ToString() + "');", true);
        }
    }



    protected void Droptype_SelectedIndexChanged(object sender, EventArgs e)
    {
        Session["itype"] = Droptype.SelectedValue;
        var stsear = from s in db.ItemInfos where s.ItemType == Droptype.SelectedValue select s;
        GridView1.DataSource = stsear;
        GridView1.DataBind();
    }
}