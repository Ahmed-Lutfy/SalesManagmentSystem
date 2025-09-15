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
    public partial class Frm_StockBankTransfireReport : DevExpress.XtraEditors.XtraForm
    {
        public Frm_StockBankTransfireReport()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();
        private void Frm_StockBankTransfireReport_Load(object sender, EventArgs e)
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
            if (rbtnAll.Checked == true)
            {
                tbl = db.readData("SELECT [Order_Id]as'رقم العملية',[Money]as'المبلغ',[Date]as'التاريخ',[From_]as'تحويل من',[To_]as'تحويل الى',[Name]as'المسئول عن التحويل'FROM [dbo].[StockBank_Transfire] where CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "';", "");
            }
            else if(rbtnFromStockToBank.Checked == true)
            {
                tbl = db.readData("SELECT [Order_Id]as'رقم العملية',[Money]as'المبلغ',[Date]as'التاريخ',[From_]as'تحويل من',[To_]as'تحويل الى',[Name]as'المسئول عن التحويل'FROM [dbo].[StockBank_Transfire] where To_=N'البنك' and CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "';", "");
            }
            else if (rbtnFromBankToStock.Checked == true)
            {
                tbl = db.readData("SELECT [Order_Id]as'رقم العملية',[Money]as'المبلغ',[Date]as'التاريخ',[From_]as'تحويل من',[To_]as'تحويل الى',[Name]as'المسئول عن التحويل'FROM [dbo].[StockBank_Transfire] where From_=N'البنك' and CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "';", "");

            }
            if (tbl.Rows.Count >= 0)
            {
                DgvSearch.DataSource = tbl;
                decimal sum = 0;
                for (int i = 0; i <= (tbl.Rows.Count) - 1; i++)
                {
                    sum += Convert.ToDecimal(tbl.Rows[i][1]);
                }
                txtTotal.Text = Math.Round(sum, 2).ToString(); // Use Math.Round to Take 2 Decemal Number Only

            }
            else
            {
                txtTotal.Text = "0";
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string data1;
            string data2;
            data1 = DtpFrom.Value.ToString("yyyy/MM/dd");
            data2 = DtpTo.Value.ToString("yyyy/MM/dd");

            if (MessageBox.Show("هل انت متأكد من رغبتك في مسح البيانات ؟", "تحذير", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                db.exceuteData("Delete from StockBank_Transfire where CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "' ", "تم المسح بنجاح");

            }
            btnSearch_Click(null, null);
        }
    }
}