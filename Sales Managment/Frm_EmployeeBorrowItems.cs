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
    public partial class Frm_EmployeeBorrowItems : DevExpress.XtraEditors.XtraForm
    {
        public Frm_EmployeeBorrowItems()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();
        private void AutoNumber()
        {
            tbl.Clear();
            tbl = db.readData("select MAX (Order_Id) from Employee_BorrowItems;", "");
            if ((tbl.Rows[0][0].ToString() == DBNull.Value.ToString()))
            {
                txtId.Text = "1";
            }
            else
            {
                txtId.Text = (Convert.ToInt32(tbl.Rows[0][0]) + 1).ToString();
            }
            NudQty.Value = 1;
            txtBarcode.Clear();
            DtpDate.Text = DateTime.Now.ToShortDateString();
            try
            {
                cbxEmployee.SelectedIndex = 0;
                cbxItems.SelectedIndex = 0;
            }catch (Exception ex) { }
            

        }
        private void FillItems()
        {
            cbxItems.DataSource = db.readData("select * from Products", "");
            cbxItems.DisplayMember = "Pro_Name";
            cbxItems.ValueMember = "Pro_Id";
        }
        private void FillEmployee()
        {
            cbxEmployee.DataSource = db.readData("select * from Employees", "");
            cbxEmployee.DisplayMember = "Emp_Name";
            cbxEmployee.ValueMember = "Emp_Id";
        }
        private void Frm_EmployeeBorrowItems_Load(object sender, EventArgs e)
        {
            try
            {
                AutoNumber();
                FillItems();
                FillEmployee();

            }catch (Exception ex) { }
        }

        private void txtBarcode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtBarcode.Text == "")
            {
                return;
            }
            DataTable tblSearch = new DataTable();
            if (e.KeyChar == 13)
            {
                tblSearch.Clear();
                tblSearch = db.readData("Select * from Products where Barcode=N'"+txtBarcode.Text+"'", "");
            }
            if (tblSearch.Rows.Count >= 1)
            {
                cbxItems.SelectedValue = Convert.ToDecimal(tblSearch.Rows[0][0]);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string d = DtpDate.Value.ToString("dd/MM/yyyy");
            if (cbxItems.Items.Count<=0 || cbxEmployee.Items.Count <= 0)
            {
                MessageBox.Show("من فضلك تأكد من اكتمال البيانات ", "تنبيه",MessageBoxButtons.OK,MessageBoxIcon.Information);
                return;
            }
            if (NudQty.Value <= 0)
            {
                MessageBox.Show("لا يمكن ان تكون الكمية المسحوبة أقل من 1", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            decimal price_ = 0 , totalPrice=0;
            try {
                price_ =Convert.ToDecimal( db.readData("select Sale_Price from Products where Pro_Id=" + cbxItems.SelectedValue+"", "").Rows[0][0]);
            }
            catch (Exception){ }
            totalPrice=price_*NudQty.Value;
            db.exceuteData("insert into Employee_SalaryMinus (Emp_Id,Emp_Name,Date,Price,Pay) values("+cbxEmployee.SelectedValue+",N'"+cbxEmployee.Text+"',N'"+d+"',"+totalPrice+",'No')", "");
            db.exceuteData("update Products set Qty=Qty-"+NudQty.Value+ " where Pro_Id="+cbxItems.SelectedValue+"", "");
            db.exceuteData("insert into Employee_BorrowItems values ("+txtId.Text+","+cbxItems.SelectedValue+","+cbxEmployee.SelectedValue+",N'"+d+"',"+NudQty.Value+")", "تمت اضافة العملية بنجاح");
            AutoNumber();
        }
    }
}