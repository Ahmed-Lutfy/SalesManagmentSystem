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
    public partial class Frm_StoreTransfireReport : DevExpress.XtraEditors.XtraForm
    {
        public Frm_StoreTransfireReport()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();
        private void FillStore()
        {
            cbxStoreFrom.DataSource = db.readData("select * from Store", "");
            cbxStoreFrom.DisplayMember = "Store_Name";
            cbxStoreFrom.ValueMember = "Store_Id";

            cbxStoreTo.DataSource = db.readData("select * from Store", "");
            cbxStoreTo.DisplayMember = "Store_Name";
            cbxStoreTo.ValueMember = "Store_Id";
        }
        private void Frm_StoreTransfireReport_Load(object sender, EventArgs e)
        {
            FillStore();
            DtpFrom.Text = DateTime.Now.ToShortDateString();
            DtpTo.Text = DateTime.Now.ToShortDateString();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            string data1;
            string data2;
            data1 = DtpFrom.Value.ToString("yyyy/MM/dd");
            data2 = DtpTo.Value.ToString("yyyy/MM/dd");
            if (rbtnAllStoreFrom.Checked == true)
            {
                if (rbtnAllStoreTo.Checked == true)
                {
                    tbl = db.readData("SELECT [Order_Id] as'رقم العملية',[Pro_Name] as'اسم المنتج',[Store_From] as'المخزن المحول منه',[Store_To] as'المخزن المحول له',[Qty] as'الكمية المحولة',[Unit] as'الوحدة',[Buy_Price] as'سعر الشراء',[Sale_Price] as'سعر البيع',[Date] as'التاريخ',[Name] as'المسئول عن التحويل',[Reason] as'سبب التحويل'FROM [dbo].[Products_Transfire] where CONVERT(date,Date,105) between '"+data1+"' and '"+data2+ "'", "");
                }
                else if (rbtnOneStoreTo.Checked == true)
                {
                    tbl = db.readData("SELECT [Order_Id] as'رقم العملية',[Pro_Name] as'اسم المنتج',[Store_From] as'المخزن المحول منه',[Store_To] as'المخزن المحول له',[Qty] as'الكمية المحولة',[Unit] as'الوحدة',[Buy_Price] as'سعر الشراء',[Sale_Price] as'سعر البيع',[Date] as'التاريخ',[Name] as'المسئول عن التحويل',[Reason] as'سبب التحويل'FROM [dbo].[Products_Transfire] where [Store_To]=N'"+cbxStoreTo.Text+ "' and CONVERT(date,Date,105) between '"+data1+"' and '"+data2+ "'", "");

                }
            }
            else if (rbtnAllStoreTo.Checked == true)
            {
                if (rbtnAllStoreFrom.Checked == true)
                {
                    tbl = db.readData("SELECT [Order_Id] as'رقم العملية',[Pro_Name] as'اسم المنتج',[Store_From] as'المخزن المحول منه',[Store_To] as'المخزن المحول له',[Qty] as'الكمية المحولة',[Unit] as'الوحدة',[Buy_Price] as'سعر الشراء',[Sale_Price] as'سعر البيع',[Date] as'التاريخ',[Name] as'المسئول عن التحويل',[Reason] as'سبب التحويل'FROM [dbo].[Products_Transfire] where CONVERT(date,Date,105) between '"+data1+"' and '"+data2+ "'", "");
                }
                else if (rbtnOneStoreFrom.Checked == true)
                {
                    tbl = db.readData("SELECT [Order_Id] as'رقم العملية',[Pro_Name] as'اسم المنتج',[Store_From] as'المخزن المحول منه',[Store_To] as'المخزن المحول له',[Qty] as'الكمية المحولة',[Unit] as'الوحدة',[Buy_Price] as'سعر الشراء',[Sale_Price] as'سعر البيع',[Date] as'التاريخ',[Name] as'المسئول عن التحويل',[Reason] as'سبب التحويل'FROM [dbo].[Products_Transfire] where [Store_From]=N'" + cbxStoreFrom.Text + "' and CONVERT(date,Date,105) between '"+data1+"' and '"+data2+ "'", "");

                }
            }

           else if (rbtnOneStoreFrom.Checked == true)
            {
                if (rbtnAllStoreTo.Checked == true)
                {
                    tbl = db.readData("SELECT [Order_Id] as'رقم العملية',[Pro_Name] as'اسم المنتج',[Store_From] as'المخزن المحول منه',[Store_To] as'المخزن المحول له',[Qty] as'الكمية المحولة',[Unit] as'الوحدة',[Buy_Price] as'سعر الشراء',[Sale_Price] as'سعر البيع',[Date] as'التاريخ',[Name] as'المسئول عن التحويل',[Reason] as'سبب التحويل'FROM [dbo].[Products_Transfire] where [Store_From]=N'" + cbxStoreFrom.Text + "' and CONVERT(date,Date,105) between '"+data1+"' and '"+data2+ "'", "");
                }
                else if (rbtnOneStoreTo.Checked == true)
                {
                    tbl = db.readData("SELECT [Order_Id] as'رقم العملية',[Pro_Name] as'اسم المنتج',[Store_From] as'المخزن المحول منه',[Store_To] as'المخزن المحول له',[Qty] as'الكمية المحولة',[Unit] as'الوحدة',[Buy_Price] as'سعر الشراء',[Sale_Price] as'سعر البيع',[Date] as'التاريخ',[Name] as'المسئول عن التحويل',[Reason] as'سبب التحويل'FROM [dbo].[Products_Transfire] where [Store_To]=N'" + cbxStoreTo.Text + "' and [Store_From]=N'"+cbxStoreFrom.Text+ "' and CONVERT(date,Date,105) between '"+data1+"' and '"+data2+ "'", "");

                }
            }
            else if (rbtnOneStoreTo.Checked == true)
            {
                if (rbtnAllStoreFrom.Checked == true)
                {
                    tbl = db.readData("SELECT [Order_Id] as'رقم العملية',[Pro_Name] as'اسم المنتج',[Store_From] as'المخزن المحول منه',[Store_To] as'المخزن المحول له',[Qty] as'الكمية المحولة',[Unit] as'الوحدة',[Buy_Price] as'سعر الشراء',[Sale_Price] as'سعر البيع',[Date] as'التاريخ',[Name] as'المسئول عن التحويل',[Reason] as'سبب التحويل'FROM [dbo].[Products_Transfire] where [Store_To]=N'" + cbxStoreTo.Text + "' and CONVERT(date,Date,105) between '"+data1+"' and '"+data2+ "'", "");
                }
                else if (rbtnOneStoreFrom.Checked == true)
                {
                    tbl = db.readData("SELECT [Order_Id] as'رقم العملية',[Pro_Name] as'اسم المنتج',[Store_From] as'المخزن المحول منه',[Store_To] as'المخزن المحول له',[Qty] as'الكمية المحولة',[Unit] as'الوحدة',[Buy_Price] as'سعر الشراء',[Sale_Price] as'سعر البيع',[Date] as'التاريخ',[Name] as'المسئول عن التحويل',[Reason] as'سبب التحويل'FROM [dbo].[Products_Transfire] where [Store_From]=N'" + cbxStoreFrom.Text + "' and [Store_To]=N'" + cbxStoreTo.Text + "' and CONVERT(date,Date,105) between '"+data1+"' and '"+data2+ "'", "");

                }
            }

            DgvSearch.DataSource = tbl;
            if (tbl.Rows.Count >= 1) {
                decimal totalQty = 0;
                for (int i = 0; i <= tbl.Rows.Count - 1; i++)
                {
                    totalQty += Convert.ToDecimal(DgvSearch.Rows[i].Cells[4].Value);
                }
                txtTotalQty.Text = Math.Round(totalQty, 2).ToString();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string data1;
            string data2;
            data1 = DtpFrom.Value.ToString("yyyy/MM/dd");
            data2 = DtpTo.Value.ToString("yyyy/MM/dd");
            if (DgvSearch.Rows.Count >= 1)
            {
                if (MessageBox.Show("هل انت متأكد من رغبتك في مسح البيانات ؟", "تحذير", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    db.exceuteData("delete  from Products_Transfire where CONVERT(date,Date,105) between '"+data1+"' and '"+data2+ "' ", "تم حذف البيانات بنجاح");
                    btnSearch_Click(null, null);
                }
            }
        }
    }
}