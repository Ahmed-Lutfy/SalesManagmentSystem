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
    public partial class Frm_Buy : DevExpress.XtraEditors.XtraForm
    {
        private static Frm_Buy frm;
        static void frm_FormClosed(object sender, FormClosedEventArgs e)
        {
            frm = null;
        }
        public static Frm_Buy GetFormBuy
        {
            get
            {
                if (frm == null)
                {
                    frm = new Frm_Buy();
                    frm.FormClosed += new FormClosedEventHandler(frm_FormClosed);
                }
                return frm;
            }
        }

        public Frm_Buy()
        {
            InitializeComponent();
            if (frm == null)
            {
                frm = this;
            }
        }
        Database db = new Database();
        DataTable tbl = new DataTable();
        private void AutoNumber()
        {
            tbl.Clear();
            tbl = db.readData("select MAX (Order_Id) from Buy;", "");
            if ((tbl.Rows[0][0].ToString() == DBNull.Value.ToString()))
            {
                txtId.Text = "1";
            }
            else
            {
                txtId.Text = (Convert.ToInt32(tbl.Rows[0][0]) + 1).ToString();
            }

            DtpDate.Text = DateTime.Now.ToShortDateString();
            DptAagel.Text = DateTime.Now.ToShortDateString();
            try
            {
                cbxItems.SelectedIndex = 0;
                cbxSuppliers.SelectedIndex = 0;
                cbxStore.SelectedIndex = 0; 
            }
            catch { }
            cbxItems.Text = "اختر منتج";
            // cbxSuppliers.Text = "";
            DgvBuy.Rows.Clear();
            rbtnCash.Checked = true;
            txtBarcode.Clear();
            txtBarcode.Focus();
            txtTotal.Clear();


        }
        private void FillItems()
        {
            cbxItems.DataSource = db.readData("select * from Products", "");
            cbxItems.DisplayMember = "Pro_Name";
            cbxItems.ValueMember = "Pro_Id";
        }
        public void FillSuppliers()
        {
            cbxSuppliers.DataSource = db.readData("select * from Suppliers", "");
            cbxSuppliers.DisplayMember = "Sup_Name";
            cbxSuppliers.ValueMember = "Sup_Id";
        }
        public void FillStore()
        {
            cbxStore.DataSource = db.readData("select * from Store", "");
            cbxStore.DisplayMember = "Store_Name";
            cbxStore.ValueMember = "Store_Id";
        }
        string stockId = "";
        private void Frm_Buy_Load(object sender, EventArgs e)
        {
            FillItems();
            FillSuppliers();
            FillStore();
            try
            {

                AutoNumber();

            }



            catch (Exception ex) { }
            stockId =Convert.ToString( Properties.Settings.Default.Stock_Id );
            lblUserName.Text = Properties.Settings.Default.USARNAME;
        }

        private void btnSuppliersBrowser_Click(object sender, EventArgs e)
        {
            Frm_Suppliers frm = new Frm_Suppliers();
            frm.ShowDialog();
        }

        private void btnItems_Click(object sender, EventArgs e)
        {
            if (cbxItems.Text == "")
            {
                MessageBox.Show("من فضلك اختر المنتج", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (cbxItems.Items.Count <= 0)
            {
                MessageBox.Show("من فضلك ادخل المنتجات أولا", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DataTable tblItems = new DataTable();
            tblItems.Clear();
            DataTable tblPrice = new DataTable();
            tblPrice.Clear();
            DataTable tblUnit = new DataTable();
            tblUnit.Clear();
            tblItems = db.readData("select * from Products where Pro_Id=" + cbxItems.SelectedValue + "", "");
            if (tblItems.Rows.Count >= 1)
            {
                try
                {
                    int CountQty = 0;
                    
                   
                    try
                    {
                        CountQty =Convert.ToInt32(db.readData("select sum(Pro_Id) from Products_Qty where Pro_Id=" + cbxItems.SelectedValue + "", ""));
                       
                    }
                    catch (Exception) { }

                    tblPrice = db.readData("select * from Products_Qty where Pro_Id=" + cbxItems.SelectedValue + "", "");


                    string Product_Id = tblItems.Rows[0][0].ToString();
                    string Product_Name = tblItems.Rows[0][1].ToString();
                    string Product_Qty = "1";
                    string Product_Price = tblPrice.Rows[CountQty][4].ToString();
                    string Product_Unit = tblItems.Rows[0][16].ToString();
                    decimal Discount = 0;


                    DgvBuy.Rows.Add(1);
                    int rowIndex = DgvBuy.Rows.Count - 1;
                    DgvBuy.Rows[rowIndex].Cells[0].Value = Product_Id;
                    DgvBuy.Rows[rowIndex].Cells[1].Value = Product_Name;
                    DgvBuy.Rows[rowIndex].Cells[2].Value = Product_Unit;
                    DgvBuy.Rows[rowIndex].Cells[3].Value = Product_Qty;
                    tblUnit = db.readData("select * from Products_Unit where Pro_Id=" + DgvBuy.CurrentRow.Cells[0].Value + " and Unit_Name=N'" + DgvBuy.CurrentRow.Cells[2].Value + "'", "");
                    decimal realPrice = 0;
                    try
                    {
                        realPrice = Convert.ToDecimal(Product_Price) / Convert.ToDecimal(tblUnit.Rows[0][3]);
                    }
                    catch (Exception) { }
                    decimal Total = Convert.ToDecimal(Product_Qty) * Convert.ToDecimal(realPrice);
                    DgvBuy.Rows[rowIndex].Cells[4].Value = Math.Round(realPrice, 2);
                    DgvBuy.Rows[rowIndex].Cells[5].Value = Discount;
                    DgvBuy.Rows[rowIndex].Cells[6].Value = Math.Round(Total, 2);
                }
                catch (Exception ex)
                {


                }
                try
                {
                    decimal TotalOrder = 0;
                    for (int i = 0; i <= DgvBuy.Rows.Count - 1; i++)
                    {
                        TotalOrder += Convert.ToDecimal(DgvBuy.Rows[i].Cells[6].Value);
                        DgvBuy.ClearSelection();
                        DgvBuy.FirstDisplayedScrollingRowIndex = DgvBuy.Rows.Count - 1;
                        DgvBuy.Rows[DgvBuy.Rows.Count - 1].Selected = true;
                    }
                    txtTotal.Text = Math.Round(TotalOrder, 2).ToString();
                    lblItemsCount.Text = DgvBuy.Rows.Count.ToString();
                }
                catch (Exception ex)
                {

                }
            }



        }

        private void btnDeleteItem_Click(object sender, EventArgs e)
        {
            if (DgvBuy.Rows.Count >= 1)
            {
                int index = DgvBuy.SelectedRows[0].Index;
                DgvBuy.Rows.RemoveAt(index);

                if (DgvBuy.Rows.Count <= 0)
                {
                    txtTotal.Text = "0";
                }

                try
                {
                    decimal TotalOrder = 0;
                    for (int i = 0; i <= DgvBuy.Rows.Count - 1; i++)
                    {
                        TotalOrder += Convert.ToDecimal(DgvBuy.Rows[i].Cells[6].Value);
                        DgvBuy.ClearSelection();
                        DgvBuy.FirstDisplayedScrollingRowIndex = DgvBuy.Rows.Count - 1;
                        DgvBuy.Rows[DgvBuy.Rows.Count - 1].Selected = true;
                    }
                    txtTotal.Text = Math.Round(TotalOrder, 2).ToString();
                    lblItemsCount.Text = DgvBuy.Rows.Count.ToString();
                }
                catch (Exception ex)
                {

                }

            }
        }

        private void txtBarcode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {

                DataTable tblItems = new DataTable();
                tblItems.Clear();
                DataTable tblPrice = new DataTable();
                tblPrice.Clear();
                DataTable tblUnit = new DataTable();
                tblUnit.Clear();
                tblItems = db.readData("select * from Products where Barcode=N'" + txtBarcode.Text + "'", "");
                if (tblItems.Rows.Count >= 1)
                {
                    try
                    {
                        cbxItems.SelectedValue = Convert.ToDecimal(tblItems.Rows[0][0]);
                    }
                    catch (Exception) { }
                    try
                    {
                        int CountQty = 0;
                        try
                        {
                            CountQty = Convert.ToInt32(db.readData("select sum(Pro_Id) from Products_Qty where Pro_Id=" + cbxItems.SelectedValue + "", ""));
                        }
                        catch (Exception) { }

                        tblPrice = db.readData("select * from Products_Qty where Pro_Id=" + cbxItems.SelectedValue + "", "");


                        string Product_Id = tblItems.Rows[0][0].ToString();
                        string Product_Name = tblItems.Rows[0][1].ToString();
                        string Product_Qty = "1";
                        string Product_Price = tblPrice.Rows[CountQty][4].ToString();
                        string Product_Unit = tblItems.Rows[0][16].ToString();
                        decimal Discount = 0;


                        DgvBuy.Rows.Add(1);
                        int rowIndex = DgvBuy.Rows.Count -1;
                        DgvBuy.Rows[rowIndex].Cells[0].Value = Product_Id;
                        DgvBuy.Rows[rowIndex].Cells[1].Value = Product_Name;
                        DgvBuy.Rows[rowIndex].Cells[2].Value = Product_Unit;
                        DgvBuy.Rows[rowIndex].Cells[3].Value = Product_Qty;
                        tblUnit = db.readData("select * from Products_Unit where Pro_Id=" + DgvBuy.CurrentRow.Cells[0].Value + " and Unit_Name=N'" + DgvBuy.CurrentRow.Cells[2].Value + "'", "");
                        decimal realPrice = 0;
                        try
                        {
                            realPrice = Convert.ToDecimal(Product_Price) / Convert.ToDecimal(tblUnit.Rows[0][3]);
                        }
                        catch (Exception) { }
                        decimal Total = Convert.ToDecimal(Product_Qty) * Convert.ToDecimal(realPrice);
                        DgvBuy.Rows[rowIndex].Cells[4].Value = Math.Round(realPrice, 2);
                        DgvBuy.Rows[rowIndex].Cells[5].Value = Discount;
                        DgvBuy.Rows[rowIndex].Cells[6].Value = Math.Round(Total, 2);
                    }
                    catch (Exception ex)
                    {


                    }
                    try
                    {
                        decimal TotalOrder = 0;
                        for (int i = 0; i <= DgvBuy.Rows.Count - 1; i++)
                        {
                            TotalOrder += Convert.ToDecimal(DgvBuy.Rows[i].Cells[6].Value);
                            DgvBuy.ClearSelection();
                            DgvBuy.FirstDisplayedScrollingRowIndex = DgvBuy.Rows.Count - 1;
                            DgvBuy.Rows[DgvBuy.Rows.Count - 1].Selected = true;
                        }
                        txtTotal.Text = Math.Round(TotalOrder, 2).ToString();
                        lblItemsCount.Text = DgvBuy.Rows.Count.ToString();
                    }
                    catch (Exception ex)
                    {

                    }
                }
                txtBarcode.Clear();
            }


        }
        // call to insert data in buy and buy detalis table and update qty in store
        private void insertAndUpdateDate()
        {
            DataTable tblUnit = new DataTable();
            tblUnit.Clear();
            DataTable tblQty = new DataTable();
            tblQty.Clear();
            string d = DtpDate.Value.ToString("dd/MM/yyyy");
            string dreminder = DptAagel.Value.ToString("dd/MM/yyyy");
            // insert data into buy table
            db.exceuteData("insert into Buy values (" + txtId.Text + ",N'" + d + "'," + cbxSuppliers.SelectedValue + ")", "");
            decimal taxValue = 0 , totalTax=0 , taxPersent = 0, priceBeforeTax = 0, qtyInMain = 0, realQty = 0;
            // for statment to insert data in buy detalis table and update qty in store
            for (int i = 0; i <= DgvBuy.Rows.Count - 1; i++)
            {
                try
                {
                    // to get products persent tax 
                    taxPersent = Convert.ToDecimal(db.readData("select * from Products where Pro_Id=" + DgvBuy.Rows[i].Cells[0].Value + "", "").Rows[0][5]);
                }
                catch (Exception) { }
                // to get product tax value 
                taxValue = (Convert.ToDecimal(DgvBuy.Rows[i].Cells[4].Value) / 100) * taxPersent;
                // to get product price before tax
                priceBeforeTax = Convert.ToDecimal(DgvBuy.Rows[i].Cells[4].Value) - taxValue;
                totalTax += taxValue * Convert.ToDecimal(DgvBuy.Rows[i].Cells[3].Value);
                // insert data into buy detalis 
                db.exceuteData("insert into Buy_Detalis values (" + txtId.Text + "," + cbxSuppliers.SelectedValue + "," + DgvBuy.Rows[i].Cells[0].Value + ",N'" + d + "'," + DgvBuy.Rows[i].Cells[3].Value + ",N'" + Properties.Settings.Default.USARNAME + "'," + priceBeforeTax + "," + DgvBuy.Rows[i].Cells[5].Value + "," + DgvBuy.Rows[i].Cells[6].Value + "," + txtTotal.Text + "," + Properties.Settings.Default.Madfou3 + "," + Properties.Settings.Default.Bakey + "," + taxValue + "," + DgvBuy.Rows[i].Cells[4].Value + ",N'" + DtpTime.Text + "',N'" + DgvBuy.Rows[i].Cells[2].Value + "' )", "");
                // to get real qty based unit name
                tblUnit = db.readData("select * from Products_Unit where Pro_Id=" + DgvBuy.Rows[i].Cells[0].Value + " and Unit_Name=N'" + DgvBuy.Rows[i].Cells[2].Value + "'", "");
                qtyInMain = Convert.ToDecimal(tblUnit.Rows[0][3]);
                realQty = Convert.ToDecimal(DgvBuy.Rows[i].Cells[3].Value) / qtyInMain;
                // update All qty in products table
                db.exceuteData("update Products set Qty=Qty+" + realQty + " where Pro_Id = " + DgvBuy.Rows[i].Cells[0].Value + "", "");
                //**********************************************************************
                // check if same product data exist or not
                tblQty = db.readData("select * from Products_Qty where Pro_Id=" + DgvBuy.Rows[i].Cells[0].Value + " and Store_Id=" + cbxStore.SelectedValue + " and Buy_Price=" + DgvBuy.Rows[i].Cells[4].Value + "", "");
                if (tblQty.Rows.Count >= 1)
                {
                    // if exist .. update data 
                    db.exceuteData("update Products_Qty set Qty = Qty + " + realQty + " where Pro_Id=" + DgvBuy.Rows[i].Cells[0].Value + " and Store_Id=" + cbxStore.SelectedValue + " and Buy_Price=" + DgvBuy.Rows[i].Cells[4].Value + "", "");
                }
                else
                {
                    decimal salePrice = 0;
                    try
                    {
                        salePrice = Convert.ToDecimal(db.readData("select * from Products where Pro_Id=" + DgvBuy.Rows[i].Cells[0].Value + "", "").Rows[0][9]);
                    }
                    catch (Exception) { }
                    // if not exist .. insert new data
                    db.exceuteData("insert into Products_Qty values (" + DgvBuy.Rows[i].Cells[0].Value + "," + cbxStore.SelectedValue + ",N'" + cbxStore.Text + "'," + realQty + "," + DgvBuy.Rows[i].Cells[4].Value + "," + salePrice + ") ", "");
                }
            }
            decimal totalBefoeTax = 0;
            totalBefoeTax = Convert.ToDecimal(txtTotal.Text) - totalTax;
            db.exceuteData("insert into Taxes_Report (Order_Num,Order_Type,Tax_Type,Sup_Name,Cust_Name,Total_Order,Total_Tax,Total_AfterTax,Date) values("+txtId.Text+",N'فاتورة مشتريات',N'القيمة المضافة',N'"+cbxSuppliers.Text+"',N'-----',"+ totalBefoeTax + ","+totalTax+","+txtTotal.Text+",N'"+d+"')", "");
        }
       // call to check if the stock have money to pay or not 
        private bool checkIfMoneyExist()
        {
            string d = DtpDate.Value.ToString("dd/MM/yyyy");
            DataTable tblStock = new DataTable();
            decimal stock_Money = 0;
            tblStock.Clear();
            tblStock = db.readData("select * from Stock where Stock_Id=" + stockId + "", "");
            stock_Money = Convert.ToDecimal(tblStock.Rows[0][1]);
            if (Convert.ToDecimal(Properties.Settings.Default.Madfou3) > stock_Money)
            {
                MessageBox.Show(" المبلغ في الخزنة غير كافي لاتمام العملية ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            db.exceuteData("insert into Stock_Pull (Stock_Id,Money,Date,Name,Type,Reason) values (" + stockId + "," + Properties.Settings.Default.Madfou3 + ",N'" + d + "',N'"+Properties.Settings.Default.USARNAME+"',N'عمليات شراء',N'') ", "");
            db.exceuteData("update Stock set Money=Money-" + Properties.Settings.Default.Madfou3 + " where Stock_Id=" + stockId + "", "");
            return true;
        }
        private void PayOrder()
        {
            string d = DtpDate.Value.ToString("dd/MM/yyyy");
            string dreminder = DptAagel.Value.ToString("dd/MM/yyyy");
            if (DgvBuy.Rows.Count >= 1)
            {
                if (cbxSuppliers.Items.Count <= 0)
                {
                    MessageBox.Show("من فضلك اختر المورد", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (cbxStore.Items.Count <= 0)
                {
                    MessageBox.Show("من فضلك اختر مخزن", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                try
                {
                    if (DgvBuy.Rows.Count >= 1)
                    {
                        Properties.Settings.Default.TotalOrder = Convert.ToDecimal(txtTotal.Text);
                        Properties.Settings.Default.Madfou3 = 0;
                        Properties.Settings.Default.Bakey = 0;
                        Properties.Settings.Default.Save();
                        Frm_PayBuy frm = new Frm_PayBuy();
                        frm.ShowDialog();


                    }

                
                if (Properties.Settings.Default.CheckButton == true)
                {
                   bool check= checkIfMoneyExist();
                    if (check==false)
                    {
                        return;
                    }
                    insertAndUpdateDate();
                    if (rbtnCash.Checked == true)
                    {
                        db.exceuteData("insert into Suppliers_Report values (" + txtId.Text + "," + Properties.Settings.Default.Madfou3 + ",N'" + d + "'," + cbxSuppliers.SelectedValue + ")", "");
                    }
                    else if (rbtnAagel.Checked == true)
                    {
                        db.exceuteData("insert into Suppliers_Money values(" + txtId.Text + "," + cbxSuppliers.SelectedValue + "," + Properties.Settings.Default.Bakey + ",N'" + d + "',N'" + dreminder + "')", "");
                        if (Properties.Settings.Default.Madfou3 >= 1)
                        {
                            db.exceuteData("insert into Suppliers_Report values (" + txtId.Text + "," + Properties.Settings.Default.Madfou3 + ",N'" + d + "'," + cbxSuppliers.SelectedValue + ")", "");
                        }
                    }
                        if (Properties.Settings.Default.BuyPrint == true) 
                        {
                            int data = 0;
                            if (Properties.Settings.Default.PrinterName == "")
                            {
                                MessageBox.Show("من فضلك اختر الطابعة من شاشة الاعدادات ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                            try
                            {
                                data =Convert.ToInt32( db.readData("select count(Name) from OrderPrintData", "").Rows[0][0]);
                            }catch(Exception) { }
                            if (data <= 0)
                            {
                                MessageBox.Show("من فضلك ادخل بيانات الفاتورة في شاشة الاعدادات ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                            for (int i = 0; i <= Properties.Settings.Default.BuyPrintNum - 1; i++)
                            {
                                Print();
                            }
                        }
                    AutoNumber();
                }

                }
                catch (Exception ex) { }

            }

           
        }

        // To Print 8 cm Order or A4
        private void Print()
        {
            int id = Convert.ToInt32(txtId.Text);
            DataTable tblRpt = new DataTable();

            tblRpt.Clear();
            tblRpt = db.readData("SELECT [Order_Id] as 'رقم الفاتورة',Suppliers.Sup_Name as 'اسم المورد',Products.Pro_Name as 'اسم المنتج',[Date] as 'التاريخ',[Buy_Detalis].Qty as 'الكمية',Unit_Name as 'الوحدة',[User_Name] as 'اسم المستخدم',[Price] as ' السعر قبل الضريبة',[Buy_Detalis].Tax_Value as 'الضريبة',Price_Tax as 'السعر بعد الضريبة',[Discount] as 'الخصم',[Total] as 'اجمالي الصنف',[TotalOrder] as 'الاجمالي العام',[Madfou3] as 'المدفوع',[Baky] as 'المبلغ المتبقي'FROM [dbo].[Buy_Detalis], Suppliers , Products where   Suppliers.Sup_Id=Buy_Detalis.Sup_Id and Products.Pro_Id=Buy_Detalis.Pro_Id and Order_Id=" + id + "", "");
            try
            {
                Frm_Printing frm = new Frm_Printing();
                frm.crystalReportViewer1.RefreshReport();
                if (Properties.Settings.Default.ButPrintKind == "8CM")
                {
                    RepOrderBuy rpt = new RepOrderBuy();
                    //rpt.SetDatabaseLogon("", "", @"AHMED-LUTFY\SQLEXPRESS", "Sales_System");
                    rpt.DataSourceConnections[0].IntegratedSecurity = true;
                    rpt.DataSourceConnections[0].SetConnection(@"AHMED-LUTFY\SQLEXPRESS", "Sales_System", "", "");
                    rpt.SetDataSource(tblRpt);
                    rpt.SetParameterValue("ID", id);
                    frm.crystalReportViewer1.ReportSource = rpt;
                    System.Drawing.Printing.PrintDocument printDocument = new System.Drawing.Printing.PrintDocument();
                    rpt.PrintOptions.PrinterName = Properties.Settings.Default.PrinterName;
                    //rpt.PrintToPrinter(1, true, 0, 0);
                    frm.ShowDialog();
                }
                else if (Properties.Settings.Default.ButPrintKind == "A4")
                {
                    RptOrderBuyA4 rpt = new RptOrderBuyA4();
                    //rpt.SetDatabaseLogon("", "", @"AHMED-LUTFY\SQLEXPRESS", "Sales_System");
                    rpt.DataSourceConnections[0].IntegratedSecurity = true;
                    rpt.DataSourceConnections[0].SetConnection(@"AHMED-LUTFY\SQLEXPRESS", "Sales_System", "", "");
                    rpt.SetDataSource(tblRpt);
                    rpt.SetParameterValue("ID", id);
                    frm.crystalReportViewer1.ReportSource = rpt;
                    System.Drawing.Printing.PrintDocument printDocument = new System.Drawing.Printing.PrintDocument();
                    rpt.PrintOptions.PrinterName = Properties.Settings.Default.PrinterName;
                    //rpt.PrintToPrinter(1, true, 0, 0);
                    frm.ShowDialog();
                }


            }
            catch (Exception ex) { }



        }
        private void UpdateQty()
        {
            if (DgvBuy.Rows.Count >= 1)
            {
                int index = DgvBuy.SelectedRows[0].Index;
                Properties.Settings.Default.Item_Qty = Convert.ToDecimal(DgvBuy.Rows[index].Cells[3].Value);
                Properties.Settings.Default.Item_BuyPrice = Convert.ToDecimal(DgvBuy.Rows[index].Cells[4].Value);
                Properties.Settings.Default.Item_Discount = Convert.ToDecimal(DgvBuy.Rows[index].Cells[5].Value);
                Properties.Settings.Default.Pro_Unit = Convert.ToString(DgvBuy.Rows[index].Cells[2].Value);
                Properties.Settings.Default.Pro_Id = Convert.ToInt32(DgvBuy.Rows[index].Cells[0].Value);
                Properties.Settings.Default.Save();

                Frm_BuyQty frm = new Frm_BuyQty();
                frm.ShowDialog();
            }
        }

        private void Frm_Buy_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F12)
            {
                PayOrder();
            }
            else if (e.KeyCode == Keys.F11)
            {
                UpdateQty();
                try
                {
                    int index = DgvBuy.SelectedRows[0].Index;
                    DgvBuy.Rows[index].Cells[3].Value = Properties.Settings.Default.Pro_Unit;
                    DgvBuy.Rows[index].Cells[3].Value = Properties.Settings.Default.Item_Qty;
                    DgvBuy.Rows[index].Cells[4].Value = Properties.Settings.Default.Item_BuyPrice;
                    DgvBuy.Rows[index].Cells[5].Value = Properties.Settings.Default.Item_Discount;

                }
                catch (Exception) { }
            }
            else if (e.KeyCode == Keys.F1)
            {
                txtBarcode.Clear();
                txtBarcode.Focus();
            }
            else if (e.KeyCode == Keys.F2)
            {
               btnItems_Click(null, null);
            }
            else if (e.KeyCode == Keys.Delete)
            {
               btnDeleteItem_Click(null, null);
            }
        }

        private void DgvBuy_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            decimal Item_Qty = 0, Item_BuyPrice = 0, Item_Discount = 0;
            try
            {
                int index = DgvBuy.SelectedRows[0].Index;
                Item_Qty = Convert.ToDecimal(DgvBuy.Rows[index].Cells[3].Value);
                Item_BuyPrice = Convert.ToDecimal(DgvBuy.Rows[index].Cells[4].Value);
                Item_Discount = Convert.ToDecimal(DgvBuy.Rows[index].Cells[5].Value);
                decimal Total = 0;
                Total = (Item_Qty * Item_BuyPrice) - Item_Discount;
                DgvBuy.Rows[index].Cells[6].Value = Total;
                decimal TotalOrder = 0;
                for (int i = 0; i <= DgvBuy.Rows.Count - 1; i++)
                {
                    TotalOrder += Convert.ToDecimal(DgvBuy.Rows[i].Cells[6].Value);
                }
                txtTotal.Text = Math.Round(TotalOrder, 2).ToString();
            }
            catch (Exception ex) { }
        }




    }
}

