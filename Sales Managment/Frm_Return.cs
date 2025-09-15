using DevExpress.Utils.Html.Internal;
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
using Microsoft.VisualBasic;

namespace Sales_Managment
{
    public partial class Frm_Return : DevExpress.XtraEditors.XtraForm
    {
        public Frm_Return()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();
        private void fillStore()
        {
            cbxStore1.DataSource = db.readData("select * from Store", "");
            cbxStore1.DisplayMember = "Store_Name";
            cbxStore1.ValueMember = "Store_Id";
            //=============================================================
            cbxStore2.DataSource = db.readData("select * from Store", "");
            cbxStore2.DisplayMember = "Store_Name";
            cbxStore2.ValueMember = "Store_Id";
        }
        string stockId = "";
        private void Frm_Return_Load(object sender, EventArgs e)
        {
            fillStore();
            DtpDate.Text=DateTime.Now.ToShortDateString();
            CustSupName();
            stockId =Convert.ToString(Properties.Settings.Default.Stock_Id);
        }
        private void CustSupName()
        {
            if (rbtnSales.Checked == true)
            {
                lblName1.Text = "اسم العميل :";
                lblName2.Text = "اسم العميل :";
                labelControl10.Text = "الى المخزن :";
                labelControl12.Text = "الى المخزن :";
            }
            else
            {
                lblName1.Text = "اسم المورد :";
                lblName2.Text = "اسم المورد :";
                labelControl10.Text = "من المخزن :";
                labelControl12.Text = "من المخزن :";
            }
            string d = DtpDate.Value.ToString("dd/MM/yyyy");
        }
        // When Press Sales Return
        private void SalesReturn()
        {
            tbl.Clear();
            tbl = db.readData("SELECT [Order_Id] as'رقم الفاتورة',[Cust_Name] as'اسم العميل',Products.Pro_Name as'اسم المنتج',Sales_Detalis.Qty as'الكمية',Price as 'السعر',([Sales_Detalis].Tax_Value * [Sales_Detalis].Qty) as 'الضريبة',[Sales_Detalis].[Price_Tax] as' السعر بعد الضريبة',[Discount] as'الخصم',[Total] as'الاجمالي',Unit as 'الوحدة',[TotalOrder] as'اجمالي الفاتورة',[Madfou3] as'المدفوع',[Baky] as'الباقي',[Date] as'التاريخ',[User_Name] as'الكاشير' FROM [dbo].[Sales_Detalis],Products where Products.Pro_Id=Sales_Detalis.Pro_Id and Order_Id=" + txtId.Text + "", "");
            DgvSearch.DataSource = tbl;

            decimal totalOrder=0 , totalMadfou3=0 , baky=0 , taxValue=0 , totalAfterTax=0;
            for (int i = 0; i <= DgvSearch.Rows.Count - 1; i++)
            {
                totalOrder += Convert.ToDecimal(DgvSearch.Rows[i].Cells[8].Value) - Convert.ToDecimal(DgvSearch.Rows[i].Cells[5].Value);
                taxValue += Convert.ToDecimal(DgvSearch.Rows[i].Cells[5].Value);
                totalAfterTax += Convert.ToDecimal(DgvSearch.Rows[i].Cells[8].Value);
            }
            try
            {
                totalMadfou3 = Convert.ToDecimal(DgvSearch.Rows[0].Cells[11].Value);
                txtTotalOrder.Text = (Math.Round(totalOrder, 2)).ToString();
                txtMadfou3.Text = (Math.Round(totalMadfou3, 2)).ToString();
                txtTotalTax.Text = (Math.Round(taxValue, 2)).ToString();
                txtTotalOrderAfterTax.Text = (Math.Round(totalAfterTax,2)).ToString();
                baky = totalAfterTax - totalMadfou3;
                txtBaky.Text = (Math.Round(baky, 2)).ToString();
            }
            catch(Exception ex) { }
            CustSupName();
            //*****************************************************************************************************************************
            // Other Method For baky
            //decimal bakyDB = 0;
            //try
            //{
            //    bakyDB = Convert.ToDecimal( db.readData("SELECT Baky FROM Sales_Detalis WHERE Order_Id="+txtId.Text+"", "").Rows[0][0]);
            //}
            //catch (Exception ex) { }
            //*****************************************************************************************************************************
        }
        // When Press Buy Return
        private void BuyReturn()
        {
            tbl.Clear();
            tbl = db.readData("SELECT [Order_Id] as 'رقم الفاتورة',Suppliers.Sup_Name as 'اسم المورد',Products.Pro_Name as 'اسم المنتج',[Date] as 'التاريخ',[Buy_Detalis].Qty as 'الكمية',Unit_Name as 'الوحدة',[Price] as ' السعر قبل الضريبة',([Buy_Detalis].Tax_Value * [Buy_Detalis].Qty) as 'الضريبة',Price_Tax as 'السعر بعد الضريبة',[Discount] as 'الخصم',[Total] as 'اجمالي الصنف',[TotalOrder] as 'الاجمالي العام',[Madfou3] as 'المدفوع',[Baky] as 'المبلغ المتبقي',[User_Name] as 'اسم المستخدم' FROM [dbo].[Buy_Detalis], Suppliers , Products where Suppliers.Sup_Id=Buy_Detalis.Sup_Id and Products.Pro_Id=Buy_Detalis.Pro_Id and Order_Id=" + txtId.Text+"", "");
            DgvSearch.DataSource = tbl;

            decimal totalOrder = 0, totalMadfou3 = 0, baky = 0, taxValue = 0, totalAfterTax = 0;
            for (int i = 0; i <= DgvSearch.Rows.Count - 1; i++)
            {
                totalOrder += Convert.ToDecimal(DgvSearch.Rows[i].Cells[10].Value) - Convert.ToDecimal(DgvSearch.Rows[i].Cells[7].Value);
                taxValue += Convert.ToDecimal(DgvSearch.Rows[i].Cells[7].Value);
                totalAfterTax += Convert.ToDecimal(DgvSearch.Rows[i].Cells[10].Value);
            }
            try
            {
                totalMadfou3 = Convert.ToDecimal(DgvSearch.Rows[0].Cells[12].Value);
                txtTotalOrder.Text = (Math.Round(totalOrder, 2)).ToString();
                txtMadfou3.Text = (Math.Round(totalMadfou3, 2)).ToString();
                txtTotalTax.Text = (Math.Round(taxValue, 2)).ToString();
                txtTotalOrderAfterTax.Text = (Math.Round(totalAfterTax, 2)).ToString();
                baky = totalAfterTax - totalMadfou3;
                txtBaky.Text = (Math.Round(baky, 2)).ToString();
            }
            catch (Exception ex) { }
            CustSupName();

        }

