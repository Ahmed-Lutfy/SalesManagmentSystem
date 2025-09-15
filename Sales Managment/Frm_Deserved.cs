using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Filtering.Templates;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Sales_Managment
{
    public partial class Frm_Deserved : DevExpress.XtraEditors.XtraForm
    {
        public Frm_Deserved()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();
        private void AutoNumber()
        {
            tbl.Clear();
            tbl = db.readData("select MAX (Des_Id) from Deserved;", "");
            if ((tbl.Rows[0][0].ToString() == DBNull.Value.ToString()))
            {
                txtId.Text = "1";
            }
            else
            {
                txtId.Text = (Convert.ToInt32(tbl.Rows[0][0]) + 1).ToString();
            }
            NudPrice.Value = 1;
            DtpDate.Text = DateTime.Now.ToShortDateString();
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
            tbl = db.readData("Select * from Deserved", "");

            if (tbl.Rows.Count <= 0)
            {
                MessageBox.Show("لا يوجد بيانات في هذه الشاشة", "تنبيه");
            }
            else
            {
                try
                {
                    txtId.Text = tbl.Rows[row][0].ToString();
                    NudPrice.Value = Convert.ToDecimal(tbl.Rows[row][1]);
                    this.Text = tbl.Rows[row][2].ToString();
                    DateTime dt = DateTime.ParseExact(this.Text, "dd/MM/yyyy", null);
                    DtpDate.Value = dt;
                    txtNote.Text = tbl.Rows[row][3].ToString();
                    cbxType.SelectedValue = Convert.ToDecimal(tbl.Rows[row][4]);
                }
                catch (Exception ex) {
                    MessageBox.Show(ex.Message);
                }
            }
            btnAdd.Enabled = false;
            btnNew.Enabled = true;
            btnSave.Enabled = true;
            btnDelete.Enabled = true;
            btnDeleteAll.Enabled = true;
        }

        private void FillType()
        {
            cbxType.DataSource = db.readData("select * from Deserved_Type", "");
            cbxType.DisplayMember = "Des_Name";
            cbxType.ValueMember = "Des_Id";
        }
        string stockId = "";
        private void Frm_Deserved_Load(object sender, EventArgs e)
        {
            AutoNumber();
            FillType();
            stockId = Convert.ToString(Properties.Settings.Default.Stock_Id);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string d = DtpDate.Value.ToString("dd/MM/yyyy");
            if (cbxType.Items.Count<=0)
            {
                MessageBox.Show("من فضلك ادخل أنواع المصروفات أولا", "تنبيه");
                return;
            }
            else if (NudPrice.Value <= 0)
            {
                MessageBox.Show("ادخال قيمة المصروف غير صحيحة", "تنبيه");
                return;
            }
            decimal stock_Money = 0;
            tbl.Clear();
            tbl = db.readData("select * from Stock where Stock_Id=" + stockId + "", "");
            stock_Money = Convert.ToDecimal(tbl.Rows[0][1]);
            if (Convert.ToDecimal(NudPrice.Value) > stock_Money)
            {
                MessageBox.Show(" المبلغ في الخزنة غير كافي لاتمام العملية ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            db.exceuteData("insert into Stock_Pull (Stock_Id,Money,Date,Name,Type,Reason) values (" + stockId + "," + NudPrice.Value + ",N'" + d + "',N'"+Properties.Settings.Default.USARNAME+"',N'مصروفات',N'" + txtNote.Text + "') ", "");
            db.exceuteData("update Stock set Money=Money-" + NudPrice.Value + " where Stock_Id=" + stockId + "", "");
            
            db.exceuteData("insert into Deserved Values (" + txtId.Text + ","+NudPrice.Value+",N'"+d+"','"+txtNote.Text+"',"+cbxType.SelectedValue+" )", "تم ادخال البيانات بنجاح");
            AutoNumber();
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            row = 0;
            show();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (row == 0)
            {
                tbl.Clear();
                tbl = db.readData("select count (Des_Id) from Deserved", "");
                row = Convert.ToInt32(tbl.Rows[0][0]) - 1;
                show();
            }
            else
            {
                row--;
                show();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("select count (Des_Id) from Deserved", "");
            if (Convert.ToInt32(tbl.Rows[0][0]) - 1 == row)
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

        private void btnLast_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("select count (Des_Id) from Deserved", "");
            row = Convert.ToInt32(tbl.Rows[0][0]) - 1;
            show();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            AutoNumber();
            FillType();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (NudPrice.Value <= 0) {
                MessageBox.Show("ادخال قيمة المصروف غير صحيحة", "تنبيه");
                return;
            }
            string d = DtpDate.Value.ToString("dd/MM/yyyy");
            db.readData("update Deserved set Price="+NudPrice.Value+",Date='"+d+"',Notes=N'"+txtNote.Text+ "',Type_Id="+cbxType.SelectedValue+"  where Des_Id=" + txtId.Text + "", "تم تعديل البيانات بنجاح");
            AutoNumber();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متأكد من رغبتك في مسح البيانات ؟", "تحذير", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                db.readData("Delete from Deserved where Des_Id=" + txtId.Text + "", "تم مسح المصروف بنجاح");
                AutoNumber();
            }
        }

        private void btnDeleteAll_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متأكد من رغبتك في مسح جميع المصروفات ؟", "تحذير", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                db.readData("Delete from Deserved ", "تم مسح بيانات جميع المصروفات بنجاح");
                AutoNumber();
            }
        }

        
    }
}