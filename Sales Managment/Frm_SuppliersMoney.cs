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
    public partial class Frm_SuppliersMoney : DevExpress.XtraEditors.XtraForm
    {
        public Frm_SuppliersMoney()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();

        private void FillSuppliers()
        {
            cbxSuppliers.DataSource = db.readData("select * from Suppliers", "");
            cbxSuppliers.DisplayMember = "Sup_Name";
            cbxSuppliers.ValueMember = "Sup_Id";

        }
        string stockId = "";
        private void Frm_SuppliersMoney_Load(object sender, EventArgs e)
        {
            stockId = Convert.ToString(Properties.Settings.Default.Stock_Id);
            try
            {
                FillSuppliers();
                rbtnPayAll_CheckedChanged(null, null);
            }
            catch (Exception ex) { }
            DtpDate.Text = DateTime.Now.ToShortDateString();
            tbl.Clear();
            tbl = db.readData("SELECT [Order_Id] as'رقم الفاتورة',Suppliers.Sup_Name as 'اسم المورد',[Price] as 'السعر',[Order_Date] as 'تاريخ الفاتورة',[Reminder_Date] as 'تاريخ الاستحقاق'FROM [dbo].[Suppliers_Money],Suppliers where Suppliers.Sup_Id = [Suppliers_Money].Sup_Id", "");
            DgvSearch.DataSource = tbl;

            decimal totalPrice = 0;
            for (int i = 0; i <= tbl.Rows.Count - 1; i++)
            {
                totalPrice += Convert.ToDecimal(DgvSearch.Rows[i].Cells[2].Value);
            }
            txtTotal.Text = Math.Round(totalPrice, 2).ToString();

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            if (rbtnAllSuppliers.Checked == true)
            {
                tbl = db.readData("SELECT [Order_Id] as'رقم الفاتورة',Suppliers.Sup_Name as 'اسم المورد',[Price] as 'السعر',[Order_Date] as 'تاريخ الفاتورة',[Reminder_Date] as 'تاريخ الاستحقاق'FROM [dbo].[Suppliers_Money],Suppliers where Suppliers.Sup_Id = [Suppliers_Money].Sup_Id", "");
            }
            else if (rbtnOneSuppliers.Checked == true)
            {
                tbl = db.readData("SELECT [Order_Id] as'رقم الفاتورة',Suppliers.Sup_Name as 'اسم المورد',[Price] as 'السعر',[Order_Date] as 'تاريخ الفاتورة',[Reminder_Date] as 'تاريخ الاستحقاق'FROM [dbo].[Suppliers_Money],Suppliers where Suppliers.Sup_Id = [Suppliers_Money].Sup_Id and Suppliers.Sup_Id=" + cbxSuppliers.SelectedValue + " ", "");

            }
            DgvSearch.DataSource = tbl;

            decimal totalPrice = 0;
            for (int i = 0; i <= tbl.Rows.Count - 1; i++)
            {
                totalPrice += Convert.ToDecimal(DgvSearch.Rows[i].Cells[2].Value);
            }
            txtTotal.Text = Math.Round(totalPrice, 2).ToString();
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (DgvSearch.Rows.Count >= 1)
            {
                string d = DtpDate.Value.ToString("dd/MM/yyyy");
                decimal stock_Money = 0;
                tbl.Clear();
                tbl = db.readData("select * from Stock where Stock_Id=" + stockId + "", "");
                stock_Money = Convert.ToDecimal(tbl.Rows[0][1]);
                if (rbtnPayAll.Checked == true)
                {
                    if (Convert.ToDecimal(DgvSearch.CurrentRow.Cells[2].Value) > stock_Money)
                    {
                        MessageBox.Show(" المبلغ في الخزنة غير كافي لاتمام العملية ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    
                }
                else
                { 
                   if( Convert.ToDecimal(NudPrice.Value) > stock_Money)
                    {
                        MessageBox.Show(" المبلغ في الخزنة غير كافي لاتمام العملية ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return; 
                    }
                }
                if (rbtnPayAll.Checked == true)
                {

                    if (MessageBox.Show("هل انت متأكد من رغبتك في سداد المبلغ ؟", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {

                        if (rbtnAllSuppliers.Checked == true)
                        {
                            MessageBox.Show("من فضلك حدد اسم المورد", "تنبيه");
                            return;
                        }
                    }
                    db.exceuteData("delete from Suppliers_Money where Order_Id = " + DgvSearch.CurrentRow.Cells[0].Value + " and Price = " + DgvSearch.CurrentRow.Cells[2].Value + "", "");
                    db.exceuteData("insert into  Suppliers_Report values (" + DgvSearch.CurrentRow.Cells[0].Value + "," + DgvSearch.CurrentRow.Cells[2].Value + ",N'" + d + "'," + cbxSuppliers.SelectedValue + ")", "تم سداد المبلغ بنجاح");
                    Frm_SuppliersMoney_Load(null, null);
                }
                else if (rbtnPayPart.Checked == true)
                {
                    if (MessageBox.Show("هل انت متأكد من رغبتك في سداد المبلغ ؟", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        if (rbtnAllSuppliers.Checked == true)
                        {
                            MessageBox.Show("من فضلك حدد اسم المورد", "تنبيه");
                            return;
                        }
                        decimal money = Convert.ToDecimal(DgvSearch.CurrentRow.Cells[2].Value) - NudPrice.Value;
                        db.exceuteData("update Suppliers_Money set Price=" + money + " where Order_Id=" + DgvSearch.CurrentRow.Cells[0].Value + " and Price=" + DgvSearch.CurrentRow.Cells[2].Value + "", "");
                        db.exceuteData("insert into Suppliers_Report values(" + DgvSearch.CurrentRow.Cells[0].Value + "," + NudPrice.Value + ",N'" + d + "'," + cbxSuppliers.SelectedValue + ")", "تم سداد المبلغ بنجاح");
                        Frm_SuppliersMoney_Load(null, null);
                    }
                }
                if (rbtnPayAll.Checked == true)
                {
                    db.exceuteData("insert into Stock_Pull (Stock_Id,Money,Date,Name,Type,Reason) values (" + stockId + "," + DgvSearch.CurrentRow.Cells[2].Value + ",N'" + d + "',N'" + Properties.Settings.Default.USARNAME + "',N'مستحقات الى موردين',N'') ", "");
                    db.exceuteData("update Stock set Money=Money - " + DgvSearch.CurrentRow.Cells[2].Value + " where Stock_Id=" + stockId + "", "");
                }
                else
                {
                    db.exceuteData("insert into Stock_Pull (Stock_Id,Money,Date,Name,Type,Reason) values (" + stockId + "," + NudPrice.Value + ",N'" + d + "',N'" + Properties.Settings.Default.USARNAME + "',N'مستحقات الى موردين',N'') ", "");
                    db.exceuteData("update Stock set Money=Money - " + NudPrice.Value + " where Stock_Id=" + stockId + "", "");

                }
            }
        }
        private void printOneSupplier()
        {
            string name = Convert.ToString(cbxSuppliers.Text);
            DataTable tblRpt = new DataTable();
            tblRpt.Clear();
            tblRpt = db.readData("SELECT [Order_Id] as'رقم الفاتورة',Suppliers.Sup_Id as 'رقم المورد',Suppliers.Sup_Name as 'اسم المورد',[Price] as 'السعر',[Order_Date] as 'تاريخ الفاتورة',[Reminder_Date] as 'تاريخ الاستحقاق'FROM [dbo].[Suppliers_Money],Suppliers where Suppliers.Sup_Id = [Suppliers_Money].Sup_Id and Suppliers.Sup_Name=N'" + name +"' ", "");
            try
            {
                Frm_Printing frm = new Frm_Printing();
                frm.crystalReportViewer1.RefreshReport();
                RptSupplierMoney rpt = new RptSupplierMoney();
                rpt.SetDatabaseLogon("", "", @"AHMED-LUTFY\SQLEXPRESS", "Sales_System");
                rpt.SetDataSource(tblRpt);
                rpt.SetParameterValue("Name", name);    
                frm.crystalReportViewer1.ReportSource = rpt;
                System.Drawing.Printing.PrintDocument printDocument = new System.Drawing.Printing.PrintDocument();
                rpt.PrintOptions.PrinterName = printDocument.PrinterSettings.PrinterName;
                //rpt.PrintToPrinter(1, true, 0, 0);
                frm.ShowDialog();

            }
            catch (Exception ex) { }



        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            if (rbtnOneSuppliers.Checked == true)
            {
                if (DgvSearch.Rows.Count >= 1)
                {
                    printOneSupplier();
                }
            }

        }

        private void rbtnPayAll_CheckedChanged(object sender, EventArgs e)
        {
            NudPrice.Enabled = false;
        }

        private void rbtnPayPart_CheckedChanged(object sender, EventArgs e)
        {
            NudPrice.Enabled = true;
        }
    }

        
    }

