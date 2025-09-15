using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sales_Managment
{
    public partial class Frm_DeservedReport : DevExpress.XtraEditors.XtraForm
    {
        public Frm_DeservedReport()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();

        private void Frm_DeservedReport_Load(object sender, EventArgs e)
        {
            DtpFrom.Text=DateTime.Now.ToShortDateString();
            DtpTo.Text=DateTime.Now.ToShortDateString();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string data1;
            string data2;
            data1 = DtpFrom.Value.ToString("yyyy/MM/dd");
            data2 = DtpTo.Value.ToString("yyyy/MM/dd");
            tbl.Clear();
            tbl = db.readData("select Deserved.Des_Id as 'رقم العملية' ,Price as 'المبلغ المدفوع' , Date as 'تاريخ الدفع' , Notes as 'ملاحظات' ,Deserved_Type.Des_Name as'نوع المصروف' from Deserved,Deserved_Type where Deserved.Type_Id = Deserved_Type.Des_Id and CONVERT(date,Date,105) between '" + data1+"' and '"+data2+"';", "");
            if (tbl.Rows.Count >= 0)
            {
                DgvSearch.DataSource = tbl;
                decimal sum = 0;
                for (int i=0; i<=(tbl.Rows.Count)-1; i++)
                {
                    sum += Convert.ToDecimal(tbl.Rows[i][1]);
                }
                txtTotal.Text =Math.Round( sum,2).ToString(); // Use Math.Round to Take 2 Decemal Number Only
                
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
                db.exceuteData("Delete from Deserved where CONVERT(date,Date,105) between '" + data1 + "' and '" + data2 + "' ", "تم المسح بنجاح");
                
            }
        }
    }
}