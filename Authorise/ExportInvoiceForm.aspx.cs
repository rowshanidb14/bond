using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;

public partial class Authorise_ExportInvoiceForm : System.Web.UI.Page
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
                        txtexporter.Text= (string)Session["factname"];
                        txtexportaddress.Text = (string)Session["factaddress"];
                        var st1 = from s in db.RecipeInfoTabs join o in db.RecipeItemTabs on s.RecipeSL equals o.RecipeSL where s.FactID == Convert.ToInt32((string)Session["factid"]) && s.RecipeStatus==true select s.RecipeName;
                        Droprecipename.DataSource = st1.Distinct();
                        Droprecipename.DataBind();
                        var stbuyer = from s in db.BuyerInfoTabs select s.BuyerName;
                        dropbuyer.DataSource = stbuyer;
                        dropbuyer.DataBind();
                        LoadRecepiSL();
                        Image1.Visible = false;
                        lblmsg.Visible = false;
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
                cmd.CommandText = "select top 15 InvNo from ExpInvoiceTab where  DATEADD(day,360,InvDate) >= '" + d + "' and DATEPART(yyyy,InvDate) = '" + d.Year + "' and  FactID = '" + count + "' AND InvNo like  '%' + @SearchText + '%'";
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

    protected void Button1_Click(object sender, EventArgs e)
    {
        try
        {
            if ((string)Session["id"] != null)
            {
                DateTime invdate = DateTime.Parse(txtinvdate.Text);
                var stinvexist = from s in db.ExpInvoiceTabs where s.InvNo == txtinvno.Text && s.InvDate.Value.Year == DateTime.Parse(txtinvdate.Text).Year && s.FactID == Convert.ToInt32((string)Session["factid"]) select s.InvNo;
                if (stinvexist.Count() > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Invoice No already exist. See below...');", true);
                }
                else
                {
                    var stexist = from s in db.ExpInvoiceTabs where s.FactID == Convert.ToInt32((string)Session["factid"]) && s.InvDate.Value.Year == invdate.Year select s.InvNo;
                    if (stexist.Count() > 0)
                    {
                        var stmax = (from s in db.ExpInvoiceTabs where s.FactID == Convert.ToInt32((string)Session["factid"]) && s.InvDate.Value.Year == invdate.Year select s.DocSL).Max() + 1;
                        if (txtdocdate.Text != "")
                        {
                            var st = new ExpInvoiceTab
                            {
                                InvNo = txtinvno.Text,
                                InvDate = DateTime.Parse(txtinvdate.Text),
                                //BLNo = txtblno.Text,
                                //BLDate = DateTime.Parse(txtbldate.Text),
                                LC_DocNo = txtdocno.Text,
                                LC_DocDate = DateTime.Parse(txtdocdate.Text),
                                LC_DocType = Dropdoctype.SelectedValue,
                                Exporter = txtexporter.Text,
                                ExAddress = txtexportaddress.Text,
                                Buyer = dropbuyer.SelectedValue,
                                BuyerAddress = txtbuyeraddress.Text,
                                FactID = Convert.ToInt32((string)Session["factid"]),
                                DocSL = stmax,
                                UserName = (string)Session["id"],
                                InsertDate = DateTime.Now.Date,
                            };
                            db.ExpInvoiceTabs.InsertOnSubmit(st);
                            db.SubmitChanges();
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Successfully Saved...');", true);
                            var stdocsl = (from s in db.ExpInvoiceTabs where s.InvNo == txtinvno.Text && s.InvDate.Value.Year == DateTime.Parse(txtinvdate.Text).Year select s).First();
                            lblinvsl.Text = stdocsl.invsl.ToString();
                        }
                        else if (txtdocdate.Text == "")
                        {
                            var st = new ExpInvoiceTab
                            {
                                InvNo = txtinvno.Text,
                                InvDate = DateTime.Parse(txtinvdate.Text),
                                //BLNo = txtblno.Text,
                                //BLDate = DateTime.Parse(txtbldate.Text),
                                LC_DocNo = txtdocno.Text,
                                //LC_DocDate = DateTime.Parse(txtdocdate.Text),
                                LC_DocType = Dropdoctype.SelectedValue,
                                Exporter = txtexporter.Text,
                                ExAddress = txtexportaddress.Text,
                                Buyer = dropbuyer.SelectedValue,
                                BuyerAddress = txtbuyeraddress.Text,
                                FactID = Convert.ToInt32((string)Session["factid"]),
                                DocSL = stmax,
                                UserName = (string)Session["id"],
                                InsertDate = DateTime.Now.Date,
                            };
                            db.ExpInvoiceTabs.InsertOnSubmit(st);
                            db.SubmitChanges();
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Successfully Saved...');", true);
                            var stdocsl = (from s in db.ExpInvoiceTabs where s.InvNo == txtinvno.Text && s.InvDate.Value.Year == DateTime.Parse(txtinvdate.Text).Year select s).First();
                            lblinvsl.Text = stdocsl.invsl.ToString();
                        }
                    }
                    else
                    {
                        if (txtdocdate.Text != "")
                        {
                            var st = new ExpInvoiceTab
                            {
                                InvNo = txtinvno.Text,
                                InvDate = DateTime.Parse(txtinvdate.Text),
                                //BLNo = txtblno.Text,
                                //BLDate = DateTime.Parse(txtbldate.Text),
                                LC_DocNo = txtdocno.Text,
                                LC_DocDate = DateTime.Parse(txtdocdate.Text),
                                LC_DocType = Dropdoctype.SelectedValue,
                                Exporter = txtexporter.Text,
                                ExAddress = txtexportaddress.Text,
                                Buyer = dropbuyer.SelectedValue,
                                BuyerAddress = txtbuyeraddress.Text,
                                FactID = Convert.ToInt32((string)Session["factid"]),
                                DocSL = 1,
                                UserName = (string)Session["id"],
                                InsertDate = DateTime.Now.Date,
                            };
                            db.ExpInvoiceTabs.InsertOnSubmit(st);
                            db.SubmitChanges();
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Successfully Saved...');", true);
                            var stdocsl = (from s in db.ExpInvoiceTabs where s.InvNo == txtinvno.Text && s.InvDate.Value.Year == DateTime.Parse(txtinvdate.Text).Year select s).First();
                            lblinvsl.Text = stdocsl.invsl.ToString();
                        }
                        else if (txtdocdate.Text == "")
                        {
                            var st = new ExpInvoiceTab
                            {
                                InvNo = txtinvno.Text,
                                InvDate = DateTime.Parse(txtinvdate.Text),
                                //BLNo = txtblno.Text,
                                //BLDate = DateTime.Parse(txtbldate.Text),
                                LC_DocNo = txtdocno.Text,
                                //LC_DocDate = DateTime.Parse(txtdocdate.Text),
                                LC_DocType = Dropdoctype.SelectedValue,
                                Exporter = txtexporter.Text,
                                ExAddress = txtexportaddress.Text,
                                Buyer = dropbuyer.SelectedValue,
                                BuyerAddress = txtbuyeraddress.Text,
                                FactID = Convert.ToInt32((string)Session["factid"]),
                                DocSL = 1,
                                UserName = (string)Session["id"],
                                InsertDate = DateTime.Now.Date,
                            };
                            db.ExpInvoiceTabs.InsertOnSubmit(st);
                            db.SubmitChanges();
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Successfully Saved...');", true);
                            var stdocsl = (from s in db.ExpInvoiceTabs where s.InvNo == txtinvno.Text && s.InvDate.Value.Year == DateTime.Parse(txtinvdate.Text).Year select s).First();
                            lblinvsl.Text = stdocsl.invsl.ToString();
                        }
                    }
                }
            }
            else
            {
                Response.Redirect("Login_Form.aspx");
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('CONTACT WITH DEVELOPER" + ex.Message.ToString() + "');", true);
        }
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        try
        {
            if ((string)Session["id"] != null)
            {
                int factid = Convert.ToInt32((string)Session["factid"]);
                int Invsl = int.Parse(lblinvsl.Text);
                var stitemexist = from s in db.ExInvItemTabs where s.invsl == Invsl select s.invsl;
                if (stitemexist.Count() > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Selected recipe already exist in this invoice...');", true);
                }
                else
                {
                    double carton = double.Parse(txttotlcarton.Text);
                    double quantity = double.Parse(txtqty.Text);
                    var st = new ExInvItemTab
                    {
                        //InvoiceNo = invno,
                        RecipeSL = int.Parse(Label4.Text),
                        Total_PCS = double.Parse(txtqtypcs.Text),
                        TotalQty = double.Parse(txtqty.Text),
                        Amount = double.Parse(txttotal.Text),
                        TotalCarton = double.Parse(txttotlcarton.Text),
                        CartonType = Dropcartontype.SelectedValue,
                        invsl = Invsl,
                    };
                    db.ExInvItemTabs.InsertOnSubmit(st);
                    db.SubmitChanges();
                    var stcartonexist = from o in db.ItemInfos
                                        join s in db.RecipeItemTabs on o.ItemSL equals s.ItemSL
                                        join ex in db.ExInvItemTabs on s.RecipeSL equals ex.RecipeSL
                                        where ex.invsl == Invsl
                                        orderby o.ItemType ascending
                                        select new { o.ItemType };

                    GridView gridType = new GridView();
                    gridType.DataSource = stcartonexist.Distinct();//for getting all type.
                    gridType.DataBind();
                    string ittyp = "";
                    for (int k = 0; k < gridType.Rows.Count; k++)
                    {

                        ittyp = gridType.Rows[k].Cells[0].Text;
                        if (ittyp == "ACCESSORIES")
                        {
                            var stcarton = from o in db.Stock_Info_Sum_Views
                                           join s in db.RecipeItemTabs on o.ItemSL equals s.ItemSL
                                           join ex in db.ExInvItemTabs on  s.RecipeSL equals   ex.RecipeSL
                                           where s.ItemType == "ACCESSORIES" && ex.invsl == Invsl && o.ReadOutStatus==true && o.FactID == factid
                                           select new { o.ItemName, ex.RecipeinvSL, s.Use_, UseQty = (carton * s.Use_) / 100, s.Wastage_, WastageQty = (carton * s.Wastage_) / 100, TotalQty = (carton * s.Use_) / 100 + (carton * s.Wastage_) / 100, o.AfterUseQty, s.RecItemSL,o.ItemSL };
                            GridView grid = new GridView();
                            grid.DataSource = stcarton;
                            grid.DataBind();
                            string itemname = ""; int recsl = 0, recitemsl = 0,itemsl=0; double usep = 0, useqty = 0, wastagep = 0, wastagrqty = 0, totqty = 0, openingqty = 0;
                            for (int i = 0; i < grid.Rows.Count; i++)
                            {
                                itemname = grid.Rows[i].Cells[0].Text;
                                recsl = Convert.ToInt32(grid.Rows[i].Cells[1].Text);
                                usep = Convert.ToDouble(grid.Rows[i].Cells[2].Text);
                                useqty = Convert.ToDouble(grid.Rows[i].Cells[3].Text);
                                wastagep = Convert.ToDouble(grid.Rows[i].Cells[4].Text);
                                wastagrqty = Convert.ToDouble(grid.Rows[i].Cells[5].Text);
                                totqty = Convert.ToDouble(grid.Rows[i].Cells[6].Text);
                                openingqty = Convert.ToDouble(grid.Rows[i].Cells[7].Text);
                                recitemsl = Convert.ToInt32(grid.Rows[i].Cells[8].Text);
                                itemsl = Convert.ToInt32(grid.Rows[i].Cells[9].Text);
                                if (openingqty > 0)
                                {
                                    var st1 = new ExpMeterialUsedTab
                                    {
                                        RecipeinvSL = recsl,
                                        UsePercent = usep,
                                        UsedQty = useqty,
                                        WastagePercent = wastagep,
                                        WastageQty = wastagrqty,
                                        TotalUPQty = totqty,
                                        TakenQty = 0,
                                        RecipeItemSL = recitemsl,
                                        ItemName = itemname,
                                        FactID = Convert.ToInt32((string)Session["factid"]),
                                        ItemSL = itemsl,
                                    };
                                    db.ExpMeterialUsedTabs.InsertOnSubmit(st1);
                                    db.SubmitChanges();
                                }
                            }
                        }
                        else if (ittyp == "CHEMICALS")
                        {
                            var stcarton = from o in db.Stock_Info_Sum_Views
                                           join s in db.RecipeItemTabs on o.ItemSL equals s.ItemSL
                                           join ex in db.ExInvItemTabs on s.RecipeSL equals ex.RecipeSL
                                           where s.ItemType == "CHEMICALS" && ex.invsl == Invsl && o.ReadOutStatus == true && o.FactID == factid
                                           select new { o.ItemName, ex.RecipeinvSL, s.Use_, UseQty = (quantity * s.Use_) / 100, s.Wastage_, WastageQty = (((quantity * s.Use_) / 100) * s.Wastage_) / 100, TotalQty = (quantity * s.Use_) / 100 + (((quantity * s.Use_) / 100) * s.Wastage_) / 100, o.AfterUseQty, s.RecItemSL ,o.ItemSL};
                            GridView grid = new GridView();
                            grid.DataSource = stcarton;
                            grid.DataBind();
                            string itemname = ""; int recsl = 0, recitemsl = 0,itemsl=0; double usep = 0, useqty = 0, wastagep = 0, wastagrqty = 0, totqty = 0, openingqty = 0;
                            for (int i = 0; i < grid.Rows.Count; i++)
                            {
                                itemname = grid.Rows[i].Cells[0].Text;
                                recsl = Convert.ToInt32(grid.Rows[i].Cells[1].Text);
                                usep = Convert.ToDouble(grid.Rows[i].Cells[2].Text);
                                useqty = Convert.ToDouble(grid.Rows[i].Cells[3].Text);
                                wastagep = Convert.ToDouble(grid.Rows[i].Cells[4].Text);
                                wastagrqty = Convert.ToDouble(grid.Rows[i].Cells[5].Text);
                                totqty = Convert.ToDouble(grid.Rows[i].Cells[6].Text);
                                openingqty = Convert.ToDouble(grid.Rows[i].Cells[7].Text);
                                recitemsl = Convert.ToInt32(grid.Rows[i].Cells[8].Text);
                                itemsl = Convert.ToInt32(grid.Rows[i].Cells[9].Text);
                                if (openingqty > 0)
                                {
                                    var st1 = new ExpMeterialUsedTab
                                    {
                                        RecipeinvSL = recsl,
                                        UsePercent = usep,
                                        UsedQty = useqty,
                                        WastagePercent = wastagep,
                                        WastageQty = wastagrqty,
                                        TotalUPQty = totqty,
                                        TakenQty = 0,
                                        RecipeItemSL = recitemsl,
                                        ItemName = itemname,
                                        FactID = Convert.ToInt32((string)Session["factid"]),
                                        ItemSL = itemsl,
                                    };
                                    db.ExpMeterialUsedTabs.InsertOnSubmit(st1);
                                    db.SubmitChanges();
                                }
                            }
                        }
                        else if (ittyp == "DYES")
                        {
                            var stcarton = from o in db.Stock_Info_Sum_Views
                                           join s in db.RecipeItemTabs on o.ItemSL equals s.ItemSL
                                           join ex in db.ExInvItemTabs on s.RecipeSL equals ex.RecipeSL
                                           where s.ItemType == "DYES" && ex.invsl == Invsl && o.ReadOutStatus == true && o.FactID == factid
                                           select new { o.ItemName, ex.RecipeinvSL, s.Use_, UseQty = (quantity * s.Use_) / 100, s.Wastage_, WastageQty = (((quantity * s.Use_) / 100) * s.Wastage_) / 100, TotalQty = (quantity * s.Use_) / 100 + (((quantity * s.Use_) / 100) * s.Wastage_) / 100, o.AfterUseQty, s.RecItemSL,o.ItemSL };
                            GridView grid = new GridView();
                            grid.DataSource = stcarton;
                            grid.DataBind();
                            string itemname = ""; int recsl = 0, recitemsl = 0, itemsl = 0; double usep = 0, useqty = 0, wastagep = 0, wastagrqty = 0, totqty = 0, openingqty = 0;
                            for (int i = 0; i < grid.Rows.Count; i++)
                            {
                                itemname = grid.Rows[i].Cells[0].Text;
                                recsl = Convert.ToInt32(grid.Rows[i].Cells[1].Text);
                                usep = Convert.ToDouble(grid.Rows[i].Cells[2].Text);
                                useqty = Convert.ToDouble(grid.Rows[i].Cells[3].Text);
                                wastagep = Convert.ToDouble(grid.Rows[i].Cells[4].Text);
                                wastagrqty = Convert.ToDouble(grid.Rows[i].Cells[5].Text);
                                totqty = Convert.ToDouble(grid.Rows[i].Cells[6].Text);
                                openingqty = Convert.ToDouble(grid.Rows[i].Cells[7].Text);
                                recitemsl = Convert.ToInt32(grid.Rows[i].Cells[8].Text);
                                itemsl = Convert.ToInt32(grid.Rows[i].Cells[9].Text);
                                if (openingqty > 0)
                                {
                                    var st1 = new ExpMeterialUsedTab
                                    {
                                        RecipeinvSL = recsl,
                                        UsePercent = usep,
                                        UsedQty = useqty,
                                        WastagePercent = wastagep,
                                        WastageQty = wastagrqty,
                                        TotalUPQty = totqty,
                                        TakenQty = 0,
                                        RecipeItemSL = recitemsl,
                                        ItemName = itemname,
                                        FactID = Convert.ToInt32((string)Session["factid"]),
                                        ItemSL = itemsl,
                                    };
                                    db.ExpMeterialUsedTabs.InsertOnSubmit(st1);
                                    db.SubmitChanges();
                                }
                            }
                        }
                        else if (ittyp == "YARN")
                        {
                            var stcarton = from o in db.Stock_Info_Sum_Views
                                           join s in db.RecipeItemTabs on o.ItemSL equals s.ItemSL
                                           join ex in db.ExInvItemTabs on s.RecipeSL equals ex.RecipeSL
                                           where o.ItemType == "YARN" && ex.invsl == Invsl && o.ReadOutStatus == true && o.FactID == factid
                                           select new { o.ItemName, ex.RecipeinvSL, s.Use_, UseQty = (quantity * s.Use_) / 100, s.Wastage_, WastageQty = (((quantity * s.Use_) / 100) * s.Wastage_) / 100, TotalQty = (quantity * s.Use_) / 100 + (((quantity * s.Use_) / 100) * s.Wastage_) / 100, o.AfterUseQty, s.RecItemSL,o.ItemSL };
                            GridView grid = new GridView();
                            grid.DataSource = stcarton;
                            grid.DataBind();
                            string itemname = ""; int recsl = 0, recitemsl = 0, itemsl = 0; double usep = 0, useqty = 0, wastagep = 0, wastagrqty = 0, totqty = 0, openingqty = 0;
                            for (int i = 0; i < grid.Rows.Count; i++)
                            {
                                itemname = grid.Rows[i].Cells[0].Text;
                                recsl = Convert.ToInt32(grid.Rows[i].Cells[1].Text);
                                usep = Convert.ToDouble(grid.Rows[i].Cells[2].Text);
                                useqty = Convert.ToDouble(grid.Rows[i].Cells[3].Text);
                                wastagep = Convert.ToDouble(grid.Rows[i].Cells[4].Text);
                                wastagrqty = Convert.ToDouble(grid.Rows[i].Cells[5].Text);
                                totqty = Convert.ToDouble(grid.Rows[i].Cells[6].Text);
                                openingqty = Convert.ToDouble(grid.Rows[i].Cells[7].Text);
                                recitemsl = Convert.ToInt32(grid.Rows[i].Cells[8].Text);
                                itemsl = Convert.ToInt32(grid.Rows[i].Cells[9].Text);
                                if (openingqty > 0)
                                {
                                    var st1 = new ExpMeterialUsedTab
                                    {
                                        RecipeinvSL = recsl,
                                        UsePercent = usep,
                                        UsedQty = useqty,
                                        WastagePercent = wastagep,
                                        WastageQty = wastagrqty,
                                        TotalUPQty = totqty,
                                        TakenQty = 0,
                                        RecipeItemSL = recitemsl,
                                        ItemName = itemname,
                                        FactID = Convert.ToInt32((string)Session["factid"]),
                                        ItemSL = itemsl,
                                    };
                                    db.ExpMeterialUsedTabs.InsertOnSubmit(st1);
                                    db.SubmitChanges();
                                }
                            }
                        }
                        else if (ittyp == "GREY TOWEL")
                        {
                            var stcarton = from o in db.Stock_Info_Sum_Views
                                           join s in db.RecipeItemTabs on o.ItemSL equals s.ItemSL
                                           join ex in db.ExInvItemTabs on s.RecipeSL equals ex.RecipeSL
                                           where s.ItemType == "GREY TOWEL" && ex.invsl == Invsl && o.ReadOutStatus == true && o.FactID == factid
                                           select new { o.ItemName, ex.RecipeinvSL, s.Use_, UseQty = (quantity * s.Use_) / 100, s.Wastage_, WastageQty = (((quantity * s.Use_) / 100) * s.Wastage_) / 100, TotalQty = (quantity * s.Use_) / 100 + (((quantity * s.Use_) / 100) * s.Wastage_) / 100, o.AfterUseQty, s.RecItemSL,o.ItemSL };
                            GridView grid = new GridView();
                            grid.DataSource = stcarton;
                            grid.DataBind();
                            string itemname = ""; int recsl = 0, recitemsl = 0, itemsl=0; double usep = 0, useqty = 0, wastagep = 0, wastagrqty = 0, totqty = 0, openingqty = 0;
                            for (int i = 0; i < grid.Rows.Count; i++)
                            {
                                itemname = grid.Rows[i].Cells[0].Text;
                                recsl = Convert.ToInt32(grid.Rows[i].Cells[1].Text);
                                usep = Convert.ToDouble(grid.Rows[i].Cells[2].Text);
                                useqty = Convert.ToDouble(grid.Rows[i].Cells[3].Text);
                                wastagep = Convert.ToDouble(grid.Rows[i].Cells[4].Text);
                                wastagrqty = Convert.ToDouble(grid.Rows[i].Cells[5].Text);
                                totqty = Convert.ToDouble(grid.Rows[i].Cells[6].Text);
                                openingqty = Convert.ToDouble(grid.Rows[i].Cells[7].Text);
                                recitemsl = Convert.ToInt32(grid.Rows[i].Cells[8].Text);
                                itemsl = Convert.ToInt32(grid.Rows[i].Cells[9].Text);
                                if (openingqty > 0)
                                {
                                    var st1 = new ExpMeterialUsedTab
                                    {
                                        RecipeinvSL = recsl,
                                        UsePercent = usep,
                                        UsedQty = useqty,
                                        WastagePercent = wastagep,
                                        WastageQty = wastagrqty,
                                        TotalUPQty = totqty,
                                        TakenQty = 0,
                                        RecipeItemSL = recitemsl,
                                        ItemName = itemname,
                                        FactID = Convert.ToInt32((string)Session["factid"]),
                                        ItemSL = itemsl,
                                    };
                                    db.ExpMeterialUsedTabs.InsertOnSubmit(st1);
                                    db.SubmitChanges();
                                }
                            }
                        }
                    }
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Successfully Saved..');", true);
                    loadInvoice();
                }
            }
            else
            {
                Response.Redirect("Login_Form.aspx");
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('CONTACT WITH DEVELOPER" + ex.Message.ToString() + "');", true);
        }
    }
    protected void Button4_Click(object sender, EventArgs e)
    {
        var st = from s in db.ExpInvoiceTabs
                 join o in db.ExInvItemTabs on s.invsl equals o.invsl
                 where s.InvNo == txtdocnosear.Text
                 select new { s.InvNo, s.InvDate, s.LC_DocNo, o.RecipeSL, o.TotalQty, o.Total_PCS, o.TotalCarton,s.invsl };
        GridView1.DataSource = st;
        GridView1.DataBind();
    }
    protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
    {
        var closeLink = (Control)sender;
        GridViewRow row = (GridViewRow)closeLink.NamingContainer;
        lblinvsl.Text = row.Cells[8].Text; // here we are
        var st1 = (from o in db.ExpInvoiceTabs where o.invsl == int.Parse(lblinvsl.Text) select o).First();
        lbldocsl.Text = st1.DocSL.ToString();
        txtinvno.Text = st1.InvNo;
        txtinvdate.Text = st1.InvDate.ToString();
        txtdocno.Text = st1.LC_DocNo;
        txtdocdate.Text = st1.LC_DocDate.ToString();
        dropbuyer.SelectedValue = st1.Buyer;
        Dropdoctype.SelectedValue = st1.LC_DocType;
        txtbuyeraddress.Text = st1.BuyerAddress;
    }
    BondSoftDataContext db = new BondSoftDataContext();
    protected void agent0_SelectedIndexChanged(object sender, EventArgs e)
    {
        var st = (from s in db.BuyerInfoTabs where s.BuyerName == dropbuyer.SelectedValue select s).First();
        txtbuyeraddress.Text = st.BuyerAddress1;
        txtblno.Focus();
    }
    void LoadRecepiSL()
    {
        var st = (from s in db.RecipeInfoTabs where s.RecipeName == Droprecipename.SelectedValue select s).First();
        Label4.Text = st.RecipeSL.ToString();

        //var st = from itm in db.ItemInfos
        //         join o in db.ImportItemTabs
        //             on itm.ItemName equals o.ItemName into temp
        //         from ss in temp.DefaultIfEmpty()
        //         where ss.AfterUseQty > 0 && ss.FactID == Convert.ToInt32((string)Session["factid"])
        //         group ss by new { itm.ItemType, itm.ItemName } into g
        //         select new { g.Key.ItemType, g.Key.ItemName, Quantity = g.Sum(x => (x.AfterUseQty)), Total = g.Sum(x => (x.Total)) };
        //GridView1.DataSource = st;
        //GridView1.DataBind();
        

        //Left outer join with sum in linq... Remember that the receipe are similar for all project..
        var strecitem = from s in db.Recipe_Total_OpenQties
                        where s.RecipeName == Droprecipename.SelectedValue && s.FactID == Convert.ToInt32((string)Session["factid"]) && s.ReadOutStatus==true orderby s.ItemType descending select new { s.ItemType, s.ItemName, s.Use_, s.Wastage_, OPQty = s.AfterUseQty };
        GridView2.DataSource = strecitem;
        GridView2.DataBind();

    }
    protected void Droprecipename_SelectedIndexChanged(object sender, EventArgs e)
    {
        LoadRecepiSL();
        txtqtypcs.Focus();
    }
    protected void txtinvno_TextChanged(object sender, EventArgs e)
    {
        var stexi = from o in db.ExpInvoiceTabs where o.InvNo == txtinvno.Text && o.InvDate.Value.Year== DateTime.Now.Year select o.InvNo;
        if (stexi.Count() > 0)
        {
            Image1.Visible = false;
            lblmsg.Visible = true;
            var st1 = (from o in db.ExpInvoiceTabs where o.InvNo == txtinvno.Text select o).First();
            lblinvsl.Text = st1.invsl.ToString();
            lbldocsl.Text = st1.DocSL.ToString();
            txtinvdate.Text = st1.InvDate.ToString();
            txtdocno.Text = st1.LC_DocNo;
            txtdocdate.Text = st1.LC_DocDate.ToString();
            Dropdoctype.SelectedValue = st1.LC_DocType;
            
            //Exporter = dropexporter.SelectedValue,
            //ExAddress = txtexportaddress.Text,
            dropbuyer.SelectedValue=st1.Buyer;
            txtbuyeraddress.Text = st1.BuyerAddress;
            loadInvoice();
        }
        else
        {
            Image1.Visible = true;
            lblmsg.Visible = false;

            lblinvsl.Text = "";
            lbldocsl.Text = "";
            txtinvdate.Text = "";
            txtdocno.Text = "";
            txtdocdate.Text = "";
            Dropdoctype.SelectedValue = "";

            //Exporter = dropexporter.SelectedValue,
            //ExAddress = txtexportaddress.Text,
            dropbuyer.SelectedValue = "";
            txtbuyeraddress.Text = "";


        }
    }
    void loadInvoice()
    {
        try
        {
            var st = from s in db.ExpInvoiceTabs
                     join o in db.ExInvItemTabs on s.invsl equals o.invsl
                     where s.InvNo == txtinvno.Text
                     select new { s.InvNo, s.InvDate, s.LC_DocNo, o.RecipeSL, o.TotalQty, o.Total_PCS, o.TotalCarton, s.invsl };
            GridView1.DataSource = st;
            GridView1.DataBind();
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('CONTACT WITH DEVELOPER" + ex.Message.ToString() + "');", true);
        }
    }
    protected void LinkButton5_Click(object sender, EventArgs e)
    {
        //var stbuyer = from s in db.BuyerInfoTabs select s.BuyerName;
        //dropbuyer.DataSource = stbuyer;
        dropbuyer.DataBind();
    }
    protected void Button5_Click(object sender, EventArgs e)
    {
        var stexi = from s in db.ExInvItemTabs join er in db.ExpMeterialUsedTabs on s.RecipeinvSL equals er.RecipeinvSL join o in db.ExpMetConsumptionTabs on er.expmetSL equals o.expmetSL where s.invsl == int.Parse(lblinvsl.Text) select s.invsl;
        if (stexi.Count() > 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Already made consumption by this invoiceno. deduct consumption first !!');", true);
        }
        else
        {
            var st = (from s in db.ExpInvoiceTabs where s.InvNo == txtinvno.Text select s).First();
            db.ExpInvoiceTabs.DeleteOnSubmit(st);
            db.SubmitChanges();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Successfully Deleted this invoice..');", true);
            loadInvoice();
        }
    }
    protected void Button6_Click(object sender, EventArgs e)
    {
        try
        {
            var stinvexist = from s in db.ExpInvoiceTabs where s.invsl == int.Parse(lblinvsl.Text)  select s.InvNo;
            if (stinvexist.Count() > 0)
            {
                var st = (from s in db.ExpInvoiceTabs where s.invsl == int.Parse(lblinvsl.Text) select s).First();
                
                st.InvNo = txtinvno.Text;
                st.InvDate = DateTime.Parse(txtinvdate.Text);
                st.LC_DocNo = txtdocno.Text;
                st.LC_DocDate = DateTime.Parse(txtdocdate.Text);
                st.LC_DocType = Dropdoctype.SelectedValue;
                st.Exporter = txtexporter.Text;
                st.ExAddress = txtexportaddress.Text;
                st.Buyer = dropbuyer.SelectedValue;
                st.BuyerAddress = txtbuyeraddress.Text;
                db.SubmitChanges();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Successfully Updated...');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('InvoiceNo not exist. Check InvoiceNo first...');", true);
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('CONTACT WITH DEVELOPER : " + ex.Message.ToString() + "');", true);
        }
    }

}