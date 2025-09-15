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
    public partial class Frm_SuppliersReport : DevExpress.XtraEditors.XtraForm
    {
        public Frm_SuppliersReport()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();

        private void FillSuppliers()
        {
            cbxSuppliers.DataSource = db.readData("select * from Suppliers", "");
            cbxSuppliers.DisplayMember = "Sup_Name";
            cbxSuppliers.ValueMember = "Sup_Id";

        }

        private void Frm_SuppliersReport_Load(object sender, EventArgs e)
        {
            try
            {
                FillSuppliers();

            }
            catch (Exception ex) { }
            DtpDate.Text = DateTime.Now.ToShortDateString();
            tbl.Clear();
            tbl = db.readData("SELECT [Order_Id]as'رقم الفاتورة',[Price]as'المبلغ',[Date]as'تاريخ الدفع',Suppliers.Sup_Name as'اسم المورد'FROM [dbo].[Suppliers_Report],Suppliers where Suppliers.Sup_Id=Suppliers_Report.Sup_Id", "");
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
            if (rbtnAllSuppliers.Checked == true)
            {
                tbl = db.readData("SELECT [Order_Id]as'رقم الفاتورة',[Price]as'المبلغ',[Date]as'تاريخ الدفع',Suppliers.Sup_Name as'اسم المورد'FROM [dbo].[Suppliers_Report],Suppliers where Suppliers.Sup_Id=Suppliers_Report.Sup_Id", "");
            }
            else if (rbtnOneSuppliers.Checked == true)
            {
                tbl = db.readData("SELECT [Order_Id]as'رقم الفاتورة',[Price]as'المبلغ',[Date]as'تاريخ الدفع',Suppliers.Sup_Name as'اسم المورد'FROM [dbo].[Suppliers_Report],Suppliers where Suppliers.Sup_Id=Suppliers_Report.Sup_Id and Suppliers.Sup_Id=" + cbxSuppliers.SelectedValue + "", "");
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
                    if (rbtnOneSuppliers.Checked == true)
                    {
                        db.exceuteData("delete from Suppliers_Report where Sup_Id=" + cbxSuppliers.SelectedValue + "", "تم مسح البيانات بنجاح");
                        Frm_SuppliersReport_Load(null,null);
                    }
                    else
                    {
                        MessageBox.Show("من فضلك حدد المورد أولا", "تنبيه");
                        return;
                    }
                }
            }
        }
    }
}