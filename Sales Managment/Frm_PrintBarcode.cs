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
    public partial class Frm_PrintBarcode : DevExpress.XtraEditors.XtraForm
    {
        public Frm_PrintBarcode()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();
        private void FillPro()
        {
            cbxProduct.DataSource = db.readData("select * from Products", "");
            cbxProduct.DisplayMember = "Pro_Name";
            cbxProduct.ValueMember = "Pro_Id";
            
        }
        private void Frm_PrintBarcode_Load(object sender, EventArgs e)
        {
            FillPro();
            txtProName.Text = Properties.Settings.Default.Pro_Name;
            txtBarcode.Text = Properties.Settings.Default.Pro_Barcode;
            txtSalePrice.Text= Properties.Settings.Default.Pro_Price.ToString();
            labelControl4_Click(null, null);
        }
        private void btnRandomBarcode_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("select * from Random_Barcode", "");
            if (tbl.Rows.Count<=0)
            {
                txtBarcode.Text = "1000000";
                db.exceuteData("insert into Random_Barcode values(1000000) ", "");
            }
            else
            {
                txtBarcode.Text = (Convert.ToInt32(tbl.Rows[0][0]) + 1).ToString();
                db.exceuteData("update Random_Barcode set Barcode="+ (Convert.ToInt32(tbl.Rows[0][0]) + 1) + " ", "");
            }
            labelControl4_Click(null, null);
        }

        private void btnPrintPreview_Click(object sender, EventArgs e)
        {
            if(txtProName.Text=="" || txtBarcode.Text=="" || txtSalePrice.Text == "")
            {
                MessageBox.Show("من فضلك اكمل البيانات", "تنبيه");
                return;
            }
            DataSet1 DS = new DataSet1();
            DS.Clear();
            RptPrintBarcode rpt = new RptPrintBarcode();
            DS.Tables["PrintBarcode"].Rows.Add(txtProName.Text,"*"+txtBarcode.Text.Trim()+ "*",txtBarcode.Text,txtSalePrice.Text);
            rpt.SetDataSource(DS);
            Frm_Printing frm = new Frm_Printing();
            frm.crystalReportViewer1.ReportSource = rpt;
            frm.crystalReportViewer1.Refresh();
            frm.ShowDialog();
            Properties.Settings.Default.Pro_Barcode=txtBarcode.Text;
            Properties.Settings.Default.Save();
            db.exceuteData("update Products set Barcode=N'"+txtBarcode.Text+ "' where Pro_Name=N'"+txtProName.Text+"'", "");
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (txtProName.Text == "" || txtBarcode.Text == "" || txtSalePrice.Text == "")
            {
                MessageBox.Show("من فضلك اكمل البيانات", "تنبيه");
                return;
            }
            DataSet1 DS = new DataSet1();
            DS.Clear();
            RptPrintBarcode rpt = new RptPrintBarcode();
            DS.Tables["PrintBarcode"].Rows.Add(txtProName.Text, "*" + txtBarcode.Text.Trim() + "*", txtBarcode.Text, txtSalePrice.Text);
            rpt.SetDataSource(DS);
            Frm_Printing frm = new Frm_Printing();
            frm.crystalReportViewer1.ReportSource = rpt;
            frm.crystalReportViewer1.Refresh();
            // frm.ShowDialog();
            System.Drawing.Printing.PrintDocument printDocument = new System.Drawing.Printing.PrintDocument();
            rpt.PrintOptions.PrinterName = printDocument.PrinterSettings.PrinterName;
            rpt.PrintToPrinter(1, true, 0, 0);
            Properties.Settings.Default.Pro_Barcode = txtBarcode.Text;
            Properties.Settings.Default.Save();
            db.exceuteData("update Products set Barcode=N'" + txtBarcode.Text + "' where Pro_Name=N'" + txtProName.Text + "'", "");
        }

        private void btnSaveBarcode_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("select * from Random_Barcode", "");
            if (tbl.Rows.Count <= 0)
            {
                
                db.exceuteData("insert into Random_Barcode values(N'"+txtBarcode.Text+"') ", "تم الحفظ بنجاح");
            }
            else
            {
                
                db.exceuteData("update Random_Barcode set Barcode='"+txtBarcode.Text+"' ", "تم الحفظ بنجاح");
            }
            labelControl4_Click(null, null);
        }

        private void labelControl4_Click(object sender, EventArgs e)
        {
            labelControl4.Text=txtBarcode.Text;
        }

        private void cbxProduct_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if(cbxProduct.Items.Count >= 1)
            {
                tbl.Clear();
                tbl = db.readData("select * from Products where Pro_Id="+cbxProduct.SelectedValue+"", "");
                if(tbl.Rows.Count >= 1) 
                {
                    txtProName.Text= tbl.Rows[0][1].ToString();
                    txtBarcode.Text= tbl.Rows[0][6].ToString();
                    txtSalePrice.Text= tbl.Rows[0][9].ToString();
                }
                labelControl4_Click(null, null);
            }
        }
    }
}