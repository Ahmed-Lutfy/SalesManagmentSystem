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
    public partial class Frm_CustomerReport : DevExpress.XtraEditors.XtraForm
    {
        public Frm_CustomerReport()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();

        private void FillCustomers()
        {
            cbxCustomers.DataSource = db.readData("select * from Customers", "");
            cbxCustomers.DisplayMember = "Cust_Name";
            cbxCustomers.ValueMember = "Cust_Id";

        }

        private void Frm_CustomerReport_Load(object sender, EventArgs e)
        {
            try
            {
                FillCustomers();
            }
            catch (Exception ex) { }
            DtpDate.Text = DateTime.Now.ToShortDateString();
            tbl.Clear();
            tbl = db.readData("SELECT [Order_Id] as'رقم الفاتورة',[Price] as'المبلغ المدفوع',[Date] as'تاريخ الدفع',[Cust_Name] as'اسم العميل'FROM [dbo].[Customers_Report]", "");
            DgvSearch.DataSource = tbl;

            decimal totalPrice = 0;
            for (int i = 0; i <= tbl.Rows.Count - 1; i++)
            {
                totalPrice += Convert.ToDecimal(DgvSearch.Rows[i].Cells[1].Value);
            }
            txtTotal.Text = Math.Round(totalPrice, 2).ToString();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            if (rbtnAllCustomers.Checked == true)
            {
                tbl = db.readData("SELECT [Order_Id] as'رقم الفاتورة',[Price] as'المبلغ المدفوع',[Date] as'تاريخ الدفع',[Cust_Name] as'اسم العميل'FROM [dbo].[Customers_Report]", "");
            }
            else
            {
                tbl = db.readData("SELECT [Order_Id] as'رقم الفاتورة',[Price] as'المبلغ المدفوع',[Date] as'تاريخ الدفع',[Cust_Name] as'اسم العميل'FROM [dbo].[Customers_Report] where Cust_Name=N'"+cbxCustomers.Text+"'", "");

            }
            DgvSearch.DataSource = tbl;
            decimal totalPrice = 0;
            for (int i = 0; i <= tbl.Rows.Count - 1; i++)
            {
                totalPrice += Convert.ToDecimal(DgvSearch.Rows[i].Cells[1].Value);
            }
            txtTotal.Text = Math.Round(totalPrice, 2).ToString();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (DgvSearch.Rows.Count >= 1)
            {
                if (MessageBox.Show("هل انت متأكد من رغبتك في مسح البيانات ؟", "تحذير", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    if (rbtnOneCustomer.Checked == true)
                    {
                        db.exceuteData("delete from Customers_Report where Cust_Name=N'" + cbxCustomers.Text + "'", "تم مسح البيانات بنجاح");
                        Frm_CustomerReport_Load(null, null);
                    }
                    else
                    {
                        MessageBox.Show("من فضلك حدد عميل أولا", "تنبيه");
                        return;
                    }
                }
            }
        }
    }
}