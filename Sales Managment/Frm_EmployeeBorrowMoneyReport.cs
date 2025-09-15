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
    public partial class Frm_EmployeeBorrowMoneyReport : DevExpress.XtraEditors.XtraForm
    {
        public Frm_EmployeeBorrowMoneyReport()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();
        private void Frm_EmployeeBorrowMoneyReport_Load(object sender, EventArgs e)
        {
            rbtnAll_CheckedChanged(null, null);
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
                tbl = db.readData("SELECT [Order_Id] as'رقم العملية',[Borrow_From] as'الدائن',[Borrow_To] as'المدين',[Order_Date] as'تاريخ السلف',[Date_Reminder] as'تاريخ الاستحقاق',[Price] as'المبلغ',[Notes] as'ملاحظات'FROM [dbo].[Employee_BorrowMoney] where CONVERT(date,[Order_Date],105) between '" + data1 + "' and '" + data2 + "';", "");
            }
            else
            {
                tbl = db.readData("SELECT [Order_Id] as'رقم العملية',[Borrow_From] as'الدائن',[Borrow_To] as'المدين',[Order_Date] as'تاريخ السلف',[Date_Reminder] as'تاريخ الاستحقاق',[Price] as'المبلغ',[Notes] as'ملاحظات'FROM [dbo].[Employee_BorrowMoney] where [Borrow_To] like N'%" + txtName.Text+ "%' and CONVERT(date,[Order_Date],105) between '" + data1 + "' and '" + data2 + "';", "");

            }
            if (tbl.Rows.Count >= 1)
            {
                DgvSearch.DataSource = tbl;
                decimal sum = 0;
                for (int i = 0; i <= (tbl.Rows.Count) - 1; i++)
                {
                    sum += Convert.ToDecimal(tbl.Rows[i][5]);
                }
                txtTotal.Text = Math.Round(sum, 2).ToString(); // Use Math.Round to Take 2 Decemal Number Only

            }
            else
            {
                txtTotal.Text = "0";
            }
        }

        private void rbtnAll_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnAll.Checked == true)
            {
                txtName.Enabled = false;
            }
        }

        private void rbtnOne_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnOne.Checked == true)
            {
                txtName.Enabled = true;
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
                db.exceuteData("Delete from Employee_BorrowMoney where CONVERT(date,[Order_Date],105) between '" + data1 + "' and '" + data2 + "' ", "تم المسح بنجاح");

            }
            btnSearch_Click(null, null);
        }
    }
}