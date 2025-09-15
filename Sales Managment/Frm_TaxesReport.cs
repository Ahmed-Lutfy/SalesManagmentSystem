using DevExpress.Charts.Native;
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
    public partial class Frm_TaxesReport : DevExpress.XtraEditors.XtraForm
    {
        public Frm_TaxesReport()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();
        private void Frm_TaxesReport_Load(object sender, EventArgs e)
        {
            DtpFrom.Text = DateTime.Now.ToShortDateString();
            DtpTo.Text = DateTime.Now.ToShortDateString();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string data1;
            string data2;
            data1 = DtpFrom.Value.ToString("yyyy/MM/dd");
            data2 = DtpTo.Value.ToString("yyyy/MM/dd");
            tbl.Clear();

            string sale = "فاتورة مبيعات", buy = "فاتورة مشتريات", returnSale = "مرتجعات مبيعات", returnBuy = "مرتجعات مشتريات";
            if (checkSale.Checked == true)
            {
                sale = "فاتورة مبيعات";
            }
            else
            {
                sale = "";
            }
            if (checkBuy.Checked == true)
            {
                buy = "فاتورة مشتريات";
            }
            else
            {
                buy = "";
            }
            if (checkSaleReturn.Checked == true)
            {
                returnSale = "مرتجعات مبيعات";
            }
            else
            {
                returnSale = "";
            }
            if (checkBuyReturn.Checked == true)
            {
                returnBuy = "مرتجعات مشتريات";
            }
            else
            {
                returnBuy = "";
            }
            tbl = db.readData("SELECT [Order_Id] as'رقم العملية',[Order_Num] as'رقم الفاتورة',[Order_Type] as'نوع العملية',[Tax_Type] as'نوع الضريبة',[Sup_Name] as'اسم المورد',[Cust_Name] as'اسم العميل',[Total_Order] as'اجمالي الفاتورة قبل الضريبة',[Total_Tax] as'اجمالي الضريبة',[Total_AfterTax] as'اجمالي الفاتورة بعد الضريبة',[Date] as'التاريخ'FROM [dbo].[Taxes_Report] where Order_Type in (N'"+sale+ "',N'"+buy+"',N'"+returnSale+"',N'"+returnBuy+"') and CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "'", "");
            DgvSearch.DataSource = tbl;
            decimal totalPrice = 0, totalTax = 0 , totalAfterTax = 0;
            for (int i = 0; i <= tbl.Rows.Count - 1; i++)
            {
                totalPrice += Convert.ToDecimal(DgvSearch.Rows[i].Cells[6].Value);
                totalTax += Convert.ToDecimal(DgvSearch.Rows[i].Cells[7].Value);
                totalAfterTax += Convert.ToDecimal(DgvSearch.Rows[i].Cells[8].Value);
            }
            txtTotal.Text = Math.Round(totalPrice, 2).ToString();
            txtTotalTax.Text = Math.Round(totalTax, 2).ToString();
            txtTotalAfterTax.Text = Math.Round(totalAfterTax, 2).ToString();
        }

        private void btnDeleteInvoice_Click(object sender, EventArgs e)
        {

            if (DgvSearch.Rows.Count >= 1)
            {
                if (MessageBox.Show("هل انت متأكد من رغبتك في حذف البيانات ؟", "تحذير", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    db.exceuteData("delete  from Taxes_Report where Order_Id = " + DgvSearch.CurrentRow.Cells[0].Value + "", "تم حذف البيانات بنجاح");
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

            string sale = "فاتورة مبيعات", buy = "فاتورة مشتريات", returnSale = "مرتجعات مبيعات", returnBuy = "مرتجعات مشتريات";
            if (checkSale.Checked == true)
            {
                sale = "فاتورة مبيعات";
            }
            else
            {
                sale = "";
            }
            if (checkBuy.Checked == true)
            {
                buy = "فاتورة مشتريات";
            }
            else
            {
                buy = "";
            }
            if (checkSaleReturn.Checked == true)
            {
                returnSale = "مرتجعات مبيعات";
            }
            else
            {
                returnSale = "";
            }
            if (checkBuyReturn.Checked == true)
            {
                returnBuy = "مرتجعات مشتريات";
            }
            else
            {
                returnBuy = "";
            }
            tblRpt.Clear();
            tblRpt = db.readData("SELECT [Order_Id] as'رقم العملية',[Order_Num] as'رقم الفاتورة',[Order_Type] as'نوع العملية',[Tax_Type] as'نوع الضريبة',[Sup_Name] as'اسم المورد',[Cust_Name] as'اسم العميل',[Total_Order] as'اجمالي الفاتورة قبل الضريبة',[Total_Tax] as'اجمالي الضريبة',[Total_AfterTax] as'اجمالي الفاتورة بعد الضريبة',[Date] as'التاريخ'FROM [dbo].[Taxes_Report] where Order_Type in (N'" + sale + "',N'" + buy + "',N'" + returnSale + "',N'" + returnBuy + "') and CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "'", "");
            try
            {
                Frm_Printing frm = new Frm_Printing();
                frm.crystalReportViewer1.RefreshReport();
                RptTaxesReport rpt = new RptTaxesReport();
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
        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            if (DgvSearch.Rows.Count >= 1)
            {
                PrintAll();
            }
        }
        private void PrintSummary()
        {
            string data1;
            string data2;
            data1 = DtpFrom.Value.ToString("yyyy/MM/dd");
            data2 = DtpTo.Value.ToString("yyyy/MM/dd");

            DataTable tblRpt = new DataTable();
            tblRpt.Clear();
            tblRpt = db.readData("select ISNULL(sum(Total_Order),0) as'اجمالي فواتير المبيعات',ISNULL(sum(Total_Tax),0) as'اجمالي ضرائب المبيعات' ,ISNULL(sum(Total_AfterTax),0) as 'اجمالي فواتير المبيعات بعد الضرائب' from Taxes_Report where Order_Type = N'فاتورة مبيعات' and CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "'", "");
            try
            {
                Frm_Printing frm = new Frm_Printing();
                frm.crystalReportViewer1.RefreshReport();
                RptTaxesReportSammury rpt = new RptTaxesReportSammury();
                rpt.SetDatabaseLogon("", "", @"AHMED-LUTFY\SQLEXPRESS", "Sales_System");
                rpt.SetDataSource(tblRpt);
                rpt.SetParameterValue("@FromSale", data1);
                rpt.SetParameterValue("@ToSale", data2);
                rpt.SetParameterValue("@FromBuy", data1);
                rpt.SetParameterValue("@ToBuy", data2);
                rpt.SetParameterValue("@FromReturnSale", data1);
                rpt.SetParameterValue("@ToReturnSale", data2);
                rpt.SetParameterValue("@FromReturnBuy", data1);
                rpt.SetParameterValue("@ToReturnBuy", data2);
                frm.crystalReportViewer1.ReportSource = rpt;
                System.Drawing.Printing.PrintDocument printDocument = new System.Drawing.Printing.PrintDocument();
                rpt.PrintOptions.PrinterName = printDocument.PrinterSettings.PrinterName;
                //rpt.PrintToPrinter(1, true, 0, 0);
                frm.ShowDialog();

            }
            catch (Exception ex) { }



        }
        private void btnPrintSummary_Click(object sender, EventArgs e)
        {
            if (DgvSearch.Rows.Count >= 1)
            {
                PrintSummary();
            }
        }
    }
}