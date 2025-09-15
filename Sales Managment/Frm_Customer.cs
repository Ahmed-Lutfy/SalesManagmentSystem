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
    public partial class Frm_Customer : DevExpress.XtraEditors.XtraForm
    {
        public Frm_Customer()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl= new DataTable();
        private void AutoNumber()
        {
            tbl.Clear();
            tbl = db.readData("select MAX (Cust_Id) from Customers;","");
            if ((tbl.Rows[0][0].ToString()==DBNull.Value.ToString()))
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
            txtNote.Clear();    
            btnAdd.Enabled = true;
            btnNew.Enabled = true;
            btnSave.Enabled = false;
            btnDelete.Enabled = false;
            btnDeleteAll.Enabled = false;

        }

        int row;
        private void show()
        {
            tbl.Clear();
            tbl= db.readData("Select * from Customers", "");

            if (tbl.Rows.Count<=0)
            {
                MessageBox.Show("لا يوجد بيانات في هذه الشاشة","تنبيه");
            }
            else
            {
                txtId.Text = tbl.Rows[row][0].ToString();
                txtName.Text = tbl.Rows[row][1].ToString();
                txtAddress.Text = tbl.Rows[row][2].ToString();
                txtPhone.Text = tbl.Rows[row][3].ToString();
                txtNote.Text = tbl.Rows[row][4].ToString();
            }
            btnAdd.Enabled = false;
            btnNew.Enabled = true;
            btnSave.Enabled = true;
            btnDelete.Enabled = true;
            btnDeleteAll.Enabled = true;
        }
        

        private void Frm_Customer_Load(object sender, EventArgs e)
        {
            AutoNumber();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text=="")
            {
                MessageBox.Show("من فضلك ادخل اسم العميل", "تنبيه");
                return;
            }
            db.exceuteData("insert into Customers Values ("+txtId.Text+",N'"+txtName.Text+"',N'"+txtAddress.Text+"',N'"+txtPhone.Text+"',N'"+txtNote.Text+"' )","تم ادخال البيانات بنجاح");
            AutoNumber();
            
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            AutoNumber();
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            row = 0;
            show();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            db.readData("update Customers set Cust_Name=N'"+txtName.Text+"', Cust_Address=N'"+txtAddress.Text+ "',Cust_Phone=N'"+txtPhone.Text+ "',Notes=N'"+txtNote.Text+ "' where Cust_Id="+txtId.Text+"", "تم تعديل البيانات بنجاح");
            AutoNumber();   
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متأكد من رغبتك في مسح البيانات ؟", "تحذير", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                db.readData("Delete from Customers where Cust_Id=" + txtId.Text + "", "تم مسح بيانات العميل بنجاح");
                AutoNumber();
            }
        }

        private void btnDeleteAll_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متأكد من رغبتك في مسح بيانات جميع العملاء ؟", "تحذير", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                db.readData("Delete from Customers ", "تم مسح بيانات جميع العملاء بنجاح");
                AutoNumber();
            }
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("select count (Cust_Id) from Customers", "");
            row = Convert.ToInt32(tbl.Rows[0][0]) - 1;
            show();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("select count (Cust_Id) from Customers", "");
            if (Convert.ToInt32(tbl.Rows[0][0])-1 == row)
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

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (row==0)
            {
                tbl.Clear();
                tbl = db.readData("select count (Cust_Id) from Customers", "");
                row = Convert.ToInt32(tbl.Rows[0][0]) - 1;
                show();
            }
            else {
                row--;
                show();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            
            try
            { 
            DataTable tblSearch = new DataTable();
            tblSearch.Clear();
            tblSearch = db.readData("select * from Customers where Cust_Name like N'%" + txtSearch.Text+ "%' OR Cust_Phone like N'%"+txtSearch.Text+"%' ; ", "");
            txtId.Text = tblSearch.Rows[0][0].ToString();
            txtName.Text = tblSearch.Rows[0][1].ToString();
            txtAddress.Text = tblSearch.Rows[0][2].ToString();
            txtPhone.Text = tblSearch.Rows[0][3].ToString();
            txtNote.Text = tblSearch.Rows[0][4].ToString();
            
        }
        catch {
                MessageBox.Show("لا يوجد بيانات تحقق المطلوب", "تنبيه");
            }
            btnAdd.Enabled = false;
            btnNew.Enabled = true;
            btnSave.Enabled = true;
            btnDelete.Enabled = true;
            btnDeleteAll.Enabled = true;
            txtSearch.Clear();
            

        }

        private void Frm_Customer_FormClosing(object sender, FormClosingEventArgs e)
        {
            try {
                Frm_Sales.GetFormsale.FillCustomers();
            }
            catch (Exception){ }
                    
        }
    }
}