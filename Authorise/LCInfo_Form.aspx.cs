using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_LCInfo_Form : System.Web.UI.Page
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
                        
                        loadTempdata();
                        btnupdate.Enabled = false;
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
   
    protected void btnadditem_Click(object sender, EventArgs e)
    {
        var sttempexist = from s in db.LCItemTemp_Tabs where s.ItemName == txtitemname.Text && s.Price== double.Parse(txtprice.Text) select s.ItemName;
        if (sttempexist.Count() > 0)
        {
            lblerrormsg.Text = "Already exist this item. See below...";
        }
        else
        {
            var stitemexist = from s in db.ItemInfos where s.ItemName == txtitemname.Text select s.ItemName;
            if (stitemexist.Count() > 0)
            {
                int itemsl = int.Parse(lblitemsl.Text);
                if (itemsl > 0)
                {
                    lblerrormsg.Text = "";
                    var st = new LCItemTemp_Tab
                    {
                        ItemName = txtitemname.Text,
                        Quantity = double.Parse(txtqty.Text),
                        Price = double.Parse(txtprice.Text),
                        BCI_P = double.Parse(txtbciP.Text),
                        InsertUser = (string)Session["id"],
                        InsertDate = DateTime.Now,
                        CSP = txtcsp.Text,
                        TPI = txttpi.Text,
                        IPI = txtipi.Text,
                        ItemSL = itemsl,


                    };
                    db.LCItemTemp_Tabs.InsertOnSubmit(st);
                    db.SubmitChanges();
                    loadTempdata();
                }
                else
                {

                    lblerrormsg.Text = "Setup Item First...";
                }
            }
            else
            {

                lblerrormsg.Text = "Setup Item First...";
            }
        }
    }

    /*void loadItemSL()
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BondDBConnectionString"].ToString());
        //SqlCommand cmd = new SqlCommand("SELECT distinct source1+'--'+CONVERT(NVARCHAR(10), OrderDate, 101) as descrip ,source1 ,OrderDate  FROM Sourcetab where Mode='Y' order by source1, OrderDate DESC", con);
        SqlCommand cmd = new SqlCommand("select s.ItemName +' - ' s.Unit as Descrip,s.ItemName, s.ItemSL from ItemInfo s where s.ItemType = '" + Dropitemtype.SelectedValue + "' order by s.ItemName ASC", con);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        if (dt.Rows.Count > 0)
        {

            ComboItemsl.DataSource = dt;
            ComboItemsl.DataTextField = "Descrip";
            ComboItemsl.DataValueField = "ItemSL";
            ComboItemsl.DataBind();
        }
        con.Close();
    }*/

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static List<string> Searcsupplier(string prefixText, int count)
    {
        DateTime d = DateTime.Now.Date;
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BondDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "select top 10 SupplierName from SupplierInfoTab where SupplierName like  @SearchText + '%'";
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
                        customers.Add(sdr["SupplierName"].ToString());
                    }
                }
                conn.Close();
                return customers;
            }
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
    
    void loadTempdata()
    {
        var st = from s in db.ItemInfos join o in db.LCItemTemp_Tabs on s.ItemName equals o.ItemName
                 where o.InsertUser== (string)Session["id"]
                 select new {o.ItemName,s.Unit,o.Quantity,o.Price,o.Total,o.BCI_P,SL=o.lctempsl,o.CSP,o.TPI,o.IPI,o.ItemSL };
        GridLCItemView.DataSource = st;
        GridLCItemView.DataBind();
        double qty = 0, total = 0;
        for (int i = 0; i < GridLCItemView.Rows.Count; i++)
        {
            qty += Convert.ToDouble(((TextBox)GridLCItemView.Rows[i].FindControl("txtlcitemqty")).Text); 
            total += Convert.ToDouble(GridLCItemView.Rows[i].Cells[4].Text);
        }
        lblsumoflc.Text = "Total Quantity : " + qty.ToString() + ". Total Value : " + total.ToString();
    }



    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            if ((string)Session["id"] != null)
            {
                int lcid = 1, itemsl=0; string lcno = txtlcno.Text, itemname = "",csp="",tpi="",ipi=""; double qtylc = 0, price = 0, bcip = 0;

                var stlcexist = from s in db.LCInfo_Tabs where s.LCNo == lcno select s.LCNo;
                if (stlcexist.Count() < 1)
                {
                    if (GridLCItemView.Rows.Count > 0)
                    {
                        for (int i = 0; i < GridLCItemView.Rows.Count; i++)
                        {

                            itemname = GridLCItemView.Rows[i].Cells[0].Text;
                            qtylc =  Convert.ToDouble(((TextBox)GridLCItemView.Rows[i].FindControl("txtlcitemqty")).Text);
                            price =  Convert.ToDouble(((TextBox)GridLCItemView.Rows[i].FindControl("txtlcitemprice")).Text);
                            bcip = Convert.ToDouble(((TextBox)GridLCItemView.Rows[i].FindControl("txtlcitembcip")).Text);
                            csp = GridLCItemView.Rows[i].Cells[7].Text;
                            tpi = GridLCItemView.Rows[i].Cells[8].Text;
                            ipi = GridLCItemView.Rows[i].Cells[9].Text;
                            itemsl = Convert.ToInt32(GridLCItemView.Rows[i].Cells[10].Text);
                            if (i == 0)
                            {
                                var st = new LCInfo_Tab
                                {
                                    type = RadioType.SelectedValue,
                                    LCNo = lcno,
                                    LCIssueDate = DateTime.Parse(txtlcdate.Text),
                                    //LCStatus = droplcstatus.SelectedValue,
                                    //StatusDate = DateTime.Parse(txtstatusdat.Text),
                                    PINO = txtpino.Text,
                                    PIDate = DateTime.Parse(txtpidate.Text),
                                    CoverNodeNo = txtcovernodeno.Text,
                                    CoverNodeDate = DateTime.Parse(txtcovernodedate.Text),
                                    ExpiryDate = DateTime.Parse(txtexpirydate.Text),
                                    LastShipmentDate = DateTime.Parse(txtlastshipdate.Text),
                                    SupplierName = txtsuppliername.Text,
                                    BankName = Dropbankname.SelectedValue,
                                    Currency = DropCurrency.SelectedValue,
                                    TolleranceLimit = txttollarencelimit.Text,
                                    CreditTerms = Dropcreditterms.SelectedValue,
                                    LCutilization = Radiolcutilization.SelectedValue,
                                    LCOpeningCharge = double.Parse(txtlcopeningcharge.Text),
                                    Remarks = txtremarks.Text,
                                    Premium = txtpremium.Text,
                                    InsertUser = (string)Session["id"],
                                    InsertDate = DateTime.Now,
                                    Approval = false,
                                    MaterialType=Droprcvtype.SelectedValue,
                                };
                                db.LCInfo_Tabs.InsertOnSubmit(st);
                                db.SubmitChanges();
                                var stLCID = (from s in db.LCInfo_Tabs where s.LCNo == lcno select s.LCID).Max();
                                lcid = stLCID;
                            }
                            var stitementry = new LCItem_Tab
                            {
                                LCID = lcid,
                                ItemName = itemname,
                                LCQuantity = qtylc,
                                Price = price,
                                BCI_P = bcip,
                                CSP=csp,
                                TPI=tpi,
                                IPI=ipi,
                                ItemSL=itemsl,
                            };
                            db.LCItem_Tabs.InsertOnSubmit(stitementry);
                            var stdeltemp = (from s in db.LCItemTemp_Tabs where s.ItemName == itemname && s.InsertUser == (string)Session["id"] select s).First();
                            db.LCItemTemp_Tabs.DeleteOnSubmit(stdeltemp);
                            db.SubmitChanges();
                        }
                        LCInfo_View(txtlcno.Text);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('There is no item in LC. Add Item first... ');", true);
                    }
                }
                else if (stlcexist.Count() > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('LC already exist ');", true);
                }
            }
            else
            {
                Response.Redirect("Login_Form.aspx");
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('"+ex.Message+" ');", true);
        }
    }
    void insertSupplier()
    {
        var stsupexis = from s in db.SupplierInfoTabs where s.SupplierName == txtsuppliername.Text select s.SupplierName;
        if (stsupexis.Count() < 1)
        {
            var stsup = new SupplierInfoTab
            {
                SupplierName = txtsuppliername.Text,
            };
            db.SupplierInfoTabs.InsertOnSubmit(stsup);
            db.SubmitChanges();
        }
    }
    void LCInfo_View(string lcno)
    {
        var st = from s in db.LCInfo_Tabs
                 join o in db.LCItem_Tabs on s.LCID equals o.LCID into temp
                 from ss in temp.DefaultIfEmpty()
                 join lc in db.ItemInfos on ss.ItemSL equals lc.ItemSL
                 where s.LCNo.Contains(lcno) && s.InsertUser == (string)Session["id"]
                 group ss by new { s.LCID, s.LCNo, s.LCIssueDate, s.PINO, s.SupplierName, s.ExpiryDate, lc.ItemType} into g
                 select new { g.Key.LCID, g.Key.LCNo, g.Key.LCIssueDate, g.Key.PINO, g.Key.SupplierName, g.Key.ExpiryDate, g.Key.ItemType, LCQty = g.Sum(x => (x.LCQuantity)), LCValue = g.Sum(x => (x.Total)) };
        GridLCView.DataSource = st;
        GridLCView.DataBind();
    }
    protected void Button4_Click(object sender, EventArgs e)
    {
        LCInfo_View(txtlcnosear.Text);
    }
    protected void chkselect_CheckedChanged(object sender, EventArgs e)
    {
        Button1.Enabled = false;
        btnupdate.Enabled = true;
        int rowIndex = ((GridViewRow)((sender as Control)).NamingContainer).RowIndex;
        int lcid = int.Parse(GridLCView.Rows[rowIndex].Cells[1].Text);
        lblsl.Text = lcid.ToString();
        var st = (from s in db.LCInfo_Tabs where s.LCID == lcid select s).First();
        RadioType.SelectedValue = st.type;
        txtlcno.Text = st.LCNo;
        txtlcdate.Text = st.LCIssueDate.Value.ToShortDateString();
        //LCStatus = droplcstatus.SelectedValue,
        //StatusDate = DateTime.Parse(txtstatusdat.Text),

        txtpino.Text = st.PINO;
        txtpidate.Text = st.PIDate.Value.ToShortDateString();
        txtcovernodeno.Text = st.CoverNodeNo;
        txtcovernodedate.Text = st.CoverNodeDate.Value.ToShortDateString();
        txtexpirydate.Text = st.ExpiryDate.Value.ToShortDateString();
        txtlastshipdate.Text = st.LastShipmentDate.Value.ToShortDateString();
        txtsuppliername.Text = st.SupplierName;
        Dropbankname.SelectedValue = st.BankName;
        DropCurrency.SelectedValue = st.Currency;
        txttollarencelimit.Text = st.TolleranceLimit;
        Dropcreditterms.SelectedValue = st.CreditTerms;
        Radiolcutilization.SelectedValue = st.LCutilization;
        txtlcopeningcharge.Text = st.LCOpeningCharge.ToString();
        txtremarks.Text = st.Remarks;
        txtpremium.Text = st.Premium;

        var stitem = from s in db.LCInfo_Tabs join o in db.LCItem_Tabs on s.LCID equals o.LCID join l in db.ItemInfos on o.ItemName equals l.ItemName
                     where s.LCID == lcid select new {o.ItemName,l.Unit,Quantity=o.LCQuantity,o.Price,o.Total,o.BCI_P,SL= o.LCItemSL,o.CSP,o.TPI,o.IPI };
        GridLCItemView.DataSource = stitem;
        GridLCItemView.DataBind();
        double qty = 0, total = 0;
        for (int i=0; i<GridLCItemView.Rows.Count;i++)
        {
            qty += Convert.ToDouble(((TextBox)GridLCItemView.Rows[i].FindControl("txtlcitemqty")).Text);
            total += Convert.ToDouble(GridLCItemView.Rows[i].Cells[4].Text);
        }
        lblsumoflc.Text = "Total Quantity : " + qty.ToString() + ". Total Value : " + total.ToString();
    }
    protected void lnkbtndelete_Click(object sender, EventArgs e)
    {
        int rowIndex = ((GridViewRow)((sender as Control)).NamingContainer).RowIndex;
        int lcitemtempsl = int.Parse(GridLCItemView.Rows[rowIndex].Cells[6].Text); 
        var stdeltemp = (from s in db.LCItemTemp_Tabs where s.lctempsl == lcitemtempsl select s).First();
        db.LCItemTemp_Tabs.DeleteOnSubmit(stdeltemp);
        db.SubmitChanges();
        loadTempdata();
    }

    protected void Dropitemtype_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            Session["itype"] = Dropitemtype.SelectedValue;
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Error : " + ex.Message + "');", true);
        }
    }

    protected void txtitemname_TextChanged(object sender, EventArgs e)
    {
        var stexist = from s in db.ItemInfos where s.ItemName == txtitemname.Text select s.ItemName;
        if (stexist.Count() > 0)
        {
            var st = (from s in db.ItemInfos where s.ItemName == txtitemname.Text select s).First();
            lblitemsl.Text = st.ItemSL.ToString();

        }
        else
        {
            lblitemsl.Text = "0";
        }
    }

    protected void btnupdate_Click(object sender, EventArgs e)
    {
        try {
            if ((string)Session["id"] != null)
            {
                int lcid = int.Parse(lblsl.Text);
                var stexist = from s in db.LCItem_Tabs
                              join o in db.ImportItemTabs on s.LCItemSL equals o.LCItemSL
                              where s.LCID == lcid
                              select o.LCItemSL;
                if (stexist.Count() > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Can not update LC Info...');", true);
                }
                else
                {
                    if (lcid > 0)
                    {

                        if (GridLCItemView.Rows.Count > 0)
                        {
                            string itemname = ""; double qtylc = 0, price = 0, bcip = 0; int lcitemsl = 0;
                            for (int i = 0; i < GridLCItemView.Rows.Count; i++)
                            {

                                itemname = GridLCItemView.Rows[i].Cells[0].Text;
                                lcitemsl = Convert.ToInt32(GridLCItemView.Rows[i].Cells[6].Text);
                                qtylc = Convert.ToDouble(((TextBox)GridLCItemView.Rows[i].FindControl("txtlcitemqty")).Text);
                                price = Convert.ToDouble(((TextBox)GridLCItemView.Rows[i].FindControl("txtlcitemprice")).Text);
                                bcip = Convert.ToDouble(((TextBox)GridLCItemView.Rows[i].FindControl("txtlcitembcip")).Text);
                                if (i == 0)
                                {
                                    var s = (from ss in db.LCInfo_Tabs where ss.LCID == lcid select ss).First();
                                    s.type = RadioType.SelectedValue;
                                    s.LCNo = txtlcno.Text;
                                    s.LCIssueDate = DateTime.Parse(txtlcdate.Text);
                                    s.PINO = txtpino.Text;
                                    s.PIDate = DateTime.Parse(txtpidate.Text);
                                    s.CoverNodeNo = txtcovernodeno.Text;
                                    s.CoverNodeDate = DateTime.Parse(txtcovernodedate.Text);
                                    s.ExpiryDate = DateTime.Parse(txtexpirydate.Text);
                                    s.LastShipmentDate = DateTime.Parse(txtlastshipdate.Text);
                                    s.SupplierName = txtsuppliername.Text;
                                    s.BankName = Dropbankname.SelectedValue;
                                    s.Currency = DropCurrency.SelectedValue;
                                    s.TolleranceLimit = txttollarencelimit.Text;
                                    s.CreditTerms = Dropcreditterms.SelectedValue;
                                    s.LCutilization = Radiolcutilization.SelectedValue;
                                    s.LCOpeningCharge = double.Parse(txtlcopeningcharge.Text);
                                    s.Remarks = txtremarks.Text;
                                    s.Premium = txtpremium.Text;
                                    s.InsertUser = (string)Session["id"];
                                    s.Updatdat = DateTime.Now;
                                    s.Approval = false;
                                    s.MaterialType = Droprcvtype.SelectedValue;
                                }

                                var stitemupdate = (from s in db.LCItem_Tabs where s.LCItemSL == lcitemsl select s).First();
                                stitemupdate.LCID = lcid;
                                stitemupdate.ItemName = itemname;
                                stitemupdate.LCQuantity = qtylc;
                                stitemupdate.Price = price;
                                stitemupdate.BCI_P = bcip;

                                db.SubmitChanges();
                            }
                            LCInfo_View(txtlcno.Text);
                        }
                    }
                }
            }
            else
            {
                Response.Redirect("Login_Form.aspx");
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Error : " + ex.Message + "');", true);
        }
    }

   
}