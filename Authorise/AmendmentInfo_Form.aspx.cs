using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_AmendmentInfo_Form : System.Web.UI.Page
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
    protected void txtlcdocno_TextChanged(object sender, EventArgs e)
    {
        LoadInvoiceItem(txtlcdocno.Text);
        loadAmendment(txtlcdocno.Text);
    }
    void LoadInvoiceItem(string LCNO)
    {
        var stexist = from s in db.LCItemRemaining_Views where s.LCNo == LCNO select s.LCNo;
        if (stexist.Count() > 0)
        {
            var st = from s in db.LCItemRemaining_Views
                     where s.LCNo == LCNO
                     select new {s.LCID, s.LCNo, s.LCIssueDate, s.PINO, s.SupplierName, s.ExpiryDate,s.LastShipmentDate, s.ItemName, s.Unit, PreLCQty = s.LCQuantity - s.AmendQty, s.LCQuantity, s.AmendQty,  s.Price, s.LCItemSL };
            GridLcItemView.DataSource = st;
            GridLcItemView.DataBind();
            var sts = st.FirstOrDefault();
            lbllcdate.Text = sts.LCIssueDate.ToString();
            lblexpirydate.Text = sts.ExpiryDate.ToString();
            lblsuppliername.Text = sts.SupplierName;
            lbllcid.Text = sts.LCID.ToString();
            lbllclastshipdate.Text = sts.LastShipmentDate.ToString();
            txtlastshipdate.Text = sts.LastShipmentDate.ToString();
            //double lc = 0, preinv = 0, remaininginv = 0;
            //for (int i = 0; i < GridInvItemView.Rows.Count; i++)
            //{
            //    lc += Convert.ToDouble(GridInvItemView.Rows[i].Cells[3].Text);
            //    preinv += Convert.ToDouble(((Label)GridInvItemView.Rows[i].FindControl("lblpreinvqty")).Text);
            //    remaininginv += Convert.ToDouble(GridInvItemView.Rows[i].Cells[5].Text);
            //}
            //lbltotal.Text = "LC Quantity : " + lc.ToString() + ". Previous INV : " + preinv.ToString() + ". Remaining : " + remaininginv.ToString();
        }
        else
        {
            lblsuppliername.Text = "";
            lbllcdate.Text = "";
            lblexpirydate.Text = "";
            GridLcItemView.DataSource = "";
            GridLcItemView.DataBind();
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            int lcid = int.Parse(lbllcid.Text);
            if (lcid > 0)
            {
                if (RadioButtonList1.SelectedValue == "Time Extension")
                {
                    if (txtlastshipdate.Text != "")
                    {
                        var st = new AmendmentInfo_Tab
                        {
                            AmendmentType = RadioButtonList1.SelectedValue,
                            LCID = lcid,
                            AmendmentNo = txtamendno.Text,
                            AmendmentDate = DateTime.Now.Date,
                            LCLastShipDate = DateTime.Parse(lbllclastshipdate.Text),
                            LastShipdate = DateTime.Parse(txtlastshipdate.Text),
                            AmendmentDescrip = txtamenddescrip.Text,
                            Remarks = txtremarks.Text,
                        };
                        db.AmendmentInfo_Tabs.InsertOnSubmit(st);
                        var stlcupdate = (from s in db.LCInfo_Tabs where s.LCID == int.Parse(lbllcid.Text) select s).First();
                        stlcupdate.LastShipmentDate = DateTime.Parse(txtlastshipdate.Text);
                        db.SubmitChanges();
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Successfully Submitted...');", true);
                    }
                }
                else if (RadioButtonList1.SelectedValue == "Quantity Increase")
                {
                    double qty = 0, price = 0, prelcprice = 0; int amendsl = 0, lcitemsl = 0;
                    if (GridLcItemView.Rows.Count > 0)
                    {
                        for (int i = 0; i < GridLcItemView.Rows.Count; i++)
                        {
                            if (((CheckBox)GridLcItemView.Rows[i].FindControl("chkselect")).Checked == true)
                            {
                                prelcprice = Convert.ToDouble(GridLcItemView.Rows[i].Cells[7].Text);
                                qty = Convert.ToDouble(((TextBox)GridLcItemView.Rows[i].FindControl("txtqty")).Text);
                                price = Convert.ToDouble(((TextBox)GridLcItemView.Rows[i].FindControl("txtprice")).Text);
                                lcitemsl = Convert.ToInt32(GridLcItemView.Rows[i].Cells[9].Text);
                                var stamexist = from s in db.AmendmentInfo_Tabs where s.LCID == int.Parse(lbllcid.Text) && s.AmendmentNo == txtamendno.Text
                                                select s.AmendSL;
                                if (stamexist.Count() == 0)
                                {
                                    var st = new AmendmentInfo_Tab
                                    {
                                        AmendmentType = RadioButtonList1.SelectedValue,
                                        LCID = lcid,
                                        AmendmentNo = txtamendno.Text,
                                        AmendmentDate = DateTime.Now.Date,
                                        LCLastShipDate = DateTime.Parse(lbllclastshipdate.Text),
                                        LastShipdate = DateTime.Parse(txtlastshipdate.Text),
                                        AmendmentDescrip = txtamenddescrip.Text,
                                        Remarks = txtremarks.Text,
                                    };
                                    db.AmendmentInfo_Tabs.InsertOnSubmit(st);
                                    db.SubmitChanges();
                                    var stamID = (from s in db.AmendmentInfo_Tabs where s.LCID == int.Parse(lbllcid.Text) select s.AmendSL).Max();
                                    amendsl = stamID;
                                }
                                var stitementry = new AmendmentItem_Tab
                                {
                                    AmendSL = amendsl,
                                    LCItemSL = lcitemsl,
                                    AmendQty = qty,
                                    AmendPrice = price,
                                    PreLCPrice = prelcprice,
                                };
                                db.AmendmentItem_Tabs.InsertOnSubmit(stitementry);
                                var stlcitemupdate = (from s in db.LCItem_Tabs where s.LCItemSL == lcitemsl select s).First();
                                stlcitemupdate.LCQuantity = stlcitemupdate.LCQuantity + qty;
                                stlcitemupdate.Price = price;
                                db.SubmitChanges();
                                ((LinkButton)GridLcItemView.Rows[i].FindControl("linkbtnmsg")).Text = "Success";
                            }
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('There is no item in LC. Add Item first... ');", true);
                    }
                }
                else if (RadioButtonList1.SelectedValue == "Price Increase")
                {
                    double qty = 0, price = 0, prelcprice = 0; int amendsl = 0, lcitemsl = 0;
                    if (GridLcItemView.Rows.Count > 0)
                    {
                        for (int i = 0; i < GridLcItemView.Rows.Count; i++)
                        {
                            if (((CheckBox)GridLcItemView.Rows[i].FindControl("chkselect")).Checked == true)
                            {
                                prelcprice = Convert.ToDouble(GridLcItemView.Rows[i].Cells[7].Text);
                                //qty = Convert.ToDouble(((TextBox)GridLcItemView.Rows[i].FindControl("txtqty")).Text);
                                price = Convert.ToDouble(((TextBox)GridLcItemView.Rows[i].FindControl("txtprice")).Text);
                                lcitemsl = Convert.ToInt32(GridLcItemView.Rows[i].Cells[9].Text);
                                if (i == 0)
                                {
                                    var st = new AmendmentInfo_Tab
                                    {
                                        AmendmentType = RadioButtonList1.SelectedValue,
                                        LCID = lcid,
                                        AmendmentNo = txtamendno.Text,
                                        AmendmentDate = DateTime.Now.Date,
                                        LCLastShipDate = DateTime.Parse(lbllclastshipdate.Text),
                                        LastShipdate = DateTime.Parse(txtlastshipdate.Text),
                                        AmendmentDescrip = txtamenddescrip.Text,
                                        Remarks = txtremarks.Text,
                                    };
                                    db.AmendmentInfo_Tabs.InsertOnSubmit(st);
                                    db.SubmitChanges();
                                    var stamID = (from s in db.AmendmentInfo_Tabs where s.LCID == int.Parse(lbllcid.Text) select s.AmendSL).Max();
                                    amendsl = stamID;
                                }
                                var stitementry = new AmendmentItem_Tab
                                {
                                    AmendSL = amendsl,
                                    LCItemSL = lcitemsl,
                                    AmendQty = 0,
                                    AmendPrice = price,
                                    PreLCPrice = prelcprice,
                                };
                                db.AmendmentItem_Tabs.InsertOnSubmit(stitementry);
                                var stlcitemupdate = (from s in db.LCItem_Tabs where s.LCItemSL == lcitemsl select s).First();
                                stlcitemupdate.Price = price;
                                db.SubmitChanges();
                                ((LinkButton)GridLcItemView.Rows[i].FindControl("linkbtnmsg")).Text = "Success";
                            }
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('There is no item in LC. Add Item first... ');", true);
                    }
                }
                else if (RadioButtonList1.SelectedValue == "Others")
                {
                    if (txtlastshipdate.Text != "")
                    {
                        var st = new AmendmentInfo_Tab
                        {
                            AmendmentType = RadioButtonList1.SelectedValue,
                            LCID = lcid,
                            AmendmentNo = txtamendno.Text,
                            AmendmentDate = DateTime.Now.Date,
                            LCLastShipDate = DateTime.Parse(lbllclastshipdate.Text),
                            LastShipdate = DateTime.Parse(txtlastshipdate.Text),
                            AmendmentDescrip = txtamenddescrip.Text,
                            Remarks = txtremarks.Text,
                        };
                        db.AmendmentInfo_Tabs.InsertOnSubmit(st);
                        db.SubmitChanges();
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Successfully Submitted...');", true);
                    }
                }
                loadAmendment(txtlcdocno.Text);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Put a valid LCNO...');", true);
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Error : " + ex.Message + "');", true);
        }
    }

    protected void Button4_Click(object sender, EventArgs e)
    {
        loadAmendment(txtlcdocno.Text);
    }
    void loadAmendment(string lcno)
    {
        var st = from s in db.AmendmentInfo_Views
                 where s.LCNo == lcno
                 select new { s.LCNo,s.LCIssueDate, s.LCLastShipDate, s.LCQuantity,s.PreLCPrice,s.AmendmentType, s.AmendmentNo,s.AmendmentDate,s.AmendmentDescrip,s.Remarks,s.LastShipdate,s.AmendQty,s.AmendPrice };
        GridAmendView.DataSource = st;
        GridAmendView.DataBind();

    }
    protected void chkselectall_CheckedChanged(object sender, EventArgs e)
    {
        bool a = ((CheckBox)GridLcItemView.HeaderRow.FindControl("chkselectall")).Checked;
        for (int i = 0; i <= GridLcItemView.Rows.Count - 1; i++)
        {
            if (a == true)
            {
                ((CheckBox)GridLcItemView.Rows[i].FindControl("chkselect")).Checked = true;
            }
            else if (a == false)
            {
                ((CheckBox)GridLcItemView.Rows[i].FindControl("chkselect")).Checked = false;
            }
        }
    }

    protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        lbllcid.Text = "0";
        txtlcdocno.Text = "";
        lblsuppliername.Text = "";
        lblexpirydate.Text = "";
        txtamendno.Text = "";
        txtlastshipdate.Text = "";
        txtamenddescrip.Text = "";
        GridLcItemView.DataSource = "";
        GridAmendView.DataBind();
    }
}