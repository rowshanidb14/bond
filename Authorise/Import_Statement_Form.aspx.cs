using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_Import_Statement_Form : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    BondSoftDataContext db = new BondSoftDataContext();
    protected void btnsearch_Click(object sender, EventArgs e)
    {
        var st = from s in db.ImportStatementViews
                 where s.FactID == Convert.ToInt32((string)Session["factid"]) && s.ItemType == Droptype.SelectedValue && s.BillEntryDate.Value.Date >= DateTime.Parse(txtfromdate.Text).Date && s.BillEntryDate.Value.Date <= DateTime.Parse(txttodate.Text).Date && s.FactID == Convert.ToInt32((string)Session["factid"])
                 orderby s.InvDate ascending
                 select new {  s.FileNo, BS_No=s.BondNo,BS_Date=s.BondDate, BE_No=s.BillEntryNo,BE_Date=s.BillEntryDate.Value.ToShortDateString(),s.InvNo,InvDate=s.InvDate.Value.ToShortDateString(),s.IPNo,IPDate=s.IPDate.Value.ToShortDateString(), s.Quantity,  s.Total,s.ItemName,s.Unit,s.InsertDate,s.InsertUser };

        GridView1.DataSource = st;
        GridView1.DataBind();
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