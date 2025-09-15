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
    public partial class Frm_StockPullMoney : DevExpress.XtraEditors.XtraForm
    {
        public Frm_StockPullMoney()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();

        private void onLoadScreen()
        {
            fillStock();
            tbl.Clear();
            tbl = db.readData("select * from Stock where Stock_Id=" + cbxStock.SelectedValue + "", "");
            if (tbl.Rows.Count <= 0)
            {
                db.exceuteData("insert into Stock values (" + cbxStock.SelectedValue + ",0) ", "");
                tbl = db.readData("select * from Stock where Stock_Id=" + cbxStock.SelectedValue + "", "");
            }
            if (Convert.ToDecimal(tbl.Rows[0][1]) <= 0)
            {
                lblMoney.Text = "0";
            }
            else if (Convert.ToDecimal(tbl.Rows[0][1]) >= 1)
            {
                lblMoney.Text = Convert.ToDecimal(tbl.Rows[0][1]) + "";
            }
            txtName.Clear();
            txtReason.Clear();
            NudPrice.Value = 1;
        }
        private void fillStock()
        {
            cbxStock.DataSource = db.readData("select * from Stock_Data", "");
            cbxStock.DisplayMember = "Stock_Name";
            cbxStock.ValueMember = "Stock_Id";
        }
        private void Frm_StockPullMoney_Load(object sender, EventArgs e)
        {
            try
            {
                DtpDate.Text = DateTime.Now.ToShortDateString();
                onLoadScreen();
            }
            catch (Exception ex) { }
        }

        private void btnPull_Click(object sender, EventArgs e)
        {
            if (cbxStock.Items.Count >= 1)
            {
                string d = DtpDate.Value.ToString("dd/MM/yyyy");
                if (txtName.Text == "")
                {
                    MessageBox.Show("من فضلك ادخل اسم الساحب", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (NudPrice.Value <= 0)
                {
                    MessageBox.Show("لابد ان يكون مبلغ السحب اكبر من صفر", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (NudPrice.Value > Convert.ToDecimal(lblMoney.Text))
                {
                    MessageBox.Show("لا يمكن سحب مبلغ اكبر من الموجود في الخزنة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                /* Other Solution **************************************************************************
                tbl.Clear();
                tbl = db.readData("select * from Stock where Stock_Id=" + cbxStock.SelectedValue + "", "");
                if (NudPrice.Value> Convert.ToDecimal(tbl.Rows[0][1]) )
                {
                    MessageBox.Show("لا يمكن سحب مبلغ اكبر من الموجود في الخزنة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                *******************************************************************************************/
                db.exceuteData("update Stock set Money=Money-" + NudPrice.Value + " where Stock_Id=" + cbxStock.SelectedValue + "", "");
                db.exceuteData("insert into Stock_Pull (Stock_Id,Money,Date,Name,Type,Reason) values (" + cbxStock.SelectedValue + "," + NudPrice.Value + ",N'" + d + "',N'" + txtName.Text + "',N'سحب يدوي',N'" + txtReason.Text + "') ", "تم السحب بنجاح");
                onLoadScreen();
            }
        }

        private void cbxStock_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                tbl.Clear();
                tbl = db.readData("select * from Stock where Stock_Id=" + cbxStock.SelectedValue + "", "");
                if (tbl.Rows.Count <= 0)
                {
                    db.exceuteData("insert into Stock values (" + cbxStock.SelectedValue + ",0) ", "");
                    tbl = db.readData("select * from Stock where Stock_Id=" + cbxStock.SelectedValue + "", "");
                }
                if (Convert.ToDecimal(tbl.Rows[0][1]) <= 0)
                {
                    lblMoney.Text = "0";
                }
                else if (Convert.ToDecimal(tbl.Rows[0][1]) >= 1)
                {
                    lblMoney.Text = Convert.ToDecimal(tbl.Rows[0][1]) + "";
                }
            }
            catch (Exception ex) { }
        }
    }
}