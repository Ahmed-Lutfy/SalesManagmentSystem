using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sales_Managment
{
    public partial class Frm_SalesReport : DevExpress.XtraEditors.XtraForm
    {
        public Frm_SalesReport()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();
        private void fillUser()
        {
            cbxUsers.DataSource = db.readData("select * from Users", "");
            cbxUsers.DisplayMember = "User_Name";
            cbxUsers.ValueMember = "User_Id";
        }
        private void Frm_SalesReport_Load(object sender, EventArgs e)
        {
            DtpFrom.Text = DateTime.Now.ToShortDateString();
            DtpTo.Text = DateTime.Now.ToShortDateString();
            fillUser();
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            string data1;
            string data2;
            data1 = DtpFrom.Value.ToString("yyyy/MM/dd");
            data2 = DtpTo.Value.ToString("yyyy/MM/dd");
            if (checkOrderNumber.Checked == false)
            {
                if (rbtnAllUsers.Checked == true)
                {
                    tbl = db.readData("SELECT [Order_Id] as'رقم الفاتورة',[Cust_Name] as'اسم العميل',Products.Pro_Name as'اسم المنتج',Sales_Detalis.Qty as'الكمية',unit as 'الوحدة',Price as'السعر قبل الضريبة',[Sales_Detalis].Tax_Value as'الضريبة',Price_Tax as'السعر شامل الضريبة',[Discount] as'الخصم',[Total] as'اجمالي الصنف',[TotalOrder] as'اجمالي الفاتورة',[Madfou3] as'المدفوع',[Baky] as'الباقي',[Date] as'التاريخ',[User_Name] as'الكاشير' FROM [dbo].[Sales_Detalis],Products where Products.Pro_Id=Sales_Detalis.Pro_Id and CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "' ORDER BY Order_Id ASC", "");
                }
                else if (rbtnOneUser.Checked == true)
                {
                    tbl = db.readData("SELECT [Order_Id] as'رقم الفاتورة',[Cust_Name] as'اسم العميل',Products.Pro_Name as'اسم المنتج',Sales_Detalis.Qty as'الكمية',unit as 'الوحدة',Price as'السعر قبل الضريبة',[Sales_Detalis].Tax_Value as'الضريبة',Price_Tax as'السعر شامل الضريبة',[Discount] as'الخصم',[Total] as'اجمالي الصنف',[TotalOrder] as'اجمالي الفاتورة',[Madfou3] as'المدفوع',[Baky] as'الباقي',[Date] as'التاريخ',[User_Name] as'الكاشير' FROM [dbo].[Sales_Detalis],Products where Products.Pro_Id=Sales_Detalis.Pro_Id and User_Name=N'" + cbxUsers.Text + "' and CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "' ORDER BY Order_Id ASC", "");

                }
            }
            else if (checkOrderNumber.Checked == true)
            {
                if (rbtnAllUsers.Checked == true)
                {
                    tbl = db.readData("SELECT [Order_Id] as'رقم الفاتورة',[Cust_Name] as'اسم العميل',Products.Pro_Name as'اسم المنتج',Sales_Detalis.Qty as'الكمية',unit as 'الوحدة',Price as'السعر قبل الضريبة',[Sales_Detalis].Tax_Value as'الضريبة',Price_Tax as'السعر شامل الضريبة',[Discount] as'الخصم',[Total] as'اجمالي الصنف',[TotalOrder] as'اجمالي الفاتورة',[Madfou3] as'المدفوع',[Baky] as'الباقي',[Date] as'التاريخ',[User_Name] as'الكاشير' FROM [dbo].[Sales_Detalis],Products where Products.Pro_Id=Sales_Detalis.Pro_Id and Order_Id=" + txtOrderNumber.Text + "  and CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "' ORDER BY Order_Id ASC", "");
                }
                else if (rbtnOneUser.Checked == true)
                {
                    tbl = db.readData("SELECT [Order_Id] as'رقم الفاتورة',[Cust_Name] as'اسم العميل',Products.Pro_Name as'اسم المنتج',Sales_Detalis.Qty as'الكمية',unit as 'الوحدة',Price as'السعر قبل الضريبة',[Sales_Detalis].Tax_Value as'الضريبة',Price_Tax as'السعر شامل الضريبة',[Discount] as'الخصم',[Total] as'اجمالي الصنف',[TotalOrder] as'اجمالي الفاتورة',[Madfou3] as'المدفوع',[Baky] as'الباقي',[Date] as'التاريخ',[User_Name] as'الكاشير' FROM [dbo].[Sales_Detalis],Products where Products.Pro_Id=Sales_Detalis.Pro_Id and Order_Id=" + txtOrderNumber.Text + " and User_Name=N'" + cbxUsers.Text + "' and CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "' ORDER BY Order_Id ASC", "");

                }
            }
            DgvSearch.DataSource = tbl;
            decimal totalPrice = 0, totalTax = 0, totalPriceTax = 0;
            for (int i = 0; i <= tbl.Rows.Count - 1; i++)
            {
                totalPrice += (Convert.ToDecimal(DgvSearch.Rows[i].Cells[5].Value) * Convert.ToDecimal(DgvSearch.Rows[i].Cells[3].Value)) - Convert.ToDecimal(DgvSearch.Rows[i].Cells[8].Value);
                totalTax += (Convert.ToDecimal(DgvSearch.Rows[i].Cells[6].Value) * Convert.ToDecimal(DgvSearch.Rows[i].Cells[3].Value));
                totalPriceTax += Convert.ToDecimal(DgvSearch.Rows[i].Cells[9].Value);
            }
            txtTotal.Text = Math.Round(totalPrice, 2).ToString();
            txtTotalTax.Text = Math.Round(totalTax, 2).ToString();
            txtPriceTax.Text = Math.Round(totalPriceTax, 2).ToString();
            decimal rb7h = 0;
            if (rbtnOneUser.Checked == true) 
            { 
            try
            {
                
                 rb7h = Convert.ToDecimal(db.readData("select * from Users where User_Id=" + cbxUsers.SelectedValue + "", "").Rows[0][5]);
                 txtUserRb7h.Text = ((Convert.ToDecimal(txtPriceTax.Text) / 100) * rb7h) + "";

                }
            catch (Exception) { }
          
            }
            
        }



        private void btnDeleteData_Click(object sender, EventArgs e)
        {
            if (DgvSearch.Rows.Count >= 1)
            {
                string data1;
                string data2;
                data1 = DtpFrom.Value.ToString("yyyy/MM/dd");
                data2 = DtpTo.Value.ToString("yyyy/MM/dd");

                if (MessageBox.Show("هل انت متأكد من رغبتك في الحذف ؟", "تحذير", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    db.exceuteData("delete  from Sales where CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "'", "تم حذف الفاتورة بنجاح");
                    btnSearch_Click(null, null);
                }
            }
        }
        private void PrintAll()
        {
            string data1;
            string data2;
            data1 = DtpFrom.Value.ToString("yyyy/MM/dd");
            data2 = DtpTo.Value.ToString("yyyy/MM/dd");

            DataTable tblRpt = new DataTable();

            tblRpt.Clear();
            tblRpt = db.readData("SELECT [Order_Id] as'رقم الفاتورة',[Cust_Name] as'اسم العميل',Products.Pro_Name as'اسم المنتج',Sales_Detalis.Qty as'الكمية',[Sales_Detalis].[Price_Tax] as'السعر',[Discount] as'الخصم',[Total] as'الاجمالي',[TotalOrder] as'اجمالي الفاتورة',[Madfou3] as'المدفوع',[Baky] as'الباقي',[Date] as'التاريخ',[User_Name] as'الكاشير' FROM [dbo].[Sales_Detalis],Products where Products.Pro_Id=Sales_Detalis.Pro_Id and CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "'ORDER BY Order_Id ASC", "");
            try
            {
                Frm_Printing frm = new Frm_Printing();
                frm.crystalReportViewer1.RefreshReport();
                RptSalesReport rpt = new RptSalesReport();
                rpt.SetDatabaseLogon("", "", @"AHMED-LUTFY\SQLEXPRESS", "Sales_System");
                rpt.SetDataSource(tblRpt);
                rpt.SetParameterValue("From", data1);
                rpt.SetParameterValue("To", data2);
                frm.crystalReportViewer1.ReportSource = rpt;
                System.Drawing.Printing.PrintDocument printDocument = new System.Drawing.Printing.PrintDocument();
                rpt.PrintOptions.PrinterName = printDocument.PrinterSettings.PrinterName;
                //rpt.PrintToPrinter(1, true, 0, 0);
                frm.ShowDialog();

            }
            catch (Exception ex) { }



        }

        private void btnPrintFullReport_Click(object sender, EventArgs e)
        {
            if (DgvSearch.Rows.Count >= 1)
            {
                PrintAll();
            }
        }


        private void btnPrintInvoice_Click(object sender, EventArgs e)
        {
            if (DgvSearch.Rows.Count >= 1)
            {
                Print();
            }
        }
        // To Print 8 cm Order
        private void Print()
        {
            int id = Convert.ToInt32(DgvSearch.CurrentRow.Cells[0].Value);
            DataTable tblRpt = new DataTable();

            tblRpt.Clear();
            tblRpt = db.readData("SELECT [Order_Id] as'رقم الفاتورة',[Cust_Name] as'اسم العميل',Products.Pro_Name as'اسم المنتج',Sales_Detalis.Qty as'الكمية',unit as 'الوحدة',Price_Tax as'السعر شامل الضريبة',[Discount] as'الخصم',[Total] as'الاجمالي',[TotalOrder] as'اجمالي الفاتورة',[Madfou3] as'المدفوع',[Baky] as'الباقي',[Date] as'التاريخ',[User_Name] as'الكاشير',[Sales_Detalis].Tax_Value as'الضريبة' FROM [dbo].[Sales_Detalis],Products where Products.Pro_Id=Sales_Detalis.Pro_Id and Order_Id=" + id + "", "");
            try
            {
                Frm_Printing frm = new Frm_Printing();
                frm.crystalReportViewer1.RefreshReport();
                if (Properties.Settings.Default.SalePrintKind == "8CM")
                {
                    RptOrderSales rpt = new RptOrderSales();
                    rpt.SetDatabaseLogon("", "", @"AHMED-LUTFY\SQLEXPRESS", "Sales_System");
                    rpt.SetDataSource(tblRpt);
                    rpt.SetParameterValue("Id", id);
                    frm.crystalReportViewer1.ReportSource = rpt;
                    System.Drawing.Printing.PrintDocument printDocument = new System.Drawing.Printing.PrintDocument();
                    rpt.PrintOptions.PrinterName = Properties.Settings.Default.PrinterName;
                    // rpt.PrintToPrinter(1, true, 0, 0);
                    frm.ShowDialog();
                }
                else if (Properties.Settings.Default.SalePrintKind == "A4")
                {
                    RptOrderSalesA4 rpt = new RptOrderSalesA4();
                    rpt.SetDatabaseLogon("", "", @"AHMED-LUTFY\SQLEXPRESS", "Sales_System");
                    rpt.SetDataSource(tblRpt);
                    rpt.SetParameterValue("Id", id);
                    frm.crystalReportViewer1.ReportSource = rpt;
                    System.Drawing.Printing.PrintDocument printDocument = new System.Drawing.Printing.PrintDocument();
                    rpt.PrintOptions.PrinterName = Properties.Settings.Default.PrinterName;
                    // rpt.PrintToPrinter(1, true, 0, 0);
                    frm.ShowDialog();
                }

            }
            catch (Exception ex) { }
    }
    }
}
