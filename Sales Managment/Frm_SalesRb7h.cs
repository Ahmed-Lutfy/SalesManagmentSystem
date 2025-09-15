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
    public partial class Frm_SalesRb7h : DevExpress.XtraEditors.XtraForm
    {
        public Frm_SalesRb7h()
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

        private void Frm_SalesRb7h_Load(object sender, EventArgs e)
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
                    tbl = db.readData("SELECT [Order_Id]as'رقم الفاتورة',[Cust_Name]as'اسم العميل',Products.Pro_Name as'المنتج',[Unit] as'الوحدة',[Sales_Rb7h].[Qty] as'الكمية',[Buy_Price] as'سعر الشراء',[Discount] as'الخصم',[Sales_Rb7h].[Tax_Value]as'الضريبة',[Price_Tax] as'السعر بعد الضريبة',([Price_Tax]-[Buy_Price])*[Sales_Rb7h].[Qty] as'الربح',[Total] as'اجمالي الصنف',[TotalOrder] as'اجمالي الفاتورة',[Madfou3] as'المبلغ المدفوع',[Baky] as'المتبقي',[User_Name] as'اسم الكاشير',[Date] as'التاريخ',[Time] as'الوقت'FROM [dbo].[Sales_Rb7h],Products where Products.Pro_Id=Sales_Rb7h.Pro_Id and CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "' ORDER BY Order_Id ASC", "");
                }
                else if (rbtnOneUser.Checked == true)
                {
                    tbl = db.readData("SELECT [Order_Id]as'رقم الفاتورة',[Cust_Name]as'اسم العميل',Products.Pro_Name as'المنتج',[Unit] as'الوحدة',[Sales_Rb7h].[Qty] as'الكمية',[Buy_Price] as'سعر الشراء',[Discount] as'الخصم',[Sales_Rb7h].[Tax_Value]as'الضريبة',[Price_Tax] as'السعر بعد الضريبة',([Price_Tax]-[Buy_Price])*[Sales_Rb7h].[Qty] as'الربح',[Total] as'اجمالي الصنف',[TotalOrder] as'اجمالي الفاتورة',[Madfou3] as'المبلغ المدفوع',[Baky] as'المتبقي',[User_Name] as'اسم الكاشير',[Date] as'التاريخ',[Time] as'الوقت'FROM [dbo].[Sales_Rb7h],Products where Products.Pro_Id=Sales_Rb7h.Pro_Id and User_Name=N'" + cbxUsers.Text + "' and CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "' ORDER BY Order_Id ASC", "");

                }
            }
            else if (checkOrderNumber.Checked == true)
            {
                if (rbtnAllUsers.Checked == true)
                {
                    tbl = db.readData("SELECT [Order_Id]as'رقم الفاتورة',[Cust_Name]as'اسم العميل',Products.Pro_Name as'المنتج',[Unit] as'الوحدة',[Sales_Rb7h].[Qty] as'الكمية',[Buy_Price] as'سعر الشراء',[Discount] as'الخصم',[Sales_Rb7h].[Tax_Value]as'الضريبة',[Price_Tax] as'السعر بعد الضريبة',([Price_Tax]-[Buy_Price])*[Sales_Rb7h].[Qty] as'الربح',[Total] as'اجمالي الصنف',[TotalOrder] as'اجمالي الفاتورة',[Madfou3] as'المبلغ المدفوع',[Baky] as'المتبقي',[User_Name] as'اسم الكاشير',[Date] as'التاريخ',[Time] as'الوقت'FROM [dbo].[Sales_Rb7h],Products where Products.Pro_Id=Sales_Rb7h.Pro_Id and Order_Id=" + txtOrderNumber.Text + "  and CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "' ORDER BY Order_Id ASC", "");
                }
                else if (rbtnOneUser.Checked == true)
                {
                    tbl = db.readData("SELECT [Order_Id]as'رقم الفاتورة',[Cust_Name]as'اسم العميل',Products.Pro_Name as'المنتج',[Unit] as'الوحدة',[Sales_Rb7h].[Qty] as'الكمية',[Buy_Price] as'سعر الشراء',[Discount] as'الخصم',[Sales_Rb7h].[Tax_Value]as'الضريبة',[Price_Tax] as'السعر بعد الضريبة',([Price_Tax]-[Buy_Price])*[Sales_Rb7h].[Qty] as'الربح',[Total] as'اجمالي الصنف',[TotalOrder] as'اجمالي الفاتورة',[Madfou3] as'المبلغ المدفوع',[Baky] as'المتبقي',[User_Name] as'اسم الكاشير',[Date] as'التاريخ',[Time] as'الوقت'FROM [dbo].[Sales_Rb7h],Products where Products.Pro_Id=Sales_Rb7h.Pro_Id and Order_Id=" + txtOrderNumber.Text + " and User_Name=N'" + cbxUsers.Text + "' and CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "' ORDER BY Order_Id ASC", "");

                }
            }
                DgvSearch.DataSource = tbl;
                decimal totalOrder = 0, totalRb7h = 0;
                for (int i = 0; i <= tbl.Rows.Count - 1; i++)
                {
                    totalOrder += Convert.ToDecimal(DgvSearch.Rows[i].Cells[10].Value);
                    totalRb7h += Convert.ToDecimal(DgvSearch.Rows[i].Cells[9].Value);
                }
                txtTotal.Text = Math.Round(totalOrder, 2).ToString();
                txtTotalRb7h.Text = Math.Round(totalRb7h, 2).ToString();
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
                        db.exceuteData("delete  from Sales_Rb7h where CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "'", "تم حذف الفاتورة بنجاح");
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
                tblRpt = db.readData("SELECT [Order_Id]as'رقم الفاتورة',[Cust_Name]as'اسم العميل',Products.Pro_Name as'المنتج',[Unit] as'الوحدة',[Sales_Rb7h].[Qty] as'الكمية',[Buy_Price] as'سعر الشراء',[Discount] as'الخصم',[Sales_Rb7h].[Tax_Value]as'الضريبة',[Price_Tax] as'السعر بعد الضريبة',([Price_Tax]-[Buy_Price])*[Sales_Rb7h].[Qty] as'الربح',[Total] as'اجمالي الصنف',[TotalOrder] as'اجمالي الفاتورة',[Madfou3] as'المبلغ المدفوع',[Baky] as'المتبقي',[User_Name] as'اسم الكاشير',[Date] as'التاريخ',[Time] as'الوقت'FROM [dbo].[Sales_Rb7h],Products where Products.Pro_Id=Sales_Rb7h.Pro_Id  and CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "'ORDER BY Order_Id ASC", "");
                try
                {
                    Frm_Printing frm = new Frm_Printing();
                    frm.crystalReportViewer1.RefreshReport();
                    RptSalesRb7h rpt = new RptSalesRb7h();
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
        }
    }
