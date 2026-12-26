using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_ImportBROut_Form : System.Web.UI.Page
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
                        Button1.Enabled = true;

                    }
                    else if (st.Insert == false)
                    {
                        Response.Redirect("NOT_Permitted.aspx");
                    }
                    //Button3.Visible = false;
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
    void GenerateFileNo()
    {
        try
        {
            if (DropDownList1.SelectedValue != "")
            {
                string ItemType = DropDownList1.SelectedValue;
                string itemty3character = ItemType.Substring(0, 3);
                DateTime d = DateTime.Now;
                int dy = d.Year;

                var stexist = from s in db.ImportInfoTabs
                              join o in db.ImportItemTabs on s.DocNo equals o.DocNo
                              join ty in db.ItemInfos on o.ItemName equals ty.ItemName
                              where s.InvDate.Value.Year == dy && ty.ItemType == ItemType
                              select s.File_No;
                if (stexist.Count() > 0)
                {
                    var st = (from s in db.ImportInfoTabs
                              join o in db.ImportItemTabs on s.DocNo equals o.DocNo
                              join ty in db.ItemInfos on o.ItemName equals ty.ItemName
                              where s.InvDate.Value.Year == dy && ty.ItemType == ItemType
                              select s.FileID).Max() + 1;
                    lblfileno.Text = st + "-" + itemty3character + "-" + dy;//st;
                }
                else if (stexist.Count() > 0)
                {
                    lblfileno.Text = "1-" + itemty3character + "-" + dy;//st;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('WONO AND Supplier can not be blank....');", true);
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Error : " + ex.Message + "');", true);
        }
    }
    public string getFileID(string file_no)
    {
        string fileid = "";
        string[] strArr = null;

        char[] hpen = { '-' };
        strArr = file_no.Split(hpen);
         fileid = strArr[0];
        return fileid; 
    }
  
    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static List<string> Searcagent(string prefixText, int count)
    {
        DateTime d = DateTime.Now.Date;
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BondDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "select AgentName from AgentInfoTab where AgentName like  @SearchText + '%'";
                // cmd.CommandText = "select distinct s.PO from Sourcetab s join SpecSheet o on s.AccList = o.AccList where " +
                //"s.Byer = 'ASDA' AND s.PO like  @SearchText + '%'";

                cmd.Parameters.AddWithValue("@SearchText", prefixText);
                cmd.Connection = conn;
                conn.Open();
                List<string> customers = new List<string>();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        customers.Add(sdr["AgentName"].ToString());
                    }
                }
                conn.Close();
                return customers;
            }
        }
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static List<string> SearcLC(string prefixText, int count)
    {
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BondDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "select LCNo from LCInfo_Tab where LCNo like  @SearchText + '%'";
                // cmd.CommandText = "select distinct s.PO from Sourcetab s join SpecSheet o on s.AccList = o.AccList where " +
                //"s.Byer = 'ASDA' AND s.PO like  @SearchText + '%'";

                cmd.Parameters.AddWithValue("@SearchText", prefixText);
                cmd.Connection = conn;
                conn.Open();
                List<string> customers = new List<string>();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        customers.Add(sdr["LCNo"].ToString());
                    }
                }
                conn.Close();
                return customers;
            }
        }
    }
    BondSoftDataContext db = new BondSoftDataContext();
    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            if ((string)Session["id"] != null)
            {
                if (txtlcdocno.Text != "" && DropDownList1.SelectedValue != "" && txtinvno.Text != "")
                {
                    string ItemType = DropDownList1.SelectedValue, file_no = ""; int fileid = 0;
                    string itemty3character = ItemType.Substring(0, 3);
                    DateTime d = DateTime.Now;
                    int dy = d.Year;

                    var stexist = from s in db.ImportInfoTabs
                                  join o in db.ImportItemTabs on s.DocNo equals o.DocNo
                                  join lc in  db.LCItem_Tabs on o.LCItemSL equals lc.LCItemSL
                                  join ty in db.ItemInfos on lc.ItemSL equals ty.ItemSL
                                  where s.InsertDate.Value.Year == dy && ty.ItemType == ItemType
                                  select s.File_No;
                    if (stexist.Count() > 0)
                    {
                        var stfileid = (from s in db.ImportInfoTabs
                                        join o in db.ImportItemTabs on s.DocNo equals o.DocNo
                                        join lc in db.LCItem_Tabs on o.LCItemSL equals lc.LCItemSL
                                        join ty in db.ItemInfos on lc.ItemSL equals ty.ItemSL
                                        where s.InsertDate.Value.Year == dy && ty.ItemType == ItemType
                                        select s.FileID).Max() + 1;
                        file_no = stfileid + "-" + itemty3character + "-" + dy;//st;
                        fileid = stfileid.Value;
                    }
                    else 
                    {
                        file_no = "1-" + itemty3character + "-" + dy;//st;
                        fileid = 1;
                    }
                    lblfileno.Text = file_no;
                    txtinvno.Enabled = false;
                    string itemname = "", lcno = txtlcdocno.Text; double remaining = 0, qtyinv = 0, price = 0, total = 0; int toinsertimportinfo=0, lcitemsl = 0,  docno = 0;

                    var stinvexist = from s in db.ImportInfoTabs where s.File_No == file_no select s.FileNo;
                    if (stinvexist.Count() < 1)
                    {
                        var stinvlcexist = from s in db.ImportInfoTabs where s.LC_Doc == lcno && s.InvNo == txtinvno.Text select s.FileNo;
                        if (stinvlcexist.Count() < 1)
                        {
                            if (GridInvItemView.Rows.Count > 0)
                            {
                                int i = 0;
                                for (i = 0; i < GridInvItemView.Rows.Count; i++)
                                {
                                    if (((CheckBox)GridInvItemView.Rows[i].FindControl("chkselect")).Checked == true)
                                    {
                                        itemname = ((TextBox)GridInvItemView.Rows[i].FindControl("txtitemname")).Text;
                                        qtyinv = Convert.ToDouble(((TextBox)GridInvItemView.Rows[i].FindControl("txtQty")).Text);
                                        remaining = Convert.ToDouble(GridInvItemView.Rows[i].Cells[5].Text);
                                        price = Convert.ToDouble(GridInvItemView.Rows[i].Cells[7].Text);
                                        lcitemsl = Convert.ToInt32(GridInvItemView.Rows[i].Cells[8].Text);


                                        if (remaining >= qtyinv)
                                        {
                                            if (toinsertimportinfo == 0)
                                            {

                                                insertAgent();
                                                var st = new ImportInfoTab
                                                {
                                                    FileNo = "0",
                                                    LC_Doc = txtlcdocno.Text,
                                                    InvNo = txtinvno.Text,
                                                    SuppName = lblsuppliername.Text,
                                                    InvDate = DateTime.Parse(txtinvdate.Text),
                                                    Agent = txtagent.Text,
                                                    FactID = Convert.ToInt32((string)Session["factid"]),
                                                    InsertUser = (string)Session["id"],
                                                    InsertDate = DateTime.Now,
                                                    SourceOfCountry = txtsourceofcountry.Text,
                                                    BLNo = txtbldeliverychno.Text,
                                                    BL_Date = DateTime.Parse(txtbilldechallandate.Text),
                                                    File_No = file_no,
                                                    FileID = fileid,
                                                    BCI_Cer_No = txtbcicertificateno.Text,
                                                    ReadOutStatus = false,
                                                    MaterialType =lblmaterialtype.Text,
                                                };
                                                db.ImportInfoTabs.InsertOnSubmit(st);
                                                db.SubmitChanges();
                                                var stlcmax = (from s in db.ImportInfoTabs select s.DocNo).Max();
                                                docno = stlcmax;
                                                toinsertimportinfo = 100;
                                            }
                                            var stitementry = new ImportItemTab
                                            {
                                                //ItemName = itemname,
                                                Quantity = qtyinv,
                                                AfterUseQty = qtyinv,
                                                Price = price,
                                                FactID = 1,
                                                DocNo = docno,
                                                LCItemSL = lcitemsl,
                                            };
                                            db.ImportItemTabs.InsertOnSubmit(stitementry);
                                            db.SubmitChanges();
                                            ((LinkButton)GridInvItemView.Rows[i].FindControl("linkbtnmsg")).Text = "Success";
                                        }
                                        else
                                        {
                                            ((LinkButton)GridInvItemView.Rows[i].FindControl("linkbtnmsg")).Text = "Failed";
                                        }
                                    }
                                }
                                loadImport(lcno);
                                //LoadInvoiceItem(txtlcdocno.Text);
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('There is no item in LC. Add Item first... ');", true);
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Can not insert duplicate invoice ');", true);
                        }
                    }
                    else if (stinvexist.Count() > 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('File No already exist ');", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Put LCNO');", true);
                }
            }
            else
            {
                Response.Redirect("Login_Form.aspx");
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('" + ex.Message + " ');", true);
        }
    }
   
    void insertAgent()
    {
        var stagentexis = from s in db.AgentInfoTabs where s.AgentName == txtagent.Text select s.AgentName;
        if (stagentexis.Count() < 1)
        {
            var stagent = new AgentInfoTab
            {
                AgentName = txtagent.Text,
            };
            db.AgentInfoTabs.InsertOnSubmit(stagent);
            db.SubmitChanges();
        }
    }

    void loadImport(string lcno)
    {
        var st = from s in db.ImportInfoTabs
                 join o in db.ImportItemTabs on s.DocNo equals o.DocNo into temp
                 from ss in temp.DefaultIfEmpty()
                 join lcite in db.LCItem_Tabs on ss.LCItemSL equals lcite.LCItemSL
                 join lc in db.ItemInfos on lcite.ItemSL equals lc.ItemSL
                 where s.LC_Doc.Contains(lcno)
                 group ss by new { s.File_No, s.InvNo, s.InvDate, s.LC_Doc, s.Agent,s.BCI_Cer_No,s.ReadOutStatus } into g
                 select new { g.Key.File_No, g.Key.InvNo, g.Key.InvDate, g.Key.LC_Doc, g.Key.Agent,g.Key.BCI_Cer_No, InvQty = g.Sum(x => (x.Quantity)), InvValue = g.Sum(x => (x.Total)),g.Key.ReadOutStatus };
        GridinvoiceView.DataSource = st;
        GridinvoiceView.DataBind();
    }
    protected void Button4_Click(object sender, EventArgs e)
    {
        loadImport(txtfilenosear.Text);
    }

    protected void chkselectall_CheckedChanged(object sender, EventArgs e)
    {
        bool a = ((CheckBox)GridInvItemView.HeaderRow.FindControl("chkselectall")).Checked;
        for (int i = 0; i <= GridInvItemView.Rows.Count - 1; i++)
        {
            if (a == true)
            {
                ((CheckBox)GridInvItemView.Rows[i].FindControl("chkselect")).Checked = true;
            }
            else if (a == false)
            {
                ((CheckBox)GridInvItemView.Rows[i].FindControl("chkselect")).Checked = false;
            }
        }
    }
    void LoadInvoiceItem(string LCNO)
    {
        var stexist = from s in db.LCItemRemaining_Views where s.LCNo == LCNO && s.ItemType == DropDownList1.SelectedValue select s.LCNo;
        if (stexist.Count() > 0)
        {
            var st = from s in db.LCItemRemaining_Views
                     where s.LCNo == LCNO && s.ItemType == DropDownList1.SelectedValue
                     select new { s.LCNo, s.LCIssueDate, s.PINO, s.SupplierName, s.ExpiryDate, s.ItemType, s.ItemName,s.Unit, s.LCQuantity, InvQty = s.Quantity, Remaining = s.Remaining, s.Price, s.LCItemSL,s.MaterialType };
            GridInvItemView.DataSource = st;
            GridInvItemView.DataBind();
            var sts = st.FirstOrDefault();
            lbllcdate.Text = sts.LCIssueDate.ToString();
            //DropDownList1.SelectedValue = sts.ItemType;
            lblexpirydate.Text = sts.ExpiryDate.ToString();
            lblsuppliername.Text = sts.SupplierName;
            lblmaterialtype.Text = sts.MaterialType;
            double lc = 0, preinv = 0, remaininginv = 0;
            for (int i = 0; i < GridInvItemView.Rows.Count; i++)
            {
                lc += Convert.ToDouble(GridInvItemView.Rows[i].Cells[3].Text);
                preinv += Convert.ToDouble(((Label)GridInvItemView.Rows[i].FindControl("lblpreinvqty")).Text);
                remaininginv += Convert.ToDouble(GridInvItemView.Rows[i].Cells[5].Text);
            }
            lbltotal.Text = "LC Quantity : " + lc.ToString() + ". Previous INV : " + preinv.ToString() + ". Remaining : " + remaininginv.ToString();
        }
        else
        {
            lblsuppliername.Text = "";
            lbllcdate.Text = "";
            lblexpirydate.Text = "";
            DropDownList1.SelectedValue="";
            GridInvItemView.DataSource = "";
            GridInvItemView.DataBind();
        }
    }
    protected void txtlcdocno_TextChanged(object sender, EventArgs e)
    {
        LoadInvoiceItem(txtlcdocno.Text);
        lblfileno.Text = "";
    }

    protected void linkbtncheckqty_Click(object sender, EventArgs e)
    {
        double qty = 0, remaining = 0;
        for (int i = 0; i < GridInvItemView.Rows.Count ; i++)
        {

            qty = Convert.ToDouble(((TextBox)GridInvItemView.Rows[i].FindControl("txtQty")).Text);
            remaining = Convert.ToDouble(GridInvItemView.Rows[i].Cells[4].Text);

            if (remaining >= qty)
            {
                ((LinkButton)GridInvItemView.Rows[i].FindControl("linkbtnmsg")).Text = "OK";
            }
            else
            {
                ((LinkButton)GridInvItemView.Rows[i].FindControl("linkbtnmsg")).Text = "Qty Error";
            }
        }
    }

    protected void linkbtnpreinvqty_Click(object sender, EventArgs e)
    {
        string lcno = txtlcdocno.Text;
        var st = from s in db.ImportInfoTabs
                 join o in db.ImportItemTabs on s.DocNo equals o.DocNo into temp
                 from ss in temp.DefaultIfEmpty()
                 where s.LC_Doc==lcno
                 group ss by new { s.File_No, s.LC_Doc, s.InvNo, s.InvDate, s.SuppName,s.ReadOutStatus } into g
                 select new { g.Key.File_No, g.Key.LC_Doc, g.Key.InvNo, g.Key.InvDate, g.Key.SuppName, InvQty=g.Sum(x=>x.Quantity),g.Key.ReadOutStatus };
        GridPreviousInvView.DataSource = st;
        GridPreviousInvView.DataBind();
        mpe.Show();
    }



    protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList1.Enabled = false;
    }
}