        private void txtId_KeyPress(object sender, KeyPressEventArgs e)
        {
            // To Write Numbers Only *****************************************
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            //****************************************************************
            if (e.KeyChar == 13)
            {
                if (txtId.Text == "")
                {
                    MessageBox.Show("من فضلك ادخل رقم الفاتورة", "تنبيه",MessageBoxButtons.OK,MessageBoxIcon.Information);
                    return;
                }
                if (rbtnSales.Checked == true)
                {
                    SalesReturn();
                }
                else if (rbtnBuy.Checked == true)
                {
                    BuyReturn();
                }
            }
        }

        private void rbtnSales_CheckedChanged(object sender, EventArgs e)
        {
            CustSupName();
        }

        private void rbtnBuy_CheckedChanged(object sender, EventArgs e)
        {
            CustSupName();
        }
        private void onLodeScreen()
        {
            tbl.Clear();
            DgvSearch.DataSource = tbl;
            txtId.Clear();
            txtMadfou3.Clear();
            txtBaky.Clear();
            txtName1.Clear();
            txtName2.Clear();
            txtTotalOrder.Clear();
            txtTotalTax.Clear();
            txtTotalOrderAfterTax.Clear();
            rbtnSales.Checked = true;
            txtBaky.Text = "0";
            txtMadfou3.Text = "0";
            NudQty.Value = 1;
            txtId.Focus();
        }
        // When Press Return All Order Sales
        private void returnAllSales()
        {
            DataTable tblStock = new DataTable();
            if (txtName1.Text == "")
            {
                MessageBox.Show("من فضلك ادخل اسم العميل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            decimal stock_Money = 0;
            tblStock.Clear();
            tblStock = db.readData("select * from Stock where Stock_Id=" + stockId + "", "");
            stock_Money = Convert.ToDecimal(tblStock.Rows[0][1]);
            if (Convert.ToDecimal(txtTotalOrderAfterTax.Text) > stock_Money)
            {
                MessageBox.Show(" المبلغ في الخزنة غير كافي لاتمام العملية ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string d = DtpDate.Value.ToString("dd/MM/yyyy");
            db.readData("delete from Sales where Order_Id=" + DgvSearch.CurrentRow.Cells[0].Value + "", "");
            db.readData("delete from Sales_Detalis where Order_Id=" + DgvSearch.CurrentRow.Cells[0].Value + "", "");
            db.readData("delete from Sales_Rb7h where Order_Id=" + DgvSearch.CurrentRow.Cells[0].Value + "", "");
            // Insert Date Into Return Table
            db.exceuteData("insert into Returns (Order_Date , Order_Type) values (N'" + d + "',N'مرتجعات مبيعات')", "");
            int id = 1;
            try
            {
                id = Convert.ToInt32(db.readData("select max(Order_Id) from Returns ", "").Rows[0][0]);
            }
            catch (Exception) { }
            decimal totalTax = 0;
            // Insert Date Into Returns_Detalis Table
            for (int i = 0; i <= DgvSearch.Rows.Count - 1; i++)
            {
                db.exceuteData("insert into Returns_Detalis values(" + id + ",N'',N'" + txtName1.Text + "',N'" + DgvSearch.Rows[i].Cells[2].Value + "',N'" + d + "'," + DgvSearch.Rows[i].Cells[3].Value + "," + DgvSearch.Rows[i].Cells[4].Value + "," + DgvSearch.Rows[i].Cells[8].Value + ",N'"+Properties.Settings.Default.USARNAME+"'," + txtTotalOrderAfterTax.Text + "," + txtMadfou3.Text + "," + txtBaky.Text + ","+txtTotalTax.Text+","+ DgvSearch.Rows[i].Cells[6].Value + ",N'"+ DgvSearch.Rows[i].Cells[9].Value + "')", "");
                int ProID = 1;
                try
                {
                    ProID = Convert.ToInt32(db.readData("select Pro_Id From Products where Pro_Name=N'"+ DgvSearch.Rows[i].Cells[2].Value + "'", "").Rows[0][0]);
                }
                catch (Exception) { }
                decimal QtyInMain = 0 , realQty = 0 ;
                DataTable tblUnit = new DataTable();
                tblUnit.Clear();
                tblUnit = db.readData("select * from Products_Unit where Pro_Id=" + ProID + " and Unit_Name=N'" + DgvSearch.Rows[i].Cells[9].Value + "'", "");
                try
                {
                    QtyInMain = Convert.ToDecimal(tblUnit.Rows[0][3]);
                }
                catch (Exception) { }
                realQty =Convert.ToDecimal( DgvSearch.Rows[i].Cells[3].Value) / QtyInMain;

                 db.exceuteData("update Products set Qty = Qty +"+ realQty + " where Pro_Id="+ProID+"", "");
                DataTable tblQty= new DataTable();
                tblQty.Clear();
                tblQty = db.readData("select top 1 * from Products_Qty where Pro_Id="+ProID+ " and Store_Id="+cbxStore1.SelectedValue+"", "");
                if(tblQty.Rows.Count >= 1)
                {
                    db.exceuteData("update Products_Qty set Qty=Qty+"+realQty+ " where Pro_Id="+ProID+ " and Store_Id="+cbxStore1.SelectedValue+ " and Qty=" + tblQty.Rows[0][3] + " and Buy_Price="+ tblQty.Rows[0][4] + "", "");
                }
                else
                {
                    tblQty.Clear();
                    tblQty = db.readData("select top 1 * from Products_Qty where Pro_Id=" + ProID + "", "");
                    if (tblQty.Rows.Count >= 1)
                    {
                        db.exceuteData("insert into Products_Qty values (" + ProID + "," + cbxStore1.SelectedValue + ",N'" + cbxStore1.Text + "'," + realQty + "," + tblQty.Rows[0][4] + "," + DgvSearch.Rows[i].Cells[6].Value + ")", "");
                    }
                    else
                    {
                        string buyPrice = Microsoft.VisualBasic.Interaction.InputBox(" ادخل سعر الشراء للمنتج" +"  "+(DgvSearch.Rows[i].Cells[2].Value), "سعر الشراء ", "من فضلك ادخل السعر هنا", 1, 1);
                        db.exceuteData("insert into Products_Qty values (" + ProID + "," + cbxStore1.SelectedValue + ",N'" + cbxStore1.Text + "'," + realQty + "," + buyPrice + "," + DgvSearch.Rows[i].Cells[6].Value + ")", "");

                    }

                }
                totalTax += Convert.ToDecimal(DgvSearch.Rows[i].Cells[5].Value);
            }

            db.exceuteData("insert into Stock_Pull (Stock_Id,Money,Date,Name,Type,Reason) values (" + stockId + "," + txtTotalOrderAfterTax.Text + ",N'" + d + "',N'"+Properties.Settings.Default.USARNAME+"',N'مرتجعات مبيعات',N'') ", "");
            db.exceuteData("update Stock set Money=Money-" + txtTotalOrderAfterTax.Text + " where Stock_Id=" + stockId + "", "");
           
            decimal totalBefoeTax = 0;
            totalBefoeTax = Convert.ToDecimal(txtTotalOrderAfterTax.Text) - totalTax;
            db.exceuteData("insert into Taxes_Report (Order_Num,Order_Type,Tax_Type,Sup_Name,Cust_Name,Total_Order,Total_Tax,Total_AfterTax,Date) values(" + Convert.ToDecimal(DgvSearch.CurrentRow.Cells[0].Value) + ",N'مرتجعات مبيعات',N'القيمة المضافة',N'-----',N'" + txtName1.Text + "'," + totalBefoeTax + "," + totalTax + "," + txtTotalOrderAfterTax.Text + ",N'" + d + "')", "");
           
            MessageBox.Show("تمت عملية الارجاع بنجاح", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Information);
            onLodeScreen();

        }
        // When Press Return All Order Buy
        private void returnAllBuy()
        {
            if (txtName1.Text == "")
            {
                MessageBox.Show("من فضلك ادخل اسم المورد", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string d = DtpDate.Value.ToString("dd/MM/yyyy");
            db.readData("delete from Buy where Order_Id=" + DgvSearch.CurrentRow.Cells[0].Value + "", "");
            db.readData("delete from Buy_Detalis where Order_Id=" + DgvSearch.CurrentRow.Cells[0].Value + "", "");
            
            // Insert Date Into Return Table
            db.exceuteData("insert into Returns (Order_Date , Order_Type) values (N'" + d + "',N'مرتجعات مشتريات')", "");
            int id = 1;
            try
            {
                id = Convert.ToInt32(db.readData("select max(Order_Id) from Returns ", "").Rows[0][0]);
            }
            catch (Exception) { }
            decimal totalTax = 0;
            // Insert Date Into Returns_Detalis Table
            for (int i = 0; i <= DgvSearch.Rows.Count - 1; i++)
            {
                db.exceuteData("insert into Returns_Detalis values(" + id + ",N'" + txtName1.Text + "',N'',N'" + DgvSearch.Rows[i].Cells[2].Value + "',N'" + d + "'," + DgvSearch.Rows[i].Cells[4].Value + "," + DgvSearch.Rows[i].Cells[6].Value + "," + DgvSearch.Rows[i].Cells[10].Value + ",N'" + Properties.Settings.Default.USARNAME + "'," + txtTotalOrderAfterTax.Text + "," + txtMadfou3.Text + "," + txtBaky.Text + "," + txtTotalTax.Text + "," + DgvSearch.Rows[i].Cells[8].Value + ",N'" + DgvSearch.Rows[i].Cells[5].Value + "')", "");
                int ProID = 1;
                try
                {
                    ProID = Convert.ToInt32(db.readData("select Pro_Id From Products where Pro_Name=N'" + DgvSearch.Rows[i].Cells[2].Value + "'", "").Rows[0][0]);
                }
                catch (Exception) { }
                decimal QtyInMain = 0, realQty = 0;
                DataTable tblUnit = new DataTable();
                tblUnit.Clear();
                tblUnit = db.readData("select * from Products_Unit where Pro_Id=" + ProID + " and Unit_Name=N'" + DgvSearch.Rows[i].Cells[5].Value + "'", "");
                try
                {
                    QtyInMain = Convert.ToDecimal(tblUnit.Rows[0][3]);
                }
                catch (Exception) { }
                realQty = Convert.ToDecimal(DgvSearch.Rows[i].Cells[4].Value) / QtyInMain;
                db.exceuteData("update Products set Qty=Qty-" + realQty + " where Pro_Id=" + ProID + "", "");

                DataTable tblQty = new DataTable();
                tblQty.Clear();
                tblQty = db.readData("select * from Products_Qty where Pro_Id=" + ProID + " and Store_Id=" + cbxStore1.SelectedValue+"", "");
                decimal def = 0;
                // مشكلة في الكود
                    def = Convert.ToDecimal(tblQty.Rows[0][3]) - realQty;
                
                if (def < 0)
                {
                    MessageBox.Show("الكمية المراد ارجاعها غير موجودة في المخزن", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                else
                {
                    db.exceuteData("update Products_Qty set Qty=Qty-" + realQty + " where Pro_Id=" + ProID + " and Store_Id=" + cbxStore1.SelectedValue + " and Qty=" + tblQty.Rows[0][3] + " and Buy_Price=" + tblQty.Rows[0][4] + "", "");
                }
                totalTax += Convert.ToDecimal(DgvSearch.Rows[i].Cells[7].Value);
            }
            db.exceuteData("insert into Stock_Insert (Stock_Id,Money,Date,Name,Type,Reason) values (" + stockId + "," + txtTotalOrderAfterTax.Text + ",N'" + d + "',N'" + Properties.Settings.Default.USARNAME + "',N'مرتجعات مشتريات',N'') ", "");
            db.exceuteData("update Stock set Money=Money+" + txtTotalOrderAfterTax.Text + " where Stock_Id=" + stockId + "", "");
            
            decimal totalBefoeTax = 0;
            totalBefoeTax = Convert.ToDecimal(txtTotalOrderAfterTax.Text) - totalTax;
            db.exceuteData("insert into Taxes_Report (Order_Num,Order_Type,Tax_Type,Sup_Name,Cust_Name,Total_Order,Total_Tax,Total_AfterTax,Date) values(" + Convert.ToDecimal(DgvSearch.CurrentRow.Cells[0].Value) + ",N'مرتجعات مشتريات',N'القيمة المضافة',N'"+txtName1.Text+"',N'-----'," + totalBefoeTax + "," + totalTax + "," + txtTotalOrderAfterTax.Text + ",N'" + d + "')", "");
           
            MessageBox.Show("تمت عملية الارجاع بنجاح", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Information);
            onLodeScreen();
        }
        private void btnReturnAll_Click(object sender, EventArgs e)
        {
            if (DgvSearch.Rows.Count >= 1)
            {
                if(rbtnSales.Checked == true)
                {
                    returnAllSales();
                }
                else if(rbtnBuy.Checked == true)
                {
                    returnAllBuy();
                }
            }
        }
        // When user press return item only in sales
        private void returnItemSaleOnly()
        {
            DataTable tblStock = new DataTable();
            if (txtName2.Text == "")
            {
                MessageBox.Show("من فضلك ادخل اسم العميل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            decimal stock_Money = 0;
            tblStock.Clear();
            tblStock = db.readData("select * from Stock where Stock_Id=" + stockId + "", "");
            stock_Money = Convert.ToDecimal(tblStock.Rows[0][1]);
            if (Convert.ToDecimal(DgvSearch.CurrentRow.Cells[8].Value) > stock_Money)
            {
                MessageBox.Show(" المبلغ في الخزنة غير كافي لاتمام العملية ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int ProID = 1;
            try
            {
                ProID = Convert.ToInt32(db.readData("select Pro_Id From Products where Pro_Name=N'" + DgvSearch.CurrentRow.Cells[2].Value + "'", "").Rows[0][0]);
            }
            catch (Exception) { }
            string d = DtpDate.Value.ToString("dd/MM/yyyy");
            db.readData("delete from Sales_Detalis where Order_Id=" + DgvSearch.CurrentRow.Cells[0].Value + " and Pro_Id="+ProID+ " and Qty="+ DgvSearch.CurrentRow.Cells[3].Value + " and Total="+ DgvSearch.CurrentRow.Cells[8].Value + "", "");
            db.readData("delete from Sales_Rb7h where Order_Id=" + DgvSearch.CurrentRow.Cells[0].Value + " and Pro_Id=" + ProID + " and Qty=" + DgvSearch.CurrentRow.Cells[3].Value + " and Total=" + DgvSearch.CurrentRow.Cells[8].Value + "", "");
            // Insert Date Into Return Table
            db.exceuteData("insert into Returns (Order_Date , Order_Type) values (N'" + d + "',N'مرتجعات مبيعات')", "");
            int id = 1;
            try
            {
                id = Convert.ToInt32(db.readData("select max(Order_Id) from Returns ", "").Rows[0][0]);
            }
            catch (Exception) { }
            // Insert Date Into Returns_Detalis Table
            
                db.exceuteData("insert into Returns_Detalis values(" + id + ",N'',N'" + txtName2.Text + "',N'" + DgvSearch.CurrentRow.Cells[2].Value + "',N'" + d + "'," + DgvSearch.CurrentRow.Cells[3].Value + "," + DgvSearch.CurrentRow.Cells[4].Value + "," + DgvSearch.CurrentRow.Cells[8].Value + ",N'" + Properties.Settings.Default.USARNAME + "'," + txtTotalOrderAfterTax.Text + "," + txtMadfou3.Text + "," + txtBaky.Text + "," + txtTotalTax.Text + "," + DgvSearch.CurrentRow.Cells[6].Value + ",N'" + DgvSearch.CurrentRow.Cells[9].Value + "')", "");
                
                decimal QtyInMain = 0, realQty = 0 , totalTax = 0 ;
                DataTable tblUnit = new DataTable();
                tblUnit.Clear();
                tblUnit = db.readData("select * from Products_Unit where Pro_Id=" + ProID + " and Unit_Name=N'" + DgvSearch.CurrentRow.Cells[9].Value + "'", "");
                try
                {
                    QtyInMain = Convert.ToDecimal(tblUnit.Rows[0][3]);
                }
                catch (Exception) { }
                realQty = Convert.ToDecimal(DgvSearch.CurrentRow.Cells[3].Value) / QtyInMain;

                db.exceuteData("update Products set Qty = Qty +" + realQty + " where Pro_Id=" + ProID + "", "");
                DataTable tblQty = new DataTable();
                tblQty.Clear();
                tblQty = db.readData("select top 1 * from Products_Qty where Pro_Id=" + ProID + " and Store_Id=" + cbxStore2.SelectedValue + "", "");
                if (tblQty.Rows.Count >= 1)
                {
                    db.exceuteData("update Products_Qty set Qty=Qty+" + realQty + " where Pro_Id=" + ProID + " and Store_Id=" + cbxStore2.SelectedValue + " and Qty=" + tblQty.Rows[0][3] + " and Buy_Price=" + tblQty.Rows[0][4] + "", "");
                }
                else
                {
                    tblQty.Clear();
                    tblQty = db.readData("select top 1 * from Products_Qty where Pro_Id=" + ProID + "", "");
                    if (tblQty.Rows.Count >= 1)
                    {
                        db.exceuteData("insert into Products_Qty values (" + ProID + "," + cbxStore2.SelectedValue + ",N'" + cbxStore2.Text + "'," + realQty + "," + tblQty.Rows[0][4] + "," + DgvSearch.CurrentRow.Cells[6].Value + ")", "");
                    }
                    else
                    {
                        string buyPrice = Microsoft.VisualBasic.Interaction.InputBox(" ادخل سعر الشراء للمنتج" + "  " + (DgvSearch.CurrentRow.Cells[2].Value), "سعر الشراء ", "من فضلك ادخل السعر هنا", 1, 1);
                        db.exceuteData("insert into Products_Qty values (" + ProID + "," + cbxStore2.SelectedValue + ",N'" + cbxStore2.Text + "'," + realQty + "," + buyPrice + "," + DgvSearch.CurrentRow.Cells[6].Value + ")", "");

                    }

                }
            
            db.exceuteData("insert into Stock_Pull (Stock_Id,Money,Date,Name,Type,Reason) values (" + stockId + "," + DgvSearch.CurrentRow.Cells[8].Value + ",N'" + d + "',N'" + Properties.Settings.Default.USARNAME + "',N'مرتجعات مبيعات',N'') ", "");
            db.exceuteData("update Stock set Money=Money-" + DgvSearch.CurrentRow.Cells[8].Value + " where Stock_Id=" + stockId + "", "");
            // Insert into Tax Report
            totalTax = Convert.ToDecimal(DgvSearch.CurrentRow.Cells[5].Value);
            decimal totalBefoeTax = 0 , totalItem = 0 ;
            totalItem = Convert.ToDecimal(DgvSearch.CurrentRow.Cells[3].Value) * Convert.ToDecimal(DgvSearch.CurrentRow.Cells[6].Value);
            totalBefoeTax = Convert.ToDecimal (totalItem) - totalTax;
            db.exceuteData("insert into Taxes_Report (Order_Num,Order_Type,Tax_Type,Sup_Name,Cust_Name,Total_Order,Total_Tax,Total_AfterTax,Date) values(" + Convert.ToDecimal(DgvSearch.CurrentRow.Cells[0].Value) + ",N'مرتجعات مبيعات',N'القيمة المضافة',N'-----',N'"+txtName2.Text+"'," + totalBefoeTax + "," + totalTax + "," + totalItem + ",N'" + d + "')", "");

            MessageBox.Show("تمت عملية الارجاع بنجاح", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Information);
            onLodeScreen();
            
        }
        //***************************************************************************************************************
        // When user press return item only in Buy
        private void returnItemBuyOnly()
        {
            string d = DtpDate.Value.ToString("dd/MM/yyyy");
            if (txtName2.Text == "")
            {
                MessageBox.Show("من فضلك ادخل اسم المورد", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int ProID = 1;
            try
            {
                ProID = Convert.ToInt32(db.readData("select Pro_Id From Products where Pro_Name=N'" + DgvSearch.CurrentRow.Cells[2].Value + "'", "").Rows[0][0]);
            }
            catch (Exception) { }

            db.exceuteData("delete from Buy_Detalis where Order_Id =" + DgvSearch.CurrentRow.Cells[0].Value + " and Pro_Id = " + ProID + " and Qty = "+ DgvSearch.CurrentRow.Cells[4].Value + " and Total = "+ DgvSearch.CurrentRow.Cells[10].Value + " ", "");

            // Insert Date Into Return Table
            db.exceuteData("insert into Returns (Order_Date , Order_Type) values (N'" + d + "',N'مرتجعات مشتريات')", "");
            int id = 1;
            try
            {
                id = Convert.ToInt32(db.readData("select max(Order_Id) from Returns ", "").Rows[0][0]);
            }
            catch (Exception) { }
            // Insert Date Into Returns_Detalis Table
                db.exceuteData("insert into Returns_Detalis values(" + id + ",N'" + txtName2.Text + "',N'',N'" + DgvSearch.CurrentRow.Cells[2].Value + "',N'" + d + "'," + DgvSearch.CurrentRow.Cells[4].Value + "," + DgvSearch.CurrentRow.Cells[6].Value + "," + DgvSearch.CurrentRow.Cells[10].Value + ",N'" + Properties.Settings.Default.USARNAME + "'," + txtTotalOrderAfterTax.Text + "," + txtMadfou3.Text + "," + txtBaky.Text + "," + txtTotalTax.Text + "," + DgvSearch.CurrentRow.Cells[8].Value + ",N'" + DgvSearch.CurrentRow.Cells[5].Value + "')", "");

            decimal QtyInMain = 0, realQty = 0;
                DataTable tblUnit = new DataTable();
                tblUnit.Clear();
                tblUnit = db.readData("select * from Products_Unit where Pro_Id=" + ProID + " and Unit_Name=N'" + DgvSearch.CurrentRow.Cells[5].Value + "'", "");
                try
                {
                    QtyInMain = Convert.ToDecimal(tblUnit.Rows[0][3]);
                }
                catch (Exception) { }
                realQty = Convert.ToDecimal(DgvSearch.CurrentRow.Cells[4].Value) / QtyInMain;
                db.exceuteData("update Products set Qty=Qty-" + realQty + " where Pro_Id=" + ProID + "", "");

                DataTable tblQty = new DataTable();
                tblQty.Clear();
                tblQty = db.readData("select * from Products_Qty where Pro_Id=" + ProID + " and Store_Id=" + cbxStore2.SelectedValue + "", "");
                decimal def = 0;
                // مشكلة في الكود
                def = Convert.ToDecimal(tblQty.Rows[0][3]) - realQty;

                if (def < 0)
                {
                    MessageBox.Show("الكمية المراد ارجاعها غير موجودة في المخزن", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                else
                {
                    db.exceuteData("update Products_Qty set Qty=Qty-" + realQty + " where Pro_Id=" + ProID + " and Store_Id=" + cbxStore2.SelectedValue + " and Qty=" + tblQty.Rows[0][3] + " and Buy_Price=" + tblQty.Rows[0][4] + "", "");
                }
            
            db.exceuteData("insert into Stock_Insert (Stock_Id,Money,Date,Name,Type,Reason) values (" + stockId + "," + DgvSearch.CurrentRow.Cells[10].Value + ",N'" + d + "',N'" + Properties.Settings.Default.USARNAME + "',N'مرتجعات مشتريات',N'') ", "");
            db.exceuteData("update Stock set Money=Money+" + DgvSearch.CurrentRow.Cells[10].Value + " where Stock_Id=" + stockId + "", "");
           // Insert into Tax Report
           decimal totalTax = 0;
            totalTax = Convert.ToDecimal(DgvSearch.CurrentRow.Cells[7].Value);
            decimal totalBefoeTax = 0, totalItem = 0;
            totalItem = Convert.ToDecimal(DgvSearch.CurrentRow.Cells[4].Value) * Convert.ToDecimal(DgvSearch.CurrentRow.Cells[8].Value);
            totalBefoeTax = Convert.ToDecimal(totalItem) - totalTax;
            db.exceuteData("insert into Taxes_Report (Order_Num,Order_Type,Tax_Type,Sup_Name,Cust_Name,Total_Order,Total_Tax,Total_AfterTax,Date) values(" + Convert.ToDecimal(DgvSearch.CurrentRow.Cells[0].Value) + ",N'مرتجعات مشتريات',N'القيمة المضافة',N'"+txtName2.Text+"',N'-----'," + totalBefoeTax + "," + totalTax + "," + totalItem + ",N'" + d + "')", "");
           
            MessageBox.Show("تمت عملية الارجاع بنجاح", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Information);
            onLodeScreen();
        }
        //***************************************************************************************************************
        // When user press return Qty in Sale
        private void returnQtySaleOnly()
        {
            string d = DtpDate.Value.ToString("dd/MM/yyyy");
            DataTable tblStock = new DataTable();
            if (txtName2.Text == "")
            {
                MessageBox.Show("من فضلك ادخل اسم العميل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            decimal stock_Money = 0;
            tblStock.Clear();
            tblStock = db.readData("select * from Stock where Stock_Id=" + stockId + "", "");
            stock_Money = Convert.ToDecimal(tblStock.Rows[0][1]);
            if ((Convert.ToDecimal(DgvSearch.CurrentRow.Cells[6].Value)*NudQty.Value) > stock_Money)
            {
                MessageBox.Show(" المبلغ في الخزنة غير كافي لاتمام العملية ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int ProID = 1;
            try
            {
                ProID = Convert.ToInt32(db.readData("select Pro_Id From Products where Pro_Name=N'" + DgvSearch.CurrentRow.Cells[2].Value + "'", "").Rows[0][0]);
            }
            catch (Exception) { }
            decimal QtyInMain = 0, realQty = 0;
            DataTable tblUnit = new DataTable();
            tblUnit.Clear();
            tblUnit = db.readData("select * from Products_Unit where Pro_Id=" + ProID + " and Unit_Name=N'" + DgvSearch.CurrentRow.Cells[9].Value + "'", "");
            try
            {
                QtyInMain = Convert.ToDecimal(tblUnit.Rows[0][3]);
            }
            catch (Exception) { }
            realQty = NudQty.Value / QtyInMain;
            if ((Convert.ToDecimal(DgvSearch.CurrentRow.Cells[3].Value) - NudQty.Value) <= 0)
            {
                MessageBox.Show(" الكمية المراد استرجاعها اكبر من الكمية التي تم بيعها ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            db.readData("update Sales_Detalis set Qty = Qty - "+ realQty +" where Order_Id=" + DgvSearch.CurrentRow.Cells[0].Value + " and Pro_Id=" + ProID + " and Qty=" + DgvSearch.CurrentRow.Cells[3].Value + " and Total=" + DgvSearch.CurrentRow.Cells[8].Value + "", "");
            db.readData("update Sales_Rb7h set Qty = Qty - " + realQty + " where Order_Id=" + DgvSearch.CurrentRow.Cells[0].Value + " and Pro_Id=" + ProID + " and Qty=" + DgvSearch.CurrentRow.Cells[3].Value + " and Total=" + DgvSearch.CurrentRow.Cells[8].Value + "", "");
            // Insert Date Into Return Table
            db.exceuteData("insert into Returns (Order_Date , Order_Type) values (N'" + d + "',N'مرتجعات مبيعات')", "");
            int id = 1;
            try
            {
                id = Convert.ToInt32(db.readData("select max(Order_Id) from Returns ", "").Rows[0][0]);
            }
            catch (Exception) { }
            // Insert Date Into Returns_Detalis Table

            db.exceuteData("insert into Returns_Detalis values(" + id + ",N'',N'" + txtName2.Text + "',N'" + DgvSearch.CurrentRow.Cells[2].Value + "',N'" + d + "'," + realQty + "," + DgvSearch.CurrentRow.Cells[4].Value + "," + DgvSearch.CurrentRow.Cells[8].Value + ",N'" + Properties.Settings.Default.USARNAME + "'," + txtTotalOrderAfterTax.Text + "," + txtMadfou3.Text + "," + txtBaky.Text + "," + txtTotalTax.Text + "," + DgvSearch.CurrentRow.Cells[6].Value + ",N'" + DgvSearch.CurrentRow.Cells[9].Value + "')", "");
            
            db.exceuteData("update Products set Qty = Qty +" + realQty + " where Pro_Id=" + ProID + "", "");
            DataTable tblQty = new DataTable();
            tblQty.Clear();
            tblQty = db.readData("select top 1 * from Products_Qty where Pro_Id=" + ProID + " and Store_Id=" + cbxStore2.SelectedValue + "", "");
            if (tblQty.Rows.Count >= 1)
            {
                db.exceuteData("update Products_Qty set Qty=Qty+" + realQty + " where Pro_Id=" + ProID + " and Store_Id=" + cbxStore2.SelectedValue + " and Qty=" + tblQty.Rows[0][3] + " and Buy_Price=" + tblQty.Rows[0][4] + "", "");
            }
            else
            {
                tblQty.Clear();
                tblQty = db.readData("select top 1 * from Products_Qty where Pro_Id=" + ProID + "", "");
                if (tblQty.Rows.Count >= 1)
                {
                    db.exceuteData("insert into Products_Qty values (" + ProID + "," + cbxStore2.SelectedValue + ",N'" + cbxStore2.Text + "'," + realQty + "," + tblQty.Rows[0][4] + "," + DgvSearch.CurrentRow.Cells[6].Value + ")", "");
                }
                else
                {
                    string buyPrice = Microsoft.VisualBasic.Interaction.InputBox(" ادخل سعر الشراء للمنتج" + "  " + (DgvSearch.CurrentRow.Cells[2].Value), "سعر الشراء ", "من فضلك ادخل السعر هنا", 1, 1);
                    db.exceuteData("insert into Products_Qty values (" + ProID + "," + cbxStore2.SelectedValue + ",N'" + cbxStore2.Text + "'," + realQty + "," + buyPrice + "," + DgvSearch.CurrentRow.Cells[6].Value + ")", "");

                }
            }
            db.exceuteData("insert into Stock_Pull (Stock_Id,Money,Date,Name,Type,Reason) values (" + stockId + "," + (Convert.ToDecimal(DgvSearch.CurrentRow.Cells[6].Value) * NudQty.Value) + ",N'" + d + "',N'" + Properties.Settings.Default.USARNAME + "',N'مرتجعات مبيعات',N'') ", "");
            db.exceuteData("update Stock set Money=Money - " + (Convert.ToDecimal(DgvSearch.CurrentRow.Cells[6].Value) * NudQty.Value) + " where Stock_Id=" + stockId + "", "");
            
            // Insert into Tax Report
            decimal totalTax = 0 , itemTax = 0;
            itemTax = Convert.ToDecimal(DgvSearch.CurrentRow.Cells[5].Value) / Convert.ToDecimal(DgvSearch.CurrentRow.Cells[3].Value);
            totalTax = itemTax * NudQty.Value;
            decimal totalBefoeTax = 0, totalItem = 0;
            totalItem = NudQty.Value * Convert.ToDecimal(DgvSearch.CurrentRow.Cells[6].Value);
            totalBefoeTax = Convert.ToDecimal(totalItem) - totalTax;
            db.exceuteData("insert into Taxes_Report (Order_Num,Order_Type,Tax_Type,Sup_Name,Cust_Name,Total_Order,Total_Tax,Total_AfterTax,Date) values(" + Convert.ToDecimal(DgvSearch.CurrentRow.Cells[0].Value) + ",N'مرتجعات مبيعات',N'القيمة المضافة',N'-----',N'" + txtName2.Text + "'," + totalBefoeTax + "," + totalTax + "," + totalItem + ",N'" + d + "')", "");
            
            MessageBox.Show("تمت عملية الارجاع بنجاح", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Information);
            onLodeScreen();
        }
        //***************************************************************************************************************
        // When user press return Qty in Buy
        private void returnQtyBuyOnly()
        {
            if (txtName2.Text == "")
            {
                MessageBox.Show("من فضلك ادخل اسم المورد", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int ProID = 1;
            try
            {
                ProID = Convert.ToInt32(db.readData("select Pro_Id From Products where Pro_Name=N'" + DgvSearch.CurrentRow.Cells[2].Value + "'", "").Rows[0][0]);
            }
            catch (Exception) { }
            string d = DtpDate.Value.ToString("dd/MM/yyyy");

            decimal QtyInMain = 0, realQty = 0;
            DataTable tblUnit = new DataTable();
            tblUnit.Clear();
            tblUnit = db.readData("select * from Products_Unit where Pro_Id=" + ProID + " and Unit_Name=N'" + DgvSearch.CurrentRow.Cells[5].Value + "'", "");
            try
            {
                QtyInMain = Convert.ToDecimal(tblUnit.Rows[0][3]);
            }
            catch (Exception) { }
            realQty = NudQty.Value ;
            if ((Convert.ToDecimal(DgvSearch.CurrentRow.Cells[4].Value) - NudQty.Value) <= 0)
            {
                MessageBox.Show(" الكمية المراد استرجاعها اكبر من الكمية التي تم شرائها ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            db.readData("update Buy_Detalis set Qty=Qty - " + realQty + " where Order_Id=" + DgvSearch.CurrentRow.Cells[0].Value + " and Pro_Id=" + ProID + " and Qty=" + DgvSearch.CurrentRow.Cells[4].Value + " and Total=" + DgvSearch.CurrentRow.Cells[10].Value + "", "");

            // Insert Date Into Return Table
            db.exceuteData("insert into Returns (Order_Date , Order_Type) values (N'" + d + "',N'مرتجعات مشتريات')", "");
            int id = 1;
            try
            {
                id = Convert.ToInt32(db.readData("select max(Order_Id) from Returns ", "").Rows[0][0]);
            }
            catch (Exception) { }
            // Insert Date Into Returns_Detalis Table
            db.exceuteData("insert into Returns_Detalis values(" + id + ",N'" + txtName2.Text + "',N'',N'" + DgvSearch.CurrentRow.Cells[2].Value + "',N'" + d + "'," + realQty + "," + DgvSearch.CurrentRow.Cells[6].Value + "," + DgvSearch.CurrentRow.Cells[10].Value + ",N'" + Properties.Settings.Default.USARNAME + "'," + txtTotalOrderAfterTax.Text + "," + txtMadfou3.Text + "," + txtBaky.Text + "," + txtTotalTax.Text + "," + DgvSearch.CurrentRow.Cells[8].Value + ",N'" + DgvSearch.CurrentRow.Cells[5].Value + "')", "");
            DataTable tblUnit2 = new DataTable();
            tblUnit2.Clear();
            tblUnit2 = db.readData("select * from Products_Unit where Pro_Id=" + ProID + " and Unit_Name=N'" + DgvSearch.CurrentRow.Cells[5].Value + "'", "");
            try
            {
                QtyInMain = Convert.ToDecimal(tblUnit2.Rows[0][3]);
            }
            catch (Exception) { }
            realQty = NudQty.Value / QtyInMain;

            db.exceuteData("update Products set Qty=Qty - " + realQty + " where Pro_Id=" + ProID + "", "");

            DataTable tblQty = new DataTable();
            tblQty.Clear();
            tblQty = db.readData("select * from Products_Qty where Pro_Id=" + ProID + " and Store_Id=" + cbxStore2.SelectedValue + "", "");
            decimal def = 0;
            // مشكلة في الكود
            def = Convert.ToDecimal(tblQty.Rows[0][3]) - realQty;

            if (def < 0)
            {
                MessageBox.Show("الكمية المراد ارجاعها غير موجودة في المخزن", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                db.exceuteData("update Products_Qty set Qty=Qty-" + realQty + " where Pro_Id=" + ProID + " and Store_Id=" + cbxStore2.SelectedValue + " and Qty=" + tblQty.Rows[0][3] + " and Buy_Price=" + tblQty.Rows[0][4] + "", "");
            }

            db.exceuteData("insert into Stock_Insert (Stock_Id,Money,Date,Name,Type,Reason) values (" + stockId + "," + (Convert.ToDecimal(DgvSearch.CurrentRow.Cells[8].Value) * NudQty.Value) + ",N'" + d + "',N'" + Properties.Settings.Default.USARNAME + "',N'مرتجعات مشتريات',N'') ", "");
            db.exceuteData("update Stock set Money=Money+" + (Convert.ToDecimal(DgvSearch.CurrentRow.Cells[8].Value) * NudQty.Value) + " where Stock_Id=" + stockId + "", "");
            // Insert into Tax Report
            decimal totalTax = 0, itemTax = 0;
            itemTax = Convert.ToDecimal(DgvSearch.CurrentRow.Cells[7].Value) / Convert.ToDecimal(DgvSearch.CurrentRow.Cells[4].Value);
            totalTax = itemTax * NudQty.Value;
            decimal totalBefoeTax = 0, totalItem = 0;
            totalItem = NudQty.Value * Convert.ToDecimal(DgvSearch.CurrentRow.Cells[8].Value);
            totalBefoeTax = Convert.ToDecimal(totalItem) - totalTax;
            db.exceuteData("insert into Taxes_Report (Order_Num,Order_Type,Tax_Type,Sup_Name,Cust_Name,Total_Order,Total_Tax,Total_AfterTax,Date) values(" + Convert.ToDecimal(DgvSearch.CurrentRow.Cells[0].Value) + ",N'مرتجعات مشتريات',N'القيمة المضافة',N'" + txtName2.Text + "',N'-----'," + totalBefoeTax + "," + totalTax + "," + totalItem + ",N'" + d + "')", "");

            MessageBox.Show("تمت عملية الارجاع بنجاح", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Information);
            onLodeScreen();
        }
        //***************************************************************************************************************
        private void btnReturnItemOnly_Click(object sender, EventArgs e)
        {
            if(DgvSearch.Rows.Count >= 1)
            {
                if(rbtnReturnItemOnly.Checked == true)
                {
                    if (rbtnSales.Checked == true)
                    {
                        returnItemSaleOnly();
                    }
                    else if(rbtnBuy.Checked == true)
                    {
                        returnItemBuyOnly();
                    }
                }
                else if (rbtnReturnQtyOnly.Checked == true)
                {
                    if (rbtnSales.Checked == true)
                    {
                        returnQtySaleOnly();
                    }
                    else if (rbtnBuy.Checked == true)
                    {
                        returnQtyBuyOnly();
                    }
                }
            }
        }

        
    }
}