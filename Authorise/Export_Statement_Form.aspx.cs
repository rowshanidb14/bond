using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_Export_Statement_Form : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

        }
    }
    BondSoftDataContext db = new BondSoftDataContext();
    protected void btnsearch_Click(object sender, EventArgs e)
    {
        var st = from s in db.ExportStatement_Views
                 where s.FactID == Convert.ToInt32((string)Session["factid"]) && s.ItemType == Droptype.SelectedValue && s.InvDate.Value.Date >= DateTime.Parse(txtfromdate.Text) && s.InvDate.Value.Date <= DateTime.Parse(txttodate.Text)
                 orderby s.InvDate ascending
                 select new { s.ExpNo, ExpDate = s.ExpDate.Value.ToShortDateString(), s.ShipBillNO, ShipBillDate = s.ShipBillDate.Value.ToShortDateString(), s.InvNo, InvDate = s.InvDate.Value.ToShortDateString(), s.ItemType, s.UsedQty, s.WastageQty, s.TotalQty, Inv_Value = s.Amount };
        if (st.Count() > 0)
        {
            GridView1.DataSource = st;
            GridView1.DataBind();
        }
        else
        {
            GridView1.DataSource = "";
            GridView1.DataBind();
        }
    }
    protected void LinkButton5_Click(object sender, EventArgs e)
    {
        Response.Clear();
        Response.AddHeader("content-disposition", "attachment;filename=FileName.xls");
        Response.Charset = "";
        Response.ContentType = "application/vnd.xls";
        System.IO.StringWriter stringWrite = new System.IO.StringWriter();
        System.Web.UI.HtmlTextWriter htmlWrite =
        new HtmlTextWriter(stringWrite);
        GridView1.RenderControl(htmlWrite);
        Response.Write(stringWrite.ToString());
        Response.End();
    }

    public override void VerifyRenderingInServerForm(Control control)
    {

    }
}