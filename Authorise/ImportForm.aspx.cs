using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;

public partial class Authorise_ImportForm : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if ((string)Session["id"] != null)
            {
                var stas = from s in db.UserPermissionTabs where s.UserName == (string)Session["id"] && s.AspxName == "Import" select s;
            if (stas.Count()>0)
            {
                var st = (from s in db.UserPermissionTabs where s.UserName == (string)Session["id"] && s.AspxName == "Import" select s).First();
                    if (st.Insert == true)
                    {
                        Button3.Visible = false;
                        Button1.Enabled = false;
                        Button2.Enabled = false;
                        Session["itype"] = Dropitemtype.SelectedValue;
                    }
                    else if (st.Insert == false)
                    {
                        Button1.Enabled = false;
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
               "ItemType = '" + HttpContext.Current.Session["itype"] + "' and ItemName like  @SearchText + '%'";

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

    protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
    {

        int sl = 0, impitemsl = 0; string iname = "";

        var closeLink = (Control)sender;
        GridViewRow row = (GridViewRow)closeLink.NamingContainer;
        sl = Convert.ToInt32(row.Cells[12].Text);
        impitemsl = Convert.ToInt32(row.Cells[11].Text);
        iname = row.Cells[7].Text;



        lblsl.Text = sl.ToString(); lblimpitemsl.Text = impitemsl.ToString();
        var st = (from s in db.ImportInfoTabs where s.DocNo == sl select s).First();
        txtfileno.Text = st.FileNo;
        txtbillofentry.Text = st.BillEntryNo;
        txtbillentrydate.Text = st.BillEntryDate.ToString();
        txtbondno.Text = st.BondNo;
        txtbonddate.Text = st.BondDate.ToString();
        txtlcdocno.Text = st.LC_Doc;
        txtlcdocdate.Text = st.LC_DocDate.ToString();
        txtipno.Text = st.IPNo;
        txtipdate.Text = st.IPDate.ToString();
        txtinvno.Text = st.InvNo;
        txtinvdate.Text = st.InvDate.ToString();
        txtsupplier.Text = st.SuppName;
        txtagent.Text = st.Agent;
        var sttype = (from s in db.ItemInfos where s.ItemName == iname select s).First();
        Dropitemtype.SelectedValue = sttype.ItemType;

        var stitem = (from s in db.ImportItemTabs where s.ImpItemSL == impitemsl select s).First();
        txtitemname.Text = stitem.ItemName;
        txtqty.Text = stitem.Quantity.ToString();
        txtprice.Text = stitem.Price.ToString();
        lblunit.Text = stitem.Unit;
        txttotal.Text = stitem.Total.ToString();

    }
    BondSoftDataContext db = new BondSoftDataContext();

    protected void DropDownList4_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txtfileno.Text = "";
            Session["itype"] = Dropitemtype.SelectedValue;
            LoadImportData(Dropitemtype.SelectedValue);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Error : " + ex.Message + "');", true);
        }
    }
    void LoadImportData(string ItemType)
    {
        var st = from s in db.ImportInfoTabs
                 join o in db.ImportItemTabs on s.BillEntryNo equals o.BillEntryNo
                 join ite in db.ItemInfos on o.ItemName equals ite.ItemName
                 where ite.ItemType==ItemType
                 orderby o.ImpItemSL descending
                 select new { s.FileNo, s.BondNo, s.LC_Doc, LC_DocDate = s.LC_DocDate.Value.ToShortDateString(), s.SuppName, s.Agent, o.ItemName, o.Quantity, o.Price, o.Unit, o.ImpItemSL, s.DocNo, s.FactID };
        GridView1.DataSource = st.Take(10);
        GridView1.DataBind();
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            var stexis = from s in db.ImportInfoTabs where s.BillEntryNo == txtbillofentry.Text select s.BillEntryNo;
            if (stexis.Count() > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('This document already submitted..');", true);
            }
            else
            {
                if ((string)Session["factid"] != null)
                {
                    string ItemType = Dropitemtype.SelectedValue, file_no = ""; int fileid = 0;
                    string itemty3character = ItemType.Substring(0, 3);
                    DateTime d = DateTime.Now;
                    int dy = d.Year;

                    var stexist = from s in db.ImportInfoTabs
                                  join o in db.ImportItemTabs on s.DocNo equals o.DocNo
                                  join ty in db.ItemInfos on o.ItemName equals ty.ItemName
                                  where s.InsertDate.Value.Year == dy && ty.ItemType == ItemType
                                  select s.File_No;
                    if (stexist.Count() > 0)
                    {
                        var stfileid = (from s in db.ImportInfoTabs
                                        join o in db.ImportItemTabs on s.DocNo equals o.DocNo
                                        join ty in db.ItemInfos on o.ItemName equals ty.ItemName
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

                    insertSupplier();
                    insertAgent();
                    var st = new ImportInfoTab
                    {
                        FileNo = txtfileno.Text,
                        BillEntryNo = txtbillofentry.Text,
                        BillEntryDate = DateTime.Parse(txtbillentrydate.Text),
                        BondNo = txtbondno.Text,
                        BondDate = DateTime.Parse(txtbonddate.Text),
                        LC_Doc = txtlcdocno.Text,
                        LC_DocDate = DateTime.Parse(txtlcdocdate.Text),
                        IPNo = txtipno.Text,
                        IPDate = DateTime.Parse(txtipdate.Text),
                        InvNo = txtinvno.Text,
                        InvDate = DateTime.Parse(txtinvdate.Text),
                        SuppName = txtsupplier.Text,
                        Agent = txtagent.Text,
                        FactID = Convert.ToInt32((string)Session["factid"]),
                        InsertUser = (string)Session["id"],
                        InsertDate = DateTime.Now,
                        ReadOutStatus = true,
                        MaterialType = Droprcvtype.SelectedValue,
                        File_No = txtfileno.Text,
                        FileID = fileid
                    };
                    db.ImportInfoTabs.InsertOnSubmit(st);

                    //db.SubmitChanges();
                    var stdoc = (from s in db.ImportInfoTabs where s.BillEntryNo == txtbillofentry.Text select s).First();
                    Label1.Text = stdoc.DocNo.ToString();
                    LoadInGrid();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Failed. Login again...');", true);
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('CONTACT WITH DEVELOPER" + ex.Message.ToString() + "');", true);
        }
    }
    void insertSupplier()
    {
        var stsupexis = from s in db.SupplierInfoTabs where s.SupplierName == txtsupplier.Text select s.SupplierName;
        if (stsupexis.Count() < 1)
        {
            var stsup = new SupplierInfoTab
            {
                SupplierName = txtsupplier.Text,
            };
            db.SupplierInfoTabs.InsertOnSubmit(stsup);
            //db.SubmitChanges();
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
            //db.SubmitChanges();
        }
    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        try
        {
            var stinfoexis = from s in db.ImportInfoTabs where s.BillEntryNo == txtbillofentry.Text && s.FactID == Convert.ToInt32((string)Session["factid"]) select s.BillEntryNo;
            if (stinfoexis.Count() > 0)
            {
                var stexis = from s in db.ImportItemTabs where s.BillEntryNo == txtbillofentry.Text && s.ItemName == txtitemname.Text select s.ItemName;
                if (stexis.Count() > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Item Name already submitted on the selected bond. See below...');", true);
                }
                else
                {
                    int isl = int.Parse(lblitemsl.Text);
                    if (isl > 0)
                    {
                        var stitemexist = from s in db.ItemInfos where s.ItemName == txtitemname.Text select s.ItemName;
                        if (stitemexist.Count() > 0)
                        {
                            var stitementry = new LCItem_Tab
                            {
                                LCID = 1,
                                ItemName = txtitemname.Text,
                                LCQuantity = double.Parse(txtqty.Text),
                                Price = double.Parse(txtprice.Text),
                                BCI_P = 0,
                                ItemSL = isl,
                            };
                            db.LCItem_Tabs.InsertOnSubmit(stitementry);
                            db.SubmitChanges();
                            var stlcitemslmax = (from s in db.LCItem_Tabs where s.LCID == 1 && s.ItemName == txtitemname.Text select s.LCItemSL).Max();

                            var st = new ImportItemTab
                            {
                                BillEntryNo = txtbillofentry.Text,
                                ItemName = txtitemname.Text,
                                Quantity = double.Parse(txtqty.Text),
                                AfterUseQty = double.Parse(txtqty.Text),
                                Unit = lblunit.Text,
                                Price = double.Parse(txtprice.Text),
                                FactID = Convert.ToInt32((string)Session["factid"]),
                                //Total=double.Parse(txttotal.Text),//computed column
                                LCItemSL = stlcitemslmax,
                                DocNo = int.Parse(Label1.Text),
                            };
                            db.ImportItemTabs.InsertOnSubmit(st);
                            var stitemstockUpdate = (from s in db.ItemInfos where s.ItemName == txtitemname.Text select s).First();
                            stitemstockUpdate.ItemQty = stitemstockUpdate.ItemQty + double.Parse(txtqty.Text);
                            //db.SubmitChanges();

                        }
                        else
                        {
                            //var stiteminsert = new ItemInfo
                            //{
                            //    ItemType = Dropitemtype.SelectedValue,
                            //    ItemName = txtitemname.Text,
                            //    ItemQty = 0,
                            //    Price = double.Parse(txtprice.Text),
                            //    FactID = 1,
                            //    //Total=double.Parse(txttotal.Text),//computed column
                            //};
                            //db.ItemInfos.InsertOnSubmit(stiteminsert);
                            //db.SubmitChanges();
                            //var stitementry = new LCItem_Tab
                            //{
                            //    LCID = 1,

                            //    ItemName = txtitemname.Text,
                            //    LCQuantity = double.Parse(txtqty.Text),
                            //    Price = double.Parse(txtprice.Text),
                            //    BCI_P = 0,
                            //};
                            //db.LCItem_Tabs.InsertOnSubmit(stitementry);
                            //db.SubmitChanges();
                            //var stlcitemslmax = (from s in db.LCItem_Tabs where s.LCID == 1 && s.ItemName == txtitemname.Text select s.LCItemSL).Max();

                            //var st = new ImportItemTab
                            //{
                            //    BillEntryNo = txtbillofentry.Text,
                            //    ItemName = txtitemname.Text,
                            //    Quantity = double.Parse(txtqty.Text),
                            //    AfterUseQty = double.Parse(txtqty.Text),
                            //    Unit = lblunit.Text,
                            //    Price = double.Parse(txtprice.Text),
                            //    FactID = Convert.ToInt32((string)Session["factid"]),
                            //    //Total=double.Parse(txttotal.Text),//computed column
                            //    LCItemSL = stlcitemslmax,
                            //    DocNo = int.Parse(Label1.Text),
                            //};
                            //db.ImportItemTabs.InsertOnSubmit(st);
                            //var stitemstockUpdate = (from s in db.ItemInfos where s.ItemName == txtitemname.Text select s).First();
                            //stitemstockUpdate.ItemQty = stitemstockUpdate.ItemQty + double.Parse(txtqty.Text);
                            //db.SubmitChanges();
                        }
                    }
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Successfully Saved. this quantity " + txtqty.Text + " will be added in the stock.. ');", true);
                    txtqty.Text = "";
                    txttotal.Text = "";
                }
            }
            else
            {
                var stinfofactid = (from s in db.ImportInfoTabs where s.BillEntryNo == txtbillofentry.Text select s).First();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('The selected Bill Of Entry is in the " + stinfofactid.FactID + " and you logged in " + (string)Session["factid"] + ". Check the Bill NO...');", true);
            }
           
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('CONTACT WITH DEVELOPER" + ex.Message.ToString() + "');", true);
        }
    }
    protected void Button3_Click(object sender, EventArgs e)
    {
        try
        {
            var stexistinexp = from s in db.ExpMetConsumptionTabs where s.ImpItemSL == int.Parse(lblimpitemsl.Text) select s.ItemName;
            if (stexistinexp.Count() > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Already made consumption by selected Bill of Entry. So its not eligible to update.Contact with administrators...');", true);
            }
            else
            {

                var st = (from s in db.ImportInfoTabs where s.DocNo == int.Parse(lblsl.Text) select s).First();
                st.FileNo = txtfileno.Text;
                st.BondNo = txtbondno.Text;
                st.BondDate = DateTime.Parse(txtbonddate.Text);
                st.BillEntryNo = txtbillofentry.Text;
                st.BillEntryDate = DateTime.Parse(txtbillentrydate.Text);
                st.LC_Doc = txtlcdocno.Text;
                st.LC_DocDate = DateTime.Parse(txtlcdocdate.Text);
                st.IPNo = txtipno.Text;
                st.IPDate = DateTime.Parse(txtipdate.Text);
                st.InvNo = txtinvno.Text;
                st.InvDate = DateTime.Parse(txtinvdate.Text);
                st.SuppName = txtsupplier.Text;
                st.Agent = txtagent.Text;
                st.FactID = Convert.ToInt32((string)Session["factid"]);
                st.InsertUser = (string)Session["id"];
                st.InsertDate = DateTime.Now;
                var st1 = (from s in db.ImportItemTabs where s.ImpItemSL == int.Parse(lblimpitemsl.Text) select s).First();
                st1.ItemName = txtitemname.Text;
                st1.Unit = lblunit.Text;
                st1.Quantity = double.Parse(txtqty.Text);
                st1.AfterUseQty = double.Parse(txtqty.Text);
                st1.Price = double.Parse(txtprice.Text);
                st1.FactID = Convert.ToInt32((string)Session["factid"]);
                //st1.Total = double.Parse(txttotal.Text);//computed column
                //db.SubmitChanges();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Successfully Updated..');", true);
                LoadInGrid();
            }
        }
        catch (Exception ex) { ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('"+ex.Message+"');", true); }
    }
    protected void Button4_Click(object sender, EventArgs e)
    {
        LoadInGrid();
    }
    void LoadInGrid()
    {
        var st = from s in db.ImportInfoTabs join o in db.ImportItemTabs on s.BillEntryNo equals o.BillEntryNo where s.File_No==txtfilenosear.Text && s.FactID== Convert.ToInt32((string)Session["factid"])
                 select new { s.File_No, s.BondNo, s.LC_Doc, LC_DocDate = s.LC_DocDate.Value.ToShortDateString(), s.SuppName, s.Agent, o.ItemName, o.Quantity, o.Price, o.Unit, o.ImpItemSL, s.DocNo, s.FactID };
        GridView1.DataSource = st;
        GridView1.DataBind();
    }
    protected void txtprice_TextChanged(object sender, EventArgs e)
    {
        LoadValue();
    }
    void LoadValue()
    {
        if (txtqty.Text != "" && txtprice.Text != "")
        {
            double a = double.Parse(txtqty.Text);
            double b = double.Parse(txtprice.Text);
            double c = a * b;
            txttotal.Text = c.ToString();
        }
        else
        {
            txttotal.Text = "";
        }
    }

    protected void txtqty_TextChanged(object sender, EventArgs e)
    {
        LoadValue();
        txtprice.Focus();
    }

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

    protected void txtbillofentry_TextChanged(object sender, EventArgs e)
    {
        var stexi = from s in db.ImportInfoTabs where s.BillEntryNo == txtbillofentry.Text && s.FactID == Convert.ToInt32((string)Session["factid"]) select s.DocNo;
        if (stexi.Count() > 0)
        {
            Label5.Text = "Already Exist";
            var st = (from s in db.ImportInfoTabs where s.BillEntryNo == txtbillofentry.Text && s.FactID==Convert.ToInt32((string)Session["factid"]) select s).First();
            Label1.Text = st.DocNo.ToString(); Label3.Text = "This document already exist....";
            txtfileno.Text = st.FileNo;
            txtbondno.Text = st.BondNo;
            txtbonddate.Text = st.BondDate.ToString();
            txtbonddate.Text = st.BondDate.ToString();
            txtbillentrydate.Text = st.BillEntryDate.ToString();
            txtlcdocno.Text = st.LC_Doc;
            txtlcdocdate.Text = st.LC_DocDate.ToString();
            txtipno.Text = st.IPNo;
            txtipdate.Text = st.IPDate.ToString();
            txtinvno.Text = st.InvNo;
            txtinvdate.Text = st.InvDate.ToString();
            txtsupplier.Text = st.SuppName;
            txtagent.Text = st.Agent;
        
        }
        else
        {
            Label5.Text = "";
            Label1.Text = ""; Label3.Text = "";
            txtbonddate.Text = "";
            txtbonddate.Text = "";
            txtbillentrydate.Text = "";
            txtlcdocno.Text = "";
            txtlcdocdate.Text = "";
            txtipno.Text = "";
            txtipdate.Text = "";
            txtinvno.Text = "";
            txtinvdate.Text = "";
            //dropsupplier.SelectedValue = "";
            //agent.SelectedValue = "";
        }
        txtbillentrydate.Focus();
        //txtbondno.Focus();
        var stview = from s in db.ImportInfoTabs join o in db.ImportItemTabs on s.BillEntryNo equals o.BillEntryNo where s.BillEntryNo == txtbillofentry.Text select new { s.FileNo, s.BondNo, s.LC_Doc, LC_DocDate = s.LC_DocDate.Value.ToShortDateString(), s.SuppName, s.Agent, o.ItemName, o.Quantity, o.Price,o.Unit, o.ImpItemSL, s.DocNo,s.FactID };
        GridView1.DataSource = stview;
        GridView1.DataBind();
    }
    protected void txtitemname_TextChanged(object sender, EventArgs e)
    {
        try
        {
            //var st1 = from s in db.ItemInfos
            //          join o in db.ImportItemTabs
            //              on s.ItemName equals o.ItemName
            //          where o.AfterUseQty > 0 && s.ItemName == Dropitem.SelectedValue
            //          select o.AfterUseQty;
            var stexist = from s in db.ItemInfos where s.ItemName == txtitemname.Text select s.ItemSL;
            if (stexist.Count() > 0)
            {
                var st2 = (from s in db.ItemInfos where s.ItemName == txtitemname.Text select s).First();

                //Label4.Text = st1.Sum().ToString();
                txtprice.Text = st2.Price.ToString();
                lblunit.Text = st2.Unit;
                txtqty.Text = "";
                lblitemsl.Text = st2.ItemSL.ToString();
                txtqty.Focus();
            }
            else
            {
                lblitemsl.Text = "0";
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('CONTACT WITH DEVELOPER : " + ex.Message.ToString() + "');", true);
        }
    }

 
}