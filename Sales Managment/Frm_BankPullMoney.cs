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
    public partial class Frm_BankPullMoney : DevExpress.XtraEditors.XtraForm
    {
        public Frm_BankPullMoney()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();

        private void onLoadScreen()
        {

            tbl.Clear();
            tbl = db.readData("select * from Bank ", "");
            if (tbl.Rows.Count <= 0)
            {
                db.exceuteData("insert into Bank values (0) ", "");
                tbl = db.readData("select * from Bank ", "");
            }
            if (Convert.ToDecimal(tbl.Rows[0][0]) <= 0)
            {
                lblMoney.Text = "0";
            }
            else if (Convert.ToDecimal(tbl.Rows[0][0]) >= 1)
            {
                lblMoney.Text = Convert.ToDecimal(tbl.Rows[0][0]) + "";
            }
            txtName.Clear();
            txtReason.Clear();
            NudPrice.Value = 1;
        }
            private void Frm_BankPullMoney_Load(object sender, EventArgs e)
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
                MessageBox.Show("لا يمكن سحب مبلغ اكبر من الموجود في البنك", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            db.exceuteData("update Bank set Money=Money-" + NudPrice.Value + " ", "");
            db.exceuteData("insert into Bank_Pull (Money,Date,Name,Type,Reason) values (" + NudPrice.Value + ",N'" + d + "',N'" + txtName.Text + "',N'سحب يدوي',N'" + txtReason.Text + "') ", "تم السحب بنجاح");
            onLoadScreen();
        }
    }
}