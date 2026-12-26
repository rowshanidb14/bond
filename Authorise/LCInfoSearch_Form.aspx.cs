using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_LCInfoSearch_Form : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            lblno.Text = "LC NO";
            lblfrom.Visible = false;
            lblto.Visible = false;
            txtno.Visible = true;
            txtfromdate.Visible = false;
            txttodate.Visible = false;
            Dropsupplier.Visible = false;
        }
    }
    BondSoftDataContext db = new BondSoftDataContext();
    DataTable dt = new DataTable();
    DataColumn dc;
    DataRow dr;
    public void TempTable()
    {
        //{ s.GRNNO, s.Grndate, s.Project, o.ChallanNo, w.QtyWo, g.QtyGrn, s.Approval, g.WOSL, g.grnID };
        dc = new DataColumn("LCNo");
        dt.Columns.Add(dc);
        dc = new DataColumn("LCIssueDate");
        dt.Columns.Add(dc);
        dc = new DataColumn("PINO");
        dt.Columns.Add(dc);
        dc = new DataColumn("PIDate");
        dt.Columns.Add(dc);
        dc = new DataColumn("CoverNodeNo");
        dt.Columns.Add(dc);
        dc = new DataColumn("CoverNodeDate");
        dt.Columns.Add(dc);
        dc = new DataColumn("ExpiryDate");
        dt.Columns.Add(dc);
        dc = new DataColumn("LastShipmentDate");
        dt.Columns.Add(dc);
        dc = new DataColumn("BankName");
        dt.Columns.Add(dc);
        dc = new DataColumn("NameOfBeneficiary");
        dt.Columns.Add(dc);
        dc = new DataColumn("LCutilization");
        dt.Columns.Add(dc);
        dc = new DataColumn("InsurenceName");
        dt.Columns.Add(dc);
        dc = new DataColumn("Premium");
        dt.Columns.Add(dc);
        dc = new DataColumn("ItemType");
        dt.Columns.Add(dc);
        dc = new DataColumn("ItemName");
        dt.Columns.Add(dc);
        dc = new DataColumn("Unit");
        dt.Columns.Add(dc);
        dc = new DataColumn("LCQuantity");
        dt.Columns.Add(dc);
        dc = new DataColumn("Inv_Qty");
        dt.Columns.Add(dc);
        dc = new DataColumn("Remaining");
        dt.Columns.Add(dc);
        dc = new DataColumn("Price");
        dt.Columns.Add(dc);
        dc = new DataColumn("Total");
        dt.Columns.Add(dc);
        dc = new DataColumn("Rem_Val");
        dt.Columns.Add(dc);
}
    protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (RadioButtonList1.SelectedValue == "LCNO")
        {
            lblno.Text = "LC NO";
            lblfrom.Visible = false;
            lblto.Visible = false;
            txtno.Visible = true;
            txtfromdate.Visible = false;
            txttodate.Visible = false;
            Dropsupplier.Visible = false;
        }
        
        else if (RadioButtonList1.SelectedValue == "LC Date")
        {
            lblno.Text = "";
            lblfrom.Visible = true;
            lblto.Visible = true;
            txtno.Visible = false;
            txtfromdate.Visible = true;
            txttodate.Visible = true;
            Dropsupplier.Visible = false;
        }

        else if (RadioButtonList1.SelectedValue == "Supplier")
        {
            lblno.Text = "Supplier";
            lblfrom.Visible = true;
            lblto.Visible = true;
            txtno.Visible = false;
            txtfromdate.Visible = true;
            txttodate.Visible = true;
            Dropsupplier.Visible = true;
        }
        else if (RadioButtonList1.SelectedValue == "Entry Date")
        {
            lblno.Text = "";
            lblfrom.Visible = true;
            lblto.Visible = true;
            txtno.Visible = false;
            txtfromdate.Visible = true;
            txttodate.Visible = true;
            Dropsupplier.Visible = false;
        }
        else if (RadioButtonList1.SelectedValue == "Expiry Date")
        {
            lblno.Text = "";
            lblfrom.Visible = true;
            lblto.Visible = true;
            txtno.Visible = false;
            txtfromdate.Visible = true;
            txttodate.Visible = true;
            Dropsupplier.Visible = false;
        }
        else if (RadioButtonList1.SelectedValue == "Bank Name")
        {
            lblno.Text = "Bank Name";
            lblfrom.Visible = true;
            lblto.Visible = true;
            txtno.Visible = true;
            txtfromdate.Visible = true;
            txttodate.Visible = true;
            Dropsupplier.Visible = false;
        }
        
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        TempTable();
        if (RadioButtonList1.SelectedValue == "LCNO")
        {
            var st = from s in db.LCItemRemaining_Views
                     where s.LCNo == txtno.Text
                     select new { s.LCNo, s.LCIssueDate, s.PINO, s.PIDate, s.CoverNodeNo, s.CoverNodeDate, s.ExpiryDate, s.LastShipmentDate, s.SupplierName, s.BankName, s.NameOfBeneficiary, s.LCutilization, s.InsurenceName, s.Premium, s.ItemType, s.ItemName, s.Unit, s.LCQuantity, Inv_Qty=s.Quantity,s.Remaining, s.Price, Total = s.LCQuantity * s.Price, Rem_Val= s.Quantity * s.Remaining };
            dt.Clear();
            double sum = 0;
            double sumval = 0;
            string lc_no = "";
            double tempsum = 0;
            double remsum = 0;
            double tempval = 0;
            double remval = 0;
            foreach (var item in st)
            {
                // Console.WriteLine("ItemCode: {0},Buyer: {1}, Size: {2}, Weight: {3}, Design: {4}",item.Item_Code,item.Buyer,item.Size,item.Weight,item.Design);
                // START: To have total quantity based on accslno
                if (lc_no != item.LCNo)
                {
                    if (tempsum != 0)
                    {
                        dr = dt.NewRow();
                        dr["LCNo"] = " ";
                        dr["LCIssueDate"] = " ";
                        dr["PINO"] = " ";
                        dr["PIDate"] = " ";
                        dr["CoverNodeNo"] = " ";
                        dr["CoverNodeDate"] = " ";
                        dr["ExpiryDate"] = " ";
                        dr["LastShipmentDate"] = " ";
                        dr["BankName"] = " ";
                        dr["NameOfBeneficiary"] = " ";
                        dr["LCutilization"] = " ";
                        dr["InsurenceName"] = " ";
                        dr["Premium"] = " ";
                        dr["ItemType"] = " ";
                        dr["ItemName"] = " ";
                        dr["Unit"] = " ";
                        dr["LCQuantity"] = tempsum;
                        dr["Inv_Qty"] = " ";
                        dr["Remaining"] = remsum;
                        dr["Price"] = " ";
                        dr["Total"] = tempval;
                        dr["Rem_Val"] = remval;
                        dt.Rows.Add(dr);
                    }
                    lc_no = item.LCNo;
                    remsum = Convert.ToDouble(item.Remaining);
                    tempsum = Convert.ToDouble(item.LCQuantity);
                    tempval = Convert.ToDouble(item.Total);
                    remval = Convert.ToDouble(item.Rem_Val);
                }
                else
                {
                    remsum = remsum + Convert.ToDouble(item.Remaining);
                    tempsum = tempsum + Convert.ToDouble(item.LCQuantity);
                    tempval = tempval + Convert.ToDouble(item.Total);
                    remval = remval + Convert.ToDouble(item.Rem_Val);
                }
                // END   s.GRNNO,s.Grndate,s.Project,o.ChallanNo,w.QtyWo,g.QtyGrn,s.Approval,g.WOSL,g.grnID };
                dr = dt.NewRow();
                dr["LCNo"] = item.LCNo;
                dr["LCIssueDate"] = item.LCIssueDate;
                dr["PINO"] = item.PINO;
                dr["PIDate"] = item.PIDate;
                dr["CoverNodeNo"] = item.CoverNodeNo;
                dr["CoverNodeDate"] = item.CoverNodeDate;
                dr["ExpiryDate"] = item.ExpiryDate;
                dr["LastShipmentDate"] = item.LastShipmentDate;
                dr["BankName"] = item.BankName;
                dr["NameOfBeneficiary"] = item.NameOfBeneficiary;
                dr["LCutilization"] = item.LCutilization;
                dr["InsurenceName"] = item.InsurenceName;
                dr["Premium"] = item.Premium;
                dr["ItemType"] = item.ItemType;
                dr["ItemName"] = item.ItemName;
                dr["Unit"] = item.Unit;
                dr["LCQuantity"] = item.LCQuantity;
                dr["Inv_Qty"] = item.Inv_Qty;
                dr["Remaining"] = item.Remaining;
                dr["Price"] = item.Price;
                dr["Total"] = item.Total;
                dr["Rem_Val"] = item.Rem_Val;

                sum = sum + Convert.ToDouble(item.LCQuantity);
                sumval = sumval + Convert.ToDouble(item.Total);
                dt.Rows.Add(dr);
                //dt.Columns.Add(dc);

            }
            // START: To have total quantity based on accslno (for last accslno)
            dr = dt.NewRow();
            dr["LCNo"] = " ";
            dr["LCIssueDate"] = " ";
            dr["PINO"] = " ";
            dr["PIDate"] = " ";
            dr["CoverNodeNo"] = " ";
            dr["CoverNodeDate"] = " ";
            dr["ExpiryDate"] = " ";
            dr["LastShipmentDate"] = " ";
            dr["BankName"] = " ";
            dr["NameOfBeneficiary"] = " ";
            dr["LCutilization"] = " ";
            dr["InsurenceName"] = " ";
            dr["Premium"] = " ";
            dr["ItemType"] = " ";
            dr["ItemName"] = " ";
            dr["Unit"] = " ";
            dr["LCQuantity"] = tempsum;
            dr["Inv_Qty"] = " ";
            dr["Remaining"] = remsum;
            dr["Price"] = " ";
            dr["Total"] = tempval;
            dr["Rem_Val"] = remval;
            dt.Rows.Add(dr);
            // END


            dr = dt.NewRow();
            dr["LCNo"] = " ";
            dr["LCIssueDate"] = " ";
            dr["PINO"] = " ";
            dr["PIDate"] = " ";
            dr["CoverNodeNo"] = " ";
            dr["CoverNodeDate"] = " ";
            dr["ExpiryDate"] = " ";
            dr["LastShipmentDate"] = " ";
            dr["BankName"] = " ";
            dr["NameOfBeneficiary"] = " ";
            dr["LCutilization"] = " ";
            dr["InsurenceName"] = " ";
            dr["Premium"] = " ";
            dr["ItemType"] = " ";
            dr["ItemName"] = " ";
            dr["Unit"] = " ";
            dr["LCQuantity"] = sum;
            dr["Inv_Qty"] = " ";
            dr["Remaining"] = remsum;
            dr["Price"] = " ";
            dr["Total"] = sumval;
            dr["Rem_Val"] = remval;
            dt.Rows.Add(dr);


            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        else if (RadioButtonList1.SelectedValue == "LC Date")
        {
            var st = from s in db.LCItemRemaining_Views
                     where s.LCIssueDate >= DateTime.Parse(txtfromdate.Text) && s.LCIssueDate <= DateTime.Parse(txttodate.Text)
                     select new { s.LCNo, s.LCIssueDate, s.PINO, s.PIDate, s.CoverNodeNo, s.CoverNodeDate, s.ExpiryDate, s.LastShipmentDate, s.SupplierName, s.BankName, s.NameOfBeneficiary, s.LCutilization, s.InsurenceName, s.Premium, s.ItemType, s.ItemName, s.Unit, s.LCQuantity, Inv_Qty = s.Quantity, s.Remaining, s.Price, Total = s.LCQuantity * s.Price, Rem_Val = s.Quantity * s.Remaining };
            dt.Clear();
            double sum = 0;
            double sumval = 0;
            string lc_no = "";
            double tempsum = 0;
            double remsum = 0;
            double tempval = 0;
            double remval = 0;
            foreach (var item in st)
            {
                // Console.WriteLine("ItemCode: {0},Buyer: {1}, Size: {2}, Weight: {3}, Design: {4}",item.Item_Code,item.Buyer,item.Size,item.Weight,item.Design);
                // START: To have total quantity based on accslno
                if (lc_no != item.LCNo)
                {
                    if (tempsum != 0)
                    {
                        dr = dt.NewRow();
                        dr["LCNo"] = " ";
                        dr["LCIssueDate"] = " ";
                        dr["PINO"] = " ";
                        dr["PIDate"] = " ";
                        dr["CoverNodeNo"] = " ";
                        dr["CoverNodeDate"] = " ";
                        dr["ExpiryDate"] = " ";
                        dr["LastShipmentDate"] = " ";
                        dr["BankName"] = " ";
                        dr["NameOfBeneficiary"] = " ";
                        dr["LCutilization"] = " ";
                        dr["InsurenceName"] = " ";
                        dr["Premium"] = " ";
                        dr["ItemType"] = " ";
                        dr["ItemName"] = " ";
                        dr["Unit"] = " ";
                        dr["LCQuantity"] = tempsum;
                        dr["Inv_Qty"] = " ";
                        dr["Remaining"] = remsum;
                        dr["Price"] = " ";
                        dr["Total"] = tempval;
                        dr["Rem_Val"] = remval;
                        dt.Rows.Add(dr);
                    }
                    lc_no = item.LCNo;
                    remsum = Convert.ToDouble(item.Remaining);
                    tempsum = Convert.ToDouble(item.LCQuantity);
                    tempval = Convert.ToDouble(item.Total);
                    remval = Convert.ToDouble(item.Rem_Val);
                }
                else
                {
                    remsum = remsum + Convert.ToDouble(item.Remaining);
                    tempsum = tempsum + Convert.ToDouble(item.LCQuantity);
                    tempval = tempval + Convert.ToDouble(item.Total);
                    remval = remval + Convert.ToDouble(item.Rem_Val);
                }
                // END   s.GRNNO,s.Grndate,s.Project,o.ChallanNo,w.QtyWo,g.QtyGrn,s.Approval,g.WOSL,g.grnID };
                dr = dt.NewRow();
                dr["LCNo"] = item.LCNo;
                dr["LCIssueDate"] = item.LCIssueDate;
                dr["PINO"] = item.PINO;
                dr["PIDate"] = item.PIDate;
                dr["CoverNodeNo"] = item.CoverNodeNo;
                dr["CoverNodeDate"] = item.CoverNodeDate;
                dr["ExpiryDate"] = item.ExpiryDate;
                dr["LastShipmentDate"] = item.LastShipmentDate;
                dr["BankName"] = item.BankName;
                dr["NameOfBeneficiary"] = item.NameOfBeneficiary;
                dr["LCutilization"] = item.LCutilization;
                dr["InsurenceName"] = item.InsurenceName;
                dr["Premium"] = item.Premium;
                dr["ItemType"] = item.ItemType;
                dr["ItemName"] = item.ItemName;
                dr["Unit"] = item.Unit;
                dr["LCQuantity"] = item.LCQuantity;
                dr["Inv_Qty"] = item.Inv_Qty;
                dr["Remaining"] = item.Remaining;
                dr["Price"] = item.Price;
                dr["Total"] = item.Total;
                dr["Rem_Val"] = item.Rem_Val;

                sum = sum + Convert.ToDouble(item.LCQuantity);
                sumval = sumval + Convert.ToDouble(item.Total);
                dt.Rows.Add(dr);
                //dt.Columns.Add(dc);

            }
            // START: To have total quantity based on accslno (for last accslno)
            dr = dt.NewRow();
            dr["LCNo"] = " ";
            dr["LCIssueDate"] = " ";
            dr["PINO"] = " ";
            dr["PIDate"] = " ";
            dr["CoverNodeNo"] = " ";
            dr["CoverNodeDate"] = " ";
            dr["ExpiryDate"] = " ";
            dr["LastShipmentDate"] = " ";
            dr["BankName"] = " ";
            dr["NameOfBeneficiary"] = " ";
            dr["LCutilization"] = " ";
            dr["InsurenceName"] = " ";
            dr["Premium"] = " ";
            dr["ItemType"] = " ";
            dr["ItemName"] = " ";
            dr["Unit"] = " ";
            dr["LCQuantity"] = tempsum;
            dr["Inv_Qty"] = " ";
            dr["Remaining"] = remsum;
            dr["Price"] = " ";
            dr["Total"] = tempval;
            dr["Rem_Val"] = remval;
            dt.Rows.Add(dr);
            // END


            dr = dt.NewRow();
            dr["LCNo"] = " ";
            dr["LCIssueDate"] = " ";
            dr["PINO"] = " ";
            dr["PIDate"] = " ";
            dr["CoverNodeNo"] = " ";
            dr["CoverNodeDate"] = " ";
            dr["ExpiryDate"] = " ";
            dr["LastShipmentDate"] = " ";
            dr["BankName"] = " ";
            dr["NameOfBeneficiary"] = " ";
            dr["LCutilization"] = " ";
            dr["InsurenceName"] = " ";
            dr["Premium"] = " ";
            dr["ItemType"] = " ";
            dr["ItemName"] = " ";
            dr["Unit"] = " ";
            dr["LCQuantity"] = sum;
            dr["Inv_Qty"] = " ";
            dr["Remaining"] = remsum;
            dr["Price"] = " ";
            dr["Total"] = sumval;
            dr["Rem_Val"] = remval;
            dt.Rows.Add(dr);

            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        else if (RadioButtonList1.SelectedValue == "Supplier")
        {
            var st = from s in db.LCItemRemaining_Views
                     where s.SupplierName==Dropsupplier.SelectedValue && s.LCIssueDate >= DateTime.Parse(txtfromdate.Text) && s.LCIssueDate <= DateTime.Parse(txttodate.Text)
                     select new { s.LCNo, s.LCIssueDate, s.PINO, s.PIDate, s.CoverNodeNo, s.CoverNodeDate, s.ExpiryDate, s.LastShipmentDate, s.SupplierName, s.BankName, s.NameOfBeneficiary, s.LCutilization, s.InsurenceName, s.Premium, s.ItemType, s.ItemName, s.Unit, s.LCQuantity, Inv_Qty = s.Quantity, s.Remaining, s.Price, Total = s.LCQuantity * s.Price, Rem_Val = s.Quantity * s.Remaining };
            dt.Clear();
            double sum = 0;
            double sumval = 0;
            string lc_no = "";
            double tempsum = 0;
            double remsum = 0;
            double tempval = 0;
            double remval = 0;
            foreach (var item in st)
            {
                // Console.WriteLine("ItemCode: {0},Buyer: {1}, Size: {2}, Weight: {3}, Design: {4}",item.Item_Code,item.Buyer,item.Size,item.Weight,item.Design);
                // START: To have total quantity based on accslno
                if (lc_no != item.LCNo)
                {
                    if (tempsum != 0)
                    {
                        dr = dt.NewRow();
                        dr["LCNo"] = " ";
                        dr["LCIssueDate"] = " ";
                        dr["PINO"] = " ";
                        dr["PIDate"] = " ";
                        dr["CoverNodeNo"] = " ";
                        dr["CoverNodeDate"] = " ";
                        dr["ExpiryDate"] = " ";
                        dr["LastShipmentDate"] = " ";
                        dr["BankName"] = " ";
                        dr["NameOfBeneficiary"] = " ";
                        dr["LCutilization"] = " ";
                        dr["InsurenceName"] = " ";
                        dr["Premium"] = " ";
                        dr["ItemType"] = " ";
                        dr["ItemName"] = " ";
                        dr["Unit"] = " ";
                        dr["LCQuantity"] = tempsum;
                        dr["Inv_Qty"] = " ";
                        dr["Remaining"] = remsum;
                        dr["Price"] = " ";
                        dr["Total"] = tempval;
                        dr["Rem_Val"] = remval;
                        dt.Rows.Add(dr);
                    }
                    lc_no = item.LCNo;
                    remsum = Convert.ToDouble(item.Remaining);
                    tempsum = Convert.ToDouble(item.LCQuantity);
                    tempval = Convert.ToDouble(item.Total);
                    remval = Convert.ToDouble(item.Rem_Val);
                }
                else
                {
                    remsum = remsum + Convert.ToDouble(item.Remaining);
                    tempsum = tempsum + Convert.ToDouble(item.LCQuantity);
                    tempval = tempval + Convert.ToDouble(item.Total);
                    remval = remval + Convert.ToDouble(item.Rem_Val);
                }
                // END   s.GRNNO,s.Grndate,s.Project,o.ChallanNo,w.QtyWo,g.QtyGrn,s.Approval,g.WOSL,g.grnID };
                dr = dt.NewRow();
                dr["LCNo"] = item.LCNo;
                dr["LCIssueDate"] = item.LCIssueDate;
                dr["PINO"] = item.PINO;
                dr["PIDate"] = item.PIDate;
                dr["CoverNodeNo"] = item.CoverNodeNo;
                dr["CoverNodeDate"] = item.CoverNodeDate;
                dr["ExpiryDate"] = item.ExpiryDate;
                dr["LastShipmentDate"] = item.LastShipmentDate;
                dr["BankName"] = item.BankName;
                dr["NameOfBeneficiary"] = item.NameOfBeneficiary;
                dr["LCutilization"] = item.LCutilization;
                dr["InsurenceName"] = item.InsurenceName;
                dr["Premium"] = item.Premium;
                dr["ItemType"] = item.ItemType;
                dr["ItemName"] = item.ItemName;
                dr["Unit"] = item.Unit;
                dr["LCQuantity"] = item.LCQuantity;
                dr["Inv_Qty"] = item.Inv_Qty;
                dr["Remaining"] = item.Remaining;
                dr["Price"] = item.Price;
                dr["Total"] = item.Total;
                dr["Rem_Val"] = item.Rem_Val;

                sum = sum + Convert.ToDouble(item.LCQuantity);
                sumval = sumval + Convert.ToDouble(item.Total);
                dt.Rows.Add(dr);
                //dt.Columns.Add(dc);

            }
            // START: To have total quantity based on accslno (for last accslno)
            dr = dt.NewRow();
            dr["LCNo"] = " ";
            dr["LCIssueDate"] = " ";
            dr["PINO"] = " ";
            dr["PIDate"] = " ";
            dr["CoverNodeNo"] = " ";
            dr["CoverNodeDate"] = " ";
            dr["ExpiryDate"] = " ";
            dr["LastShipmentDate"] = " ";
            dr["BankName"] = " ";
            dr["NameOfBeneficiary"] = " ";
            dr["LCutilization"] = " ";
            dr["InsurenceName"] = " ";
            dr["Premium"] = " ";
            dr["ItemType"] = " ";
            dr["ItemName"] = " ";
            dr["Unit"] = " ";
            dr["LCQuantity"] = tempsum;
            dr["Inv_Qty"] = " ";
            dr["Remaining"] = remsum;
            dr["Price"] = " ";
            dr["Total"] = tempval;
            dr["Rem_Val"] = remval;
            dt.Rows.Add(dr);
            // END


            dr = dt.NewRow();
            dr["LCNo"] = " ";
            dr["LCIssueDate"] = " ";
            dr["PINO"] = " ";
            dr["PIDate"] = " ";
            dr["CoverNodeNo"] = " ";
            dr["CoverNodeDate"] = " ";
            dr["ExpiryDate"] = " ";
            dr["LastShipmentDate"] = " ";
            dr["BankName"] = " ";
            dr["NameOfBeneficiary"] = " ";
            dr["LCutilization"] = " ";
            dr["InsurenceName"] = " ";
            dr["Premium"] = " ";
            dr["ItemType"] = " ";
            dr["ItemName"] = " ";
            dr["Unit"] = " ";
            dr["LCQuantity"] = sum;
            dr["Inv_Qty"] = " ";
            dr["Remaining"] = remsum;
            dr["Price"] = " ";
            dr["Total"] = sumval;
            dr["Rem_Val"] = remval;
            dt.Rows.Add(dr);


            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Entry Date")
        {
            var st = from s in db.LCItemRemaining_Views
                     where s.InsertDate.Value.Date >= DateTime.Parse(txtfromdate.Text) && s.InsertDate.Value.Date <= DateTime.Parse(txttodate.Text)
                     select new { s.LCNo, s.LCIssueDate, s.PINO, s.PIDate, s.CoverNodeNo, s.CoverNodeDate, s.ExpiryDate, s.LastShipmentDate, s.SupplierName, s.BankName, s.NameOfBeneficiary, s.LCutilization, s.InsurenceName, s.Premium, s.ItemType, s.ItemName, s.Unit, s.LCQuantity, Inv_Qty = s.Quantity, s.Remaining, s.Price, Total = s.LCQuantity * s.Price, Rem_Val = s.Quantity * s.Remaining };
            dt.Clear();
            double sum = 0;
            double sumval = 0;
            string lc_no = "";
            double tempsum = 0;
            double remsum = 0;
            double tempval = 0;
            double remval = 0;
            foreach (var item in st)
            {
                // Console.WriteLine("ItemCode: {0},Buyer: {1}, Size: {2}, Weight: {3}, Design: {4}",item.Item_Code,item.Buyer,item.Size,item.Weight,item.Design);
                // START: To have total quantity based on accslno
                if (lc_no != item.LCNo)
                {
                    if (tempsum != 0)
                    {
                        dr = dt.NewRow();
                        dr["LCNo"] = " ";
                        dr["LCIssueDate"] = " ";
                        dr["PINO"] = " ";
                        dr["PIDate"] = " ";
                        dr["CoverNodeNo"] = " ";
                        dr["CoverNodeDate"] = " ";
                        dr["ExpiryDate"] = " ";
                        dr["LastShipmentDate"] = " ";
                        dr["BankName"] = " ";
                        dr["NameOfBeneficiary"] = " ";
                        dr["LCutilization"] = " ";
                        dr["InsurenceName"] = " ";
                        dr["Premium"] = " ";
                        dr["ItemType"] = " ";
                        dr["ItemName"] = " ";
                        dr["Unit"] = " ";
                        dr["LCQuantity"] = tempsum;
                        dr["Inv_Qty"] = " ";
                        dr["Remaining"] = remsum;
                        dr["Price"] = " ";
                        dr["Total"] = tempval;
                        dr["Rem_Val"] = remval;
                        dt.Rows.Add(dr);
                    }
                    lc_no = item.LCNo;
                    remsum = Convert.ToDouble(item.Remaining);
                    tempsum = Convert.ToDouble(item.LCQuantity);
                    tempval = Convert.ToDouble(item.Total);
                    remval = Convert.ToDouble(item.Rem_Val);
                }
                else
                {
                    remsum = remsum + Convert.ToDouble(item.Remaining);
                    tempsum = tempsum + Convert.ToDouble(item.LCQuantity);
                    tempval = tempval + Convert.ToDouble(item.Total);
                    remval = remval + Convert.ToDouble(item.Rem_Val);
                }
                // END   s.GRNNO,s.Grndate,s.Project,o.ChallanNo,w.QtyWo,g.QtyGrn,s.Approval,g.WOSL,g.grnID };
                dr = dt.NewRow();
                dr["LCNo"] = item.LCNo;
                dr["LCIssueDate"] = item.LCIssueDate;
                dr["PINO"] = item.PINO;
                dr["PIDate"] = item.PIDate;
                dr["CoverNodeNo"] = item.CoverNodeNo;
                dr["CoverNodeDate"] = item.CoverNodeDate;
                dr["ExpiryDate"] = item.ExpiryDate;
                dr["LastShipmentDate"] = item.LastShipmentDate;
                dr["BankName"] = item.BankName;
                dr["NameOfBeneficiary"] = item.NameOfBeneficiary;
                dr["LCutilization"] = item.LCutilization;
                dr["InsurenceName"] = item.InsurenceName;
                dr["Premium"] = item.Premium;
                dr["ItemType"] = item.ItemType;
                dr["ItemName"] = item.ItemName;
                dr["Unit"] = item.Unit;
                dr["LCQuantity"] = item.LCQuantity;
                dr["Inv_Qty"] = item.Inv_Qty;
                dr["Remaining"] = item.Remaining;
                dr["Price"] = item.Price;
                dr["Total"] = item.Total;
                dr["Rem_Val"] = item.Rem_Val;

                sum = sum + Convert.ToDouble(item.LCQuantity);
                sumval = sumval + Convert.ToDouble(item.Total);
                dt.Rows.Add(dr);
                //dt.Columns.Add(dc);

            }
            // START: To have total quantity based on accslno (for last accslno)
            dr = dt.NewRow();
            dr["LCNo"] = " ";
            dr["LCIssueDate"] = " ";
            dr["PINO"] = " ";
            dr["PIDate"] = " ";
            dr["CoverNodeNo"] = " ";
            dr["CoverNodeDate"] = " ";
            dr["ExpiryDate"] = " ";
            dr["LastShipmentDate"] = " ";
            dr["BankName"] = " ";
            dr["NameOfBeneficiary"] = " ";
            dr["LCutilization"] = " ";
            dr["InsurenceName"] = " ";
            dr["Premium"] = " ";
            dr["ItemType"] = " ";
            dr["ItemName"] = " ";
            dr["Unit"] = " ";
            dr["LCQuantity"] = tempsum;
            dr["Inv_Qty"] = " ";
            dr["Remaining"] = remsum;
            dr["Price"] = " ";
            dr["Total"] = tempval;
            dr["Rem_Val"] = remval;
            dt.Rows.Add(dr);
            // END


            dr = dt.NewRow();
            dr["LCNo"] = " ";
            dr["LCIssueDate"] = " ";
            dr["PINO"] = " ";
            dr["PIDate"] = " ";
            dr["CoverNodeNo"] = " ";
            dr["CoverNodeDate"] = " ";
            dr["ExpiryDate"] = " ";
            dr["LastShipmentDate"] = " ";
            dr["BankName"] = " ";
            dr["NameOfBeneficiary"] = " ";
            dr["LCutilization"] = " ";
            dr["InsurenceName"] = " ";
            dr["Premium"] = " ";
            dr["ItemType"] = " ";
            dr["ItemName"] = " ";
            dr["Unit"] = " ";
            dr["LCQuantity"] = sum;
            dr["Inv_Qty"] = " ";
            dr["Remaining"] = remsum;
            dr["Price"] = " ";
            dr["Total"] = sumval;
            dr["Rem_Val"] = remval;
            dt.Rows.Add(dr);


            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Expiry Date")
        {
            var st = from s in db.LCItemRemaining_Views
                     where s.ExpiryDate >= DateTime.Parse(txtfromdate.Text) && s.ExpiryDate <= DateTime.Parse(txttodate.Text)
                     select new { s.LCNo, s.LCIssueDate, s.PINO, s.PIDate, s.CoverNodeNo, s.CoverNodeDate, s.ExpiryDate, s.LastShipmentDate, s.SupplierName, s.BankName, s.NameOfBeneficiary, s.LCutilization, s.InsurenceName, s.Premium, s.ItemType, s.ItemName, s.Unit, s.LCQuantity, Inv_Qty = s.Quantity, s.Remaining, s.Price, Total = s.LCQuantity * s.Price, Rem_Val = s.Quantity * s.Remaining };
            dt.Clear();
            double sum = 0;
            double sumval = 0;
            string lc_no = "";
            double tempsum = 0;
            double remsum = 0;
            double tempval = 0;
            double remval = 0;
            foreach (var item in st)
            {
                // Console.WriteLine("ItemCode: {0},Buyer: {1}, Size: {2}, Weight: {3}, Design: {4}",item.Item_Code,item.Buyer,item.Size,item.Weight,item.Design);
                // START: To have total quantity based on accslno
                if (lc_no != item.LCNo)
                {
                    if (tempsum != 0)
                    {
                        dr = dt.NewRow();
                        dr["LCNo"] = " ";
                        dr["LCIssueDate"] = " ";
                        dr["PINO"] = " ";
                        dr["PIDate"] = " ";
                        dr["CoverNodeNo"] = " ";
                        dr["CoverNodeDate"] = " ";
                        dr["ExpiryDate"] = " ";
                        dr["LastShipmentDate"] = " ";
                        dr["BankName"] = " ";
                        dr["NameOfBeneficiary"] = " ";
                        dr["LCutilization"] = " ";
                        dr["InsurenceName"] = " ";
                        dr["Premium"] = " ";
                        dr["ItemType"] = " ";
                        dr["ItemName"] = " ";
                        dr["Unit"] = " ";
                        dr["LCQuantity"] = tempsum;
                        dr["Inv_Qty"] = " ";
                        dr["Remaining"] = remsum;
                        dr["Price"] = " ";
                        dr["Total"] = tempval;
                        dr["Rem_Val"] = remval;
                        dt.Rows.Add(dr);
                    }
                    lc_no = item.LCNo;
                    remsum = Convert.ToDouble(item.Remaining);
                    tempsum = Convert.ToDouble(item.LCQuantity);
                    tempval = Convert.ToDouble(item.Total);
                    remval = Convert.ToDouble(item.Rem_Val);
                }
                else
                {
                    remsum = remsum + Convert.ToDouble(item.Remaining);
                    tempsum = tempsum + Convert.ToDouble(item.LCQuantity);
                    tempval = tempval + Convert.ToDouble(item.Total);
                    remval = remval + Convert.ToDouble(item.Rem_Val);
                }
                // END   s.GRNNO,s.Grndate,s.Project,o.ChallanNo,w.QtyWo,g.QtyGrn,s.Approval,g.WOSL,g.grnID };
                dr = dt.NewRow();
                dr["LCNo"] = item.LCNo;
                dr["LCIssueDate"] = item.LCIssueDate;
                dr["PINO"] = item.PINO;
                dr["PIDate"] = item.PIDate;
                dr["CoverNodeNo"] = item.CoverNodeNo;
                dr["CoverNodeDate"] = item.CoverNodeDate;
                dr["ExpiryDate"] = item.ExpiryDate;
                dr["LastShipmentDate"] = item.LastShipmentDate;
                dr["BankName"] = item.BankName;
                dr["NameOfBeneficiary"] = item.NameOfBeneficiary;
                dr["LCutilization"] = item.LCutilization;
                dr["InsurenceName"] = item.InsurenceName;
                dr["Premium"] = item.Premium;
                dr["ItemType"] = item.ItemType;
                dr["ItemName"] = item.ItemName;
                dr["Unit"] = item.Unit;
                dr["LCQuantity"] = item.LCQuantity;
                dr["Inv_Qty"] = item.Inv_Qty;
                dr["Remaining"] = item.Remaining;
                dr["Price"] = item.Price;
                dr["Total"] = item.Total;
                dr["Rem_Val"] = item.Rem_Val;

                sum = sum + Convert.ToDouble(item.LCQuantity);
                sumval = sumval + Convert.ToDouble(item.Total);
                dt.Rows.Add(dr);
                //dt.Columns.Add(dc);

            }
            // START: To have total quantity based on accslno (for last accslno)
            dr = dt.NewRow();
            dr["LCNo"] = " ";
            dr["LCIssueDate"] = " ";
            dr["PINO"] = " ";
            dr["PIDate"] = " ";
            dr["CoverNodeNo"] = " ";
            dr["CoverNodeDate"] = " ";
            dr["ExpiryDate"] = " ";
            dr["LastShipmentDate"] = " ";
            dr["BankName"] = " ";
            dr["NameOfBeneficiary"] = " ";
            dr["LCutilization"] = " ";
            dr["InsurenceName"] = " ";
            dr["Premium"] = " ";
            dr["ItemType"] = " ";
            dr["ItemName"] = " ";
            dr["Unit"] = " ";
            dr["LCQuantity"] = tempsum;
            dr["Inv_Qty"] = " ";
            dr["Remaining"] = remsum;
            dr["Price"] = " ";
            dr["Total"] = tempval;
            dr["Rem_Val"] = remval;
            dt.Rows.Add(dr);
            // END


            dr = dt.NewRow();
            dr["LCNo"] = " ";
            dr["LCIssueDate"] = " ";
            dr["PINO"] = " ";
            dr["PIDate"] = " ";
            dr["CoverNodeNo"] = " ";
            dr["CoverNodeDate"] = " ";
            dr["ExpiryDate"] = " ";
            dr["LastShipmentDate"] = " ";
            dr["BankName"] = " ";
            dr["NameOfBeneficiary"] = " ";
            dr["LCutilization"] = " ";
            dr["InsurenceName"] = " ";
            dr["Premium"] = " ";
            dr["ItemType"] = " ";
            dr["ItemName"] = " ";
            dr["Unit"] = " ";
            dr["LCQuantity"] = sum;
            dr["Inv_Qty"] = " ";
            dr["Remaining"] = remsum;
            dr["Price"] = " ";
            dr["Total"] = sumval;
            dr["Rem_Val"] = remval;
            dt.Rows.Add(dr);

            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Bank Name")
        {
            var st = from s in db.LCItemRemaining_Views
                     where s.BankName== txtno.Text && s.LCIssueDate >= DateTime.Parse(txtfromdate.Text) && s.LCIssueDate <= DateTime.Parse(txttodate.Text)
                     select new { s.LCNo, s.LCIssueDate, s.PINO, s.PIDate, s.CoverNodeNo, s.CoverNodeDate, s.ExpiryDate, s.LastShipmentDate, s.SupplierName, s.BankName, s.NameOfBeneficiary, s.LCutilization, s.InsurenceName, s.Premium, s.ItemType, s.ItemName, s.Unit, s.LCQuantity, Inv_Qty = s.Quantity, s.Remaining, s.Price, Total = s.LCQuantity * s.Price, Rem_Val = s.Quantity * s.Remaining };
            dt.Clear();
            double sum = 0;
            double sumval = 0;
            string lc_no = "";
            double tempsum = 0;
            double remsum = 0;
            double tempval = 0;
            double remval = 0;
            foreach (var item in st)
            {
                // Console.WriteLine("ItemCode: {0},Buyer: {1}, Size: {2}, Weight: {3}, Design: {4}",item.Item_Code,item.Buyer,item.Size,item.Weight,item.Design);
                // START: To have total quantity based on accslno
                if (lc_no != item.LCNo)
                {
                    if (tempsum != 0)
                    {
                        dr = dt.NewRow();
                        dr["LCNo"] = " ";
                        dr["LCIssueDate"] = " ";
                        dr["PINO"] = " ";
                        dr["PIDate"] = " ";
                        dr["CoverNodeNo"] = " ";
                        dr["CoverNodeDate"] = " ";
                        dr["ExpiryDate"] = " ";
                        dr["LastShipmentDate"] = " ";
                        dr["BankName"] = " ";
                        dr["NameOfBeneficiary"] = " ";
                        dr["LCutilization"] = " ";
                        dr["InsurenceName"] = " ";
                        dr["Premium"] = " ";
                        dr["ItemType"] = " ";
                        dr["ItemName"] = " ";
                        dr["Unit"] = " ";
                        dr["LCQuantity"] = tempsum;
                        dr["Inv_Qty"] = " ";
                        dr["Remaining"] = remsum;
                        dr["Price"] = " ";
                        dr["Total"] = tempval;
                        dr["Rem_Val"] = remval;
                        dt.Rows.Add(dr);
                    }
                    lc_no = item.LCNo;
                    remsum = Convert.ToDouble(item.Remaining);
                    tempsum = Convert.ToDouble(item.LCQuantity);
                    tempval = Convert.ToDouble(item.Total);
                    remval = Convert.ToDouble(item.Rem_Val);
                }
                else
                {
                    remsum = remsum + Convert.ToDouble(item.Remaining);
                    tempsum = tempsum + Convert.ToDouble(item.LCQuantity);
                    tempval = tempval + Convert.ToDouble(item.Total);
                    remval = remval + Convert.ToDouble(item.Rem_Val);
                }
                // END   s.GRNNO,s.Grndate,s.Project,o.ChallanNo,w.QtyWo,g.QtyGrn,s.Approval,g.WOSL,g.grnID };
                dr = dt.NewRow();
                dr["LCNo"] = item.LCNo;
                dr["LCIssueDate"] = item.LCIssueDate;
                dr["PINO"] = item.PINO;
                dr["PIDate"] = item.PIDate;
                dr["CoverNodeNo"] = item.CoverNodeNo;
                dr["CoverNodeDate"] = item.CoverNodeDate;
                dr["ExpiryDate"] = item.ExpiryDate;
                dr["LastShipmentDate"] = item.LastShipmentDate;
                dr["BankName"] = item.BankName;
                dr["NameOfBeneficiary"] = item.NameOfBeneficiary;
                dr["LCutilization"] = item.LCutilization;
                dr["InsurenceName"] = item.InsurenceName;
                dr["Premium"] = item.Premium;
                dr["ItemType"] = item.ItemType;
                dr["ItemName"] = item.ItemName;
                dr["Unit"] = item.Unit;
                dr["LCQuantity"] = item.LCQuantity;
                dr["Inv_Qty"] = item.Inv_Qty;
                dr["Remaining"] = item.Remaining;
                dr["Price"] = item.Price;
                dr["Total"] = item.Total;
                dr["Rem_Val"] = item.Rem_Val;

                sum = sum + Convert.ToDouble(item.LCQuantity);
                sumval = sumval + Convert.ToDouble(item.Total);
                dt.Rows.Add(dr);
                //dt.Columns.Add(dc);

            }
            // START: To have total quantity based on accslno (for last accslno)
            dr = dt.NewRow();
            dr["LCNo"] = " ";
            dr["LCIssueDate"] = " ";
            dr["PINO"] = " ";
            dr["PIDate"] = " ";
            dr["CoverNodeNo"] = " ";
            dr["CoverNodeDate"] = " ";
            dr["ExpiryDate"] = " ";
            dr["LastShipmentDate"] = " ";
            dr["BankName"] = " ";
            dr["NameOfBeneficiary"] = " ";
            dr["LCutilization"] = " ";
            dr["InsurenceName"] = " ";
            dr["Premium"] = " ";
            dr["ItemType"] = " ";
            dr["ItemName"] = " ";
            dr["Unit"] = " ";
            dr["LCQuantity"] = tempsum;
            dr["Inv_Qty"] = " ";
            dr["Remaining"] = remsum;
            dr["Price"] = " ";
            dr["Total"] = tempval;
            dr["Rem_Val"] = remval;
            dt.Rows.Add(dr);
            // END


            dr = dt.NewRow();
            dr["LCNo"] = " ";
            dr["LCIssueDate"] = " ";
            dr["PINO"] = " ";
            dr["PIDate"] = " ";
            dr["CoverNodeNo"] = " ";
            dr["CoverNodeDate"] = " ";
            dr["ExpiryDate"] = " ";
            dr["LastShipmentDate"] = " ";
            dr["BankName"] = " ";
            dr["NameOfBeneficiary"] = " ";
            dr["LCutilization"] = " ";
            dr["InsurenceName"] = " ";
            dr["Premium"] = " ";
            dr["ItemType"] = " ";
            dr["ItemName"] = " ";
            dr["Unit"] = " ";
            dr["LCQuantity"] = sum;
            dr["Inv_Qty"] = " ";
            dr["Remaining"] = remsum;
            dr["Price"] = " ";
            dr["Total"] = sumval;
            dr["Rem_Val"] = remval;
            dt.Rows.Add(dr);


            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        //required to avoid the run time error "  
        //Control 'GridView1' of type 'Grid View' must be placed inside a form tag with runat=server."  
    }
    protected void LinkButton5_Click(object sender, EventArgs e)
    {
        Response.Clear();
        Response.Buffer = true;
        Response.ContentType = "application/ms-excel";
        Response.AddHeader("content-disposition", string.Format("attachment;filename={0}.xls", "selectedrows"));
        Response.Charset = "";
        System.IO.StringWriter stringwriter = new StringWriter();
        HtmlTextWriter htmlwriter = new HtmlTextWriter(stringwriter);
        GridView1.RenderControl(htmlwriter);
        Response.Write(stringwriter.ToString());
        Response.End();
    }
}