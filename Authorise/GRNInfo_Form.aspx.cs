using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_GRNInfo_Form : System.Web.UI.Page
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
                        txtcepzgatepassdate.Text = DateTime.Now.Date.ToShortDateString();
                        LoadFileNo(false);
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
    void LoadFileNo(bool rstatus)
    {
        var st = from s in db.ImportInfoTabs where s.ReadOutStatus == rstatus select s.File_No;
        Dropfileno.DataSource = st;
        Dropfileno.DataBind();
    }
    BondSoftDataContext db = new BondSoftDataContext();

    protected void chkselectall_CheckedChanged(object sender, EventArgs e)
    {
        bool a = ((CheckBox)GridGrnItemView.HeaderRow.FindControl("chkselectall")).Checked;
        for (int i = 0; i <= GridGrnItemView.Rows.Count - 1; i++)
        {
            if (a == true)
            {
                ((CheckBox)GridGrnItemView.Rows[i].FindControl("chkselect")).Checked = true;
            }
            else if (a == false)
            {
                ((CheckBox)GridGrnItemView.Rows[i].FindControl("chkselect")).Checked = false;
            }
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            //tracking will be created as file name.
            string cepzgpass = txtcepzgatepass.Text, itemname = "", file_No = Dropfileno.SelectedValue; double remaining = 0, qtygrn = 0, price = 0, total = 0; int toinsertingrninfo=0, impitemsl = 0, grnno = 0;
            if (cepzgpass != "")
            {
                if (GridGrnItemView.Rows.Count > 0)
                {
                    for (int i = 0; i < GridGrnItemView.Rows.Count; i++)
                    {
                        if (((CheckBox)GridGrnItemView.Rows[i].FindControl("chkselect")).Checked == true)
                        {
                            itemname = ((TextBox)GridGrnItemView.Rows[i].FindControl("txtitemname")).Text;
                            qtygrn = Convert.ToDouble(((TextBox)GridGrnItemView.Rows[i].FindControl("txtQty")).Text);
                            remaining = Convert.ToDouble(GridGrnItemView.Rows[i].Cells[5].Text);
                            price = Convert.ToDouble(GridGrnItemView.Rows[i].Cells[7].Text);
                            impitemsl = Convert.ToInt32(GridGrnItemView.Rows[i].Cells[8].Text);
                            if (remaining >= qtygrn)
                            {
                                if (toinsertingrninfo == 0)
                                {

                                    var st = new ImportInvGRN_Tab
                                    {
                                        File_No = file_No,
                                        GRNNO = txtgrnno.Text,
                                        GRN_Date = DateTime.Parse(txtgrndate.Text),
                                        GatePassNo = cepzgpass,
                                        GatePassDate = DateTime.Parse(txtcepzgatepassdate.Text),
                                        InsertUser = (string)Session["id"],
                                        InsertDate = DateTime.Now,
                                        GRN_Remarks = txtremarks.Text,
                                    };
                                    db.ImportInvGRN_Tabs.InsertOnSubmit(st);
                                    db.SubmitChanges();
                                    var stgrnID = (from s in db.ImportInvGRN_Tabs where s.GatePassNo == cepzgpass select s.GRSL).Max();
                                    grnno = stgrnID;
                                    toinsertingrninfo = 100;
                                }
                                var stexist = from o in db.ImportInvGRN_Tabs join s in db.ImportInvGRNItem_Tabs on o.GRSL equals s.GRSL
                                              where s.ImpItemSL == impitemsl && o.GRNNO== txtgrnno.Text select s.ImpItemSL;
                                if (stexist.Count() > 0)
                                {
                                    ((LinkButton)GridGrnItemView.Rows[i].FindControl("linkbtnmsg")).Text = "Failed";
                                }
                                else
                                {
                                    var stitementry = new ImportInvGRNItem_Tab
                                    {
                                        GRSL = grnno,
                                        GrnQty = qtygrn,
                                        Price = price,
                                        ImpItemSL = impitemsl,
                                    };
                                    db.ImportInvGRNItem_Tabs.InsertOnSubmit(stitementry);
                                    db.SubmitChanges();
                                    ((LinkButton)GridGrnItemView.Rows[i].FindControl("linkbtnmsg")).Text = "Success";
                                }
                            }
                            else
                            {
                                ((LinkButton)GridGrnItemView.Rows[i].FindControl("linkbtnmsg")).Text = "Failed";
                            }
                        }
                    }
                    loadGRN(file_No);
                    LoadInvoiceItem(file_No);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('There is no item in LC. Add Item first... ');", true);
                }

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Gatepass no and Date can not be blank ');", true);
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('" + ex.Message + " ');", true);
        }
    }
    void loadGRN(string fileno)
    {
        var st = from s in db.ImportInvGRN_Tabs
                 join o in db.ImportInvGRNItem_Tabs on s.GRSL equals o.GRSL into temp
                 from ss in temp.DefaultIfEmpty()
                 where s.File_No == fileno
                 group ss by new { s.File_No, s.GRNNO, s.GatePassNo, s.GatePassDate,s.GRN_Remarks } into g
                 select new { g.Key.File_No, g.Key.GRNNO, g.Key.GatePassNo, g.Key.GatePassDate, GRNQty = g.Sum(x => (x.GrnQty)), GRNValue = g.Sum(x => (x.Total)),g.Key.GRN_Remarks };
        GridGrnView.DataSource = st;
        GridGrnView.DataBind();
    }

    protected void Button4_Click(object sender, EventArgs e)
    {
        loadGRN(txtfilenosear.Text);
    }

 

    protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
    {
        int rowIndex = ((GridViewRow)((sender as Control)).NamingContainer).RowIndex;
        Session["grnno"] = GridGrnView.Rows[rowIndex].Cells[2].Text;
        Session["fileno"] = GridGrnView.Rows[rowIndex].Cells[1].Text;
        Response.Redirect("GRNInfoView_Form.aspx");
    }

    protected void btnget_Click(object sender, EventArgs e)
    {
        LoadInvoiceItem(Dropfileno.SelectedValue);
    }

    void LoadInvoiceItem( string fileno)
    {
        var st = from s in db.ImportItemRemaining_Views
                 where s.File_No == fileno
                 select new { s.InvNo, s.InvDate, s.SuppName, s.CNF_Agent, s.ItemName, s.Unit, s.Quantity, GRNQty = s.GrnQty, Remaining = s.Quantity-s.GrnQty, s.Price, s.ImpItemSL };
        var sts = st.FirstOrDefault();
        lblinvno.Text = sts.InvNo;
        lblinvdate.Text = sts.InvDate.Value.ToShortDateString();
        lblsuppname.Text = sts.SuppName;
        lblcnfagent.Text = sts.CNF_Agent;
        GridGrnItemView.DataSource = st;
        GridGrnItemView.DataBind();
        double invqty = 0, preinv = 0, remaininginv = 0;
        for (int i = 0; i < GridGrnItemView.Rows.Count; i++)
        {
            invqty += Convert.ToDouble(GridGrnItemView.Rows[i].Cells[3].Text);
            preinv += Convert.ToDouble(((Label)GridGrnItemView.Rows[i].FindControl("lblpregrnqty")).Text);
            remaininginv += Convert.ToDouble(GridGrnItemView.Rows[i].Cells[5].Text);
        }
        lbltotal.Text = "Total Quantity : " + invqty.ToString() + ". Previous GRN : " + preinv.ToString() + ". Remaining : " + remaininginv.ToString();
    }
    protected void linkbtncheckqty_Click(object sender, EventArgs e)
    {
        double qty = 0, remaining = 0;
        for (int i = 0; i < GridGrnItemView.Rows.Count; i++)
        {

            qty = Convert.ToDouble(((TextBox)GridGrnItemView.Rows[i].FindControl("txtQty")).Text);
            remaining = Convert.ToDouble(GridGrnItemView.Rows[i].Cells[4].Text);

            if (remaining >= qty)
            {
                ((LinkButton)GridGrnItemView.Rows[i].FindControl("linkbtnmsg")).Text = "OK";
            }
            else
            {
                ((LinkButton)GridGrnItemView.Rows[i].FindControl("linkbtnmsg")).Text = "Qty Error";
            }
        }
    }
    protected void linkbtnpregrnqty_Click(object sender, EventArgs e)
    {
        //string file_no = Dropfileno.SelectedValue;
        //var st = from s in db.ImportInvGRN_Tabs
        //         join o in db.ImportInvGRNItem_Tabs on s.GRNNo equals o.GRNNO into temp
        //         from ss in temp.DefaultIfEmpty()
        //         where s.File_No == file_no
        //         group ss by new { s.File_No, s.GatePassNo, s.GatePassDate, s.GRNNo } into g
        //         select new { g.Key.File_No, g.Key.GatePassNo, g.Key.GatePassDate, g.Key.GRNNo,  GRNQty = g.Sum(x => x.GrnQty) };
        //GridPreviousGrnView.DataSource = st;
        //GridPreviousGrnView.DataBind();
        //mpe.Show();
    }

    protected void Dropfileno_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblinvno.Text = "";
        lblinvdate.Text = "";
        lblsuppname.Text = "";
        lblcnfagent.Text = "";
        GridGrnItemView.DataSource ="";
        GridGrnItemView.DataBind();
    }
}