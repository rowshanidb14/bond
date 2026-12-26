using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_Exp_Inv_Receive_Form : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            loadPendingView("Audit");
            loadRcvdView();
        }
    }
    void loadPendingView(string dept)
    {
        var stbill = from s in db.Exp_Inv_Trans_Views
                     where s.Concern_Dept == dept && s.Received_By == "Nill"
                     select new { s.RcvSL, s.Send_By };
        GripendingRcvView.DataSource = stbill;
        GripendingRcvView.DataBind();
    }

    BondSoftDataContext db = new BondSoftDataContext();
    protected void chkselect_CheckedChanged(object sender, EventArgs e)
    {
        int rowIndex = ((GridViewRow)((sender as Control)).NamingContainer).RowIndex;
        int sl = int.Parse(GripendingRcvView.Rows[rowIndex].Cells[1].Text);
        var stbill = from s in db.Bill_In_Custody_Views
                     where s.maxrcvsl == sl
                     select new { s.Concern_Dept, s.Buyer, s.ExInvStatus, s.ExInvStatusUser, s.ExInvStatusDate, s.Send_By, s, s.Received_By, s.Received_Date, s.Rcv_Remarks, s.InvNo, s.maxrcvsl };
        var st = stbill.FirstOrDefault();
        Dropdept.SelectedValue = st.Concern_Dept;
        txtsuppname.Text = st.Buyer;
        lblbsl.Text = st.InvNo;
        lblrcvsl.Text = st.maxrcvsl.ToString();
    }

    protected void btnreceive_Click(object sender, EventArgs e)
    {
        try
        {
            var st = (from s in db.Invoice_Transaction_Tabs where s.RcvSL == int.Parse(lblrcvsl.Text) select s).First();
            st.Received_By = (string)Session["id"];
            st.Received_Date = DateTime.Now;
            st.Rcv_Remarks = txtrcvremarks.Text;
            db.SubmitChanges();
            lblrcvsl.Text = "0";

            loadPendingView((string)Session["dept"]);
            loadRcvdView();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('" + ex.Message + " ');", true);
        }
    }
    void loadRcvdView()
    {
        var stbill = from s in db.Exp_Inv_Trans_Views
                     where s.Received_By == (string)Session["id"]
                     orderby s.RcvSL descending
                     select new { s.invsl, s.InvNo, s.Buyer, s.Send_By, s.Sending_Date, s.Send_Remarks, s.Received_By, s.Received_Date, s.Rcv_Remarks };
        GridrcvdView.DataSource = stbill.Take(10);
        GridrcvdView.DataBind();
    }
}