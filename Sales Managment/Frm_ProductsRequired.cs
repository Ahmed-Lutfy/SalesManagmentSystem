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
    public partial class Frm_ProductsRequired : DevExpress.XtraEditors.XtraForm
    {
        public Frm_ProductsRequired()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();
        private void Frm_ProductsRequired_Load(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("select Pro_Name as'اسم المنتج' , Qty as'الكمية' , MinQty as'حد الطلب' from Products where MinQty >=1 and Qty <=MinQty", "");
            DgvSearch.DataSource = tbl;
            txtTotal.Text=DgvSearch.Rows.Count.ToString();
        }
    }
}