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
using System.Xml.Linq;

namespace Sales_Managment
{
    public partial class Frm_CustomerMoney : DevExpress.XtraEditors.XtraForm
    {
        public Frm_CustomerMoney()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();
        private void FillCustomers()
        {
            cbxCustomer.DataSource = db.readData("select * from Customers", "");
            cbxCustomer.DisplayMember = "Cust_Name";
            cbxCustomer.ValueMember = "Cust_Id";

        }
        string stock_Id = "";
        private void Frm_CustomerMoney_Load(object sender, EventArgs e)
        {
            stock_Id = Convert.ToString(Properties.Settings.Default.Stock_Id);
            try
            {
                FillCustomers();
                NudPrice.Value = 1;
                rbtnPayAll_CheckedChanged(null, null);
                
            }
            catch (Exception ex) { }
            DtpDate.Text = DateTime.Now.ToShortDateString();
            tbl.Clear();
            tbl = db.readData("SELECT [Order_Id] as 'رقم الفاتورة',[Cust_Name] as 'اسم العميل',[Price] as 'المبلغ المستحق',[Order_Date] as 'تاريخ الفاتورة',[Reminder_Date] as 'تاريخ الاستحقاق'FROM [dbo].[Customers_Money]", "");
            DgvSearch.DataSource = tbl;

            decimal totalPrice = 0;
            for (int i = 0; i <= tbl.Rows.Count - 1; i++)
            {
                totalPrice += Convert.ToDecimal(DgvSearch.Rows[i].Cells[2].Value);
            }
            txtTotal.Text = Math.Round(totalPrice, 2).ToString();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            if (rbtnAllCustomers.Checked == true)
            {
                tbl = db.readData("SELECT [Order_Id] as 'رقم الفاتورة',[Cust_Name] as 'اسم العميل',[Price] as 'المبلغ المستحق',[Order_Date] as 'تاريخ الفاتورة',[Reminder_Date] as 'تاريخ الاستحقاق'FROM [dbo].[Customers_Money]  ", "");
            }
            else if (rbtnOneCustomer.Checked == true)
            {
                tbl = db.readData("SELECT [Order_Id] as 'رقم الفاتورة',[Cust_Name] as 'اسم العميل',[Price] as 'المبلغ المستحق',[Order_Date] as 'تاريخ الفاتورة',[Reminder_Date] as 'تاريخ الاستحقاق'FROM [dbo].[Customers_Money] where Cust_Name=N'" + cbxCustomer.Text + "' ", "");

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
                if (rbtnPayAll.Checked == true)
                {

                    if (MessageBox.Show("هل انت متأكد من رغبتك في سداد المبلغ ؟", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {

                        if (rbtnAllCustomers.Checked == true)
                        {
                            MessageBox.Show("من فضلك حدد اسم العميل", "تنبيه");
                            return;
                        }
                    }
                    db.exceuteData("delete from Customers_Money where Order_Id = " + DgvSearch.CurrentRow.Cells[0].Value + " and Price = " + DgvSearch.CurrentRow.Cells[2].Value + "", "");
                    db.exceuteData("insert into  Customers_Report values (" + DgvSearch.CurrentRow.Cells[0].Value + "," + DgvSearch.CurrentRow.Cells[2].Value + ",N'" + d + "',N'" + cbxCustomer.Text + "')", "تم سداد المبلغ بنجاح");
                    Frm_CustomerMoney_Load(null, null);
                }
                else if (rbtnPayPart.Checked == true)
                {
                    if (MessageBox.Show("هل انت متأكد من رغبتك في سداد المبلغ ؟", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        if (rbtnAllCustomers.Checked == true)
                        {
                            MessageBox.Show("من فضلك حدد اسم العميل", "تنبيه");
                            return;
                        }
                        decimal money = Convert.ToDecimal(DgvSearch.CurrentRow.Cells[2].Value) - NudPrice.Value;
                        db.exceuteData("update Customers_Money set Price=" + money + " where Order_Id=" + DgvSearch.CurrentRow.Cells[0].Value + " and Price=" + DgvSearch.CurrentRow.Cells[2].Value + "", "");
                        db.exceuteData("insert into Customers_Report values(" + DgvSearch.CurrentRow.Cells[0].Value + "," + NudPrice.Value + ",N'" + d + "',N'" + cbxCustomer.Text + "')", "تم سداد المبلغ بنجاح");
                        Frm_CustomerMoney_Load(null, null);
                    }
                }
                if (rbtnPayAll.Checked == true)
                {
                    db.exceuteData("insert into Stock_Insert (Stock_Id,Money,Date,Name,Type,Reason) values (" + stock_Id + "," + DgvSearch.CurrentRow.Cells[2].Value + ",N'" + d + "',N'" + Properties.Settings.Default.USARNAME + "',N'مستحقات من عملاء',N'') ", "");
                    db.exceuteData("update Stock set Money=Money + " + DgvSearch.CurrentRow.Cells[2].Value + " where Stock_Id=" + stock_Id + "", "");
                }
                else
                {
                    db.exceuteData("insert into Stock_Insert (Stock_Id,Money,Date,Name,Type,Reason) values (" + stock_Id + "," + NudPrice.Value + ",N'" + d + "',N'" + Properties.Settings.Default.USARNAME + "',N'مستحقات من عملاء',N'') ", "");
                    db.exceuteData("update Stock set Money=Money + " + NudPrice.Value + " where Stock_Id=" + stock_Id + "", "");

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
        private void printOneCustomer()
        {
            string name = Convert.ToString(cbxCustomer.Text);
            DataTable tblRpt = new DataTable();

            tblRpt.Clear();
            tblRpt = db.readData("SELECT [Order_Id] as 'رقم الفاتورة',[Cust_Name] as 'اسم العميل',[Price] as 'المبلغ المستحق',[Order_Date] as 'تاريخ الفاتورة',[Reminder_Date] as 'تاريخ الاستحقاق'FROM [dbo].[Customers_Money] where Cust_Name=N'"+name+"'  ", "");
            try
            {
                Frm_Printing frm = new Frm_Printing();
                frm.crystalReportViewer1.RefreshReport();
                RptCustomerMoney rpt = new RptCustomerMoney ();
                rpt.SetDatabaseLogon("", "", @"AHMED-LUTFY\SQLEXPRESS", "Sales_System");
                rpt.SetDataSource(tblRpt);
                rpt.SetParameterValue("Name", name);
                frm.crystalReportViewer1.ReportSource = rpt;
                System.Drawing.Printing.PrintDocument printDocument = new System.Drawing.Printing.PrintDocument();
                rpt.PrintOptions.PrinterName = printDocument.PrinterSettings.PrinterName;
                // rpt.PrintToPrinter(1, true, 0, 0);
                frm.ShowDialog();

            }
            catch (Exception ex) { }



        }
        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            if (rbtnOneCustomer.Checked == true)
            {
                if (DgvSearch.Rows.Count >= 1)
                {
                    printOneCustomer();
                }
            }
        }
    }
}