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
    public partial class Frm_EmployeeBorrowMoney : DevExpress.XtraEditors.XtraForm
    {
        public Frm_EmployeeBorrowMoney()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();
        private void AutoNumber()
        {
            tbl.Clear();
            tbl = db.readData("select MAX (Order_Id) from Employee_BorrowMoney;", "");
            if ((tbl.Rows[0][0].ToString() == DBNull.Value.ToString()))
            {
                txtId.Text = "1";
            }
            else
            {
                txtId.Text = (Convert.ToInt32(tbl.Rows[0][0]) + 1).ToString();
            }
            rbtnNormal_CheckedChanged(null, null);
            NudPrice.Value = 1;
            txtCreditor.Clear();
            txtName.Clear();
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
        private void Frm_EmployeeBorrowMoney_Load(object sender, EventArgs e)
        {

            try
            {
                AutoNumber();   
                FillEmployee();

            }
            catch (Exception ex) { }
            stockId = Convert.ToString(Properties.Settings.Default.Stock_Id);
        }

        private void rbtnNormal_CheckedChanged(object sender, EventArgs e)
        {
            cbxEmployee.Enabled = false;
            txtName.Enabled = true;
        }

        private void rbtnEmployee_CheckedChanged(object sender, EventArgs e)
        {
            cbxEmployee.Enabled = true;
            txtName.Enabled = false;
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
            if (NudPrice.Value <= 0)
            {
                MessageBox.Show("لا يمكن ان يكون مبلغ السلف أقل من 1", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string Name = "";
            if (rbtnEmployee.Checked == true)
            {
                Name = cbxEmployee.Text;
            }
            else
            {
                if (txtName.Text == "")
                {
                    MessageBox.Show(" من فضلك ادخل اسم الشخص المدين ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                Name=txtName.Text;
            }
            decimal stock_Money = 0;
            tbl.Clear();
            tbl=db.readData("select * from Stock where Stock_Id="+stockId+"", "");
            stock_Money = Convert.ToDecimal( tbl.Rows[0][1] );
            if (NudPrice.Value > stock_Money)
            {
                MessageBox.Show(" المبلغ في الخزنة غير كافي لاتمام العملية ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (rbtnEmployee.Checked == true)
            {
                db.exceuteData("insert into Employee_SalaryMinus (Emp_Id,Emp_Name,Date,Price,Pay) values(" + cbxEmployee.SelectedValue + ",N'" + Name + "',N'" + d + "'," + NudPrice.Value + ",'No')", "");
            }
            db.exceuteData("insert into Stock_Pull (Stock_Id,Money,Date,Name,Type,Reason) values (" + stockId + "," + NudPrice.Value + ",N'" + d + "',N'" + txtCreditor.Text + "',N'سلفيات',N'" + txtNotes.Text + "') ", "");
            db.exceuteData("update Stock set Money=Money-"+NudPrice.Value+ " where Stock_Id="+stockId+"", "");
            db.readData("insert into Employee_BorrowMoney values ("+txtId.Text+",N'"+txtCreditor.Text+"',N'"+Name+"',N'"+d+"',N'"+dReminder+"',"+NudPrice.Value+",N'"+txtNotes.Text+"')", "تمت العملية بنجاح");
            AutoNumber();
        }
    }
}