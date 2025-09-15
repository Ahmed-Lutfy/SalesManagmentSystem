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
    public partial class Frm_Employee : DevExpress.XtraEditors.XtraForm
    {
        public Frm_Employee()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();
        private void AutoNumber()
        {
            tbl.Clear();
            tbl = db.readData("select MAX (Emp_Id) from Employees;", "");
            if ((tbl.Rows[0][0].ToString() == DBNull.Value.ToString()))
            {
                txtId.Text = "1";
            }
            else
            {
                txtId.Text = (Convert.ToInt32(tbl.Rows[0][0]) + 1).ToString();
            }
            
            txtName.Clear();
            txtAddress.Clear();
            txtPhone.Clear();
            txtNationalId.Clear();
            txtSalary.Clear();
            txtSearch.Clear();
            btnAdd.Enabled = true;
            btnNew.Enabled = true;
            btnSave.Enabled = false;
            btnDelete.Enabled = false;
            btnDeleteAll.Enabled = false;
            DtpDate.Text = DateTime.Now.ToShortDateString();

        }

        int row;
        private void show()
        {
            tbl.Clear();
            tbl = db.readData("Select * from Employees", "");

            if (tbl.Rows.Count <= 0)
            {
                MessageBox.Show("لا يوجد بيانات في هذه الشاشة", "تنبيه");
            }
            else
            {
                try
                {
                    txtId.Text = tbl.Rows[row][0].ToString();
                    txtName.Text = tbl.Rows[row][1].ToString();
                    txtSalary.Text = tbl.Rows[row][2].ToString();
                    txtNationalId.Text = tbl.Rows[row][4].ToString();
                    txtPhone.Text = tbl.Rows[row][5].ToString();
                    txtAddress.Text = tbl.Rows[row][6].ToString();
                    DtpDate.Text = tbl.Rows[row][3].ToString();
                    DateTime dt = DateTime.ParseExact(this.Text, "dd/MM/yyyy", null);
                    DtpDate.Value = dt;
                }
                catch (Exception ex) { }
                
            }
            btnAdd.Enabled = false;
            btnNew.Enabled = true;
            btnSave.Enabled = true;
            btnDelete.Enabled = true;
            btnDeleteAll.Enabled = true;
        }
        private void Frm_Employee_Load(object sender, EventArgs e)
        {
            AutoNumber();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            AutoNumber();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            
            if (txtName.Text == "")
            {
                MessageBox.Show("من فضلك ادخل اسم الموظف", "تنبيه");
                return;
            }
            if (txtSalary.Text == "")
            {
                MessageBox.Show("من فضلك ادخل راتب الموظف", "تنبيه");
                return;
            }
            if (txtNationalId.Text == "")
            {
                MessageBox.Show("من فضلك ادخل تحقيق الشخصية للموظف", "تنبيه");
                return;
            }

            string d = DtpDate.Value.ToString("yyyy/MM/dd");
            db.exceuteData("insert into Employees Values (" + txtId.Text + ",N'" + txtName.Text + "',"+txtSalary.Text+",N'"+d+"',N'" + txtNationalId.Text + "',N'" + txtPhone.Text + "',N'" + txtAddress.Text + "' )", "تم ادخال البيانات بنجاح");
            AutoNumber();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "")
            {
                MessageBox.Show("من فضلك ادخل اسم الموظف", "تنبيه");
                return;
            }
            if (txtSalary.Text == "")
            {
                MessageBox.Show("من فضلك ادخل راتب الموظف", "تنبيه");
                return;
            }
            if (txtNationalId.Text == "")
            {
                MessageBox.Show("من فضلك ادخل تحقيق الشخصية للموظف", "تنبيه");
                return;
            }

            string d = DtpDate.Value.ToString("yyyy/MM/dd");
            db.exceuteData("update Employees set Emp_Name= N'" + txtName.Text + "',Salary=" + txtSalary.Text + ",Date=N'" + d + "',National_Id=N'" + txtNationalId.Text + "',Emp_Phone=N'" + txtPhone.Text + "',Emp_Address=N'" + txtAddress.Text + "' where Emp_Id=" + txtId.Text + " ", "تم تعديل البيانات بنجاح");
            AutoNumber();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متأكد من رغبتك في مسح بيانات الموظف ؟", "تحذير", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                db.readData("Delete from Employees where Emp_Id=" + txtId.Text + "", "تم مسح بيانات الموظف بنجاح");
                AutoNumber();
            }
        }

        private void btnDeleteAll_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متأكد من رغبتك في مسح بيانات جميع الوظفين ؟", "تحذير", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                db.readData("Delete from Employees ", "تم مسح بيانات جميع الموظفين بنجاح");
                AutoNumber();
            }
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            row = 0;
            show();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (row == 0)
            {
                tbl.Clear();
                tbl = db.readData("select count (Emp_Id) from Employees", "");
                row = Convert.ToInt32(tbl.Rows[0][0]) - 1;
                show();
            }
            else
            {
                row--;
                show();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("select count (Emp_Id) from Employees", "");
            if (Convert.ToInt32(tbl.Rows[0][0]) - 1 == row)
            {
                row = 0;
                show();
            }
            else
            {
                row++;
                show();
            }
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("select count (Emp_Id) from Employees", "");
            row = Convert.ToInt32(tbl.Rows[0][0]) - 1;
            show();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable tblSearch = new DataTable();
                tblSearch.Clear();
                tblSearch = db.readData("select * from Employees where Emp_Name like N'%" + txtSearch.Text + "%' OR Emp_Phone like N'%" + txtSearch.Text + "%' OR National_Id like N'%" + txtSearch.Text + "%' ; ", "");
                txtId.Text = tblSearch.Rows[0][0].ToString();
                txtName.Text = tblSearch.Rows[0][1].ToString();
                txtSalary.Text = tblSearch.Rows[0][2].ToString();
                txtNationalId.Text = tblSearch.Rows[0][4].ToString();
                txtPhone.Text = tblSearch.Rows[0][5].ToString();
                txtAddress.Text = tblSearch.Rows[0][6].ToString();
                DtpDate.Text = tblSearch.Rows[0][3].ToString();
                DateTime dt = DateTime.ParseExact(this.Text, "dd/MM/yyyy", null);
                DtpDate.Value = dt;
            }
            catch(Exception ex) {
                
            }
           
            btnAdd.Enabled = false;
            btnNew.Enabled = true;
            btnSave.Enabled = true;
            btnDelete.Enabled = true;
            btnDeleteAll.Enabled = true;
            txtSearch.Clear();

        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                btnSearch_Click(null, null);
            }
        }
    }
}