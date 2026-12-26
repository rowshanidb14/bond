using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using CrystalDecisions.CrystalReports.Engine;

public partial class Test_testpage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BondDBConnectionString"].ToString());
        con.Open();
        SqlCommand cmd = new SqlCommand("SELECT [ItemName]+'-'+cast([ItemQty] as varchar(10)) as descrip, ItemName FROM [ItemInfo]", con);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dt1 = new DataTable();
        da.Fill(dt1);
        if (dt1.Rows.Count > 0)
        {
            //for (int i = 0; i <= GridView1.Rows.Count - 1; i++)
            //{
                //((DropDownList)GridView1.Rows[i].FindControl("DropDownList2")).DataSource = dt1;
                DropDownList3.DataSource = dt1;
                DropDownList3.DataTextField = "descrip";
                DropDownList3.DataValueField = "ItemName";
                DropDownList3.DataBind();
                //((DropDownList)GridView1.Rows[i].FindControl("DropDownList2")).DataBind();
            //}
        }
        con.Close();
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        SetInitialRow();

    }
    BondSoftDataContext db = new BondSoftDataContext();
    private void SetInitialRow()
    {
       
        DataTable dt = new DataTable();
        DataRow dr = null;
        //dt.Columns.Add(new DataColumn("Column0", typeof(string)));
        dt.Columns.Add(new DataColumn("ItemName", typeof(string)));
        dt.Columns.Add(new DataColumn("Use_", typeof(string)));
        dt.Columns.Add(new DataColumn("Wastage_", typeof(string)));
        dt.Columns.Add(new DataColumn("RecItemSL", typeof(string)));
        var stexi = from s in db.RecipeItemTabs select s.ItemName;
        if (stexi.Count() > 0)
        {
            var st = from s in db.RecipeItemTabs select s;
            dt.Clear();
            foreach (var item in st)
            {
                //s.AmmandNO, s.LCNo, s.Qty_Type, ammandDate = s.ammandDate.Value.ToShortDateString(), Expiritydat = s.Expiritydat.Value.ToShortDateString(), LastShipmentDate = s.LastShipmentdat.Value.ToShortDateString() };
                dr = dt.NewRow();
                dr["ItemName"] = item.ItemName;
                dr["Use_"] = item.Use_;
                dr["Wastage_"] = item.Wastage_;
                dr["RecItemSL"] = item.RecItemSL;
                dt.Rows.Add(dr);
            }

            //dr = dt.NewRow();
            //dr["Column0"] = string.Empty;
            //dr["Column1"] = string.Empty;
            //dr["Column2"] = string.Empty;
            //dr["Column3"] = string.Empty;
            //dt.Rows.Add(dr);

            //Store the DataTable in ViewState
            ViewState["CurrentTable"] = dt;

            GridView1.DataSource = dt;
            GridView1.DataBind();

            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BondDBConnectionString"].ToString());
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT [ItemName]+'-'+cast([ItemQty] as varchar(10)) as descrip, ItemName FROM [ItemInfo]", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt1 = new DataTable();
            da.Fill(dt1);
            if (dt1.Rows.Count > 0)
            {
                for (int i = 0; i <= GridView1.Rows.Count - 1; i++)
                {
                    ((DropDownList)GridView1.Rows[i].FindControl("DropDownList2")).DataSource = dt1;
                    ((DropDownList)GridView1.Rows[i].FindControl("DropDownList2")).DataTextField = "descrip";
                    ((DropDownList)GridView1.Rows[i].FindControl("DropDownList2")).DataValueField = "ItemName";
                    //DropDownList3.DataSource = dt1;
                    //DropDownList3.DataTextField = "descrip";
                    //DropDownList3.DataValueField = "ItemName";
                    //DropDownList3.DataBind();
                    ((DropDownList)GridView1.Rows[i].FindControl("DropDownList2")).DataBind();
                }
            }
            con.Close();

            int sl = 0;
            for (int i = 0; i <= GridView1.Rows.Count - 1; i++)
            {

                sl = Convert.ToInt32(((Label)GridView1.Rows[i].FindControl("lblsl")).Text);

                var stitem = (from s in db.RecipeItemTabs where s.RecItemSL == sl select s).First();
                ((DropDownList)GridView1.Rows[i].FindControl("DropDownList2")).SelectedValue = stitem.ItemName;
            }

        }
        else
        {
            dr = dt.NewRow();
            //dr["ItemName"] = string.Empty;
            //dr["Use_"] = string.Empty;
            //dr["Wastage_"] = string.Empty;
            dt.Rows.Add(dr);
            ViewState["CurrentTable"] = dt;
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }


    }
    protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
    {
        string val = "";
        int Index = ((GridViewRow)((sender as Control)).NamingContainer).RowIndex;
        val = ((DropDownList)GridView1.Rows[Index].FindControl("DropDownList2")).Text;
            ((TextBox)GridView1.Rows[Index].FindControl("TextBox3")).Text = val;
        
        //ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('selected "+Index+"');", true);
    }
    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        int rowIndex = ((GridViewRow)((sender as Control)).NamingContainer).RowIndex;

        //int rowIndex = 0;
        double amt = 0;

        if (ViewState["CurrentTable"] != null)
        {
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
            DataRow drCurrentRow = null;
            int rowcoun=dtCurrentTable.Rows.Count;
            if ( rowcoun> 0)
            {
                //for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
                //{
                    //extract the TextBox values
                    //CheckBox box0 = (CheckBox)GridView1.Rows[rowIndex].Cells[1].FindControl("CheckBox1");
                    //DropDownList box1 = (DropDownList)GridView1.Rows[rowIndex].Cells[1].FindControl("DropDownList2");
                    //TextBox box2 = (TextBox)GridView1.Rows[rowIndex].Cells[2].FindControl("TextBox2");
                    //TextBox box3 = (TextBox)GridView1.Rows[rowIndex].Cells[3].FindControl("TextBox3");
                    //Label box4 = (Label)GridView1.Rows[rowIndex].Cells[3].FindControl("lblsl");
                    amt = Convert.ToDouble(((TextBox)GridView1.Rows[rowIndex].FindControl("TextBox2")).Text);
                    drCurrentRow = dtCurrentTable.NewRow();
                    //drCurrentRow["RowNumber"] = i + 1;
                    
                    //dtCurrentTable.Rows[i - 1]["Column0"] = box0.Text;
                    //dtCurrentTable.Rows[i - 1]["ItemName"] = box1.Text;
                    //dtCurrentTable.Rows[i - 1]["Use_"] = box2.Text;
                    //dtCurrentTable.Rows[i - 1]["Wastage_"] = box3.Text;
                    //dtCurrentTable.Rows[i - 1]["RecItemSL"] = box4.Text;

                    //rowIndex++;
                //}
                //drCurrentRow = dtCurrentTable.NewRow();
                dtCurrentTable.Rows.Add(drCurrentRow);
                dtCurrentTable.Rows[rowcoun]["Use_"] = amt.ToString();
                ViewState["CurrentTable"] = dtCurrentTable;

                GridView1.DataSource = dtCurrentTable;
                GridView1.DataBind();

            }
        }
        else
        {

        }

    }
    private void AddNewRowToGrid()
    {
        int rowIndex = 0;

        if (ViewState["CurrentTable"] != null)
        {
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
            DataRow drCurrentRow = null;
            if (dtCurrentTable.Rows.Count > 0)
            {
                for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
                {
                    //extract the TextBox values
                    CheckBox box0 = (CheckBox)GridView1.Rows[rowIndex].Cells[1].FindControl("CheckBox1");
                    DropDownList box1 = (DropDownList)GridView1.Rows[rowIndex].Cells[1].FindControl("DropDownList2");
                    TextBox box2 = (TextBox)GridView1.Rows[rowIndex].Cells[2].FindControl("TextBox2");
                    TextBox box3 = (TextBox)GridView1.Rows[rowIndex].Cells[3].FindControl("TextBox3");
                    Label box4 = (Label)GridView1.Rows[rowIndex].Cells[3].FindControl("lblsl");

                    drCurrentRow = dtCurrentTable.NewRow();
                    //drCurrentRow["RowNumber"] = i + 1;

                    //dtCurrentTable.Rows[i - 1]["Column0"] = box0.Text;
                    //dtCurrentTable.Rows[i - 1]["ItemName"] = box1.Text;
                    //dtCurrentTable.Rows[i - 1]["Use_"] = box2.Text;
                    //dtCurrentTable.Rows[i - 1]["Wastage_"] = box3.Text;
                    //dtCurrentTable.Rows[i - 1]["RecItemSL"] = box4.Text;

                    //rowIndex++;
                }

                dtCurrentTable.Rows.Add(drCurrentRow);
                ViewState["CurrentTable"] = dtCurrentTable;

                GridView1.DataSource = dtCurrentTable;
                GridView1.DataBind();

            }
        }
        else
        {

        }

        //Set Previous Data on Postbacks
        //SetPreviousData();
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        // full outer join
        var studentsWithoutTeachers =
    from s in db.ImportInfoTabs
    join o in db.ImportItemTabs on s.BillEntryNo equals o.BillEntryNo into g
    from o in g.DefaultIfEmpty()
    //where st == null
    select new { s.BillEntryNo, o.AfterUseQty };
        GridView2.DataSource = studentsWithoutTeachers;
        GridView2.DataBind();

     
        //var stcarton = from o in db.ItemInfos
        //                    join s in db.RecipeItemTabs on o.ItemName equals s.ItemName
        //                    join ex in db.ExInvItemTabs on s.RecipeSL equals ex.RecipeSL
        //                    where ex.InvoiceNo == "MITALI/1888 MILLS/002(01)CHOICE HOTEL"
        //                    orderby s.ItemType descending
        //                    select new { s.ItemType };

        //GridView2.DataSource = stcarton.Distinct();//for getting all type.
        //GridView2.DataBind();



        //var st = from s in db.CalculationBasedOn_Recipes
        //         where s.InvoiceNo == "MITALI/INTERLIN/004(01)" && s.FactID == Convert.ToInt32((string)Session["factid"])
        //         orderby s.ItemType descending //&& s.ItemType != "ACCESSORIES"
        //         select new { s.ItemType, s.ItemName, s.UsePercent, s.UsedQty, s.WastagePercent, s.WastageQty, s.TotalUPQty, s.TakenQty, OpeningQty = s.AfterUseQty, OpeningVal = s.TotalCloseValue, ClosingQty = s.AfterUseQty - s.TotalUPQty, ClosingVal = (s.AfterUseQty - s.TotalUPQty) * (s.TotalCloseValue / s.AfterUseQty), s.expmetSL, Status = "" };

        //GridView2.DataSource = st;
        //GridView2.DataBind();

        //int b=10;
        //if (b == 10)
        //{
        //    b=b+2;
        //}
        //else if (b == 12)
        //{
        //    b = b - 12;
        //}
        //var st = from itm in db.ItemInfos
        //         join o in db.ImportItemTabs
        //             on itm.ItemName equals o.ItemName into temp
        //         from ss in temp.DefaultIfEmpty()
        //         where ss.AfterUseQty > 0 && ss.FactID == Convert.ToInt32((string)Session["factid"])
        //         group ss by new { itm.ItemType, itm.ItemName } into g
        //         select new { g.Key.ItemType, g.Key.ItemName, Quantity = g.Sum(x => (x.AfterUseQty)), Total = g.Sum(x => (x.Total)) };
        //var st = from s in db.CalculationBasedOn_Recipes select s;
        //GridView2.DataSource = studentsWithoutTeachers;
        //GridView2.DataBind();
        //LoadTakenQty();
    }
    //void LoadTakenQty()//Load data in gridview including taken quantity.
    //{
    //    var stconsumptionexist = from s in db.ExInvItemTabs
    //                             join o in db.ExpMeterialUsedTabs on s.RecipeinvSL equals o.RecipeinvSL
    //                             join r in db.ExpMetConsumptionTabs on o.expmetSL equals r.expmetSL
                                
    //                             select s.InvoiceNo;
    //    if (stconsumptionexist.Count() > 0)
    //    {
    //        DataTable dt = new DataTable();
    //        DataRow dr = null;
    //        ////dt.Columns.Add(new DataColumn("Column0", typeof(string)));
    //        dt.Columns.Add(new DataColumn("ItemName", typeof(string)));
    //        dt.Columns.Add(new DataColumn("UsePercent", typeof(string)));
    //        dt.Columns.Add(new DataColumn("UseQty", typeof(string)));
    //        dt.Columns.Add(new DataColumn("WastagePercent", typeof(string)));
    //        dt.Columns.Add(new DataColumn("WastageQty", typeof(string)));
    //        dt.Columns.Add(new DataColumn("TotalUPQty", typeof(string)));
    //        dt.Columns.Add(new DataColumn("TakenQty", typeof(string)));
    //        dt.Columns.Add(new DataColumn("OpeningQty", typeof(string)));
    //        dt.Columns.Add(new DataColumn("OpeningVal", typeof(string)));
    //        dt.Columns.Add(new DataColumn("ClosingQty", typeof(string)));
    //        dt.Columns.Add(new DataColumn("ClosingVal", typeof(string)));
    //        dt.Columns.Add(new DataColumn("expmetSL", typeof(string)));
    //        dt.Columns.Add(new DataColumn("Status", typeof(string)));
    //        var st = from s in db.CalculationBasedOn_Recipes
    //                 where s.InvoiceNo == "MTL/SIMBA-NZ/004(01)"
    //                 orderby s.ItemType descending //&& s.ItemType != "ACCESSORIES"
    //                 select new { s.ItemType, s.ItemName, s.UsePercent, s.UsedQty, s.WastagePercent, s.WastageQty, s.TotalUPQty, s.TakenQty, OpeningQty = s.AfterUseQty, OpeningVal = s.TotalCloseValue, ClosingQty = s.AfterUseQty - s.TotalUPQty, ClosingVal = (s.AfterUseQty - s.TotalUPQty) * s.Price, s.expmetSL, Status = "Add" };
    //        dt.Clear();
    //        foreach (var item in st)
    //        {
    //            dr = dt.NewRow();
    //            dr["ItemName"] = item.ItemName;
    //            dr["UsePercent"] = item.UsePercent;
    //            dr["UseQty"] = item.UsedQty;
    //            dr["WastagePercent"] = item.WastagePercent;
    //            dr["WastageQty"] = item.WastageQty;
    //            dr["TotalUPQty"] = item.TotalUPQty;
    //            dr["TakenQty"] = item.TakenQty;
    //            dr["OpeningQty"] = item.OpeningQty;
    //            dr["OpeningVal"] = item.OpeningVal;
    //            dr["ClosingQty"] = item.ClosingQty;
    //            dr["ClosingVal"] = item.ClosingVal;
    //            dr["expmetSL"] = item.expmetSL;
    //            dr["Status"] = item.Status;
    //            dt.Rows.Add(dr);
    //        }

    //        ViewState["CurrentTable"] = dt;
    //        GridView2.DataSource = dt;
    //        GridView2.DataBind();
    //    }
    //    else if (stconsumptionexist.Count() < 1)
    //    {
    //        DataTable dt = new DataTable();
    //        DataRow dr = null;
    //        ////dt.Columns.Add(new DataColumn("Column0", typeof(string)));
    //        dt.Columns.Add(new DataColumn("ItemName", typeof(string)));
    //        dt.Columns.Add(new DataColumn("UsePercent", typeof(string)));
    //        dt.Columns.Add(new DataColumn("UseQty", typeof(string)));
    //        dt.Columns.Add(new DataColumn("WastagePercent", typeof(string)));
    //        dt.Columns.Add(new DataColumn("WastageQty", typeof(string)));
    //        dt.Columns.Add(new DataColumn("TotalUPQty", typeof(string)));
    //        dt.Columns.Add(new DataColumn("TakenQty", typeof(string)));
    //        dt.Columns.Add(new DataColumn("OpeningQty", typeof(string)));
    //        dt.Columns.Add(new DataColumn("OpeningVal", typeof(string)));
    //        dt.Columns.Add(new DataColumn("ClosingQty", typeof(string)));
    //        dt.Columns.Add(new DataColumn("ClosingVal", typeof(string)));
    //        dt.Columns.Add(new DataColumn("expmetSL", typeof(string)));
    //        dt.Columns.Add(new DataColumn("Status", typeof(string)));
    //        var st = from s in db.CalculationBasedOn_Recipes
    //                 where s.InvoiceNo == "MTL/SIMBA-NZ/004(01)"
    //                 orderby s.ItemType descending //&& s.ItemType != "ACCESSORIES"
    //                 select new { s.ItemType, s.ItemName, s.UsePercent, s.UsedQty, s.WastagePercent, s.WastageQty, s.TotalUPQty, s.TakenQty, OpeningQty = s.AfterUseQty, OpeningVal = s.TotalCloseValue, ClosingQty = s.AfterUseQty - s.TotalUPQty, ClosingVal = (s.AfterUseQty - s.TotalUPQty) * s.Price, s.expmetSL, Status = "" };
    //        dt.Clear();
    //        foreach (var item in st)
    //        {
    //            dr = dt.NewRow();
    //            dr["ItemName"] = item.ItemName;
    //            dr["UsePercent"] = item.UsePercent;
    //            dr["UseQty"] = item.UsedQty;
    //            dr["WastagePercent"] = item.WastagePercent;
    //            dr["WastageQty"] = item.WastageQty;
    //            dr["TotalUPQty"] = item.TotalUPQty;
    //            dr["TakenQty"] = item.TakenQty;
    //            dr["OpeningQty"] = item.OpeningQty;
    //            dr["OpeningVal"] = item.OpeningVal;
    //            dr["ClosingQty"] = item.ClosingQty;
    //            dr["ClosingVal"] = item.ClosingVal;
    //            dr["expmetSL"] = item.expmetSL;
    //            dr["Status"] = item.Status;
    //            dt.Rows.Add(dr);
    //        }
    //        ViewState["CurrentTable"] = dt;
    //        GridView2.DataSource = dt;
    //        GridView2.DataBind();
    //    }
    //}
    public override void VerifyRenderingInServerForm(Control control)
    {
        //required to avoid the run time error "  
        //Control 'GridView1' of type 'Grid View' must be placed inside a form tag with runat=server."  
    } 
    protected void LinkButton2_Click(object sender, EventArgs e)
    {
        Response.Clear();
        Response.Buffer = true;
        Response.ContentType = "application/ms-excel";
        Response.AddHeader("content-disposition", string.Format("attachment;filename={0}.xls", "selectedrows"));
        Response.Charset = "";
        System.IO.StringWriter stringwriter = new StringWriter();
        HtmlTextWriter htmlwriter = new HtmlTextWriter(stringwriter);
        GridView2.RenderControl(htmlwriter);
        Response.Write(stringwriter.ToString());
        Response.End();
    }
    ReportDocument crystalReport = new ReportDocument();
    protected void Button3_Click(object sender, EventArgs e)
    {
        SqlConnection conn = new SqlConnection();
        conn.ConnectionString = ConfigurationManager.ConnectionStrings["BondDBConnectionString"].ToString();

        conn.Open();
        crystalReport.Load(Server.MapPath("~/Report/consumptionCertificateTest.rpt"));
        //Load crystal report made in design view
        //Set DataBase Login Info
        //crystalReport.SetDatabaseLogon
        //    ("amitjain", "password", @"AMITJAIN\SQL", "Northwind");
        //Provide parameter values

        //                string sqlstring = "SELECT DISTINCT  TOP (100) PERCENT dbo.ExpInvoiceTab.InvNo, dbo.ExpInvoiceTab.InvDate, dbo.ExpInvoiceTab.LC_DocNo, dbo.ExpInvoiceTab.LC_DocDate, dbo.ExpInvoiceTab.LC_DocType, dbo.ExpInvoiceTab.Buyer,  dbo.ExpInvoiceTab.EPNo, dbo.ExpInvoiceTab.EPDate, dbo.ExpInvoiceTab.ShipBillNO, dbo.ExpInvoiceTab.ShipBillDate, dbo.ExpInvoiceTab.FactID, dbo.ExInvItemTab.Total_PCS, dbo.ExInvItemTab.TotalQty, dbo.ExInvItemTab.Rate, dbo.ExInvItemTab.Amount, dbo.ExInvItemTab.TotalCarton,  dbo.ExpMeterialUsedTab.UsePercent, dbo.ExpMeterialUsedTab.UsedQty, dbo.ExpMeterialUsedTab.WastagePercent, dbo.ExpMeterialUsedTab.WastageQty,  dbo.ExpMeterialUsedTab.TotalUPQty, dbo.ExpMeterialUsedTab.TakenQty, dbo.ImportItemTab.ItemName, dbo.ImportItemTab.Quantity, dbo.ImportItemTab.AfterUseQty, dbo.ImportItemTab.Unit, dbo.ImportItemTab.Price, dbo.ImportItemTab.Total, dbo.ExpMetConsumptionTab.OpeningQty, dbo.ExpMetConsumptionTab.OpeningValue, dbo.ExpMetConsumptionTab.ClosingQty, dbo.ExpMetConsumptionTab.ClosingVal, dbo.ImportInfoTab.BillEntryDate, dbo.ItemInfo.ItemType, dbo.ExpMetConsumptionTab.UseConsumQty, dbo.ExpMetConsumptionTab.UseConsumQty * dbo.ImportItemTab.Price AS TakenValue,  dbo.ExInvItemTab.CartonType, dbo.ExpInvoiceTab.DocSL, dbo.ImportInfoTab.FileNo,dbo.ImportInfoTab.BillEntryNo, dbo.ImportInfoTab.BondNo"+
        //"FROM  dbo.ExpInvoiceTab INNER JOIN dbo.ExInvItemTab ON dbo.ExpInvoiceTab.InvNo = dbo.ExInvItemTab.InvoiceNo INNER JOIN dbo.ExpMeterialUsedTab ON dbo.ExInvItemTab.RecipeinvSL = dbo.ExpMeterialUsedTab.RecipeinvSL INNER JOIN dbo.ExpMetConsumptionTab ON dbo.ExpMeterialUsedTab.expmetSL = dbo.ExpMetConsumptionTab.expmetSL INNER JOIN dbo.ImportItemTab ON dbo.ExpMetConsumptionTab.ImpItemSL = dbo.ImportItemTab.ImpItemSL INNER JOIN dbo.ImportInfoTab ON dbo.ImportItemTab.BillEntryNo = dbo.ImportInfoTab.BillEntryNo INNER JOIN dbo.ItemInfo ON dbo.ImportItemTab.ItemName = dbo.ItemInfo.ItemName INNER JOIN dbo.FactoryInfoTab ON dbo.ExpInvoiceTab.FactID = dbo.FactoryInfoTab.FactSL ORDER BY dbo.ExpInvoiceTab.DocSL";
        string sqlstring = "select * from Consumption_Certificate_View where InvNo='" + TextBox4.Text + "'";
        SqlCommand comm = new SqlCommand(sqlstring, conn);
        DataSet ds = new DataSet();
        SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);
        adapter.Fill(ds, "Consumption_Certificate_View");
        DataTable dt = ds.Tables["Consumption_Certificate_View"];
        crystalReport.SetDataSource(dt);
        //crystalReport.SetParameterValue("WONo", id);
        CrystalReportViewer1.ReportSource = crystalReport;
        CrystalReportViewer1.DataBind();
    }
}