using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sales_Managment
{
    public partial class Frm_StockTransfire : DevExpress.XtraEditors.XtraForm
    {
        public Frm_StockTransfire()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();
        private void fillStock()
        {
            cbxStockFrom.DataSource = db.readData("select * from Stock_Data", "");
            cbxStockFrom.DisplayMember = "Stock_Name";
            cbxStockFrom.ValueMember = "Stock_Id";
            cbxStockTo.DataSource = db.readData("select * from Stock_Data", "");
            cbxStockTo.DisplayMember = "Stock_Name";
            cbxStockTo.ValueMember = "Stock_Id";
        }
        private void onLoadScreen()
        {
            
            tbl.Clear();
            tbl = db.readData("select * from Stock where Stock_Id=" + cbxStockFrom.SelectedValue + "", "");
            if (tbl.Rows.Count <= 0)
            {
                db.exceuteData("insert into Stock values (" + cbxStockFrom.SelectedValue + ",0) ", "");
                tbl = db.readData("select * from Stock where Stock_Id=" + cbxStockFrom.SelectedValue + "", "");
            }
            if (Convert.ToDecimal(tbl.Rows[0][1]) <= 0)
            {
                lblMoney1.Text = "0";
                lblMoney2.Text = "0";
            }
            else if (Convert.ToDecimal(tbl.Rows[0][1]) >= 1)
            {
                lblMoney1.Text = Convert.ToDecimal(tbl.Rows[0][1]) + "";
                lblMoney2.Text = Convert.ToDecimal(tbl.Rows[0][1]) + "";
            }
            txtName.Clear();
            txtReason.Clear();
            NudPrice.Value = 1;
            FromStock1();
            ToStock2();
        }
        private void FromStock1()
        {
            tbl.Clear();
            tbl = db.readData("select * from Stock where Stock_Id=" + cbxStockFrom.SelectedValue + "", "");
            if (tbl.Rows.Count <= 0)
            {
                db.exceuteData("insert into Stock values (" + cbxStockFrom.SelectedValue + ",0) ", "");
                tbl = db.readData("select * from Stock where Stock_Id=" + cbxStockFrom.SelectedValue + "", "");
            }
            if (Convert.ToDecimal(tbl.Rows[0][1]) <= 0)
            {
                lblMoney1.Text = "0";
               
            }
            else if (Convert.ToDecimal(tbl.Rows[0][1]) >= 1)
            {
                lblMoney1.Text = Convert.ToDecimal(tbl.Rows[0][1]) + "";
              
            }
            txtName.Clear();
            txtReason.Clear();
            NudPrice.Value = 1;
        }
        private void ToStock2()
        {
            tbl.Clear();
            tbl = db.readData("select * from Stock where Stock_Id=" + cbxStockTo.SelectedValue + "", "");
            if (tbl.Rows.Count <= 0)
            {
                db.exceuteData("insert into Stock values (" + cbxStockTo.SelectedValue + ",0) ", "");
                tbl = db.readData("select * from Stock where Stock_Id=" + cbxStockTo.SelectedValue + "", "");
            }
            if (Convert.ToDecimal(tbl.Rows[0][1]) <= 0)
            {
                lblMoney2.Text = "0";

            }
            else if (Convert.ToDecimal(tbl.Rows[0][1]) >= 1)
            {
                lblMoney2.Text = Convert.ToDecimal(tbl.Rows[0][1]) + "";

            }
            txtName.Clear();
            txtReason.Clear();
            NudPrice.Value = 1;
        }
        private void Frm_StockTransfire_Load(object sender, EventArgs e)
        {
            DtpDate.Text = DateTime.Now.ToShortDateString();
            fillStock();
            try
            {
                
                onLoadScreen();
            }
            catch (Exception ex) { }
        }

        private void cbxStockFrom_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                FromStock1();
            }catch (Exception ex) { }
        }

        private void cbxStockTo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                ToStock2();
            }catch (Exception ex) { }
        }

        private void btnTransfire_Click(object sender, EventArgs e)
        {
            try
            {
                string d = DtpDate.Value.ToString("dd/MM/yyyy");
                if (cbxStockTo.Items.Count <= 0)
                {
                    MessageBox.Show("من فضلك ادخل املىء بيانات الخزنات أولا", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (Convert.ToInt32(cbxStockFrom.SelectedValue) == Convert.ToInt32(cbxStockTo.SelectedValue))
                {
                    MessageBox.Show("لا يمكن تحويل رصيد لنفس الخزنة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (NudPrice.Value > Convert.ToDecimal(lblMoney1.Text))
                {
                    MessageBox.Show("الرصيد الموجود بالخزنة لا يكفي للتحويل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (NudPrice.Value ==0)
                {
                    MessageBox.Show("مبلغ التحويل لا بد ان يكون اكبر من صفر", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (txtName.Text == "")
                {
                    MessageBox.Show("من فضلك ادخل اسم المسئول عن التحويل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                db.exceuteData("Update Stock set Money=Money-" + NudPrice.Value + " where Stock_Id=" + cbxStockFrom.SelectedValue + "", "");
                db.exceuteData("Update Stock set Money=Money+" + NudPrice.Value + " where Stock_Id=" + cbxStockTo.SelectedValue + "", "");
                db.exceuteData("insert into Stock_Pull (Stock_Id,Money,Date,Name,Type,Reason) values (" + cbxStockFrom.SelectedValue + "," + NudPrice.Value + ",N'" + d + "',N'" + txtName.Text + "',N'تحويل الى خزنة أخرى',N'" + txtReason.Text + "') ", "");
                db.exceuteData("insert into Stock_Insert (Stock_Id,Money,Date,Name,Type,Reason) values (" + cbxStockFrom.SelectedValue + "," + NudPrice.Value + ",N'" + d + "',N'" + txtName.Text + "',N'تحويل من خزنة أخرى',N'" + txtReason.Text + "') ", "");
                db.exceuteData("insert into Stock_Transfire (Money,Date,From_,To_,Name,Reason) values (" + NudPrice.Value + ",N'" + d + "'," + cbxStockFrom.SelectedValue + "," + cbxStockTo.SelectedValue + ",N'" + txtName.Text + "',N'" + txtReason.Text + "') ", "تمت عملية التحويل بنجاح");
                onLoadScreen();
            }
            catch (Exception ex) { }



        }
    }
    
}