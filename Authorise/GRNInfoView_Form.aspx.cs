using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_GRNInfoView_Form : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string grnno = (string)Session["grnno"];
            string fileno = (string)Session["fileno"];
            LoadGRNInfo(grnno, fileno);
        }
    }
    BondSoftDataContext db = new BondSoftDataContext();
    void LoadGRNInfo(string grnno, string fileno)
    {
        var st = from s in db.ImportItemRemaining_Views
                 join gr in db.ImportInvGRNItem_Tabs on s.ImpItemSL equals gr.ImpItemSL
                 join grinfo in db.ImportInvGRN_Tabs on gr.GRSL equals grinfo.GRSL
                 where grinfo.GRNNO == grnno && grinfo.File_No== fileno
                 select new { grinfo.GRNNO, grinfo.GatePassNo, grinfo.GatePassDate, s.File_No, s.InvNo, s.InvDate, s.SuppName, s.CNF_Agent, s.ItemName, gr.GrnQty, s.Price, gr.Total,grinfo.GRSL };
        var sts = st.FirstOrDefault();
        txtinvno.Text = sts.InvNo;
        txtinvdate.Text = sts.InvDate.Value.ToShortDateString();
        txtsupplier.Text = sts.SuppName;
        txtagent.Text = sts.CNF_Agent;
        txtcepzgatepass.Text = sts.GatePassNo;
        txtcepzgatepassdate.Text = sts.GatePassDate.Value.ToShortDateString();
        txtfileno.Text = sts.File_No;
        lblsl.Text = sts.GRSL.ToString();
        GridGrnView.DataSource = st;
        GridGrnView.DataBind();
        double grnqty = 0, grnvalue = 0;
        for (int i = 0; i < GridGrnView.Rows.Count; i++)
        {
            grnqty += Convert.ToDouble(GridGrnView.Rows[i].Cells[2].Text);
            grnvalue += Convert.ToDouble(GridGrnView.Rows[i].Cells[4].Text);
        }
        lbltotal.Text = "Total Quantity : " + grnqty.ToString() + ". Total Value : " + grnvalue.ToString();
    }

    protected void LinkBtnDelete_Click(object sender, EventArgs e)
    {
        try
        {
            var stexist = from s in db.ImportInfoTabs where s.File_No == txtfileno.Text && s.ReadOutStatus == true select s.File_No;
            if (stexist.Count() > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Can not delete GRN after having ReadOut.');", true);
            }
            else
            {
                var stdelete = from s in db.ImportInvGRN_Tabs where s.GRSL == int.Parse(lblsl.Text) && s.InsertUser == (string)Session["id"] select s.GRSL;
                if (stdelete.Count() > 0)
                {
                    var st = (from s in db.ImportInvGRN_Tabs where s.GRSL == int.Parse(lblsl.Text) && s.InsertUser == (string)Session["id"] select s).First();
                    db.ImportInvGRN_Tabs.DeleteOnSubmit(st);
                    db.SubmitChanges();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Insert User can delete the GRN.');", true);
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('" + ex.Message + " ');", true);
        }
    }
}