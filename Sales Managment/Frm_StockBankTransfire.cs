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
    public partial class Frm_StockBankTransfire : DevExpress.XtraEditors.XtraForm
    {
        public Frm_StockBankTransfire()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();
        DataTable tblBank = new DataTable();
        private void fillStock()
        {
            cbxStock.DataSource = db.readData("select * from Stock_Data", "");
            cbxStock.DisplayMember = "Stock_Name";
            cbxStock.ValueMember = "Stock_Id";
            
        }
        private void onLoadScreen()
        {

            tbl.Clear();
            tblBank.Clear();
            tbl = db.readData("select * from Stock where Stock_Id=" + cbxStock.SelectedValue + "", "");
            if (tbl.Rows.Count <= 0)
            {
                db.exceuteData("insert into Stock values (" + cbxStock.SelectedValue + ",0) ", "");
                tbl = db.readData("select * from Stock where Stock_Id=" + cbxStock.SelectedValue + "", "");
            }
            if (Convert.ToDecimal(tbl.Rows[0][1]) <= 0)
            {
                lblMoneyStock.Text = "0";
                
            }
            else if (Convert.ToDecimal(tbl.Rows[0][1]) >= 1)
            {
                lblMoneyStock.Text = Convert.ToDecimal(tbl.Rows[0][1]) + "";
                
            }
            tblBank = db.readData("select * from Bank", "");
            if (Convert.ToDecimal(tblBank.Rows[0][0]) <= 0)
            {
                lblMoneyBank.Text = "0";

            }
            else if (Convert.ToDecimal(tblBank.Rows[0][0]) >= 1)
            {
                lblMoneyBank.Text = Convert.ToDecimal(tblBank.Rows[0][0]) + "";

            }

            txtName.Clear();
            NudPrice.Value = 1;
           
        }
        private void Frm_StockBankTransfire_Load(object sender, EventArgs e)
        {
            DtpDate.Text = DateTime.Now.ToShortDateString();
            fillStock();
            try
            {

                onLoadScreen();
            }
            catch (Exception ex) { }
        }

        private void cbxStock_SelectionChangeCommitted(object sender, EventArgs e)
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
                lblMoneyStock.Text = "0";

            }
            else if (Convert.ToDecimal(tbl.Rows[0][1]) >= 1)
            {
                lblMoneyStock.Text = Convert.ToDecimal(tbl.Rows[0][1]) + "";

            }
            txtName.Clear();
            NudPrice.Value = 1;
        }
        private void fromStockToBank()
        {
            string d = DtpDate.Value.ToString("dd/MM/yyyy");
            if (NudPrice.Value == 0)
            {
                MessageBox.Show("مبلغ التحويل لا بد ان يكون اكبر من صفر", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (NudPrice.Value > Convert.ToDecimal(lblMoneyStock.Text))
            {
                MessageBox.Show("الرصيد الموجود بالخزنة لا يكفي للتحويل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            db.exceuteData("Update Stock set Money=Money-" + NudPrice.Value + " where Stock_Id=" + cbxStock.SelectedValue + "", "");
            db.exceuteData("insert into Stock_Pull (Stock_Id,Money,Date,Name,Type,Reason) values (" + cbxStock.SelectedValue + "," + NudPrice.Value + ",N'" + d + "',N'" + txtName.Text + "',N'تحويل الى بنك',N'' ) ", "");
            db.exceuteData("update Bank set Money=Money+"+NudPrice.Value+"", "");
            db.exceuteData("insert into Bank_Insert (Money,Date,Name,Type,Reason) values (" + NudPrice.Value + ",N'" + d + "',N'" + txtName.Text + "',N'تحويل من خزنة',N'' ) ", "");
            db.exceuteData("insert into StockBank_Transfire (Money,Date,From_,To_,Name) values (" + NudPrice.Value + ",N'" + d + "',N'" + cbxStock.Text + "',N'البنك',N'" + txtName.Text + "') ", "تمت عملية التحويل بنجاح");
            onLoadScreen();
        }
        private void frombankToStock()
        {
            string d = DtpDate.Value.ToString("dd/MM/yyyy");
            if (NudPrice.Value == 0)
            {
                MessageBox.Show("مبلغ التحويل لا بد ان يكون اكبر من صفر", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (NudPrice.Value > Convert.ToDecimal(lblMoneyBank.Text))
            {
                MessageBox.Show("الرصيد الموجود بالبنك لا يكفي للتحويل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            db.exceuteData("Update Stock set Money=Money+" + NudPrice.Value + " where Stock_Id=" + cbxStock.SelectedValue + "", "");
            db.exceuteData("insert into Stock_Insert (Stock_Id,Money,Date,Name,Type,Reason) values (" + cbxStock.SelectedValue + "," + NudPrice.Value + ",N'" + d + "',N'" + txtName.Text + "',N'تحويل من بنك',N'' ) ", "");
            db.exceuteData("update Bank set Money=Money-" + NudPrice.Value + "", "");
            db.exceuteData("insert into Bank_Pull (Money,Date,Name,Type,Reason) values (" + NudPrice.Value + ",N'" + d + "',N'" + txtName.Text + "',N'تحويل الى خزنة',N'' ) ", "");
            db.exceuteData("insert into StockBank_Transfire (Money,Date,From_,To_,Name) values (" + NudPrice.Value + ",N'" + d + "',N'البنك',N'" + cbxStock.Text + "',N'" + txtName.Text + "') ", "تمت عملية التحويل بنجاح");
            onLoadScreen();
        }
        
        private void btnTransfire_Click(object sender, EventArgs e)
        {
            string d = DtpDate.Value.ToString("dd/MM/yyyy");
            if (cbxStock.Items.Count <= 0)
            {
                MessageBox.Show("من فضلك ادخل املىء بيانات الخزنات أولا", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (txtName.Text == "")
            {
                MessageBox.Show("من فضلك ادخل اسم المسئول عن التحويل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if(rbtnFromStockToBank.Checked==true)
            {
                try
                {
                    fromStockToBank();
                }catch(Exception ex) { }
            }
            else
            {
                try
                {
                    frombankToStock();
                }
                catch (Exception ex) { }
            }
        }
    }
}