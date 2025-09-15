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
    public partial class Frm_BuyReport : DevExpress.XtraEditors.XtraForm
    {
        public Frm_BuyReport()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();
        private void FillSuppliers()
        {
            cbxSuppliers.DataSource = db.readData("select * from Suppliers", "");
            cbxSuppliers.DisplayMember = "Sup_Name";
            cbxSuppliers.ValueMember = "Sup_Id";

        }
        private void Frm_BuyReport_Load(object sender, EventArgs e)
        {
            FillSuppliers();
            DtpFrom.Text = DateTime.Now.ToShortDateString();
            DtpTo.Text = DateTime.Now.ToShortDateString();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            string data1;
            string data2;
            data1 = DtpFrom.Value.ToString("yyyy/MM/dd");
            data2 = DtpTo.Value.ToString("yyyy/MM/dd");
           
            if (rbtnAllSuppliers.Checked == true)
            {
                if (checkOrderNumber.Checked == false)
                {
                    tbl = db.readData("SELECT [Order_Id] as 'رقم الفاتورة',Suppliers.Sup_Name as 'اسم المورد',Products.Pro_Name as 'اسم المنتج',[Date] as 'التاريخ',[Buy_Detalis].Qty as 'الكمية',Unit_Name as 'الوحدة',[Price] as ' السعر قبل الضريبة',[Buy_Detalis].Tax_Value as 'الضريبة',Price_Tax as 'السعر بعد الضريبة',[Discount] as 'الخصم',[Total] as 'اجمالي الصنف',[TotalOrder] as 'الاجمالي العام',[Madfou3] as 'المدفوع',[Baky] as 'المبلغ المتبقي',[User_Name] as 'اسم المستخدم'FROM [dbo].[Buy_Detalis], Suppliers , Products where Suppliers.Sup_Id=Buy_Detalis.Sup_Id and Products.Pro_Id=Buy_Detalis.Pro_Id and CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "' ORDER BY Order_Id ASC", "");
                }
                else if (checkOrderNumber.Checked == true)
                {
                    tbl = db.readData("SELECT [Order_Id] as 'رقم الفاتورة',Suppliers.Sup_Name as 'اسم المورد',Products.Pro_Name as 'اسم المنتج',[Date] as 'التاريخ',[Buy_Detalis].Qty as 'الكمية',Unit_Name as 'الوحدة',[Price] as ' السعر قبل الضريبة',[Buy_Detalis].Tax_Value as 'الضريبة',Price_Tax as 'السعر بعد الضريبة',[Discount] as 'الخصم',[Total] as 'اجمالي الصنف',[TotalOrder] as 'الاجمالي العام',[Madfou3] as 'المدفوع',[Baky] as 'المبلغ المتبقي',[User_Name] as 'اسم المستخدم'FROM [dbo].[Buy_Detalis], Suppliers , Products where Suppliers.Sup_Id=Buy_Detalis.Sup_Id and Products.Pro_Id=Buy_Detalis.Pro_Id and Order_Id=" + txtOrderNumber.Text+" and CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "' ORDER BY Order_Id ASC", "");

                }
            }
            else if(rbtnOneSuppliers.Checked == true)
            {
                if (checkOrderNumber.Checked == false)
                {
                    tbl = db.readData("SELECT [Order_Id] as 'رقم الفاتورة',Suppliers.Sup_Name as 'اسم المورد',Products.Pro_Name as 'اسم المنتج',[Date] as 'التاريخ',[Buy_Detalis].Qty as 'الكمية',Unit_Name as 'الوحدة',[Price] as ' السعر قبل الضريبة',[Buy_Detalis].Tax_Value as 'الضريبة',Price_Tax as 'السعر بعد الضريبة',[Discount] as 'الخصم',[Total] as 'اجمالي الصنف',[TotalOrder] as 'الاجمالي العام',[Madfou3] as 'المدفوع',[Baky] as 'المبلغ المتبقي',[User_Name] as 'اسم المستخدم'FROM [dbo].[Buy_Detalis], Suppliers , Products where Suppliers.Sup_Id=Buy_Detalis.Sup_Id and Products.Pro_Id=Buy_Detalis.Pro_Id and [Buy_Detalis].Sup_Id=" + cbxSuppliers.SelectedValue + " and CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "' ORDER BY Order_Id ASC", "");
                }
                else if (checkOrderNumber.Checked == true)
                {
                    tbl = db.readData("SELECT [Order_Id] as 'رقم الفاتورة',Suppliers.Sup_Name as 'اسم المورد',Products.Pro_Name as 'اسم المنتج',[Date] as 'التاريخ',[Buy_Detalis].Qty as 'الكمية',Unit_Name as 'الوحدة',[Price] as ' السعر قبل الضريبة',[Buy_Detalis].Tax_Value as 'الضريبة',Price_Tax as 'السعر بعد الضريبة',[Discount] as 'الخصم',[Total] as 'اجمالي الصنف',[TotalOrder] as 'الاجمالي العام',[Madfou3] as 'المدفوع',[Baky] as 'المبلغ المتبقي',[User_Name] as 'اسم المستخدم'FROM [dbo].[Buy_Detalis], Suppliers , Products where Suppliers.Sup_Id=Buy_Detalis.Sup_Id and Products.Pro_Id=Buy_Detalis.Pro_Id and Order_Id=" + txtOrderNumber.Text + " and CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "' ORDER BY Order_Id ASC", "");

                }
            }
            DgvSearch.DataSource = tbl;
            decimal totalPrice = 0 ,totalTax=0;
            for (int i = 0; i <= tbl.Rows.Count - 1; i++)
            {
                totalPrice += Convert.ToDecimal(DgvSearch.Rows[i].Cells[10].Value);
                totalTax += Convert.ToDecimal(DgvSearch.Rows[i].Cells[7].Value)* Convert.ToDecimal(DgvSearch.Rows[i].Cells[4].Value);
            }
            txtTotal.Text = Math.Round(totalPrice, 2).ToString();
            txtTotalTax.Text = Math.Round(totalTax, 2).ToString();
        }
        // To Print 8 cm Order or A4
        private void Print()
        {
            int id = Convert.ToInt32(DgvSearch.CurrentRow.Cells[0].Value);
            DataTable tblRpt = new DataTable();

            tblRpt.Clear();
            tblRpt = db.readData("SELECT [Order_Id] as 'رقم الفاتورة',Suppliers.Sup_Name as 'اسم المورد',Products.Pro_Name as 'اسم المنتج',[Date] as 'التاريخ',[Buy_Detalis].Qty as 'الكمية',Unit_Name as 'الوحدة',[User_Name] as 'اسم المستخدم',[Price] as ' السعر قبل الضريبة',[Buy_Detalis].Tax_Value as 'الضريبة',Price_Tax as 'السعر بعد الضريبة',[Discount] as 'الخصم',[Total] as 'اجمالي الصنف',[TotalOrder] as 'الاجمالي العام',[Madfou3] as 'المدفوع',[Baky] as 'المبلغ المتبقي'FROM [dbo].[Buy_Detalis], Suppliers , Products where   Suppliers.Sup_Id=Buy_Detalis.Sup_Id and Products.Pro_Id=Buy_Detalis.Pro_Id and Order_Id=" + id + "", "");
            try
            {
                Frm_Printing frm = new Frm_Printing();
                frm.crystalReportViewer1.RefreshReport();
                if (Properties.Settings.Default.ButPrintKind == "8CM")
                {
                    RepOrderBuy rpt = new RepOrderBuy();
                    rpt.SetDatabaseLogon("", "", @"AHMED-LUTFY\SQLEXPRESS", "Sales_System");
                    rpt.SetDataSource(tblRpt);
                    rpt.SetParameterValue("ID", id);
                    frm.crystalReportViewer1.ReportSource = rpt;
                    System.Drawing.Printing.PrintDocument printDocument = new System.Drawing.Printing.PrintDocument();
                    rpt.PrintOptions.PrinterName = Properties.Settings.Default.PrinterName;
                    //rpt.PrintToPrinter(1, true, 0, 0);
                    frm.ShowDialog();
                }
                else if (Properties.Settings.Default.ButPrintKind == "A4")
                {
                    RptOrderBuyA4 rpt = new RptOrderBuyA4();
                    rpt.SetDatabaseLogon("", "", @"AHMED-LUTFY\SQLEXPRESS", "Sales_System");
                    rpt.SetDataSource(tblRpt);
                    rpt.SetParameterValue("ID", id);
                    frm.crystalReportViewer1.ReportSource = rpt;
                    System.Drawing.Printing.PrintDocument printDocument = new System.Drawing.Printing.PrintDocument();
                    rpt.PrintOptions.PrinterName = Properties.Settings.Default.PrinterName;
                    //rpt.PrintToPrinter(1, true, 0, 0);
                    frm.ShowDialog();
                }


            }
            catch (Exception ex) { }



        }

        private void btnPrintInvoice_Click(object sender, EventArgs e)
        {
            if (DgvSearch.Rows.Count >=1) 
            {
                Print();
            }
        }

        private void btnDeleteInvoice_Click(object sender, EventArgs e)
        {
            if (DgvSearch.Rows.Count >= 1)
            {
                if (MessageBox.Show("هل انت متأكد من رغبتك في مسح الفاتورة ؟", "تحذير", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    db.exceuteData("delete  from Buy where Order_Id=" + DgvSearch.CurrentRow.Cells[0].Value + "", "تم حذف الفاتورة بنجاح");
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
            tblRpt = db.readData("SELECT [Order_Id] as 'رقم الفاتورة',Suppliers.Sup_Name as 'اسم المورد',Products.Pro_Name as 'اسم المنتج',[Date] as 'التاريخ',[Buy_Detalis].Qty as 'الكمية',Unit_Name as 'الوحدة',[User_Name] as 'اسم المستخدم',[Price] as ' السعر قبل الضريبة',[Buy_Detalis].Tax_Value as 'الضريبة',Price_Tax as 'السعر بعد الضريبة',[Discount] as 'الخصم',[Total] as 'اجمالي الصنف',[TotalOrder] as 'الاجمالي العام',[Madfou3] as 'المدفوع',[Baky] as 'المبلغ المتبقي'FROM [dbo].[Buy_Detalis], Suppliers , Products where Suppliers.Sup_Id=Buy_Detalis.Sup_Id and Products.Pro_Id=Buy_Detalis.Pro_Id and CONVERT(date,Date,105) between '" + data1+"' and '"+data2+ "'ORDER BY Order_Id ASC", "");
            try
            {
                Frm_Printing frm = new Frm_Printing();
                frm.crystalReportViewer1.RefreshReport();
                RptBuyReport rpt = new RptBuyReport();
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

        private void btnPrintAllInvoices_Click(object sender, EventArgs e)
        {
            if(DgvSearch.Rows.Count >= 1)
            {
                PrintAll();
            }
        }
    }
}