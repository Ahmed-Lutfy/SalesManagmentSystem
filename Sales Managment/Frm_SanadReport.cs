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
    public partial class Frm_SanadReport : DevExpress.XtraEditors.XtraForm
    {
        public Frm_SanadReport()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();
        private void Frm_SanadReport_Load(object sender, EventArgs e)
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
            if (rbtnSanadKabd.Checked == true)
            {
                tbl = db.readData("SELECT [Order_Id] as'رقم العملية',[Name] as'اسم المسئول ',[Price] as'المبلغ',[Date] as'تاريخ العملية',[From_] as'تم القبض من',[Reason] as'السبب'FROM [dbo].[Sanad_Kabd] where CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "';", "");
            }
            else
            {
                tbl = db.readData("SELECT [Order_Id] as'رقم العملية',[Name] as'اسم المسئول ',[Price] as'المبلغ',[Date] as'تاريخ العملية',[To_] as'تم الصرف الى',[Reason] as'السبب'FROM [dbo].[Sanad_Sarf] where CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "';", "");

            }
            if (tbl.Rows.Count >= 1)
            {
                DgvSearch.DataSource = tbl;
                decimal sum = 0;
                for (int i = 0; i <= (tbl.Rows.Count) - 1; i++)
                {
                    sum += Convert.ToDecimal(tbl.Rows[i][2]);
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
                if (rbtnSanadKabd.Checked == true)
                {
                    db.exceuteData("Delete from Sanad_Kabd where CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "' ", "تم المسح بنجاح");
                }
                else
                {
                    db.exceuteData("Delete from Sanad_Sarf where CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "' ", "تم المسح بنجاح");
                }
            }
            btnSearch_Click(null, null);
        }
    }
}