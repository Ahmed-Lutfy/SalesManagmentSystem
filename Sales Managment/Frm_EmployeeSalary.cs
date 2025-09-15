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
using System.Xml.Linq;

namespace Sales_Managment
{
    public partial class Frm_EmployeeSalary : DevExpress.XtraEditors.XtraForm
    {
        public Frm_EmployeeSalary()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();
        private void AutoNumber()
        {
            tbl.Clear();
            tbl = db.readData("select MAX (Order_Id) from Employee_Salary;", "");
            if ((tbl.Rows[0][0].ToString() == DBNull.Value.ToString()))
            {
                txtId.Text = "1";
            }
            else
            {
                txtId.Text = (Convert.ToInt32(tbl.Rows[0][0]) + 1).ToString();
            }
            txtTotalSalary.Clear();
            txtTotalBorrow.Clear();
            txtSafySalary.Clear();
            txtNotes.Clear();
            DtpDate.Text = DateTime.Now.ToShortDateString();
            DtpReminder.Text = DateTime.Now.ToShortDateString();
            try
            {
                cbxEmployee.SelectedIndex = 0;
            }
            catch (Exception ex) { }


        }
        private void FillEmployee()
        {
            cbxEmployee.DataSource = db.readData("select * from Employees", "");
            cbxEmployee.DisplayMember = "Emp_Name";
            cbxEmployee.ValueMember = "Emp_Id";
        }
        string stockId = "";
        private void Frm_EmployeeSalary_Load(object sender, EventArgs e)
        {
            try
            {
                AutoNumber();
                FillEmployee();

            }
            catch (Exception ex) { }
            stockId =Convert.ToString( Properties.Settings.Default.Stock_Id );
        }

        private void cbxEmployee_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {

                tbl.Clear();
                tbl = db.readData("select Salary , Date from Employees where Emp_Id=" + cbxEmployee.SelectedValue + "", "");
                txtTotalSalary.Text = (tbl.Rows[0][0]).ToString();
                DtpReminder.Text = tbl.Rows[0][1].ToString();
                DateTime dt = DateTime.ParseExact(this.Text, "dd/MM/yyyy", null);
                DtpReminder.Value = dt;
                
            }
            catch (Exception ) { }

            try
            {
                decimal totalBorrow = 0;
                DataTable tblCheck = new DataTable();
                tblCheck.Clear();
                tblCheck = db.readData("select * from Employee_SalaryMinus where Emp_Id=" + cbxEmployee.SelectedValue + "and Pay=N'No'", "");
                for (int i = 0; i <= tblCheck.Rows.Count - 1; i++)
                {
                    totalBorrow += Convert.ToDecimal(tblCheck.Rows[i][4]);
                }
                txtTotalBorrow.Text = (Math.Round(totalBorrow, 2)).ToString();
                txtSafySalary.Text = (Convert.ToDecimal(txtTotalSalary.Text) - Convert.ToDecimal(txtTotalBorrow.Text)).ToString();

            }
            catch (Exception) { }
        }
        private void payBorrow()
        {
            DataTable tblPrice= new DataTable();
            tblPrice.Clear();
            tblPrice = db.readData("select Price from Employee_SalaryMinus where Emp_Id="+cbxEmployee.SelectedValue+"", "");
            decimal totalSa = Convert.ToDecimal(txtTotalSalary.Text);
            for(int i = 0;i <= tblPrice.Rows.Count -1;i++)
            {
                if (totalSa >= Convert.ToDecimal(tblPrice.Rows[i][0]))
                {
                    db.exceuteData("update Employee_SalaryMinus set Pay='Yes' where Emp_Id="+cbxEmployee.SelectedValue+ " and Pay='No' and Emp_Name=N'" +cbxEmployee.Text+ "' and Price=" + tblPrice.Rows[i][0] + "", "");
                    totalSa = totalSa - Convert.ToDecimal(tblPrice.Rows[i][0]);
                }
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            string d = DtpDate.Value.ToString("dd/MM/yyyy");
            string dReminder = DtpReminder.Value.ToString("dd/MM/yyyy");
            if (cbxEmployee.Items.Count <= 0)
            {
                MessageBox.Show("من فضلك تأكد من اكتمال بيانات الموظفين ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            decimal stock_Money = 0;
            tbl.Clear();
            tbl = db.readData("select * from Stock where Stock_Id=" + stockId + "", "");
            stock_Money = Convert.ToDecimal(tbl.Rows[0][1]);
            if (Convert.ToDecimal(txtSafySalary.Text) > stock_Money)
            {
                MessageBox.Show(" المبلغ في الخزنة غير كافي لاتمام العملية ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            db.exceuteData("insert into Stock_Pull (Stock_Id,Money,Date,Name,Type,Reason) values (" + stockId + "," + txtSafySalary.Text + ",N'" + d + "',N'"+Properties.Settings.Default.USARNAME+"',N'مرتبات',N'" + txtNotes.Text + "') ", "");
            db.exceuteData("update Stock set Money=Money-" + txtSafySalary.Text + " where Stock_Id=" + stockId + "", "");
            db.exceuteData("insert into Employee_Salary values ("+txtId.Text+","+cbxEmployee.SelectedValue+","+txtTotalSalary.Text+","+txtTotalBorrow.Text+","+txtSafySalary.Text+",N'"+d+"',N'"+dReminder+"',N'"+txtNotes.Text+"')", "تمت عملية صرف الراتب بنجاح");
            try
            {
                payBorrow();
            }
            catch (Exception ex) { }
            AutoNumber();
        }
    }
}