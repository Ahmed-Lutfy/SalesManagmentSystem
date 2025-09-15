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
    public partial class Frm_BuyQty : DevExpress.XtraEditors.XtraForm
    {
        public Frm_BuyQty()
        {
            InitializeComponent();
        }
        Database db = new Database();
        private void Frm_BuyQty_Load(object sender, EventArgs e)
        {
            txtQty.Text = Properties.Settings.Default.Item_Qty.ToString();
            txtBuyPrice.Text = Properties.Settings.Default.Item_BuyPrice.ToString();
            txtDiscount.Text = Properties.Settings.Default.Item_Discount.ToString();

            try
            {
                cbxUnit.DataSource = db.readData("select * from Products_Unit where Pro_Id=" + Properties.Settings.Default.Pro_Id + "", "");
                cbxUnit.DisplayMember = "Unit_Name";
                cbxUnit.ValueMember = "Unit_Id";
            }
            catch (Exception) { }
            cbxUnit.Text = Properties.Settings.Default.Pro_Unit.ToString();
            txtQty.Focus();
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            if (txtQty.Text == "")
            {
                MessageBox.Show("من فضلك ادخل الكمية ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtBuyPrice.Text == "")
            {
                MessageBox.Show("من فضلك ادخل سعر الشراء  ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtDiscount.Text == "")
            {
                MessageBox.Show("من فضلك ادخل الخصم أو ادخل 0  ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Properties.Settings.Default.Item_Qty = Convert.ToDecimal(txtQty.Text);
            Properties.Settings.Default.Item_BuyPrice = Convert.ToDecimal(txtBuyPrice.Text);
            Properties.Settings.Default.Item_Discount = Convert.ToDecimal(txtDiscount.Text);
            Properties.Settings.Default.Pro_Unit= Convert.ToString(cbxUnit.Text);
            Properties.Settings.Default.Save();
            Close();
        }

        private void Frm_BuyQty_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtQty.Text == "")
                {
                    MessageBox.Show("من فضلك ادخل الكمية ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (txtBuyPrice.Text == "")
                {
                    MessageBox.Show("من فضلك ادخل سعر الشراء  ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (txtDiscount.Text == "")
                {
                    MessageBox.Show("من فضلك ادخل الخصم أو ادخل 0  ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Properties.Settings.Default.Item_Qty = Convert.ToDecimal(txtQty.Text);
                Properties.Settings.Default.Item_BuyPrice = Convert.ToDecimal(txtBuyPrice.Text);
                Properties.Settings.Default.Item_Discount = Convert.ToDecimal(txtDiscount.Text);
                Properties.Settings.Default.Pro_Unit = Convert.ToString(cbxUnit.Text);
                Properties.Settings.Default.Save();
                Close();
            }
        }

        private void Frm_BuyQty_FormClosed(object sender, FormClosedEventArgs e)
        {
            try {
                int index = Frm_Buy.GetFormBuy.DgvBuy.SelectedRows[0].Index;
                Frm_Buy.GetFormBuy.DgvBuy.Rows[index].Cells[2].Value = Properties.Settings.Default.Pro_Unit;
                Frm_Buy.GetFormBuy.DgvBuy.Rows[index].Cells[3].Value = Properties.Settings.Default.Item_Qty;
                Frm_Buy.GetFormBuy.DgvBuy.Rows[index].Cells[4].Value = Properties.Settings.Default.Item_BuyPrice;
                Frm_Buy.GetFormBuy.DgvBuy.Rows[index].Cells[5].Value = Properties.Settings.Default.Item_Discount;

            }
            catch (Exception) { }
        }

        private void cbxUnit_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DataTable tblItems = new DataTable();
            tblItems.Clear();
            DataTable tblPrice = new DataTable();
            tblPrice.Clear();
            DataTable tblUnit = new DataTable();
            tblUnit.Clear();
            try
            {
                int CountQty = 0;
                try
                {
                    CountQty = Convert.ToInt32(db.readData("select sum(Pro_Id) from Products_Qty where Pro_Id=" + Properties.Settings.Default.Pro_Id + "", ""));
                }
                catch (Exception) { }

                tblPrice = db.readData("select * from Products_Qty where Pro_Id=" + Properties.Settings.Default.Pro_Id + "", "");
                string Product_Price = tblPrice.Rows[CountQty][4].ToString();
                tblUnit = db.readData("select * from Products_Unit where Pro_Id=" + Properties.Settings.Default.Pro_Id + " and Unit_Id=" + cbxUnit.SelectedValue + "", "");
                decimal realPrice = 0;
                try
                {
                    realPrice = Convert.ToDecimal(Product_Price) / Convert.ToDecimal(tblUnit.Rows[0][3]);
                }
                catch (Exception) { }
                txtBuyPrice.Text=Math.Round(realPrice,2)+"";
            }
            catch(Exception) { }
        }
    }
}