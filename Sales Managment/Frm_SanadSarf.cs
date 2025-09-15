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
    public partial class Frm_SanadSarf : DevExpress.XtraEditors.XtraForm
    {
        public Frm_SanadSarf()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();
        private void AutoNumber()
        {
            tbl.Clear();
            tbl = db.readData("select MAX (Order_Id) from Sanad_Sarf;", "");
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
            txtName.Clear();
            txtTo.Clear();
            txtReason.Clear();
            btnAdd.Enabled = true;
            btnNew.Enabled = true;
            btnDelete.Enabled = false;
            btnDeleteAll.Enabled = false;

        }

        int row;
        private void show()
        {
            tbl.Clear();
            tbl = db.readData("Select * from Sanad_Sarf", "");

            if (tbl.Rows.Count <= 0)
            {
                MessageBox.Show("لا يوجد بيانات في هذه الشاشة", "تنبيه");
            }
            else
            {
                try
                {
                    txtId.Text = tbl.Rows[row][0].ToString();
                    txtName.Text = tbl.Rows[row][1].ToString();
                    NudPrice.Value = Convert.ToDecimal(tbl.Rows[row][2]);
                    this.Text = tbl.Rows[row][3].ToString();
                    DateTime dt = DateTime.ParseExact(this.Text, "dd/MM/yyyy", null);
                    DtpDate.Value = dt;
                    txtTo.Text = tbl.Rows[row][4].ToString();
                    txtReason.Text = tbl.Rows[row][5].ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            btnAdd.Enabled = false;
            btnNew.Enabled = true;
            btnDelete.Enabled = true;
            btnDeleteAll.Enabled = true;
        }
        string stock_Id = "";
        private void Frm_SanadSarf_Load(object sender, EventArgs e)
        {
            AutoNumber();
              stock_Id =Convert.ToString( Properties.Settings.Default.Stock_Id );
        }
        private void Print()
        {
            int Id = Convert.ToInt32(txtId.Text);
            DataTable tblRpt = new DataTable();

            tblRpt.Clear();
            tblRpt = db.readData("SELECT [Order_Id] as'رقم العملية',[Name] as'اسم المسئول ',[Price] as'المبلغ',[Date] as'تاريخ العملية',[To_] as'تم الصرف الى',[Reason] as'السبب'FROM [dbo].[Sanad_Sarf] where Order_Id=" + txtId.Text + "", "");
            try
            {
                Frm_Printing frm = new Frm_Printing();
                frm.crystalReportViewer1.RefreshReport();
                RptSanadSarf rpt = new RptSanadSarf();
                rpt.SetDatabaseLogon("", "", @"AHMED-LUTFY\SQLEXPRESS", "Sales_System");
                rpt.SetDataSource(tblRpt);
                rpt.SetParameterValue("ID", Id);
                frm.crystalReportViewer1.ReportSource = rpt;
                System.Drawing.Printing.PrintDocument printDocument = new System.Drawing.Printing.PrintDocument();
                rpt.PrintOptions.PrinterName = printDocument.PrinterSettings.PrinterName;
                // rpt.PrintToPrinter(1, true, 0, 0);
                frm.ShowDialog();

            }
            catch (Exception ex) { }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "")
            {
                MessageBox.Show("من فضلك ادخل اسم المسئول عن الصرف", "تنبيه");
                return;
            }
            if (txtTo.Text == "")
            {
                MessageBox.Show("من فضلك ادخل اسم المسئول عن استلام سند الصرف", "تنبيه");
                return;
            }
            if (NudPrice.Value <= 0)
            {
                MessageBox.Show("من فضلك ادخل قيمة سند قبض صحيحة", "تنبيه");
                return;
            }
            string d = DtpDate.Value.ToString("dd/MM/yyyy");
            decimal stock_Money = 0;
            try
            {
                stock_Money = Convert.ToDecimal(db.readData("select * from Stock where Stock_Id="+stock_Id+"", "").Rows[0][1]);
                
            }
            catch (Exception) { }
            if (stock_Money < NudPrice.Value)
            {
                MessageBox.Show("لا يوجد في الخزنة رصيد كافي لاتمام العملية", "تنبيه");
                return;
            }
            db.exceuteData("update Stock set Money=Money-" + NudPrice.Value + " where Stock_Id=" + stock_Id + "", "");
            db.exceuteData("insert into Stock_Pull (Stock_Id,Money,Date,Name,Type,Reason) values (" + stock_Id + "," + NudPrice.Value + ",N'" + d + "',N'" + txtName.Text + "',N'سند صرف',N'" + txtReason.Text + "') ", "");
            db.exceuteData("insert into Sanad_Sarf Values (" + txtId.Text + ",N'" + txtName.Text + "'," + NudPrice.Value + ",N'" + d + "',N'" + txtTo.Text + "',N'" + txtReason.Text + "')", "تم ادخال بيانات سند الصرف بنجاح");
            Print();
            AutoNumber();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            AutoNumber();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متأكد من رغبتك في مسح البيانات ؟", "تحذير", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                db.readData("Delete from Sanad_Sarf where Order_Id=" + txtId.Text + "", "تم مسح البيانات بنجاح");
                AutoNumber();
            }
        }

        private void btnDeleteAll_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("هل انت متأكد من رغبتك في مسح جميع المصروفات ؟", "تحذير", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                db.readData("Delete from Sanad_Sarf ", "تم مسح بيانات جميع البيانات بنجاح");
                AutoNumber();
            }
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
                tbl = db.readData("select count (Order_Id) from Sanad_Sarf", "");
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
            tbl = db.readData("select count (Order_Id) from Sanad_Sarf", "");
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
            tbl = db.readData("select count (Order_Id) from Sanad_Sarf", "");
            row = Convert.ToInt32(tbl.Rows[0][0]) - 1;
            show();
        }
    }
}