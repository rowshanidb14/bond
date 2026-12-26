using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Drawing;
using System.Data.SqlClient;
using System.Configuration;

public partial class Authorise_ExportForm : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if ((string)Session["id"] != null)
            {
                var stas = from s in db.UserPermissionTabs where s.UserName == (string)Session["id"] && s.AspxName == "Export" select s;
                if (stas.Count() > 0)
                {
                    var st = (from s in db.UserPermissionTabs where s.UserName == (string)Session["id"] && s.AspxName == "Export" select s).First();
                    if (st.Insert == true)
                    {
                        Button1.Enabled = true;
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

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static List<string> Searchinv(string prefixText, int count)
    {
        DateTime d = DateTime.Now.Date;
        count = Convert.ToInt32(HttpContext.Current.Session["factid"]);
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BondDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "select top 15 InvNo from ExpInvoiceTab where " +
                "DATEADD(day,15,InsertDate) >= '" + d + "'and FactID = '" + count + "' AND InvNo like '%' + @SearchText + '%'";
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
                        customers.Add(sdr["InvNo"].ToString());
                    }
                }
                conn.Close();
                return customers;
            }
        }
    }

    protected void chkSelectAll_CheckedChanged(object sender, EventArgs e)
    {
        bool a = ((CheckBox)GridView1.HeaderRow.FindControl("chkSelectAll")).Checked;
        for (int i = 0; i <= GridView1.Rows.Count - 1; i++)
        {
            if (a == true)
            {
                ((CheckBox)GridView1.Rows[i].FindControl("chb1")).Checked = true;
            }
            else if (a == false)
            {
                ((CheckBox)GridView1.Rows[i].FindControl("chb1")).Checked = false;
            }
        }
    }
    BondSoftDataContext db = new BondSoftDataContext();
    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            var stexist = from s in db.ExpInvoiceTabs where s.InvNo == txtinvno.Text && s.InvDate.Value.Year == DateTime.Now.Year select s.invsl;
            if (stexist.Count() > 0)
            {
                var st = (from s in db.ExpInvoiceTabs where s.InvNo == txtinvno.Text && s.InvDate.Value.Year == DateTime.Now.Year select s).First();
                lblinvsl.Text = st.invsl.ToString();
                LoadTakenQty();
                LoadGridView3();
                //LoadSelectedItemInDropDown();
            }
            else
            {
                lblinvsl.Text = "";
                GridView1.DataSource = "";
                GridView1.DataBind();
                GridView3.DataSource = "";
                GridView3.DataBind();
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('" + ex.Message + "');", true);
        }
    }

    void LoadGridView3()
    {
        var stconsumptin = from s in db.ExpInvoiceTabs join p in db.ExInvItemTabs on s.invsl equals p.invsl
                           join o in db.ExpMeterialUsedTabs on p.RecipeinvSL equals o.RecipeinvSL
                           join r in db.ExpMetConsumptionTabs on o.expmetSL equals r.expmetSL
                           join im in db.ImportItemTabs on r.ImpItemSL equals im.ImpItemSL
                           join imp in db.ImportInfoTabs on im.DocNo equals imp.DocNo
                           where s.InvNo == txtinvno.Text && s.InvDate.Value.Year== DateTime.Now.Year
                           orderby r.SLNO ascending
                           select new { s.InvNo, imp.BillEntryNo, r.ItemName, r.OpeningQty, r.OpeningValue, WastageP = o.WastagePercent, o.TotalUPQty, r.UseConsumQty, r.ClosingQty, r.ClosingVal };
        GridView3.DataSource = stconsumptin.Distinct();
        GridView3.DataBind();
    }
    protected void LinkBtnStatus_Click(object sender, EventArgs e)
    {
        if ((string)Session["id"] != null)
        {
            int rowIndex = ((GridViewRow)((sender as Control)).NamingContainer).RowIndex; double closingvalTemp = 0;
            if (((LinkButton)GridView1.Rows[rowIndex].FindControl("LinkBtnStatus")).Text == "Add")
            {
                lblinvno.Text = txtinvno.Text;
                //To load data in dropdown in modal popup extender...
                SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BondDBConnectionString"].ToString());
                con.Open();
                var st = (from s in db.CalculationBasedOn_Recipes where s.invsl == int.Parse(lblinvsl.Text) && s.ItemName == ((Label)GridView1.Rows[rowIndex].FindControl("lbliname")).Text select s).First();
                string type = st.ItemType;
                SqlCommand cmd = new SqlCommand("SELECT s.ItemName+'~~'+Convert(varchar(20), s.AfterUseQty) as descrip, s.ItemSL, s.ItemName FROM Stock_Info_Sum_View s where s.ReadOutStatus = 'true' and s.AfterUseQty > 0 and s.ItemType = '" + type + "'AND s.FactID = '" + Convert.ToInt32((string)Session["factid"]) + "' order by s.ItemName ASC", con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt1 = new DataTable();
                da.Fill(dt1);
                if (dt1.Rows.Count > 0)
                {
                    DropDownList2.DataSource = dt1;
                    DropDownList2.DataTextField = "descrip";
                    DropDownList2.DataValueField = "ItemSL";
                    DropDownList2.DataBind();
                }
                con.Close();
                double totqty = double.Parse(GridView1.Rows[rowIndex].Cells[6].Text), openingqty = double.Parse(GridView1.Rows[rowIndex].Cells[8].Text), tookqty = double.Parse(GridView1.Rows[rowIndex].Cells[7].Text);
                if (totqty <= openingqty)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('there is suficient opening quantity. No need to increase in the selected item.....');", true);
                }
                else if (totqty == tookqty)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Already taken this quantity. No need to increase in the selected item.....');", true);
                }
                else if (totqty > openingqty)
                {
                    //if (openingqty > 0)
                    //{
                    //    var stmetupdate = (from s in db.ExpMeterialUsedTabs where s.expmetSL == int.Parse(GridView1.Rows[rowIndex].Cells[12].Text) select s).First();
                    //    if (totqty > stmetupdate.TakenQty)
                    //    {

                    //        var qtyitemAsBond = from s in db.ImportItemTabs
                    //                            where s.ItemName == ((Label)GridView1.Rows[rowIndex].FindControl("lbliname")).Text && s.AfterUseQty > 0
                    //                            orderby s.ImpItemSL ascending
                    //                            select new { s.BillEntryNo, s.ImpItemSL, s.AfterUseQty, openingvalue = s.AfterUseQty * s.Price, s.Price };
                    //        GridView griditemqty = new GridView();
                    //        griditemqty.DataSource = qtyitemAsBond;
                    //        griditemqty.DataBind();
                    //        double openqty = 0, openval = 0, closeqty = 0, closeval = 0, price = 0; int impitemsl = 0;
                    //        for (int j = 0; j < griditemqty.Rows.Count; j++)
                    //        {
                    //            impitemsl = Convert.ToInt32(griditemqty.Rows[j].Cells[1].Text);
                    //            openqty = Convert.ToDouble(griditemqty.Rows[j].Cells[2].Text);
                    //            openval = Convert.ToDouble(griditemqty.Rows[j].Cells[3].Text);
                    //            price = Convert.ToDouble(griditemqty.Rows[j].Cells[4].Text);
                    //            closeqty = openqty - totqty; if (closeqty < 0) closeqty = 0; closeval = closeqty * price;
                    //            var stinsertconsumption = new ExpMetConsumptionTab
                    //            {
                    //                expmetSL = int.Parse(GridView1.Rows[rowIndex].Cells[12].Text),
                    //                ImpItemSL = impitemsl,
                    //                ItemName = ((Label)GridView1.Rows[rowIndex].FindControl("lbliname")).Text,
                    //                OpeningQty = openqty,
                    //                OpeningValue = openval,
                    //                ClosingQty = closeqty,
                    //                ClosingVal = closeval,
                    //            };
                    //            db.ExpMetConsumptionTabs.InsertOnSubmit(stinsertconsumption);
                    //            var stafterueupdate = (from s in db.ImportItemTabs where s.ImpItemSL == impitemsl select s).First();
                    //            stafterueupdate.AfterUseQty = closeqty;
                    //            stmetupdate.TakenQty = stmetupdate.TakenQty + openqty;
                    //            db.SubmitChanges();
                    //            closingvalTemp = closingvalTemp + closeval;
                    //            //((LinkButton)GridView1.Rows[i].FindControl("LinkBtnStatus")).Text = "Success";
                    //        }
                    //    }
                    //    else if (totqty <= stmetupdate.TakenQty.Value)
                    //    {
                    //        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Already took the necessery quantity.....');", true);
                    //    }
                    //    //var stmetupdate = (from s in db.ExpMeterialUsedTabs where s.expmetSL == int.Parse(GridView1.Rows[rowIndex].Cells[12].Text) select s).First();
                    //    //var stitem = (from s in db.ImportItemTabs where s.ItemName == ((Label)GridView1.Rows[rowIndex].FindControl("lbliname")).Text select s).First();
                    //    //stitem.ItemQty = 0;
                    //    //stmetupdate.TakenQty = openingqty;
                    //    //var stinsert = new ExpMetConsumptionTab
                    //    //{// for taking the existing quantity in the consumption table.
                    //    //    ItemName = ((Label)GridView1.Rows[rowIndex].FindControl("lbliname")).Text,
                    //    //    expmetSL = int.Parse(GridView1.Rows[rowIndex].Cells[12].Text),
                    //    //    OpeningQty = double.Parse(GridView1.Rows[rowIndex].Cells[8].Text),
                    //    //    OpeningValue = double.Parse(GridView1.Rows[rowIndex].Cells[9].Text),
                    //    //    ClosingQty = 0,
                    //    //    ClosingVal = 0,
                    //    //};
                    //    //db.ExpMetConsumptionTabs.InsertOnSubmit(stinsert);
                    //    //db.SubmitChanges();
                    //}

                    //DropDownList2.SelectedValue = st.ItemName;
                    lblselecteditem.Text = st.ItemName;
                    Label1.Text = st.ItemType;
                    lblopenqty.Text = st.AfterUseQty.ToString();
                    lblopenvalue.Text = st.TotalCloseValue.ToString();
                    lbltotqty.Text = st.TotalUPQty.ToString();
                    lbltakenqty.Text = st.TakenQty.ToString();
                    double necqty = st.TotalUPQty.Value - st.TakenQty;
                    lblnecesseryqty.Text = necqty.ToString();
                    double closinqty = st.AfterUseQty - st.TakenQty;
                    if (closinqty < 1) closinqty = 0;
                    lblcloseqty.Text = closinqty.ToString();
                    //double pric = st.Price.Value;
                    //double closingval = pric * closinqty;
                    lblclosevalue.Text = closingvalTemp.ToString();
                    Label9.Text = st.expmetSL.ToString();


                    ModalPopupExtender1.Show();
                }
            }
        }
        else
        {
            Response.Redirect("Login_Form.aspx");
        }
    }
    int select;
    protected void Button2_Click(object sender, EventArgs e)
    {
        try
        {
            if ((string)Session["id"] != null)
            {
                if (txtinvno.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Load Invoice NO by writing INV NO and lick Find');", true);
                }
                else
                {
                    string invno = "", itemname = ""; int sl = 0; double usep = 0, useqty = 0, wastagep = 0, wastageqty = 0, totalqty = 0, takenqty = 0, openingqty = 0, openingval, closingQty = 0, closingval;
                    for (int i = 0; i <= GridView1.Rows.Count - 1; i++)
                    {
                        GridViewRow row = GridView1.Rows[i];
                        CheckBox Chbox = (CheckBox)row.FindControl("chb1");
                        if (Chbox.Checked == true)
                        {
                            select++; //This is for find selected checkbox.
                        }
                    }
                    // if u load this grid by page_load its show this messsage and its one kinds of error dont do ot in page_load.
                    if (select == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('select checkbox for insert)');", true);
                        return;
                    }

                    for (int i = 0; i <= GridView1.Rows.Count - 1; i++)
                    {
                        GridViewRow row = GridView1.Rows[i];
                        CheckBox Chbox = (CheckBox)row.FindControl("chb1");
                        if (Chbox.Checked == true)
                        {
                            //this is for read grdview.
                            invno = txtinvno.Text;
                            itemname = ((Label)GridView1.Rows[i].FindControl("lbliname")).Text;
                            usep = double.Parse(GridView1.Rows[i].Cells[2].Text);
                            useqty = double.Parse(GridView1.Rows[i].Cells[3].Text);
                            wastagep = double.Parse(GridView1.Rows[i].Cells[4].Text);
                            wastageqty = double.Parse(GridView1.Rows[i].Cells[5].Text);
                            takenqty = double.Parse(GridView1.Rows[i].Cells[7].Text);
                            openingqty = double.Parse(GridView1.Rows[i].Cells[8].Text);
                            sl = int.Parse(GridView1.Rows[i].Cells[12].Text);
                            totalqty = useqty + wastageqty;

                            if (totalqty == takenqty)
                            {
                                ((LinkButton)GridView1.Rows[i].FindControl("LinkBtnStatus")).Text = "Failed";
                            }
                            else
                            {
                                if (openingqty > 0)
                                {
                                    var stmetupdate = (from s in db.ExpMeterialUsedTabs where s.expmetSL == sl select s).First();// for getting the taken qty from material used table

                                    var qtyitemAsBond = from c in db.ItemInfos join lc in db.LCItem_Tabs on c.ItemSL equals lc.ItemSL
                                                        join s in db.ImportItemTabs  on lc.LCItemSL equals s.LCItemSL
                                                        join o in db.ImportInfoTabs on s.DocNo equals o.DocNo
                                                        where o.ReadOutStatus==true && c.ItemName == itemname && s.AfterUseQty > 0 && s.FactID == Convert.ToInt32((string)Session["factid"])
                                                        orderby s.ImpItemSL ascending
                                                        select new { s.BillEntryNo, s.ImpItemSL, s.AfterUseQty, openingvalue = s.AfterUseQty * s.Price, s.Price };
                                    GridView griditemqty = new GridView();
                                    griditemqty.DataSource = qtyitemAsBond;
                                    griditemqty.DataBind();
                                    double openqty = 0, openval = 0, closeqty = 0, closeval = 0, price = 0, useconsumqty = 0; int impitemsl = 0;
                                    for (int j = 0; j < griditemqty.Rows.Count; j++)
                                    {
                                        if (totalqty != 0)
                                        {
                                            if (totalqty != stmetupdate.TakenQty.Value)
                                            {
                                                impitemsl = Convert.ToInt32(griditemqty.Rows[j].Cells[1].Text);
                                                openqty = Convert.ToDouble(griditemqty.Rows[j].Cells[2].Text);
                                                openval = Convert.ToDouble(griditemqty.Rows[j].Cells[3].Text);
                                                price = Convert.ToDouble(griditemqty.Rows[j].Cells[4].Text);

                                                if (totalqty >= openqty)
                                                {
                                                    useconsumqty = openqty;//Consumption quantity based on item..
                                                    closeqty = 0; closeval = closeqty * price;
                                                    stmetupdate.TakenQty = stmetupdate.TakenQty + openqty;// this is update the taken qty.
                                                    totalqty = totalqty - openqty;

                                                    var st = new ExpMetConsumptionTab
                                                    {
                                                        expmetSL = sl,
                                                        ImpItemSL = impitemsl,
                                                        ItemName = itemname,
                                                        OpeningQty = openqty,
                                                        OpeningValue = openval,
                                                        UseConsumQty = useconsumqty,
                                                        ClosingQty = closeqty,
                                                        ClosingVal = closeval,
                                                    };
                                                    db.ExpMetConsumptionTabs.InsertOnSubmit(st);
                                                    var stafterueupdate = (from s in db.ImportItemTabs where s.ImpItemSL == impitemsl select s).First();
                                                    stafterueupdate.AfterUseQty = closeqty;// stafterueupdate.TotalCloseValue = closeval;Compuetd column
                                                    var stitemstockUpdate = (from s in db.ItemInfos where s.ItemName == itemname select s).First();
                                                    stitemstockUpdate.ItemQty = stitemstockUpdate.ItemQty - useconsumqty; //Update stock in item info
                                                    db.SubmitChanges();
                                                    ((LinkButton)GridView1.Rows[i].FindControl("LinkBtnStatus")).Text = "Success";
                                                }
                                                else if (totalqty < openqty)
                                                {
                                                    useconsumqty = totalqty;//Consumption quantity based on item..
                                                    closeqty = openqty - totalqty; closeval = closeqty * price;
                                                    stmetupdate.TakenQty = stmetupdate.TakenQty + totalqty;//this is update the taken qty.
                                                    totalqty = 0;

                                                    var st = new ExpMetConsumptionTab
                                                    {
                                                        expmetSL = sl,
                                                        ImpItemSL = impitemsl,
                                                        ItemName = itemname,
                                                        OpeningQty = openqty,
                                                        OpeningValue = openval,
                                                        UseConsumQty = useconsumqty,
                                                        ClosingQty = closeqty,
                                                        ClosingVal = closeval,
                                                    };
                                                    db.ExpMetConsumptionTabs.InsertOnSubmit(st);
                                                    var stafterueupdate = (from s in db.ImportItemTabs where s.ImpItemSL == impitemsl select s).First();
                                                    stafterueupdate.AfterUseQty = closeqty;// stafterueupdate.TotalCloseValue = closeval;Compuetd column
                                                    var stitemstockUpdate = (from s in db.ItemInfos where s.ItemName == itemname select s).First();
                                                    stitemstockUpdate.ItemQty = stitemstockUpdate.ItemQty - useconsumqty; //Update stock in item info
                                                    db.SubmitChanges();
                                                    ((LinkButton)GridView1.Rows[i].FindControl("LinkBtnStatus")).Text = "Success";
                                                }

                                            }
                                            else
                                            {
                                                ((LinkButton)GridView1.Rows[i].FindControl("LinkBtnStatus")).Text = "Over";
                                                break;
                                            }
                                        }
                                        else
                                        {
                                            ((LinkButton)GridView1.Rows[i].FindControl("LinkBtnStatus")).Text = "Over";
                                            break;
                                        }
                                        takenqty = stmetupdate.TakenQty.Value;
                                    }
                                }
                            }
                        }

                    }
                    LoadGridView3();
                }
            }
            else
            {
                Response.Redirect("Login_Form.aspx");
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Error :" + ex.Message.ToString() + "');", true);
        }
    }

    protected void btnClose_Click(object sender, EventArgs e)
    {
        DropDownList2.DataSource = "";
        DropDownList2.DataBind();
    }

    protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
    {
        //in this section after selecting the dropdown its calculate the items necessery quantity based on selected value.
        lblinvno.Text = txtinvno.Text;
        int itemsl = int.Parse(DropDownList2.SelectedValue);
        var stexist = from o in db.ImportInfoTabs join s in db.ImportItemTabs on o.DocNo equals s.DocNo join l in db.LCItem_Tabs on s.LCItemSL equals l.LCItemSL
                      where o.ReadOutStatus== true && l.ItemSL == itemsl && s.AfterUseQty > 0 && s.FactID == Convert.ToInt32((string)Session["factid"]) orderby s.ImpItemSL ascending select s.ItemName;
        if (stexist.Count() > 0)
        {
            /*var stsl = (from o in db.ImportInfoTabs
                        join s in db.ImportItemTabs on o.DocNo equals s.DocNo
                        join l in db.LCItem_Tabs on s.LCItemSL equals l.LCItemSL
                        where o.ReadOutStatus == true && l.ItemSL == itemsl && s.AfterUseQty > 0 && s.FactID == Convert.ToInt32((string)Session["factid"]) orderby s.ImpItemSL ascending select s).First();


            var st = db.ImportItemTabs.Where(d => d.AfterUseQty > 0 && d.ItemName == DropDownList2.SelectedValue && d.FactID == Convert.ToInt32((string)Session["factid"]));
            var opennqty = st.Sum(d => d.AfterUseQty);
            var openval = st.Sum(d => d.TotalCloseValue);


            var stbaserecepi = (from s in db.CalculationBasedOn_Recipes where s.invsl == int.Parse(lblinvsl.Text) && s.ItemName == lblselecteditem.Text select s).First();
            //DropDownList2.SelectedValue = st.ItemName;
            lblimpitemsl.Text = stsl.ImpItemSL.ToString();
            //Label1.Text = st.ItemType;
            double openqty = 0, openingval = 0, takenqty = 0, totqty = 0, necqty = 0, closinqty = 0, closingval = 0, dueqty = 0;
            //openqty = st.AfterUseQty.Value;
            lblopenqty.Text = opennqty.ToString();
            openqty = double.Parse(lblopenqty.Text);
            //openingval = st.AfterUseQty.Value * st.Price.Value;
            lblopenvalue.Text = openval.ToString();

            totqty = double.Parse(lbltotqty.Text);//It tooks from Link button;
            //lbltotqty.Text = totqty.ToString();
            takenqty = double.Parse(lbltakenqty.Text);// stbaserecepi.TakenQty;
            lbltakenqty.Text = stbaserecepi.TakenQty.ToString();
            necqty = totqty - takenqty;
            if (necqty >= openqty)
            {
                dueqty = totqty - (openqty + takenqty);
                closinqty = 0; closingval = 0;
            }
            else
            {
                dueqty = 0;
                closinqty = openqty - necqty; closingval = closinqty * stsl.Price.Value;
            }
            //lblnecesseryqty.Text = necqty.ToString();
            lblcloseqty.Text = closinqty.ToString();
            lblclosevalue.Text = closingval.ToString();
            lbldueqty.Text = dueqty.ToString();*/
            ModalPopupExtender1.Show();
        }
        else
        {
            ModalPopupExtender1.Show();
        }
    }
    void LoadTakenQty()//Load data in gridview including taken quantity.
    {
        var stconsumptionexist = from s in db.ExpInvoiceTabs join p in db.ExInvItemTabs on s.invsl equals p.invsl
                                 join o in db.ExpMeterialUsedTabs on p.RecipeinvSL equals o.RecipeinvSL
                                 join r in db.ExpMetConsumptionTabs on o.expmetSL equals r.expmetSL
                                 where s.InvNo == txtinvno.Text && s.InvDate.Value.Year== DateTime.Now.Year && o.FactID == Convert.ToInt32((string)Session["factid"])
                                 select s.InvNo;
        if (stconsumptionexist.Count() > 0)
        {
            DataTable dt = new DataTable();
            DataRow dr = null;
            ////dt.Columns.Add(new DataColumn("Column0", typeof(string)));
            dt.Columns.Add(new DataColumn("ItemName", typeof(string)));
            dt.Columns.Add(new DataColumn("UsePercent", typeof(string)));
            dt.Columns.Add(new DataColumn("UsedQty", typeof(string)));
            dt.Columns.Add(new DataColumn("WastagePercent", typeof(string)));
            dt.Columns.Add(new DataColumn("WastageQty", typeof(string)));
            dt.Columns.Add(new DataColumn("TotalUPQty", typeof(string)));
            dt.Columns.Add(new DataColumn("TakenQty", typeof(string)));
            dt.Columns.Add(new DataColumn("OpeningQty", typeof(string)));
            dt.Columns.Add(new DataColumn("OpeningVal", typeof(string)));
            dt.Columns.Add(new DataColumn("ClosingQty", typeof(string)));
            dt.Columns.Add(new DataColumn("ClosingVal", typeof(string)));
            dt.Columns.Add(new DataColumn("expmetSL", typeof(string)));
            dt.Columns.Add(new DataColumn("Status", typeof(string)));
            var st = from s in db.CalculationBasedOn_Recipes join o in db.ExpMetConsumptionTabs on s.expmetSL equals o.expmetSL
                     into temp from ss in temp.DefaultIfEmpty()
                     where s.invsl == int.Parse(lblinvsl.Text)
                    
                     group ss by new {s.ItemType, s.ItemName, s.UsePercent, s.UsedQty, s.WastagePercent, s.WastageQty, s.TotalUPQty, s.TakenQty, s.expmetSL, Status = ""}into g
                     orderby g.Key.ItemType descending //&& s.ItemType != "ACCESSORIES"
                     select new { g.Key.ItemType, g.Key.ItemName, g.Key.UsePercent, g.Key.UsedQty, g.Key.WastagePercent, g.Key.WastageQty, g.Key.TotalUPQty, g.Key.TakenQty, OpeningQty = g.Sum(x=>(x.OpeningQty)) , OpeningVal = g.Sum(x=>(x.OpeningValue)), ClosingQty =g.Sum(x=>(x.ClosingQty)) , ClosingVal =g.Sum(x=>(x.ClosingVal)) , g.Key.expmetSL, Status = "Add" };
            dt.Clear();
            foreach (var item in st)
            {
                dr = dt.NewRow();
                dr["ItemName"] = item.ItemName;
                dr["UsePercent"] = item.UsePercent;
                dr["UsedQty"] = item.UsedQty;
                dr["WastagePercent"] = item.WastagePercent;
                dr["WastageQty"] = item.WastageQty;
                dr["TotalUPQty"] = item.TotalUPQty;
                dr["TakenQty"] = item.TakenQty;
                dr["OpeningQty"] = item.OpeningQty;
                dr["OpeningVal"] = item.OpeningVal;
                dr["ClosingQty"] = item.ClosingQty;
                dr["ClosingVal"] = item.ClosingVal;
                dr["expmetSL"] = item.expmetSL;
                dr["Status"] = item.Status;
                dt.Rows.Add(dr);
            }

            ViewState["CurrentTable"] = dt;
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
        else if (stconsumptionexist.Count() < 1)// if not exported the invoice....
        {
            DataTable dt = new DataTable();
            ////dt.Columns.Add(new DataColumn("Column0", typeof(string)));
            dt.Columns.Add(new DataColumn("ItemName", typeof(string)));
            dt.Columns.Add(new DataColumn("UsePercent", typeof(string)));
            dt.Columns.Add(new DataColumn("UsedQty", typeof(string)));
            dt.Columns.Add(new DataColumn("WastagePercent", typeof(string)));
            dt.Columns.Add(new DataColumn("WastageQty", typeof(string)));
            dt.Columns.Add(new DataColumn("TotalUPQty", typeof(string)));
            dt.Columns.Add(new DataColumn("TakenQty", typeof(string)));
            dt.Columns.Add(new DataColumn("OpeningQty", typeof(string)));
            dt.Columns.Add(new DataColumn("OpeningVal", typeof(string)));
            dt.Columns.Add(new DataColumn("ClosingQty", typeof(string)));
            dt.Columns.Add(new DataColumn("ClosingVal", typeof(string)));
            dt.Columns.Add(new DataColumn("expmetSL", typeof(string)));
            dt.Columns.Add(new DataColumn("Status", typeof(string)));
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BondDBConnectionString"].ToString();
            string query = " select  s.ItemType, s.ItemName, s.UsePercent, s.UsedQty, s.WastagePercent, s.WastageQty, s.TotalUPQty, s.TakenQty, OpeningQty = s.AfterUseQty, OpeningVal = s.TotalCloseValue, ClosingQty = s.AfterUseQty - s.TotalUPQty,  ClosingVal = isnull(((s.AfterUseQty - s.TotalUPQty) * (s.TotalCloseValue / nullif(s.AfterUseQty,0))),0), s.expmetSL,Status='' from CalculationBasedOn_Recipe s where s.invsl ='" + int.Parse(lblinvsl.Text) + "' And s.FactID ='" + Convert.ToInt32((string)Session["factid"]) + "' Order by s.ItemType desc";

            //SqlCommand cmd = new SqlCommand(query, conn);
            conn.Open();

            // create data adapter
            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            // this will query your database and return the result to your datatable
            da.Fill(dt);
            conn.Close();
            da.Dispose();
            GridView1.DataSource = dt;
            GridView1.DataBind();

           /* DataTable dt = new DataTable();
            DataRow dr = null;
            ////dt.Columns.Add(new DataColumn("Column0", typeof(string)));
            dt.Columns.Add(new DataColumn("ItemName", typeof(string)));
            dt.Columns.Add(new DataColumn("UsePercent", typeof(string)));
            dt.Columns.Add(new DataColumn("UseQty", typeof(string)));
            dt.Columns.Add(new DataColumn("WastagePercent", typeof(string)));
            dt.Columns.Add(new DataColumn("WastageQty", typeof(string)));
            dt.Columns.Add(new DataColumn("TotalUPQty", typeof(string)));
            dt.Columns.Add(new DataColumn("TakenQty", typeof(string)));
            dt.Columns.Add(new DataColumn("OpeningQty", typeof(string)));
            dt.Columns.Add(new DataColumn("OpeningVal", typeof(string)));
            dt.Columns.Add(new DataColumn("ClosingQty", typeof(string)));
            dt.Columns.Add(new DataColumn("ClosingVal", typeof(string)));
            dt.Columns.Add(new DataColumn("expmetSL", typeof(string)));
            dt.Columns.Add(new DataColumn("Status", typeof(string)));
            var st = from s in db.CalculationBasedOn_Recipes
                     where s.InvoiceNo == txtinvno.Text && s.FactID == Convert.ToInt32((string)Session["factid"])
                     orderby s.ItemType descending //&& s.ItemType != "ACCESSORIES"
                     select new { s.ItemType, s.ItemName, s.UsePercent, s.UsedQty, s.WastagePercent, s.WastageQty, s.TotalUPQty, s.TakenQty, OpeningQty = s.AfterUseQty, OpeningVal = s.TotalCloseValue, ClosingQty = s.AfterUseQty - s.TotalUPQty, ClosingVal = ((s.AfterUseQty - s.TotalUPQty) * (s.TotalCloseValue / s.AfterUseQty)), s.expmetSL, Status = "" };
            dt.Clear(); //(s.AfterUseQty - s.TotalUPQty) * (s.TotalCloseValue / s.AfterUseQty)
            foreach (var item in st)
            {
                dr = dt.NewRow();
                dr["ItemName"] = item.ItemName;
                dr["UsePercent"] = item.UsePercent;
                dr["UseQty"] = item.UsedQty;
                dr["WastagePercent"] = item.WastagePercent;
                dr["WastageQty"] = item.WastageQty;
                dr["TotalUPQty"] = item.TotalUPQty;
                dr["TakenQty"] = item.TakenQty;
                dr["OpeningQty"] = item.OpeningQty;
                dr["OpeningVal"] = item.OpeningVal;
                dr["ClosingQty"] = item.ClosingQty;
                dr["ClosingVal"] = item.ClosingVal;
                dr["expmetSL"] = item.expmetSL;
                dr["Status"] = item.Status;
                dt.Rows.Add(dr);
            }
            ViewState["CurrentTable"] = dt;
            GridView1.DataSource = dt;
            GridView1.DataBind();*/
        }
    }

    protected void Button4_Click(object sender, EventArgs e)
    {
        //Consumption entry(Opening balance & closing balance)
        //double openqtylbl = double.Parse(lblopenqty.Text), openval = double.Parse(lblopenvalue.Text), neceqty = double.Parse(lblnecesseryqty.Text),closeqty = double.Parse(lblcloseqty.Text), closeval = double.Parse(lblclosevalue.Text);

        var stupdate = (from s in db.ExpMeterialUsedTabs where s.expmetSL == int.Parse(Label9.Text) select s).First();
        var qtyitemAsBond = from o in db.ImportInfoTabs join s in db.ImportItemTabs on o.DocNo equals s.DocNo join l in db.LCItem_Tabs on s.LCItemSL equals l.LCItemSL
                            where o.ReadOutStatus == true && l.ItemSL == int.Parse(DropDownList2.SelectedValue) && s.AfterUseQty > 0 && s.FactID == Convert.ToInt32((string)Session["factid"])
                            orderby s.ImpItemSL ascending
                            select new { s.BillEntryNo, s.ImpItemSL, s.AfterUseQty, openingvalue = s.AfterUseQty * s.Price, s.Price };
        GridView griditemqty = new GridView();
        griditemqty.DataSource = qtyitemAsBond;
        griditemqty.DataBind();
        double openqty = 0, openval = 0, closeqty = 0, closeval = 0, price = 0, useconsumqty = 0, neceseryqty = double.Parse(lblnecesseryqty.Text); int impitemsl = 0;
        for (int j = 0; j < griditemqty.Rows.Count; j++)
        {

            impitemsl = Convert.ToInt32(griditemqty.Rows[j].Cells[1].Text);
            openqty = Convert.ToDouble(griditemqty.Rows[j].Cells[2].Text);
            openval = Convert.ToDouble(griditemqty.Rows[j].Cells[3].Text);
            price = Convert.ToDouble(griditemqty.Rows[j].Cells[4].Text);
            var stexist = from s in db.ExpMetConsumptionTabs where s.expmetSL == int.Parse(Label9.Text) && s.ImpItemSL == impitemsl select s.expmetSL;
            if (stexist.Count() > 0)
            {
                lblerrormsg.Text = "Already exist.";
            }
            else
            {
                lblerrormsg.Text = "";
            if (neceseryqty >= openqty)
            {
                useconsumqty = openqty;//Consumption quantity based on item..
                closeqty = 0; closeval = closeqty * price;
                stupdate.TakenQty = stupdate.TakenQty + openqty;// this is update the taken qty.
                neceseryqty = neceseryqty - openqty;
                var st = new ExpMetConsumptionTab
                {
                    expmetSL = int.Parse(Label9.Text),
                    ImpItemSL = impitemsl,
                    ItemName = DropDownList2.SelectedValue,
                    OpeningQty = openqty,
                    OpeningValue = openval,
                    UseConsumQty = useconsumqty,
                    ClosingQty = closeqty,
                    ClosingVal = closeval,
                };
                db.ExpMetConsumptionTabs.InsertOnSubmit(st);
                var stafterueupdate = (from s in db.ImportItemTabs where s.ImpItemSL == impitemsl select s).First();
                stafterueupdate.AfterUseQty = closeqty;// stafterueupdate.TotalCloseValue = closeval;Compuetd column
                db.SubmitChanges();
            }
            else if (neceseryqty < openqty && neceseryqty > 0)
            {
                useconsumqty = neceseryqty;//Consumption quantity based on item..
                closeqty = openqty - neceseryqty; closeval = closeqty * price;
                stupdate.TakenQty = stupdate.TakenQty + neceseryqty;//this is update the taken qty.
                neceseryqty = 0;
                var st = new ExpMetConsumptionTab
                {
                    expmetSL = int.Parse(Label9.Text),
                    ImpItemSL = impitemsl,
                    ItemName = DropDownList2.SelectedValue,
                    OpeningQty = openqty,
                    OpeningValue = openval,
                    UseConsumQty = useconsumqty,
                    ClosingQty = closeqty,
                    ClosingVal = closeval,
                };
                db.ExpMetConsumptionTabs.InsertOnSubmit(st);
                var stafterueupdate = (from s in db.ImportItemTabs where s.ImpItemSL == impitemsl select s).First();
                stafterueupdate.AfterUseQty = closeqty;// stafterueupdate.TotalCloseValue = closeval;Compuetd column

                db.SubmitChanges();
            }
        }
        }
        ModalPopupExtender1.Hide();
    }
    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        for (int i = 0; i < GridView1.Rows.Count; i++)
        {
            if (Convert.ToDouble(GridView1.Rows[i].Cells[6].Text) == Convert.ToDouble(GridView1.Rows[i].Cells[7].Text))
            {
                GridView1.Rows[i].BackColor = Color.White;
            }
        }
    }
    protected void txtinvno_TextChanged(object sender, EventArgs e)
    {

    }
}