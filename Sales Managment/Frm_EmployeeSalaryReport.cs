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
    public partial class Frm_EmployeeSalaryReport : DevExpress.XtraEditors.XtraForm
    {
        public Frm_EmployeeSalaryReport()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();
        private void FillEmployee()
        {
            cbxEmployee.DataSource = db.readData("select * from Employees", "");
            cbxEmployee.DisplayMember = "Emp_Name";
            cbxEmployee.ValueMember = "Emp_Id";
        }
        private void Frm_EmployeeSalaryReport_Load(object sender, EventArgs e)
        {
            FillEmployee();
            rbtnAllEmp_CheckedChanged(null, null);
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
            if (rbtnAllEmp.Checked == true)
            {
                tbl = db.readData("SELECT [Order_Id] as'رقم العملية',Employees.[Emp_Name] as'اسم الموظف ',[Total_Salary] as'اجمالي الراتب',[Total_Borrow] as'اجمالي السلفيات والمسحوبات',[Safy_Salary] as'صافي الراتب',[Order_Date] as'تاريخ الصرف',[Date_Reminder] as'تاريخ الاستحقاق',[Notes] as'ملاحظات'FROM [dbo].[Employee_Salary],Employees where Employees.Emp_Id=[Employee_Salary].Emp_Id and CONVERT(date,Order_Date,105) between '" + data1 + "' and '" + data2 + "';", "");
            }
            else
            {
                tbl = db.readData("SELECT [Order_Id] as'رقم العملية',Employees.[Emp_Name] as'اسم الموظف ',[Total_Salary] as'اجمالي الراتب',[Total_Borrow] as'اجمالي السلفيات والمسحوبات',[Safy_Salary] as'صافي الراتب',[Order_Date] as'تاريخ الصرف',[Date_Reminder] as'تاريخ الاستحقاق',[Notes] as'ملاحظات'FROM [dbo].[Employee_Salary],Employees where Employees.Emp_Id=[Employee_Salary].Emp_Id and Employee_Salary.Emp_Id=" + cbxEmployee.SelectedValue + " and CONVERT(date,Order_Date,105) between '" + data1 + "' and '" + data2 + "';", "");

            }
            if (tbl.Rows.Count >= 1)
            {
                DgvSearch.DataSource = tbl;
                decimal sum = 0;
                for (int i = 0; i <= (tbl.Rows.Count) - 1; i++)
                {
                    sum += Convert.ToDecimal(tbl.Rows[i][4]);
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
                db.exceuteData("Delete from Employee_Salary where CONVERT(date,Order_Date,105) between '" + data1 + "' and '" + data2 + "' ", "تم المسح بنجاح");

            }
            btnSearch_Click(null, null);
        }

        private void rbtnAllEmp_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnAllEmp.Checked == true)
            {
                cbxEmployee.Enabled = false;
            }
        }

        private void rbtnOneEmp_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnOneEmp.Checked == true)
            {
                cbxEmployee.Enabled = true;
            }
        }
    }
}