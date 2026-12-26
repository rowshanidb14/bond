using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_ImportBROutView_Form : System.Web.UI.Page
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
    BondSoftDataContext db = new BondSoftDataContext();
    void LoadFileNo(bool rstatus)
    {
        var st = from s in db.ImportInfoTabs where s.ReadOutStatus == rstatus select s.File_No;
        Dropfileno.DataSource = st;
        Dropfileno.DataBind();
    }
    void LoadInvoice(string file_No)
    {
        var st = (from s in db.ImportInfoTabs where s.File_No == file_No select s).First();
        lblfileno.Text = st.File_No;
        lblinvno.Text = st.InvNo;
        lblinvdate.Text = st.InvDate.Value.ToShortDateString();
        txtbillofentry.Text = st.BillEntryNo;
        //txtbillentrydate.Text = st.BillEntryDate.Value.ToShortDateString();
        txtbondno.Text = st.BondNo;
        //txtbonddate.Text = st.BondDate.Value.ToShortDateString();
        lbllcno.Text = st.LC_Doc;
        lbllcdate.Text = st.LC_DocDate.ToString();
        txtipno.Text = st.IPNo;
        //txtipdate.Text = st.IPDate.Value.ToShortDateString();
        //txtinvdate.Text = st.InvDate.Value.ToShortDateString();
        lblbldchno.Text = st.BLNo;
        lblbldchdate.Text = st.BL_Date.Value.ToShortDateString();
        txtbankrefno.Text = st.Bank_Ref;
        //txtbankrefdate.Text = st.Bank_Ref_Date.Value.ToShortDateString();
        lblcnfagent.Text = st.Agent;
        Dropmodeofpayment.SelectedValue = st.ModeOfPayment;
        //txtmodofPayDate.Text = st.MOP_Date.Value.ToShortDateString();
        var stiem = from o in db.ImportItemRemaining_Views
                    where o.File_No == file_No select new { o.File_No,o.ItemName,o.Quantity,o.GrnQty,RemainingGRN = o.Quantity- o.GrnQty };
        GridInvItemView.DataSource = stiem;
        GridInvItemView.DataBind();
        double qty = 0, pregrn = 0, remaining=0;
        for (int i = 0; i < GridInvItemView.Rows.Count; i++)
        {
            qty += Convert.ToDouble(GridInvItemView.Rows[i].Cells[2].Text);
            pregrn += Convert.ToDouble(GridInvItemView.Rows[i].Cells[3].Text);
            remaining += Convert.ToDouble(GridInvItemView.Rows[i].Cells[4].Text);
        }
        lbltotal.Text = "Total Invoice Quantity : " + qty.ToString() + ". Total GRN : " + pregrn.ToString() + "Total Remaining : ";
        lblremaining.Text= remaining.ToString();
    }

    protected void btnROut_Click(object sender, EventArgs e)
    {
        try
        {
            DateTime bend = DateTime.Parse(txtbillentrydate.Text);
            if (GridInvItemView.Rows.Count > 0)
            {
                if (RadioGrnStatus.SelectedValue == "Without GRN")
                {
                    if (txtbillofentry.Text != "")
                    {
                        var stexist = from s in db.ImportInfoTabs where s.BillEntryNo == txtbillofentry.Text && s.BillEntryDate.Value.Year == bend.Year select s.BillEntryNo;
                        if (stexist.Count() > 0)
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('BillEntryNo already exist');", true);
                        }
                        else
                        {
                            string file_No = lblfileno.Text;
                            var st = (from s in db.ImportInfoTabs where s.File_No == file_No select s).First();
                            st.BillEntryNo = txtbillofentry.Text;
                            st.BillEntryDate = DateTime.Parse(txtbillentrydate.Text);
                            st.BondNo = txtbondno.Text;
                            st.BondDate = DateTime.Parse(txtbonddate.Text);
                            st.IPNo = txtipno.Text;
                            st.IPDate = DateTime.Parse(txtipdate.Text);
                            st.Bank_Ref = txtbankrefno.Text;
                            st.Bank_Ref_Date = DateTime.Parse(txtbankrefdate.Text);
                            st.ModeOfPayment = Dropmodeofpayment.SelectedValue;
                            st.MOP_Date = DateTime.Parse(txtmodofPayDate.Text);
                            st.CNF_Bill = double.Parse(txtbillofcnf.Text);
                            st.ReadOutStatus = true;
                            st.ReadOutDate = DateTime.Now;
                            st.ReadOutUser = (string)Session["id"];
                            db.SubmitChanges();
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Successfully Read Out');", true);
                            LoadFileNo(false);
                            GridInvItemView.DataSource = "";
                            GridInvItemView.DataBind();
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('BillEntryNo can not be blank');", true);
                    }
                }
                else
                {
                    if (double.Parse(lblremaining.Text) == 0)
                    {
                        if (txtbillofentry.Text != "")
                        {
                            var stexist = from s in db.ImportInfoTabs where s.BillEntryNo == txtbillofentry.Text && s.BillEntryDate.Value.Year == bend.Year select s.BillEntryNo;
                            if (stexist.Count() > 0)
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('BillEntryNo already exist');", true);
                            }
                            else
                            {
                                string file_No = lblfileno.Text;
                                var st = (from s in db.ImportInfoTabs where s.File_No == file_No select s).First();
                                st.BillEntryNo = txtbillofentry.Text;
                                st.BillEntryDate = DateTime.Parse(txtbillentrydate.Text);
                                st.BondNo = txtbondno.Text;
                                st.BondDate = DateTime.Parse(txtbonddate.Text);
                                st.IPNo = txtipno.Text;
                                st.IPDate = DateTime.Parse(txtipdate.Text);
                                st.Bank_Ref = txtbankrefno.Text;
                                st.Bank_Ref_Date = DateTime.Parse(txtbankrefdate.Text);
                                st.ModeOfPayment = Dropmodeofpayment.SelectedValue;
                                st.MOP_Date = DateTime.Parse(txtmodofPayDate.Text);
                                st.CNF_Bill = double.Parse(txtbillofcnf.Text);
                                st.ReadOutStatus = true;
                                st.ReadOutDate = DateTime.Now;
                                st.ReadOutUser = (string)Session["id"];
                                db.SubmitChanges();
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Successfully Read Out');", true);
                                LoadFileNo(false);
                                GridInvItemView.DataSource = "";
                                GridInvItemView.DataBind();
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('BillEntryNo can not be blank');", true);
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Must receive full items as far Invoice');", true);
                    }
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Select file no and load item');", true);
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('" + ex.Message + " ');", true);
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        LoadInvoice(Dropfileno.SelectedValue);
    }

    protected void Dropfileno_SelectedIndexChanged(object sender, EventArgs e)
    {
        LoadInvoice(Dropfileno.SelectedValue);
    }
}