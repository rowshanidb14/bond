using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_Test : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    BondSoftDataContext db = new BondSoftDataContext();
    protected void Button1_Click(object sender, EventArgs e)
    {
        LoadImportInfo();
    }
    void LoadImportInfo()
    {
        var st = from s in db.ImportInfoTabs join o in db.ImportItemTabs on s.DocNo equals o.DocNo
                 join ty in db.ItemInfos on o.ItemName equals ty.ItemName
                 where s.InsertDate > DateTime.Parse("12/31/2021")
                 orderby s.InvDate ascending
                 select new { s.DocNo, s.FileNo, s.InvNo, s.InsertDate, s.LC_Doc, s.Agent, s.FileID, s.File_No, ty.ItemType };

        GridView1.DataSource = st;
        GridView1.DataBind();
    }
    void GenerateFileNo()
    {
        try
        {
            DateTime invdate = DateTime.Now; int dy = 0, fileid=0,  docno=0; string File_no = "", itemtype="";
            for (int i = 1; i < GridView1.Rows.Count; i++)
            {
                invdate = Convert.ToDateTime(GridView1.Rows[i].Cells[3].Text);
                docno= Convert.ToInt32(GridView1.Rows[i].Cells[0].Text);
                itemtype = GridView1.Rows[i].Cells[8].Text;
                File_no = itemtype.Substring(0, 3);
                dy = invdate.Year;
                var stexist = from s in db.ImportInfoTabs
                              join o in db.ImportItemTabs on s.DocNo equals o.DocNo
                              join ty in db.ItemInfos on o.ItemName equals ty.ItemName
                              where s.InsertDate.Value.Year == dy && ty.ItemType== itemtype select s.File_No;
                if (stexist.Count() > 0)
                {
                    var st = (from s in db.ImportInfoTabs
                              join o in db.ImportItemTabs on s.DocNo equals o.DocNo
                              join ty in db.ItemInfos on o.ItemName equals ty.ItemName
                              where s.InvDate.Value.Year == dy && ty.ItemType == itemtype
                              select s.FileID).Max() + 1;
                    var stupdate= (from s in db.ImportInfoTabs where s.DocNo == docno select s).First();
                    stupdate.File_No = st + "-"+ File_no + "-" + dy;//st;
                    stupdate.FileID = st;
                    db.SubmitChanges();

                }
                else if (stexist.Count() < 0)
                {
                    var st = (from s in db.ImportInfoTabs where s.DocNo == docno select s).First();
                    st.File_No = "1-"+ File_no +"-"+ dy;
                    st.FileID = 1;
                    db.SubmitChanges();

                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Error : " + ex.Message + "');", true);
        }
    }
    public string getType(string file_no)
    {
        string fileid = "";
        string[] strArr = null;

        char[] hpen = { '-' };
        strArr = file_no.Split(hpen);
        fileid = strArr[0];
        return fileid;
    }


    //itel for LC Item
    void LoadIitemInfo()
    {
        var st = from s in db.ImportItemTabs
                 where s.ItemName != "10/1 OE"
                 orderby s.ItemName ascending
                 group s by new { s.ItemName, s.Price, MSG = "" } into g
                 select new { g.Key.ItemName,g.Key.Price, Qty=g.Sum(x=>(x.Quantity)), g.Key.MSG };

        GridView1.DataSource = st.Distinct();
        GridView1.DataBind();
    }
    void InsertLCItem()
    {
        int lcid = 1; string lcno = "DemoLC", itemname = ""; double qtylc = 0, price = 0, bcip = 0;
        for (int i = 0; i < GridView1.Rows.Count; i++)
        {
            itemname = GridView1.Rows[i].Cells[0].Text;
            qtylc = Convert.ToDouble(GridView1.Rows[i].Cells[2].Text);
            price = Convert.ToDouble(GridView1.Rows[i].Cells[1].Text);
            //bcip = Convert.ToDouble(GridView1.Rows[i].Cells[5].Text);

            var stitementry = new LCItem_Tab
            {
                LCID = lcid,
                ItemName = itemname,
                LCQuantity = qtylc,
                Price = price,
                BCI_P = 0,
            };
            db.LCItem_Tabs.InsertOnSubmit(stitementry);
            //db.SubmitChanges();
            GridView1.Rows[i].Cells[3].Text = "Success";
        }
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        GenerateFileNo();
    }

    protected void Button3_Click(object sender, EventArgs e)
    {
        DateTime invdate = DateTime.Now; int dy = 0, fileid = 0, docno = 0; string File_no = "", itemtype = "";
        for (int i = 0; i < 1; i++)
        {
            invdate = Convert.ToDateTime(GridView1.Rows[i].Cells[3].Text);
            docno = Convert.ToInt32(GridView1.Rows[i].Cells[0].Text);
            itemtype = GridView1.Rows[i].Cells[8].Text;
            File_no = itemtype.Substring(0, 3);
            dy = invdate.Year;
            var st = (from s in db.ImportInfoTabs where s.DocNo == docno select s).First();
            st.File_No = "1-" + File_no + "-" + dy;
            st.FileID = 1;
            db.SubmitChanges();
        }
    }
}