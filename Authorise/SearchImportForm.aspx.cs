using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;

public partial class Authorise_SearchImportForm : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            lblno.Text = "BOE NO";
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
        dc = new DataColumn("InvNo");
        dt.Columns.Add(dc);
        dc = new DataColumn("BondNo");
        dt.Columns.Add(dc);
        dc = new DataColumn("BondDate");
        dt.Columns.Add(dc);
        dc = new DataColumn("File_No");
        dt.Columns.Add(dc);
        dc = new DataColumn("BillEntryNo");
        dt.Columns.Add(dc);
        dc = new DataColumn("LC_Doc");
        dt.Columns.Add(dc);
        dc = new DataColumn("SuppName");
        dt.Columns.Add(dc);

        //newly Added
        dc = new DataColumn("CNF_Agent");
        dt.Columns.Add(dc);
        dc = new DataColumn("SourceOfCountry");
        dt.Columns.Add(dc);
        dc = new DataColumn("BLNo");
        dt.Columns.Add(dc);
        dc = new DataColumn("BL_Date");
        dt.Columns.Add(dc);
        dc = new DataColumn("Vess_FLT_Truck");
        dt.Columns.Add(dc);
        dc = new DataColumn("Bank_Ref");
        dt.Columns.Add(dc);
        dc = new DataColumn("Bank_Ref_Date");
        dt.Columns.Add(dc);
        dc = new DataColumn("ModeOfPayment");
        dt.Columns.Add(dc);
        dc = new DataColumn("MOP_Date");
        dt.Columns.Add(dc);
        dc = new DataColumn("CNF_Bill");
        dt.Columns.Add(dc);
        dc = new DataColumn("ReadOutStatus");
        dt.Columns.Add(dc);
        //New Till Now

        dc = new DataColumn("ItemName");
        dt.Columns.Add(dc);
        dc = new DataColumn("Quantity");
        dt.Columns.Add(dc);
        dc = new DataColumn("GrnQty");
        dt.Columns.Add(dc);
        dc = new DataColumn("RemainingGRN");
        dt.Columns.Add(dc);

        dc = new DataColumn("Price");
        dt.Columns.Add(dc);
        dc = new DataColumn("Inv_Val");
        dt.Columns.Add(dc);
        dc = new DataColumn("RemainingVal");
        dt.Columns.Add(dc);

    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        TempTable();
        if (RadioButtonList1.SelectedValue == "BILL ENTRY NO")
        {
            var st = from s in db.ImportItemRemaining_Views
                     where s.BillEntryNo == txtno.Text
                     select new {s.InvNo, s.BondNo, BondDate=s.BondDate, s.File_No, s.BillEntryNo, s.LC_Doc, s.SuppName,s.CNF_Agent,s.SourceOfCountry,s.BLNo,s.BL_Date,s.Vess_FLT_Truck,s.Bank_Ref,s.Bank_Ref_Date,s.ModeOfPayment,s.MOP_Date,s.CNF_Bill,s.ReadOutStatus, s.ItemName, s.Quantity,s.GrnQty,s.RemainingGRN,  s.Price, Inv_Val=s.Quantity *s.Price, RemainingVal =s.RemainingGRN*s.Price};
            dt.Clear();

            double sum = 0;
            double sumval = 0;
            string temitem = "";
            double tempsum = 0;
            double remsum = 0;
            double tempval = 0;
            double remval = 0;
            foreach (var item in st)
            {
                // Console.WriteLine("ItemCode: {0},Buyer: {1}, Size: {2}, Weight: {3}, Design: {4}",item.Item_Code,item.Buyer,item.Size,item.Weight,item.Design);
                // START: To have total quantity based on accslno
                if (temitem != item.LC_Doc)
                {
                    if (tempsum != 0)
                    {
                        dr = dt.NewRow();
                        dr["InvNo"] = " ";
                        dr["BondNo"] = " ";
                        dr["BondDate"] = "";
                        dr["File_No"] = " ";
                        dr["BillEntryNo"] = " ";
                        dr["LC_Doc"] = " ";
                        dr["SuppName"] = " ";
                        dr["CNF_Agent"] = " ";
                        dr["SourceOfCountry"] = " ";
                        dr["BLNo"] = " ";
                        dr["BL_Date"] = "";
                        dr["Vess_FLT_Truck"] = " ";
                        dr["Bank_Ref"] = " ";
                        dr["Bank_Ref_Date"] = "";
                        dr["ModeOfPayment"] = " ";
                        dr["MOP_Date"] = "";
                        dr["CNF_Bill"] = " ";
                        dr["ReadOutStatus"] = " ";
                        dr["ItemName"] = " ";
                        dr["Quantity"] = tempsum;
                        dr["GrnQty"] = " ";
                        dr["RemainingGRN"] = " ";
                        dr["Price"] = " ";
                        dr["Inv_Val"] = " ";
                        dr["RemainingVal"] = " ";
                        dt.Rows.Add(dr);

                    }
                    temitem = item.LC_Doc;
                    remsum = Convert.ToDouble(item.RemainingGRN);
                    tempsum = Convert.ToDouble(item.Quantity);
                    tempval = Convert.ToDouble(item.Inv_Val);
                    remval = Convert.ToDouble(item.RemainingVal);
                }
                else
                {
                    remsum = remsum + Convert.ToDouble(item.RemainingGRN);
                    tempsum = tempsum + Convert.ToDouble(item.Quantity);
                    tempval = tempval + Convert.ToDouble(item.Inv_Val);
                    remval = remval + Convert.ToDouble(item.RemainingVal);
                }
                // END   s.GRNNO,s.Grndate,s.Project,o.ChallanNo,w.QtyWo,g.QtyGrn,s.Approval,g.WOSL,g.grnID };
                dr = dt.NewRow();
                dr["InvNo"] = item.InvNo;
                dr["BondNo"] = item.BondNo;
                dr["BondDate"] = item.BondDate;
                dr["File_No"] = item.File_No;
                dr["BillEntryNo"] = item.BillEntryNo;
                dr["LC_Doc"] = item.LC_Doc;
                dr["SuppName"] = item.SuppName;
                dr["CNF_Agent"] = item.CNF_Agent;
                dr["SourceOfCountry"] = item.SourceOfCountry;
                dr["BLNo"] = item.BLNo;
                dr["BL_Date"] = item.BL_Date;
                dr["Vess_FLT_Truck"] = item.Vess_FLT_Truck;
                dr["Bank_Ref"] = item.Bank_Ref;
                dr["Bank_Ref_Date"] = item.Bank_Ref_Date;
                dr["ModeOfPayment"] = item.ModeOfPayment;
                dr["MOP_Date"] = item.MOP_Date;
                dr["CNF_Bill"] = item.CNF_Bill;
                dr["ReadOutStatus"] = item.ReadOutStatus;
                dr["ItemName"] = item.ItemName;
                dr["Quantity"] = item.Quantity;
                dr["GrnQty"] = item.GrnQty;
                dr["RemainingGRN"] = item.RemainingGRN;
                dr["Price"] = item.Price;
                dr["Inv_Val"] = item.Inv_Val;
                dr["RemainingVal"] = item.RemainingVal;
                sum = sum + Convert.ToDouble(item.Quantity);
                sumval = sumval + Convert.ToDouble(item.Inv_Val);
                dt.Rows.Add(dr);
                //dt.Columns.Add(dc);

            }
            // START: To have total quantity based on accslno (for last accslno)
            dr = dt.NewRow();
            dr["InvNo"] = " ";
            dr["BondNo"] = " ";
            dr["BondDate"] = " ";
            dr["File_No"] = " ";
            dr["BillEntryNo"] = " ";
            dr["LC_Doc"] = " ";
            dr["SuppName"] = " ";
            dr["CNF_Agent"] = " ";
            dr["SourceOfCountry"] = " ";
            dr["BLNo"] = " ";
            dr["BL_Date"] = " ";
            dr["Vess_FLT_Truck"] = " ";
            dr["Bank_Ref"] = " ";
            dr["Bank_Ref_Date"] = " ";
            dr["ModeOfPayment"] = " ";
            dr["MOP_Date"] = " ";
            dr["CNF_Bill"] = " ";
            dr["ReadOutStatus"] = " ";
            dr["ItemName"] = " ";
            dr["Quantity"] = tempsum;
            dr["GrnQty"] = " ";
            dr["RemainingGRN"] = remsum;
            dr["Price"] = " ";
            dr["Inv_Val"] = tempval;
            dr["RemainingVal"] = remval;
            dt.Rows.Add(dr);
            // END
        
            dr = dt.NewRow();
            dr["InvNo"] = " ";
            dr["BondNo"] = " ";
            dr["BondDate"] = " ";
            dr["File_No"] = " ";
            dr["BillEntryNo"] = " ";
            dr["LC_Doc"] = " ";
            dr["SuppName"] = " ";
            dr["CNF_Agent"] = " ";
            dr["SourceOfCountry"] = " ";
            dr["BLNo"] = " ";
            dr["BL_Date"] = " ";
            dr["Vess_FLT_Truck"] = " ";
            dr["Bank_Ref"] = " ";
            dr["Bank_Ref_Date"] = " ";
            dr["ModeOfPayment"] = " ";
            dr["MOP_Date"] = " ";
            dr["CNF_Bill"] = " ";
            dr["ReadOutStatus"] = " ";
            dr["ItemName"] = " ";
            dr["Quantity"] = sum;
            dr["GrnQty"] = " ";
            dr["RemainingGRN"] = remsum;
            dr["Price"] = " ";
            dr["Inv_Val"] = sumval;
            dr["RemainingVal"] = remval;
            dt.Rows.Add(dr);
            
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "FILE NO")
        {
            var st = from s in db.ImportItemRemaining_Views
                     where s.File_No == txtno.Text
                     select new { s.InvNo, s.BondNo, BondDate = s.BondDate, s.File_No, s.BillEntryNo, s.LC_Doc, s.SuppName, s.CNF_Agent, s.SourceOfCountry, s.BLNo, s.BL_Date, s.Vess_FLT_Truck, s.Bank_Ref, s.Bank_Ref_Date, s.ModeOfPayment, s.MOP_Date, s.CNF_Bill, s.ReadOutStatus, s.ItemName, s.Quantity, s.GrnQty, s.RemainingGRN, s.Price, Inv_Val = s.Quantity * s.Price, RemainingVal = s.RemainingGRN * s.Price };
            dt.Clear();

            double sum = 0;
            double sumval = 0;
            string temitem = "";
            double tempsum = 0;
            double remsum = 0;
            double tempval = 0;
            double remval = 0;
            foreach (var item in st)
            {
                // Console.WriteLine("ItemCode: {0},Buyer: {1}, Size: {2}, Weight: {3}, Design: {4}",item.Item_Code,item.Buyer,item.Size,item.Weight,item.Design);
                // START: To have total quantity based on accslno
                if (temitem != item.InvNo)
                {
                    if (tempsum != 0)
                    {
                        dr = dt.NewRow();
                        dr["InvNo"] = " ";
                        dr["BondNo"] = " ";
                        dr["BondDate"] = "";
                        dr["File_No"] = " ";
                        dr["BillEntryNo"] = " ";
                        dr["LC_Doc"] = " ";
                        dr["SuppName"] = " ";
                        dr["CNF_Agent"] = " ";
                        dr["SourceOfCountry"] = " ";
                        dr["BLNo"] = " ";
                        dr["BL_Date"] = "";
                        dr["Vess_FLT_Truck"] = " ";
                        dr["Bank_Ref"] = " ";
                        dr["Bank_Ref_Date"] = "";
                        dr["ModeOfPayment"] = " ";
                        dr["MOP_Date"] = "";
                        dr["CNF_Bill"] = " ";
                        dr["ReadOutStatus"] = " ";
                        dr["ItemName"] = " ";
                        dr["Quantity"] = tempsum;
                        dr["GrnQty"] = " ";
                        dr["RemainingGRN"] = " ";
                        dr["Price"] = " ";
                        dr["Inv_Val"] = " ";
                        dr["RemainingVal"] = " ";
                        dt.Rows.Add(dr);

                    }
                    temitem = item.InvNo;
                    remsum = Convert.ToDouble(item.RemainingGRN);
                    tempsum = Convert.ToDouble(item.Quantity);
                    tempval = Convert.ToDouble(item.Inv_Val);
                    remval = Convert.ToDouble(item.RemainingVal);
                }
                else
                {
                    remsum = remsum + Convert.ToDouble(item.RemainingGRN);
                    tempsum = tempsum + Convert.ToDouble(item.Quantity);
                    tempval = tempval + Convert.ToDouble(item.Inv_Val);
                    remval = remval + Convert.ToDouble(item.RemainingVal);
                }
                // END   s.GRNNO,s.Grndate,s.Project,o.ChallanNo,w.QtyWo,g.QtyGrn,s.Approval,g.WOSL,g.grnID };
                dr = dt.NewRow();
                dr["InvNo"] = item.InvNo;
                dr["BondNo"] = item.BondNo;
                dr["BondDate"] = item.BondDate;
                dr["File_No"] = item.File_No;
                dr["BillEntryNo"] = item.BillEntryNo;
                dr["LC_Doc"] = item.LC_Doc;
                dr["SuppName"] = item.SuppName;
                dr["CNF_Agent"] = item.CNF_Agent;
                dr["SourceOfCountry"] = item.SourceOfCountry;
                dr["BLNo"] = item.BLNo;
                dr["BL_Date"] = item.BL_Date;
                dr["Vess_FLT_Truck"] = item.Vess_FLT_Truck;
                dr["Bank_Ref"] = item.Bank_Ref;
                dr["Bank_Ref_Date"] = item.Bank_Ref_Date;
                dr["ModeOfPayment"] = item.ModeOfPayment;
                dr["MOP_Date"] = item.MOP_Date;
                dr["CNF_Bill"] = item.CNF_Bill;
                dr["ReadOutStatus"] = item.ReadOutStatus;
                dr["ItemName"] = item.ItemName;
                dr["Quantity"] = item.Quantity;
                dr["GrnQty"] = item.GrnQty;
                dr["RemainingGRN"] = item.RemainingGRN;
                dr["Price"] = item.Price;
                dr["Inv_Val"] = item.Inv_Val;
                dr["RemainingVal"] = item.RemainingVal;
                sum = sum + Convert.ToDouble(item.Quantity);
                sumval = sumval + Convert.ToDouble(item.Inv_Val);
                dt.Rows.Add(dr);
                //dt.Columns.Add(dc);

            }
            // START: To have total quantity based on accslno (for last accslno)
            dr = dt.NewRow();
            dr["InvNo"] = " ";
            dr["BondNo"] = " ";
            dr["BondDate"] = " ";
            dr["File_No"] = " ";
            dr["BillEntryNo"] = " ";
            dr["LC_Doc"] = " ";
            dr["SuppName"] = " ";
            dr["CNF_Agent"] = " ";
            dr["SourceOfCountry"] = " ";
            dr["BLNo"] = " ";
            dr["BL_Date"] = " ";
            dr["Vess_FLT_Truck"] = " ";
            dr["Bank_Ref"] = " ";
            dr["Bank_Ref_Date"] = " ";
            dr["ModeOfPayment"] = " ";
            dr["MOP_Date"] = " ";
            dr["CNF_Bill"] = " ";
            dr["ReadOutStatus"] = " ";
            dr["ItemName"] = " ";
            dr["Quantity"] = tempsum;
            dr["GrnQty"] = " ";
            dr["RemainingGRN"] = remsum;
            dr["Price"] = " ";
            dr["Inv_Val"] = tempval;
            dr["RemainingVal"] = remval;
            dt.Rows.Add(dr);
            // END

            dr = dt.NewRow();
            dr["InvNo"] = " ";
            dr["BondNo"] = " ";
            dr["BondDate"] = " ";
            dr["File_No"] = " ";
            dr["BillEntryNo"] = " ";
            dr["LC_Doc"] = " ";
            dr["SuppName"] = " ";
            dr["CNF_Agent"] = " ";
            dr["SourceOfCountry"] = " ";
            dr["BLNo"] = " ";
            dr["BL_Date"] = " ";
            dr["Vess_FLT_Truck"] = " ";
            dr["Bank_Ref"] = " ";
            dr["Bank_Ref_Date"] = " ";
            dr["ModeOfPayment"] = " ";
            dr["MOP_Date"] = " ";
            dr["CNF_Bill"] = " ";
            dr["ReadOutStatus"] = " ";
            dr["ItemName"] = " ";
            dr["Quantity"] = sum;
            dr["GrnQty"] = " ";
            dr["RemainingGRN"] = remsum;
            dr["Price"] = " ";
            dr["Inv_Val"] = sumval;
            dr["RemainingVal"] = remval;
            dt.Rows.Add(dr);

            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Invoice No")
        {
            var st = from s in db.ImportItemRemaining_Views
                     where s.InvNo == txtno.Text
                     select new { s.InvNo, s.BondNo, BondDate = s.BondDate, s.File_No, s.BillEntryNo, s.LC_Doc, s.SuppName, s.CNF_Agent, s.SourceOfCountry, s.BLNo, s.BL_Date, s.Vess_FLT_Truck, s.Bank_Ref, s.Bank_Ref_Date, s.ModeOfPayment, s.MOP_Date, s.CNF_Bill, s.ReadOutStatus, s.ItemName, s.Quantity, s.GrnQty, s.RemainingGRN, s.Price, Inv_Val = s.Quantity * s.Price, RemainingVal = s.RemainingGRN * s.Price };
            dt.Clear();

            double sum = 0;
            double sumval = 0;
            string temitem = "";
            double tempsum = 0;
            double remsum = 0;
            double tempval = 0;
            double remval = 0;
            foreach (var item in st)
            {
                // Console.WriteLine("ItemCode: {0},Buyer: {1}, Size: {2}, Weight: {3}, Design: {4}",item.Item_Code,item.Buyer,item.Size,item.Weight,item.Design);
                // START: To have total quantity based on accslno
                if (temitem != item.InvNo)
                {
                    if (tempsum != 0)
                    {
                        dr = dt.NewRow();
                        dr["InvNo"] = " ";
                        dr["BondNo"] = " ";
                        dr["BondDate"] = "";
                        dr["File_No"] = " ";
                        dr["BillEntryNo"] = " ";
                        dr["LC_Doc"] = " ";
                        dr["SuppName"] = " ";
                        dr["CNF_Agent"] = " ";
                        dr["SourceOfCountry"] = " ";
                        dr["BLNo"] = " ";
                        dr["BL_Date"] = "";
                        dr["Vess_FLT_Truck"] = " ";
                        dr["Bank_Ref"] = " ";
                        dr["Bank_Ref_Date"] = "";
                        dr["ModeOfPayment"] = " ";
                        dr["MOP_Date"] = "";
                        dr["CNF_Bill"] = " ";
                        dr["ReadOutStatus"] = " ";
                        dr["ItemName"] = " ";
                        dr["Quantity"] = tempsum;
                        dr["GrnQty"] = " ";
                        dr["RemainingGRN"] = " ";
                        dr["Price"] = " ";
                        dr["Inv_Val"] = " ";
                        dr["RemainingVal"] = " ";
                        dt.Rows.Add(dr);

                    }
                    temitem = item.InvNo;
                    remsum = Convert.ToDouble(item.RemainingGRN);
                    tempsum = Convert.ToDouble(item.Quantity);
                    tempval = Convert.ToDouble(item.Inv_Val);
                    remval = Convert.ToDouble(item.RemainingVal);
                }
                else
                {
                    remsum = remsum + Convert.ToDouble(item.RemainingGRN);
                    tempsum = tempsum + Convert.ToDouble(item.Quantity);
                    tempval = tempval + Convert.ToDouble(item.Inv_Val);
                    remval = remval + Convert.ToDouble(item.RemainingVal);
                }
                // END   s.GRNNO,s.Grndate,s.Project,o.ChallanNo,w.QtyWo,g.QtyGrn,s.Approval,g.WOSL,g.grnID };
                dr = dt.NewRow();
                dr["InvNo"] = item.InvNo;
                dr["BondNo"] = item.BondNo;
                dr["BondDate"] = item.BondDate;
                dr["File_No"] = item.File_No;
                dr["BillEntryNo"] = item.BillEntryNo;
                dr["LC_Doc"] = item.LC_Doc;
                dr["SuppName"] = item.SuppName;
                dr["CNF_Agent"] = item.CNF_Agent;
                dr["SourceOfCountry"] = item.SourceOfCountry;
                dr["BLNo"] = item.BLNo;
                dr["BL_Date"] = item.BL_Date;
                dr["Vess_FLT_Truck"] = item.Vess_FLT_Truck;
                dr["Bank_Ref"] = item.Bank_Ref;
                dr["Bank_Ref_Date"] = item.Bank_Ref_Date;
                dr["ModeOfPayment"] = item.ModeOfPayment;
                dr["MOP_Date"] = item.MOP_Date;
                dr["CNF_Bill"] = item.CNF_Bill;
                dr["ReadOutStatus"] = item.ReadOutStatus;
                dr["ItemName"] = item.ItemName;
                dr["Quantity"] = item.Quantity;
                dr["GrnQty"] = item.GrnQty;
                dr["RemainingGRN"] = item.RemainingGRN;
                dr["Price"] = item.Price;
                dr["Inv_Val"] = item.Inv_Val;
                dr["RemainingVal"] = item.RemainingVal;
                sum = sum + Convert.ToDouble(item.Quantity);
                sumval = sumval + Convert.ToDouble(item.Inv_Val);
                dt.Rows.Add(dr);
                //dt.Columns.Add(dc);

            }
            // START: To have total quantity based on accslno (for last accslno)
            dr = dt.NewRow();
            dr["InvNo"] = " ";
            dr["BondNo"] = " ";
            dr["BondDate"] = " ";
            dr["File_No"] = " ";
            dr["BillEntryNo"] = " ";
            dr["LC_Doc"] = " ";
            dr["SuppName"] = " ";
            dr["CNF_Agent"] = " ";
            dr["SourceOfCountry"] = " ";
            dr["BLNo"] = " ";
            dr["BL_Date"] = "";
            dr["Vess_FLT_Truck"] = " ";
            dr["Bank_Ref"] = " ";
            dr["Bank_Ref_Date"] = " ";
            dr["ModeOfPayment"] = " ";
            dr["MOP_Date"] = " ";
            dr["CNF_Bill"] = " ";
            dr["ReadOutStatus"] = " ";
            dr["ItemName"] = " ";
            dr["Quantity"] = tempsum;
            dr["GrnQty"] = " ";
            dr["RemainingGRN"] = remsum;
            dr["Price"] = " ";
            dr["Inv_Val"] = tempval;
            dr["RemainingVal"] = remval;
            dt.Rows.Add(dr);
            // END

            dr = dt.NewRow();
            dr["InvNo"] = " ";
            dr["BondNo"] = " ";
            dr["BondDate"] = " ";
            dr["File_No"] = " ";
            dr["BillEntryNo"] = " ";
            dr["LC_Doc"] = " ";
            dr["SuppName"] = " ";
            dr["CNF_Agent"] = " ";
            dr["SourceOfCountry"] = " ";
            dr["BLNo"] = " ";
            dr["BL_Date"] = " ";
            dr["Vess_FLT_Truck"] = " ";
            dr["Bank_Ref"] = " ";
            dr["Bank_Ref_Date"] = " ";
            dr["ModeOfPayment"] = " ";
            dr["MOP_Date"] = " ";
            dr["CNF_Bill"] = " ";
            dr["ReadOutStatus"] = " ";
            dr["ItemName"] = " ";
            dr["Quantity"] = sum;
            dr["GrnQty"] = " ";
            dr["RemainingGRN"] = remsum;
            dr["Price"] = " ";
            dr["Inv_Val"] = sumval;
            dr["RemainingVal"] = remval;
            dt.Rows.Add(dr);

            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Supplier")
        {
            var st = from s in db.ImportItemRemaining_Views
                     where s.SuppName== Dropsupplier.SelectedValue && s.InvDate >= DateTime.Parse(txtfromdate.Text) && s.InvDate <= DateTime.Parse(txttodate.Text)
                     orderby s.LC_Doc ascending
                     select new { s.InvNo, s.BondNo, BondDate = s.BondDate, s.File_No, s.BillEntryNo, s.LC_Doc, s.SuppName, s.CNF_Agent, s.SourceOfCountry, s.BLNo, s.BL_Date, s.Vess_FLT_Truck, s.Bank_Ref, s.Bank_Ref_Date, s.ModeOfPayment, s.MOP_Date, s.CNF_Bill, s.ReadOutStatus, s.ItemName, s.Quantity, s.GrnQty, s.RemainingGRN, s.Price, Inv_Val = s.Quantity * s.Price, RemainingVal = s.RemainingGRN * s.Price };
            dt.Clear();

            double sum = 0;
            double sumval = 0;
            string temitem = "";
            double tempsum = 0;
            double remsum = 0;
            double tempval = 0;
            double remval = 0;
            foreach (var item in st)
            {
                // Console.WriteLine("ItemCode: {0},Buyer: {1}, Size: {2}, Weight: {3}, Design: {4}",item.Item_Code,item.Buyer,item.Size,item.Weight,item.Design);
                // START: To have total quantity based on accslno
                if (temitem != item.LC_Doc)
                {
                    if (tempsum != 0)
                    {
                        dr = dt.NewRow();
                        dr["InvNo"] = " ";
                        dr["BondNo"] = " ";
                        dr["BondDate"] = "";
                        dr["File_No"] = " ";
                        dr["BillEntryNo"] = " ";
                        dr["LC_Doc"] = " ";
                        dr["SuppName"] = " ";
                        dr["CNF_Agent"] = " ";
                        dr["SourceOfCountry"] = " ";
                        dr["BLNo"] = " ";
                        dr["BL_Date"] = "";
                        dr["Vess_FLT_Truck"] = " ";
                        dr["Bank_Ref"] = " ";
                        dr["Bank_Ref_Date"] = "";
                        dr["ModeOfPayment"] = " ";
                        dr["MOP_Date"] = "";
                        dr["CNF_Bill"] = " ";
                        dr["ReadOutStatus"] = " ";
                        dr["ItemName"] = " ";
                        dr["Quantity"] = tempsum;
                        dr["GrnQty"] = " ";
                        dr["RemainingGRN"] = " ";
                        dr["Price"] = " ";
                        dr["Inv_Val"] = " ";
                        dr["RemainingVal"] = " ";
                        dt.Rows.Add(dr);

                    }
                    temitem = item.LC_Doc;
                    remsum = Convert.ToDouble(item.RemainingGRN);
                    tempsum = Convert.ToDouble(item.Quantity);
                    tempval = Convert.ToDouble(item.Inv_Val);
                    remval = Convert.ToDouble(item.RemainingVal);
                }
                else
                {
                    remsum = remsum + Convert.ToDouble(item.RemainingGRN);
                    tempsum = tempsum + Convert.ToDouble(item.Quantity);
                    tempval = tempval + Convert.ToDouble(item.Inv_Val);
                    remval = remval + Convert.ToDouble(item.RemainingVal);
                }
                // END   s.GRNNO,s.Grndate,s.Project,o.ChallanNo,w.QtyWo,g.QtyGrn,s.Approval,g.WOSL,g.grnID };
                dr = dt.NewRow();
                dr["InvNo"] = item.InvNo;
                dr["BondNo"] = item.BondNo;
                dr["BondDate"] = item.BondDate;
                dr["File_No"] = item.File_No;
                dr["BillEntryNo"] = item.BillEntryNo;
                dr["LC_Doc"] = item.LC_Doc;
                dr["SuppName"] = item.SuppName;
                dr["CNF_Agent"] = item.CNF_Agent;
                dr["SourceOfCountry"] = item.SourceOfCountry;
                dr["BLNo"] = item.BLNo;
                dr["BL_Date"] = item.BL_Date;
                dr["Vess_FLT_Truck"] = item.Vess_FLT_Truck;
                dr["Bank_Ref"] = item.Bank_Ref;
                dr["Bank_Ref_Date"] = item.Bank_Ref_Date;
                dr["ModeOfPayment"] = item.ModeOfPayment;
                dr["MOP_Date"] = item.MOP_Date;
                dr["CNF_Bill"] = item.CNF_Bill;
                dr["ReadOutStatus"] = item.ReadOutStatus;
                dr["ItemName"] = item.ItemName;
                dr["Quantity"] = item.Quantity;
                dr["GrnQty"] = item.GrnQty;
                dr["RemainingGRN"] = item.RemainingGRN;
                dr["Price"] = item.Price;
                dr["Inv_Val"] = item.Inv_Val;
                dr["RemainingVal"] = item.RemainingVal;
                sum = sum + Convert.ToDouble(item.Quantity);
                sumval = sumval + Convert.ToDouble(item.Inv_Val);
                dt.Rows.Add(dr);
                //dt.Columns.Add(dc);

            }
            // START: To have total quantity based on accslno (for last accslno)
            dr = dt.NewRow();
            dr["InvNo"] = " ";
            dr["BondNo"] = " ";
            dr["BondDate"] = " ";
            dr["File_No"] = " ";
            dr["BillEntryNo"] = " ";
            dr["LC_Doc"] = " ";
            dr["SuppName"] = " ";
            dr["CNF_Agent"] = " ";
            dr["SourceOfCountry"] = " ";
            dr["BLNo"] = " ";
            dr["BL_Date"] = "";
            dr["Vess_FLT_Truck"] = " ";
            dr["Bank_Ref"] = " ";
            dr["Bank_Ref_Date"] = " ";
            dr["ModeOfPayment"] = " ";
            dr["MOP_Date"] = " ";
            dr["CNF_Bill"] = " ";
            dr["ReadOutStatus"] = " ";
            dr["ItemName"] = " ";
            dr["Quantity"] = tempsum;
            dr["GrnQty"] = " ";
            dr["RemainingGRN"] = remsum;
            dr["Price"] = " ";
            dr["Inv_Val"] = tempval;
            dr["RemainingVal"] = remval;
            dt.Rows.Add(dr);
            // END

            dr = dt.NewRow();
            dr["InvNo"] = " ";
            dr["BondNo"] = " ";
            dr["BondDate"] = " ";
            dr["File_No"] = " ";
            dr["BillEntryNo"] = " ";
            dr["LC_Doc"] = " ";
            dr["SuppName"] = " ";
            dr["CNF_Agent"] = " ";
            dr["SourceOfCountry"] = " ";
            dr["BLNo"] = " ";
            dr["BL_Date"] = " ";
            dr["Vess_FLT_Truck"] = " ";
            dr["Bank_Ref"] = " ";
            dr["Bank_Ref_Date"] = " ";
            dr["ModeOfPayment"] = " ";
            dr["MOP_Date"] = " ";
            dr["CNF_Bill"] = " ";
            dr["ReadOutStatus"] = " ";
            dr["ItemName"] = " ";
            dr["Quantity"] = sum;
            dr["GrnQty"] = " ";
            dr["RemainingGRN"] = remsum;
            dr["Price"] = " ";
            dr["Inv_Val"] = sumval;
            dr["RemainingVal"] = remval;
            dt.Rows.Add(dr);

            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Invoice Date")
        {
            var st = from s in db.ImportItemRemaining_Views
                     where s.InvDate >= DateTime.Parse(txtfromdate.Text) && s.InvDate <= DateTime.Parse(txttodate.Text)
                     orderby s.LC_Doc ascending
                     select new { s.InvNo, s.BondNo, BondDate = s.BondDate, s.File_No, s.BillEntryNo, s.LC_Doc, s.SuppName, s.CNF_Agent, s.SourceOfCountry, s.BLNo, s.BL_Date, s.Vess_FLT_Truck, s.Bank_Ref, s.Bank_Ref_Date, s.ModeOfPayment, s.MOP_Date, s.CNF_Bill, s.ReadOutStatus, s.ItemName, s.Quantity, s.GrnQty, s.RemainingGRN, s.Price, Inv_Val = s.Quantity * s.Price, RemainingVal = s.RemainingGRN * s.Price };
            dt.Clear();

            double sum = 0;
            double sumval = 0;
            string temitem = "";
            double tempsum = 0;
            double remsum = 0;
            double tempval = 0;
            double remval = 0;
            foreach (var item in st)
            {
                // Console.WriteLine("ItemCode: {0},Buyer: {1}, Size: {2}, Weight: {3}, Design: {4}",item.Item_Code,item.Buyer,item.Size,item.Weight,item.Design);
                // START: To have total quantity based on accslno
                if (temitem != item.LC_Doc)
                {
                    if (tempsum != 0)
                    {
                        dr = dt.NewRow();
                        dr["InvNo"] = " ";
                        dr["BondNo"] = " ";
                        dr["BondDate"] = "";
                        dr["File_No"] = " ";
                        dr["BillEntryNo"] = " ";
                        dr["LC_Doc"] = " ";
                        dr["SuppName"] = " ";
                        dr["CNF_Agent"] = " ";
                        dr["SourceOfCountry"] = " ";
                        dr["BLNo"] = " ";
                        dr["BL_Date"] = "";
                        dr["Vess_FLT_Truck"] = " ";
                        dr["Bank_Ref"] = " ";
                        dr["Bank_Ref_Date"] = "";
                        dr["ModeOfPayment"] = " ";
                        dr["MOP_Date"] = "";
                        dr["CNF_Bill"] = " ";
                        dr["ReadOutStatus"] = " ";
                        dr["ItemName"] = " ";
                        dr["Quantity"] = tempsum;
                        dr["GrnQty"] = " ";
                        dr["RemainingGRN"] = " ";
                        dr["Price"] = " ";
                        dr["Inv_Val"] = " ";
                        dr["RemainingVal"] = " ";
                        dt.Rows.Add(dr);

                    }
                    temitem = item.LC_Doc;
                    remsum = Convert.ToDouble(item.RemainingGRN);
                    tempsum = Convert.ToDouble(item.Quantity);
                    tempval = Convert.ToDouble(item.Inv_Val);
                    remval = Convert.ToDouble(item.RemainingVal);
                }
                else
                {
                    remsum = remsum + Convert.ToDouble(item.RemainingGRN);
                    tempsum = tempsum + Convert.ToDouble(item.Quantity);
                    tempval = tempval + Convert.ToDouble(item.Inv_Val);
                    remval = remval + Convert.ToDouble(item.RemainingVal);
                }
                // END   s.GRNNO,s.Grndate,s.Project,o.ChallanNo,w.QtyWo,g.QtyGrn,s.Approval,g.WOSL,g.grnID };
                dr = dt.NewRow();
                dr["InvNo"] = item.InvNo;
                dr["BondNo"] = item.BondNo;
                dr["BondDate"] = item.BondDate;
                dr["File_No"] = item.File_No;
                dr["BillEntryNo"] = item.BillEntryNo;
                dr["LC_Doc"] = item.LC_Doc;
                dr["SuppName"] = item.SuppName;
                dr["CNF_Agent"] = item.CNF_Agent;
                dr["SourceOfCountry"] = item.SourceOfCountry;
                dr["BLNo"] = item.BLNo;
                dr["BL_Date"] = item.BL_Date;
                dr["Vess_FLT_Truck"] = item.Vess_FLT_Truck;
                dr["Bank_Ref"] = item.Bank_Ref;
                dr["Bank_Ref_Date"] = item.Bank_Ref_Date;
                dr["ModeOfPayment"] = item.ModeOfPayment;
                dr["MOP_Date"] = item.MOP_Date;
                dr["CNF_Bill"] = item.CNF_Bill;
                dr["ReadOutStatus"] = item.ReadOutStatus;
                dr["ItemName"] = item.ItemName;
                dr["Quantity"] = item.Quantity;
                dr["GrnQty"] = item.GrnQty;
                dr["RemainingGRN"] = item.RemainingGRN;
                dr["Price"] = item.Price;
                dr["Inv_Val"] = item.Inv_Val;
                dr["RemainingVal"] = item.RemainingVal;
                sum = sum + Convert.ToDouble(item.Quantity);
                sumval = sumval + Convert.ToDouble(item.Inv_Val);
                dt.Rows.Add(dr);
                //dt.Columns.Add(dc);

            }
            // START: To have total quantity based on accslno (for last accslno)
            dr = dt.NewRow();
            dr["InvNo"] = " ";
            dr["BondNo"] = " ";
            dr["BondDate"] = " ";
            dr["File_No"] = " ";
            dr["BillEntryNo"] = " ";
            dr["LC_Doc"] = " ";
            dr["SuppName"] = " ";
            dr["CNF_Agent"] = " ";
            dr["SourceOfCountry"] = " ";
            dr["BLNo"] = " ";
            dr["BL_Date"] = "";
            dr["Vess_FLT_Truck"] = " ";
            dr["Bank_Ref"] = " ";
            dr["Bank_Ref_Date"] = " ";
            dr["ModeOfPayment"] = " ";
            dr["MOP_Date"] = " ";
            dr["CNF_Bill"] = " ";
            dr["ReadOutStatus"] = " ";
            dr["ItemName"] = " ";
            dr["Quantity"] = tempsum;
            dr["GrnQty"] = " ";
            dr["RemainingGRN"] = remsum;
            dr["Price"] = " ";
            dr["Inv_Val"] = tempval;
            dr["RemainingVal"] = remval;
            dt.Rows.Add(dr);
            // END

            dr = dt.NewRow();
            dr["InvNo"] = " ";
            dr["BondNo"] = " ";
            dr["BondDate"] = " ";
            dr["File_No"] = " ";
            dr["BillEntryNo"] = " ";
            dr["LC_Doc"] = " ";
            dr["SuppName"] = " ";
            dr["CNF_Agent"] = " ";
            dr["SourceOfCountry"] = " ";
            dr["BLNo"] = " ";
            dr["BL_Date"] = " ";
            dr["Vess_FLT_Truck"] = " ";
            dr["Bank_Ref"] = " ";
            dr["Bank_Ref_Date"] = " ";
            dr["ModeOfPayment"] = " ";
            dr["MOP_Date"] = " ";
            dr["CNF_Bill"] = " ";
            dr["ReadOutStatus"] = " ";
            dr["ItemName"] = " ";
            dr["Quantity"] = sum;
            dr["GrnQty"] = " ";
            dr["RemainingGRN"] = remsum;
            dr["Price"] = " ";
            dr["Inv_Val"] = sumval;
            dr["RemainingVal"] = remval;
            dt.Rows.Add(dr);

            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Entry Date")
        {
            var st = from s in db.ImportItemRemaining_Views
                     where s.InsertDate >= DateTime.Parse(txtfromdate.Text) && s.InsertDate <= DateTime.Parse(txttodate.Text)
                     orderby s.LC_Doc ascending
                     select new { s.InvNo, s.BondNo, BondDate = s.BondDate, s.File_No, s.BillEntryNo, s.LC_Doc, s.SuppName, s.CNF_Agent, s.SourceOfCountry, s.BLNo, s.BL_Date, s.Vess_FLT_Truck, s.Bank_Ref, s.Bank_Ref_Date, s.ModeOfPayment, s.MOP_Date, s.CNF_Bill, s.ReadOutStatus, s.ItemName, s.Quantity, s.GrnQty, s.RemainingGRN, s.Price, Inv_Val = s.Quantity * s.Price, RemainingVal = s.RemainingGRN * s.Price };
            dt.Clear();

            double sum = 0;
            double sumval = 0;
            string temitem = "";
            double tempsum = 0;
            double remsum = 0;
            double tempval = 0;
            double remval = 0;
            foreach (var item in st)
            {
                // Console.WriteLine("ItemCode: {0},Buyer: {1}, Size: {2}, Weight: {3}, Design: {4}",item.Item_Code,item.Buyer,item.Size,item.Weight,item.Design);
                // START: To have total quantity based on accslno
                if (temitem != item.LC_Doc)
                {
                    if (tempsum != 0)
                    {
                        dr = dt.NewRow();
                        dr["InvNo"] = " ";
                        dr["BondNo"] = " ";
                        dr["BondDate"] = "";
                        dr["File_No"] = " ";
                        dr["BillEntryNo"] = " ";
                        dr["LC_Doc"] = " ";
                        dr["SuppName"] = " ";
                        dr["CNF_Agent"] = " ";
                        dr["SourceOfCountry"] = " ";
                        dr["BLNo"] = " ";
                        dr["BL_Date"] = "";
                        dr["Vess_FLT_Truck"] = " ";
                        dr["Bank_Ref"] = " ";
                        dr["Bank_Ref_Date"] = "";
                        dr["ModeOfPayment"] = " ";
                        dr["MOP_Date"] = "";
                        dr["CNF_Bill"] = " ";
                        dr["ReadOutStatus"] = " ";
                        dr["ItemName"] = " ";
                        dr["Quantity"] = tempsum;
                        dr["GrnQty"] = " ";
                        dr["RemainingGRN"] = " ";
                        dr["Price"] = " ";
                        dr["Inv_Val"] = " ";
                        dr["RemainingVal"] = " ";
                        dt.Rows.Add(dr);

                    }
                    temitem = item.LC_Doc;
                    remsum = Convert.ToDouble(item.RemainingGRN);
                    tempsum = Convert.ToDouble(item.Quantity);
                    tempval = Convert.ToDouble(item.Inv_Val);
                    remval = Convert.ToDouble(item.RemainingVal);
                }
                else
                {
                    remsum = remsum + Convert.ToDouble(item.RemainingGRN);
                    tempsum = tempsum + Convert.ToDouble(item.Quantity);
                    tempval = tempval + Convert.ToDouble(item.Inv_Val);
                    remval = remval + Convert.ToDouble(item.RemainingVal);
                }
                // END   s.GRNNO,s.Grndate,s.Project,o.ChallanNo,w.QtyWo,g.QtyGrn,s.Approval,g.WOSL,g.grnID };
                dr = dt.NewRow();
                dr["InvNo"] = item.InvNo;
                dr["BondNo"] = item.BondNo;
                dr["BondDate"] = item.BondDate;
                dr["File_No"] = item.File_No;
                dr["BillEntryNo"] = item.BillEntryNo;
                dr["LC_Doc"] = item.LC_Doc;
                dr["SuppName"] = item.SuppName;
                dr["CNF_Agent"] = item.CNF_Agent;
                dr["SourceOfCountry"] = item.SourceOfCountry;
                dr["BLNo"] = item.BLNo;
                dr["BL_Date"] = item.BL_Date;
                dr["Vess_FLT_Truck"] = item.Vess_FLT_Truck;
                dr["Bank_Ref"] = item.Bank_Ref;
                dr["Bank_Ref_Date"] = item.Bank_Ref_Date;
                dr["ModeOfPayment"] = item.ModeOfPayment;
                dr["MOP_Date"] = item.MOP_Date;
                dr["CNF_Bill"] = item.CNF_Bill;
                dr["ReadOutStatus"] = item.ReadOutStatus;
                dr["ItemName"] = item.ItemName;
                dr["Quantity"] = item.Quantity;
                dr["GrnQty"] = item.GrnQty;
                dr["RemainingGRN"] = item.RemainingGRN;
                dr["Price"] = item.Price;
                dr["Inv_Val"] = item.Inv_Val;
                dr["RemainingVal"] = item.RemainingVal;
                sum = sum + Convert.ToDouble(item.Quantity);
                sumval = sumval + Convert.ToDouble(item.Inv_Val);
                dt.Rows.Add(dr);
                //dt.Columns.Add(dc);

            }
            // START: To have total quantity based on accslno (for last accslno)
            dr = dt.NewRow();
            dr["InvNo"] = " ";
            dr["BondNo"] = " ";
            dr["BondDate"] = " ";
            dr["File_No"] = " ";
            dr["BillEntryNo"] = " ";
            dr["LC_Doc"] = " ";
            dr["SuppName"] = " ";
            dr["CNF_Agent"] = " ";
            dr["SourceOfCountry"] = " ";
            dr["BLNo"] = " ";
            dr["BL_Date"] = "";
            dr["Vess_FLT_Truck"] = " ";
            dr["Bank_Ref"] = " ";
            dr["Bank_Ref_Date"] = " ";
            dr["ModeOfPayment"] = " ";
            dr["MOP_Date"] = " ";
            dr["CNF_Bill"] = " ";
            dr["ReadOutStatus"] = " ";
            dr["ItemName"] = " ";
            dr["Quantity"] = tempsum;
            dr["GrnQty"] = " ";
            dr["RemainingGRN"] = remsum;
            dr["Price"] = " ";
            dr["Inv_Val"] = tempval;
            dr["RemainingVal"] = remval;
            dt.Rows.Add(dr);
            // END

            dr = dt.NewRow();
            dr["InvNo"] = " ";
            dr["BondNo"] = " ";
            dr["BondDate"] = " ";
            dr["File_No"] = " ";
            dr["BillEntryNo"] = " ";
            dr["LC_Doc"] = " ";
            dr["SuppName"] = " ";
            dr["CNF_Agent"] = " ";
            dr["SourceOfCountry"] = " ";
            dr["BLNo"] = " ";
            dr["BL_Date"] = " ";
            dr["Vess_FLT_Truck"] = " ";
            dr["Bank_Ref"] = " ";
            dr["Bank_Ref_Date"] = " ";
            dr["ModeOfPayment"] = " ";
            dr["MOP_Date"] = " ";
            dr["CNF_Bill"] = " ";
            dr["ReadOutStatus"] = " ";
            dr["ItemName"] = " ";
            dr["Quantity"] = sum;
            dr["GrnQty"] = " ";
            dr["RemainingGRN"] = remsum;
            dr["Price"] = " ";
            dr["Inv_Val"] = sumval;
            dr["RemainingVal"] = remval;
            dt.Rows.Add(dr);

            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Item")
        {
            double sum = 0, tot = 0;
            if (txtno.Text != "")
            {
                var st = from itm in db.ItemInfos
                         join o in db.ImportItemTabs
                             on itm.ItemName equals o.ItemName into temp
                         from ss in temp.DefaultIfEmpty()
                         where itm.ItemType == txtno.Text && ss.AfterUseQty > 0 && ss.FactID == Convert.ToInt32((string)Session["factid"])
                         group ss by new { itm.ItemType, itm.ItemName } into g
                         select new { g.Key.ItemType, g.Key.ItemName, Quantity = g.Sum(x => (x.AfterUseQty)), Total = g.Sum(x => (x.Total)) };
                GridView1.DataSource = st;
                GridView1.DataBind();
                
                for (int i = 0; i < GridView1.Rows.Count; i++)
                {
                    sum += Convert.ToDouble(GridView1.Rows[i].Cells[2].Text);
                    tot += Convert.ToDouble(GridView1.Rows[i].Cells[3].Text);
                }
                lbltotal.Text = "( Quantity : " + sum.ToString() + " ) ( Total : " + tot.ToString() + " )";
            }
            else
            {
                var st = from itm in db.ItemInfos
                         join o in db.ImportItemTabs
                             on itm.ItemName equals o.ItemName into temp
                         from ss in temp.DefaultIfEmpty()
                         where ss.AfterUseQty > 0 && ss.FactID == Convert.ToInt32((string)Session["factid"])
                         group ss by new { itm.ItemType, itm.ItemName } into g
                         select new { g.Key.ItemType, g.Key.ItemName, Quantity = g.Sum(x => (x.AfterUseQty)), Total = g.Sum(x => (x.Total)) };
                GridView1.DataSource = st;
                GridView1.DataBind();
                for (int i = 0; i < GridView1.Rows.Count; i++)
                {
                    sum += Convert.ToDouble(GridView1.Rows[i].Cells[2].Text);
                    tot += Convert.ToDouble(GridView1.Rows[i].Cells[3].Text);
                }
                lbltotal.Text = "( Quantity : " + sum.ToString() + " ) ( Total : " + tot.ToString()+" )";
            }
        }
        else if (RadioButtonList1.SelectedValue == "Consumption")
        {
            TempTable1();
            var st = from s in db.ExpInvoiceTabs
                     join o in db.ExInvItemTabs on s.invsl equals o.invsl
                     join r in db.ExpMeterialUsedTabs on o.RecipeinvSL equals r.RecipeinvSL
                     join c in db.ExpMetConsumptionTabs on r.expmetSL equals c.expmetSL
                     join im in db.ImportItemTabs on c.ImpItemSL equals im.ImpItemSL
                     join itmnam in db.ItemInfos on im.ItemName equals itmnam.ItemName
                     where itmnam.ItemType == txtno.Text && r.FactID == Convert.ToInt32((string)Session["factid"]) && s.InsertDate >= DateTime.Parse(txtfromdate.Text) && s.InsertDate <= DateTime.Parse(txttodate.Text)
                     orderby s.InvNo ascending
                     select new { im.BillEntryNo, im.ItemName, s.InvNo, o.TotalQty, o.Total_PCS, o.TotalCarton, r.TotalUPQty, r.TakenQty, c.OpeningQty, c.UseConsumQty, c.ClosingQty, s.UserName };
            

            dt.Clear();
            double sumConsump = 0;
            foreach (var item in st)
            {
                // END   s.GRNNO,s.Grndate,s.Project,o.ChallanNo,w.QtyWo,g.QtyGrn,s.Approval,g.WOSL,g.grnID };
                dr1 = dt1.NewRow();
                dr1["BillEntryNo"] = item.BillEntryNo;
                dr1["ItemName"] = item.ItemName;
                dr1["InvNo"] = item.InvNo;
                dr1["TotalQty"] = item.TotalQty;
                dr1["Total_PCS"] = item.Total_PCS;
                dr1["TotalCarton"] = item.TotalCarton;
                dr1["TotalUPQty"] = item.TotalUPQty;
                dr1["TakenQty"] = item.TakenQty;
                dr1["OpeningQty"] = item.OpeningQty;
                dr1["UseConsumQty"] = item.UseConsumQty;
                dr1["ClosingQty"] = item.ClosingQty;
                dr1["UserName"] = item.UserName;
                dt1.Rows.Add(dr1);
                sumConsump = sumConsump + Convert.ToDouble(item.UseConsumQty);

                
                //dt.Columns.Add(dc);

            }
            
            dr1 = dt1.NewRow();
            dr1["BillEntryNo"] = " ";
            dr1["ItemName"] = " ";
            dr1["InvNo"] = " ";
            dr1["TotalQty"] = " ";
            dr1["Total_PCS"] = " ";
            dr1["TotalCarton"] = " ";
            dr1["TotalUPQty"] = " ";
            dr1["TakenQty"] = " ";
            dr1["OpeningQty"] = " ";
            dr1["UseConsumQty"] = " ";
            dr1["ClosingQty"] = " ";
            dr1["UserName"] = " ";
            dt1.Rows.Add(dr1);
            // END


            dr1 = dt1.NewRow();
            dr1["BillEntryNo"] = " ";
            dr1["ItemName"] = " ";
            dr1["InvNo"] = " ";
            dr1["TotalQty"] = " ";
            dr1["Total_PCS"] = " ";
            dr1["TotalCarton"] = " ";
            dr1["TotalUPQty"] = " ";
            dr1["TakenQty"] = " ";
            dr1["OpeningQty"] = " ";
            dr1["UseConsumQty"] = sumConsump;
            dr1["ClosingQty"] = " ";
            dr1["UserName"] = " ";
            dt1.Rows.Add(dr1);



            GridView1.DataSource = dt1;
            GridView1.DataBind();
        }
    }

    DataTable dt1 = new DataTable();
    DataColumn dc1;
    DataRow dr1;
    public void TempTable1()
    {
        dc1 = new DataColumn("BillEntryNo");
        dt1.Columns.Add(dc1);
        dc1 = new DataColumn("ItemName");
        dt1.Columns.Add(dc1);
        dc1 = new DataColumn("InvNo");
        dt1.Columns.Add(dc1);
        dc1 = new DataColumn("TotalQty");
        dt1.Columns.Add(dc1);
        dc1 = new DataColumn("Total_PCS");
        dt1.Columns.Add(dc1);
        dc1 = new DataColumn("TotalCarton");
        dt1.Columns.Add(dc1);
        dc1 = new DataColumn("TotalUPQty");
        dt1.Columns.Add(dc1);
        dc1 = new DataColumn("TakenQty");
        dt1.Columns.Add(dc1);
        dc1 = new DataColumn("OpeningQty");
        dt1.Columns.Add(dc1);
        dc1 = new DataColumn("UseConsumQty");
        dt1.Columns.Add(dc1);
        dc1 = new DataColumn("ClosingQty");
        dt1.Columns.Add(dc1);
        dc1 = new DataColumn("UserName");
        dt1.Columns.Add(dc1);
       

    }



    protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (RadioButtonList1.SelectedValue == "BILL ENTRY NO")
        {
            lbldescription.Text = "Import Info.";
            lblno.Text = "BOE NO";
            lblfrom.Visible = false;
            lblto.Visible = false;
            txtno.Visible = true;
            txtfromdate.Visible = false;
            txttodate.Visible = false;
            Dropsupplier.Visible = false;
        }
        else if (RadioButtonList1.SelectedValue == "FILE NO")
        {
            lbldescription.Text = "Import Info.";
            lblno.Text = "FILE NO";
            lblfrom.Visible = false;
            lblto.Visible = false;
            txtno.Visible = true;
            txtfromdate.Visible = false;
            txttodate.Visible = false;
            Dropsupplier.Visible = false;
        }
        else if (RadioButtonList1.SelectedValue == "Invoice No")
        {
            lbldescription.Text = "Import Info.";
            lblno.Text = "Invoice No";
            lblfrom.Visible = false;
            lblto.Visible = false;
            txtno.Visible = true;
            txtfromdate.Visible = false;
            txttodate.Visible = false;
            Dropsupplier.Visible = false;
        }
        else if (RadioButtonList1.SelectedValue == "Supplier")
        {
            lbldescription.Text = "Import Info.";
            lblno.Text = "Supplier";
            lblfrom.Visible = true;
            lblto.Visible = true;
            txtno.Visible = false;
            txtfromdate.Visible = true;
            txttodate.Visible = true;
            Dropsupplier.Visible = true;
        }
        else if (RadioButtonList1.SelectedValue == "Invoice Date")
        {
            lblno.Text = "";
            lblfrom.Visible = true;
            lblto.Visible = true;
            txtno.Visible = false;
            txtfromdate.Visible = true;
            txttodate.Visible = true;
            Dropsupplier.Visible = false;
        }
        else if (RadioButtonList1.SelectedValue == "Entry Date")
        {
            lbldescription.Text = "Import Info.";
            lblno.Text = "";
            lblfrom.Visible = true;
            lblto.Visible = true;
            txtno.Visible = false;
            txtfromdate.Visible = true;
            txttodate.Visible = true;
            Dropsupplier.Visible = false;
        }
        else if (RadioButtonList1.SelectedValue == "Item")
        {
            lbldescription.Text = "Balance summary Info.";
            lblno.Text = "Item Type";
            lblfrom.Visible = false;
            lblto.Visible = false;
            txtno.Visible = true;
            txtfromdate.Visible = false;
            txttodate.Visible = false;
            Dropsupplier.Visible = false;
        }
        else if (RadioButtonList1.SelectedValue == "Consumption")
        {
            lbldescription.Text = "Consumption Info.";
            lblno.Text = "Item Type";
            lblfrom.Visible = true;
            lblto.Visible = true;
            txtno.Visible = true;
            txtfromdate.Visible = true;
            txttodate.Visible = true;
            Dropsupplier.Visible = false;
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