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
using static DevExpress.Xpo.DB.DataStoreLongrunnersWatch;

namespace Sales_Managment
{
    public partial class Frm_Sales : DevExpress.XtraEditors.XtraForm
    {
        private static Frm_Sales frm;
        static void frm_FormClosed(object sender, FormClosedEventArgs e)
        {
            frm = null;
        }
        public static Frm_Sales GetFormsale
        {
            get
            {
                if (frm == null)
                {
                    frm = new Frm_Sales();
                    frm.FormClosed += new FormClosedEventHandler(frm_FormClosed);
                }
                return frm;
            }
        }

        public Frm_Sales()
        {
            InitializeComponent();
            if (frm == null)
            {
                frm = this;
            }
        }
        Database db = new Database();
        DataTable tbl = new DataTable();
        private void FillItems()
        {
            cbxItems.DataSource = db.readData("select * from Products", "");
            cbxItems.DisplayMember = "Pro_Name";
            cbxItems.ValueMember = "Pro_Id";
        }
        public void FillCustomers()
        {
            cbxCustomers.DataSource = db.readData("select * from Customers", "");
            cbxCustomers.DisplayMember = "Cust_Name";
            cbxCustomers.ValueMember = "Cust_Id";
        }
        private void AutoNumber()
        {
            tbl.Clear();
            tbl = db.readData("select MAX (Order_Id) from Sales;", "");
            if ((tbl.Rows[0][0].ToString() == DBNull.Value.ToString()))
            {
                txtId.Text = "1";
            }
            else
            {
                txtId.Text = (Convert.ToInt32(tbl.Rows[0][0]) + 1).ToString();
            }

            DtpDate.Text = DateTime.Now.ToShortDateString();
            DptRemendar.Text = DateTime.Now.ToShortDateString();
            try
            {
                cbxItems.SelectedIndex = 0;
                cbxCustomers.SelectedIndex = 0;
            }
            catch { }
            cbxItems.Text = "اختر المنتج";
            cbxCustomers.Text = "اختر العميل";
            Dgvsale.Rows.Clear();
            rbtnCustNakdy.Checked = true;
            txtBarcode.Clear();
            txtBarcode.Focus();
            txtTotal.Clear();
            txtCustomer.Clear();


        }
        string stockId = "";
        private void Frm_Sales_Load(object sender, EventArgs e)
        {
            FillItems();
            FillCustomers();
            DtpDate.Text = DateTime.Now.ToShortDateString();
            DptRemendar.Text = DateTime.Now.ToShortDateString();
            rbtnCustNakdy_CheckedChanged(null, null);
            try
            {
                AutoNumber();
            }
            catch (Exception ex) { }
            stockId = Convert.ToString(Properties.Settings.Default.Stock_Id);
            lblUserName.Text = Properties.Settings.Default.USARNAME;
        }

        private void rbtnCustNakdy_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                cbxCustomers.Enabled = false;
                btnCustomersBrowser.Enabled = false;
                DptRemendar.Enabled = false;
            }
            catch (Exception ex) { }
        }

        private void rbtnCustAgel_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                cbxCustomers.Enabled = true;
                btnCustomersBrowser.Enabled = true;
                DptRemendar.Enabled = true;
            }
            catch (Exception ex) { }
        }

        private void btnCustomersBrowser_Click(object sender, EventArgs e)
        {
            Frm_Customer frm = new Frm_Customer();
            frm.ShowDialog();
        }

        private void btnItems_Click(object sender, EventArgs e)
        {
            if (cbxItems.Text == "اختر المنتج")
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
            DataTable tblUnit = new DataTable();
            tblUnit.Clear();
            tblItems = db.readData("select * from Products where Pro_Id=" + cbxItems.SelectedValue + "", "");
            if (tblItems.Rows.Count >= 1)
            {
                try
                {
                    string Product_Id = tblItems.Rows[0][0].ToString();
                    string Product_Name = tblItems.Rows[0][1].ToString();
                    string Product_Qty = "1";
                    string Product_Price = "0";
                    decimal Discount = 0;
                    string Product_Unit= tblItems.Rows[0][14].ToString();
                    
                    Dgvsale.Rows.Add(1);
                    int rowIndex = Dgvsale.Rows.Count - 1;
                    
                    Dgvsale.Rows[rowIndex].Cells[0].Value = Product_Id;
                    Dgvsale.Rows[rowIndex].Cells[1].Value = Product_Name;
                    Dgvsale.Rows[rowIndex].Cells[2].Value = Product_Unit;
                    Dgvsale.Rows[rowIndex].Cells[3].Value = Product_Qty;
                    tblUnit = db.readData("select * from Products_Unit where Pro_Id=" + Dgvsale.CurrentRow.Cells[0].Value + " and Unit_Name=N'" + Dgvsale.CurrentRow.Cells[2].Value + "'", "");
                    decimal realPrice = 0;
                    try
                    {
                        realPrice = Convert.ToDecimal(tblUnit.Rows[0][5]) / Convert.ToDecimal(tblUnit.Rows[0][3]);
                    }
                    catch (Exception) { }
                    Dgvsale.Rows[rowIndex].Cells[4].Value = realPrice;
                    decimal Total = Convert.ToDecimal(Product_Qty) * Convert.ToDecimal(realPrice);
                    Dgvsale.Rows[rowIndex].Cells[5].Value = Discount;
                    Dgvsale.Rows[rowIndex].Cells[6].Value = Total;
                }
                catch (Exception ex)
                {


                }
                try
                {
                    decimal TotalOrder = 0;
                    for (int i = 0; i <= Dgvsale.Rows.Count - 1; i++)
                    {
                        TotalOrder += Convert.ToDecimal(Dgvsale.Rows[i].Cells[6].Value);
                        Dgvsale.ClearSelection();
                        Dgvsale.FirstDisplayedScrollingRowIndex = Dgvsale.Rows.Count - 1;
                        Dgvsale.Rows[Dgvsale.Rows.Count - 1].Selected = true;
                    }
                    txtTotal.Text = Math.Round(TotalOrder, 2).ToString();
                    lblItemsCount.Text = Dgvsale.Rows.Count.ToString();
                }
                catch (Exception ex)
                {

                }
            }
        }
        private void UpdateQty()
        {
            if (Dgvsale.Rows.Count >= 1)
            {
                int index = Dgvsale.SelectedRows[0].Index;
                Properties.Settings.Default.Pro_Id = Convert.ToInt32(Dgvsale.Rows[index].Cells[0].Value);
                Properties.Settings.Default.Item_Qty = Convert.ToDecimal(Dgvsale.Rows[index].Cells[3].Value);
                Properties.Settings.Default.Item_SalePrice = Convert.ToDecimal(Dgvsale.Rows[index].Cells[4].Value);
                Properties.Settings.Default.Item_Discount = Convert.ToDecimal(Dgvsale.Rows[index].Cells[5].Value);
                Properties.Settings.Default.Pro_Unit = Convert.ToString(Dgvsale.Rows[index].Cells[2].Value);
                Properties.Settings.Default.Save();

                Frm_SaleQty frm = new Frm_SaleQty();
                frm.ShowDialog();
                try
                {
                    int index2 = Dgvsale.SelectedRows[0].Index;
                    Dgvsale.Rows[index2].Cells[3].Value = Properties.Settings.Default.Pro_Unit;
                    Dgvsale.Rows[index2].Cells[3].Value = Properties.Settings.Default.Item_Qty;
                    Dgvsale.Rows[index2].Cells[4].Value = Properties.Settings.Default.Item_SalePrice;
                    Dgvsale.Rows[index2].Cells[5].Value = Properties.Settings.Default.Item_Discount;

                }
                catch (Exception) { }
            }
        }

        //==========================================================================================================================
        // Call when insert sales rb7h table
        private void insertSalesRb7h(int i, decimal priceBeforeTax, decimal taxValue, decimal realQty, decimal buyPrice)
        {
            string d = DtpDate.Value.ToString("dd/MM/yyyy");
            db.exceuteData("insert into Sales_Rb7h values (" + txtId.Text + ",N'" + Cust_Name + "'," + Dgvsale.Rows[i].Cells[0].Value + ",'" + d + "'," + realQty + ",N'" + Properties.Settings.Default.USARNAME + "'," + priceBeforeTax + "," + Dgvsale.Rows[i].Cells[5].Value + "," + Dgvsale.Rows[i].Cells[6].Value + "," + Properties.Settings.Default.TotalOrder + "," + Properties.Settings.Default.Madfou3 + "," + Properties.Settings.Default.Bakey + ",N'" + Dgvsale.Rows[i].Cells[2].Value + "'," + taxValue + "," + Dgvsale.Rows[i].Cells[4].Value + ",N'" + DtpTime.Text + "'," + buyPrice + ")", "");

        }
        //=========================================================================================================================
        private void UpdateQtyInStore(int Pro_Id, decimal realQty , int x, decimal priceBeforeTax,decimal taxValue)
        {
            DataTable tblQty = new DataTable();
            decimal QtyInStoreFirstRow = 0;
            db.exceuteData("delete from Products_Qty where Qty<=0", "");
            int countQty = 0;
            try
            {
                countQty =Convert.ToInt32( db.readData("select count(Pro_Id) from Products_Qty where Pro_Id= " + Pro_Id + " ", "").Rows[0][0]);
            }
            catch (Exception) { }
            decimal currentQty = realQty;
            for (int i=0; i<= countQty - 1;i++) {
                try
                {
                    tblQty.Clear();
                    tblQty = db.readData("select Top 1 * from Products_Qty where Pro_Id=" + Pro_Id + "", "");
                    QtyInStoreFirstRow = Convert.ToDecimal(tblQty.Rows[0][3]);
                    if (QtyInStoreFirstRow - realQty >= 1)
                    {
                        db.exceuteData("update Products_Qty set Qty=Qty-" + realQty + " where Pro_Id=" + Pro_Id + "and Store_Id=" + Convert.ToDecimal(tblQty.Rows[0][1]) + " and Qty=" + QtyInStoreFirstRow + "and Buy_Price=" + Convert.ToDecimal(tblQty.Rows[0][4]) + " ", "");
                        insertSalesRb7h(x, priceBeforeTax, taxValue, realQty, Convert.ToDecimal(tblQty.Rows[0][4]));
                         currentQty -= realQty;
                        return;
                    }
                    else if (QtyInStoreFirstRow - realQty == 0)
                    {
                        db.exceuteData("update Products_Qty set Qty=Qty-" + realQty + " where Pro_Id=" + Pro_Id + "and Store_Id=" + Convert.ToDecimal(tblQty.Rows[0][1]) + " and Qty=" + QtyInStoreFirstRow + "and Buy_Price=" + Convert.ToDecimal(tblQty.Rows[0][4]) + " ", "");
                        db.exceuteData("delete from Products_Qty where Qty<=0", "");
                        insertSalesRb7h(x, priceBeforeTax, taxValue, realQty, Convert.ToDecimal(tblQty.Rows[0][4]));
                        currentQty -= realQty;
                        return;
                    }
                    else if (QtyInStoreFirstRow - realQty < 0)
                    {

                        db.exceuteData("update Products_Qty set Qty=Qty-" + QtyInStoreFirstRow + " where Pro_Id=" + Pro_Id + "and Store_Id=" + Convert.ToDecimal(tblQty.Rows[0][1]) + " and Qty=" + QtyInStoreFirstRow + "and Buy_Price=" + Convert.ToDecimal(tblQty.Rows[0][4]) + " ", "");
                        db.exceuteData("delete from Products_Qty where Qty<=0", "");
                        insertSalesRb7h(x, priceBeforeTax, taxValue, QtyInStoreFirstRow, Convert.ToDecimal(tblQty.Rows[0][4]));
                        currentQty -= QtyInStoreFirstRow;
                        decimal baky = Math.Abs(QtyInStoreFirstRow - realQty);
                        tblQty.Clear();
                        tblQty = db.readData("select Top 1 * from Products_Qty where Pro_Id=" + Pro_Id + "", "");
                        QtyInStoreFirstRow = Convert.ToDecimal(tblQty.Rows[0][3]);
                        if (QtyInStoreFirstRow - baky >= 0)
                        {
                            db.exceuteData("update Products_Qty set Qty=Qty-" + baky + " where Pro_Id=" + Pro_Id + "and Store_Id=" + Convert.ToDecimal(tblQty.Rows[0][1]) + " and Qty=" + QtyInStoreFirstRow + "and Buy_Price=" + Convert.ToDecimal(tblQty.Rows[0][4]) + " ", "");
                            db.exceuteData("delete from Products_Qty where Qty<=0", "");
                            insertSalesRb7h(x, priceBeforeTax, taxValue, baky, Convert.ToDecimal(tblQty.Rows[0][4]));
                            return;
                        }
                        else if (QtyInStoreFirstRow - baky < 0)
                        {
                            decimal secondbaky = Math.Abs(QtyInStoreFirstRow - baky);
                            db.exceuteData("update Products_Qty set Qty=Qty-" + QtyInStoreFirstRow + " where Pro_Id=" + Pro_Id + "and Store_Id=" + Convert.ToDecimal(tblQty.Rows[0][1]) + " and Qty=" + QtyInStoreFirstRow + "and Buy_Price=" + Convert.ToDecimal(tblQty.Rows[0][4]) + " ", "");
                            db.exceuteData("delete from Products_Qty where Qty<=0", "");
                            insertSalesRb7h(x, priceBeforeTax, taxValue, QtyInStoreFirstRow, Convert.ToDecimal(tblQty.Rows[0][4]));
                            currentQty -= QtyInStoreFirstRow;
                            tblQty.Clear();
                            tblQty = db.readData("select Top 1 * from Products_Qty where Pro_Id=" + Pro_Id + "", "");
                            QtyInStoreFirstRow = Convert.ToDecimal(tblQty.Rows[0][3]);
                            if (QtyInStoreFirstRow - secondbaky >= 0)
                            {
                                db.exceuteData("update Products_Qty set Qty=Qty-" + secondbaky + " where Pro_Id=" + Pro_Id + "and Store_Id=" + Convert.ToDecimal(tblQty.Rows[0][1]) + " and Qty=" + QtyInStoreFirstRow + "and Buy_Price=" + Convert.ToDecimal(tblQty.Rows[0][4]) + " ", "");
                                db.exceuteData("delete from Products_Qty where Qty<=0", "");
                                insertSalesRb7h(x, priceBeforeTax, taxValue, secondbaky, Convert.ToDecimal(tblQty.Rows[0][4]));
                                return;
                            }
                            else if (QtyInStoreFirstRow - secondbaky < 0)
                            {
                                decimal thirdbaky = Math.Abs(QtyInStoreFirstRow - secondbaky);
                                db.exceuteData("update Products_Qty set Qty=Qty-" + QtyInStoreFirstRow + " where Pro_Id=" + Pro_Id + "and Store_Id=" + Convert.ToDecimal(tblQty.Rows[0][1]) + " and Qty=" + QtyInStoreFirstRow + "and Buy_Price=" + Convert.ToDecimal(tblQty.Rows[0][4]) + " ", "");
                                db.exceuteData("delete from Products_Qty where Qty<=0", "");
                                insertSalesRb7h(x, priceBeforeTax, taxValue, QtyInStoreFirstRow, Convert.ToDecimal(tblQty.Rows[0][4]));
                                currentQty -= QtyInStoreFirstRow;
                                tblQty.Clear();
                                tblQty = db.readData("select Top 1 * from Products_Qty where Pro_Id=" + Pro_Id + "", "");
                                QtyInStoreFirstRow = Convert.ToDecimal(tblQty.Rows[0][3]);
                                if (QtyInStoreFirstRow - thirdbaky >= 0)
                                {
                                    db.exceuteData("update Products_Qty set Qty=Qty-" + thirdbaky + " where Pro_Id=" + Pro_Id + "and Store_Id=" + Convert.ToDecimal(tblQty.Rows[0][1]) + " and Qty=" + QtyInStoreFirstRow + "and Buy_Price=" + Convert.ToDecimal(tblQty.Rows[0][4]) + " ", "");
                                    db.exceuteData("delete from Products_Qty where Qty<=0", "");
                                    insertSalesRb7h(x, priceBeforeTax, taxValue, thirdbaky, Convert.ToDecimal(tblQty.Rows[0][4]));
                                    return;
                                }
                                else if (QtyInStoreFirstRow - thirdbaky < 0)
                                {
                                    decimal fourthdbaky = Math.Abs(QtyInStoreFirstRow - thirdbaky);
                                    db.exceuteData("update Products_Qty set Qty=Qty-" + QtyInStoreFirstRow + " where Pro_Id=" + Pro_Id + "and Store_Id=" + Convert.ToDecimal(tblQty.Rows[0][1]) + " and Qty=" + QtyInStoreFirstRow + "and Buy_Price=" + Convert.ToDecimal(tblQty.Rows[0][4]) + " ", "");
                                    db.exceuteData("delete from Products_Qty where Qty<=0", "");
                                    insertSalesRb7h(x, priceBeforeTax, taxValue, QtyInStoreFirstRow, Convert.ToDecimal(tblQty.Rows[0][4]));
                                    currentQty -= QtyInStoreFirstRow;
                                    tblQty.Clear();
                                    tblQty = db.readData("select Top 1 * from Products_Qty where Pro_Id=" + Pro_Id + "", "");
                                    QtyInStoreFirstRow = Convert.ToDecimal(tblQty.Rows[0][3]);
                                    if (QtyInStoreFirstRow - fourthdbaky >= 0)
                                    {
                                        db.exceuteData("update Products_Qty set Qty=Qty-" + fourthdbaky + " where Pro_Id=" + Pro_Id + "and Store_Id=" + Convert.ToDecimal(tblQty.Rows[0][1]) + " and Qty=" + QtyInStoreFirstRow + "and Buy_Price=" + Convert.ToDecimal(tblQty.Rows[0][4]) + " ", "");
                                        db.exceuteData("delete from Products_Qty where Qty<=0", "");
                                        insertSalesRb7h(x, priceBeforeTax, taxValue, fourthdbaky, Convert.ToDecimal(tblQty.Rows[0][4]));
                                        return;
                                    }
                                    else if (QtyInStoreFirstRow - fourthdbaky < 0)
                                    {
                                        db.exceuteData("update Products_Qty set Qty=Qty-" + QtyInStoreFirstRow + " where Pro_Id=" + Pro_Id + "and Store_Id=" + Convert.ToDecimal(tblQty.Rows[0][1]) + " and Qty=" + QtyInStoreFirstRow + "and Buy_Price=" + Convert.ToDecimal(tblQty.Rows[0][4]) + " ", "");
                                        db.exceuteData("delete from Products_Qty where Qty<=0", "");
                                        insertSalesRb7h(x, priceBeforeTax, taxValue, QtyInStoreFirstRow, Convert.ToDecimal(tblQty.Rows[0][4]));
                                        currentQty -= QtyInStoreFirstRow;
                                    }

                                }
                            }
                        }

                    }
                    if (currentQty <= 0)
                    {
                        return;
                    }
                }
                catch(Exception) { }
            }
        }
        //==========================================================================================================================
        // To insert data into sales table and update qty in store
        string Cust_Name = "";
        private void insertDataInSalesUpdateStoreQty()
        {
            string d = DtpDate.Value.ToString("dd/MM/yyyy");
            string dreminder = DtpDate.Value.ToString("dd/MM/yyyy");
            
            if (rbtnCustAgel.Checked == true)
            {
                Cust_Name = cbxCustomers.Text;

            }
            else
            {
                if (txtCustomer.Text == "")
                {
                    Cust_Name = "عميل نقدي";
                }
                else if (txtCustomer.Text != "")
                {
                    Cust_Name = txtCustomer.Text;
                }
            }
            Properties.Settings.Default.TotalOrder = Convert.ToDecimal(txtTotal.Text);
            Properties.Settings.Default.Madfou3 = 0;
            Properties.Settings.Default.Bakey = 0;
            Properties.Settings.Default.Save();


            Frm_PaySale frm = new Frm_PaySale();
            frm.ShowDialog();
            db.exceuteData("insert into Sales values(" + txtId.Text + ",'" + d + "',N'" + Cust_Name + "')", "");
            decimal priceBeforeTax = 0, taxValue = 0, totalTax=0 , qtyInMain = 0, realQty = 0;
            DataTable tblPro = new DataTable();
            tblPro.Clear();
            DataTable tblQty = new DataTable();
            tblQty.Clear();
            for (int i = 0; i <= Dgvsale.Rows.Count - 1; i++)
            {
                tblPro = db.readData("select * from Products where Pro_Id=" + Dgvsale.Rows[i].Cells[0].Value + "", "");
                tblQty = db.readData("select * from Products_Unit where Pro_Id=" + Dgvsale.Rows[i].Cells[0].Value + " and Unit_Name=N'" + Dgvsale.Rows[i].Cells[2].Value + "'", "");
                qtyInMain = Convert.ToDecimal(tblQty.Rows[0][3]);
                taxValue = (Convert.ToDecimal(tblPro.Rows[0][9]) - Convert.ToDecimal(tblPro.Rows[0][4])) / qtyInMain;
                priceBeforeTax = Convert.ToDecimal(tblPro.Rows[0][4]);
                realQty = Convert.ToDecimal(Dgvsale.Rows[i].Cells[3].Value) / qtyInMain;
                totalTax += taxValue * Convert.ToDecimal(Dgvsale.Rows[i].Cells[3].Value);
                if (Convert.ToDecimal(tblPro.Rows[0][2]) - realQty < 0)
                {
                    MessageBox.Show("الكمية الموجودة غير كافية", "تنبيه",MessageBoxButtons.OK,MessageBoxIcon.Stop);
                    return;
                }
                db.exceuteData("insert into Sales_Detalis values (" + txtId.Text + ",N'" + Cust_Name + "'," + Dgvsale.Rows[i].Cells[0].Value + ",'" + d + "'," + Dgvsale.Rows[i].Cells[3].Value + ",N'" + Properties.Settings.Default.USARNAME + "'," + priceBeforeTax + "," + Dgvsale.Rows[i].Cells[5].Value + "," + Dgvsale.Rows[i].Cells[6].Value + "," + Properties.Settings.Default.TotalOrder + "," + Properties.Settings.Default.Madfou3 + "," + Properties.Settings.Default.Bakey + ",N'" + Dgvsale.Rows[i].Cells[2].Value + "'," + taxValue + "," + Dgvsale.Rows[i].Cells[4].Value + ",N'" + DtpTime.Text + "')", "");
                db.exceuteData("update Products set Qty=Qty-" + realQty + " where Pro_Id = " + Dgvsale.Rows[i].Cells[0].Value + "", "");
                UpdateQtyInStore(Convert.ToInt32(Dgvsale.Rows[i].Cells[0].Value), realQty,i, priceBeforeTax, taxValue);

            }
            decimal totalBefoeTax = 0;
            totalBefoeTax = Convert.ToDecimal(txtTotal.Text) - totalTax;
            db.exceuteData("insert into Taxes_Report (Order_Num,Order_Type,Tax_Type,Sup_Name,Cust_Name,Total_Order,Total_Tax,Total_AfterTax,Date) values(" + txtId.Text + ",N'فاتورة مبيعات',N'القيمة المضافة',N'-----',N'"+Cust_Name+"'," + totalBefoeTax + "," + totalTax + "," + txtTotal.Text + ",N'" + d + "')", "");
        }
        //==========================================================================================================================
        private void PayOrder()
        {
            string d = DtpDate.Value.ToString("dd/MM/yyyy");
            string dreminder = DtpDate.Value.ToString("dd/MM/yyyy");
            if (Dgvsale.Rows.Count >= 1)
            {
               // Call to insert data in sales detalis and sales rb7h and update qty in store 
                insertDataInSalesUpdateStoreQty();
                if (Properties.Settings.Default.CheckButton == true)
                {
                    try
                    {
                        
                        if (rbtnCustNakdy.Checked == true)
                        {
                            db.exceuteData("insert into Customers_Report values (" + txtId.Text + "," + Properties.Settings.Default.Madfou3 + ",N'" + d + "',N'" + Cust_Name + "')", "");
                        }
                        else if (rbtnCustAgel.Checked == true)
                        {
                            db.exceuteData("insert into Customers_Money values(" + txtId.Text + ",N'" + Cust_Name + "'," + Properties.Settings.Default.Bakey + ",N'" + d + "',N'" + dreminder + "')", "");
                            if (Properties.Settings.Default.Madfou3 >= 1)
                            {
                                db.exceuteData("insert into Customers_Report values (" + txtId.Text + "," + Properties.Settings.Default.Madfou3 + ",N'" + d + "',N'" + Cust_Name + "')", "");
                            }
                        }
                        insertMoneyIntoStock();
                        if (Properties.Settings.Default.SalesPrint == true)
                        {
                            int data = 0;
                            if (Properties.Settings.Default.PrinterName == "")
                            {
                                MessageBox.Show("من فضلك اختر الطابعة من شاشة الاعدادات ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                            try
                            {
                                data = Convert.ToInt32(db.readData("select count(Name) from OrderPrintData", "").Rows[0][0]);
                            }
                            catch (Exception) { }
                            if (data <= 0)
                            {
                                MessageBox.Show("من فضلك ادخل بيانات الفاتورة في شاشة الاعدادات ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                            for (int i = 0; i <= Properties.Settings.Default.SalesPrintNum - 1; i++)
                            {
                               Print();
                            }
                        }
                        AutoNumber();
                    }
                    catch (Exception) { }
                }

            }
        }
        //==========================================================================================================================
        // Call to insert money in stock insert and update money in stock
        private void insertMoneyIntoStock()
        {
            string d = DtpDate.Value.ToString("dd/MM/yyyy");
            DataTable tblStock = new DataTable();
            if (Properties.Settings.Default.Pay_Visa == false)
            {
                db.exceuteData("insert into Stock_Insert (Stock_Id,Money,Date,Name,Type,Reason) values (" + stockId + "," + Properties.Settings.Default.Madfou3 + ",N'" + d + "',N'" + Properties.Settings.Default.USARNAME + "',N'عمليات مبيعات',N'') ", "");
                db.exceuteData("update Stock set Money=Money+" + Properties.Settings.Default.Madfou3 + " where Stock_Id=" + stockId + "", "");
            }
            else
            {
                db.exceuteData("insert into Bank_Insert (Money,Date,Name,Type,Reason) values (" + Properties.Settings.Default.Madfou3 + ",N'" + d + "',N'" + Properties.Settings.Default.USARNAME + "',N'عمليات مبيعات',N'') ", "");
                db.exceuteData("update Bank set Money=Money+" + Properties.Settings.Default.Madfou3 + "", "");
            }
        }
        //==========================================================================================================================
        // To Print 8 cm Order
        private void Print()
        {
            int id = Convert.ToInt32(txtId.Text);
            DataTable tblRpt = new DataTable();

            tblRpt.Clear();
            tblRpt = db.readData("SELECT [Order_Id] as'رقم الفاتورة',[Cust_Name] as'اسم العميل',Products.Pro_Name as'اسم المنتج',Sales_Detalis.Qty as'الكمية',unit as 'الوحدة',Price_Tax as'السعر شامل الضريبة',[Discount] as'الخصم',[Total] as'الاجمالي',[TotalOrder] as'اجمالي الفاتورة',[Madfou3] as'المدفوع',[Baky] as'الباقي',[Date] as'التاريخ',[User_Name] as'الكاشير',[Sales_Detalis].Tax_Value as'الضريبة' FROM [dbo].[Sales_Detalis],Products where Products.Pro_Id=Sales_Detalis.Pro_Id and Order_Id=" + id + "", "");
            try
            {
                Frm_Printing frm = new Frm_Printing();
                frm.crystalReportViewer1.RefreshReport();
                if (Properties.Settings.Default.SalePrintKind == "8CM")
                {
                    RptOrderSales rpt = new RptOrderSales();
                    //rpt.SetDatabaseLogon("", "", @"AHMED-LUTFY\SQLEXPRESS", "Sales_System");
                    rpt.DataSourceConnections[0].IntegratedSecurity = true;
                    rpt.DataSourceConnections[0].SetConnection(@"AHMED-LUTFY\SQLEXPRESS", "Sales_System", "", "");
                    rpt.SetDataSource(tblRpt);
                    rpt.SetParameterValue("Id", id);
                    frm.crystalReportViewer1.ReportSource = rpt;
                    System.Drawing.Printing.PrintDocument printDocument = new System.Drawing.Printing.PrintDocument();
                    rpt.PrintOptions.PrinterName = Properties.Settings.Default.PrinterName;
                    // rpt.PrintToPrinter(1, true, 0, 0);
                    frm.ShowDialog();
                }
                else if (Properties.Settings.Default.SalePrintKind == "A4")
                {
                    RptOrderSalesA4 rpt = new RptOrderSalesA4();
                    //rpt.SetDatabaseLogon("", "", @"AHMED-LUTFY\SQLEXPRESS", "Sales_System");
                    rpt.DataSourceConnections[0].IntegratedSecurity = true;
                    rpt.DataSourceConnections[0].SetConnection(@"AHMED-LUTFY\SQLEXPRESS", "Sales_System", "", "");
                    rpt.SetDataSource(tblRpt);
                    rpt.SetParameterValue("Id", id);
                    frm.crystalReportViewer1.ReportSource = rpt;
                    System.Drawing.Printing.PrintDocument printDocument = new System.Drawing.Printing.PrintDocument();
                    rpt.PrintOptions.PrinterName = Properties.Settings.Default.PrinterName;
                    // rpt.PrintToPrinter(1, true, 0, 0);
                    frm.ShowDialog();
                }
                

            }
            catch (Exception ex) { }
        }
        //==========================================================================================================================

        private void Frm_Sales_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.F2)
            {
                btnItems_Click(null,null);
            }
            else if(e.KeyCode == Keys.F1)
            {
                txtBarcode.Clear();
                txtBarcode.Focus();
            }
            else if (e.KeyCode == Keys.Delete)
            {
                btnDeleteItem_Click(null,null);
            }
            else if (e.KeyCode == Keys.F11)
            {
                UpdateQty();

            }
            else if (e.KeyCode == Keys.F12)
            {
                PayOrder();

            }
        }

        private void txtBarcode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {

                
                DataTable tblItems = new DataTable();
                tblItems.Clear();
                DataTable tblUnit = new DataTable();
                tblUnit.Clear();
                tblItems = db.readData("select * from Products where Barcode=N'" + txtBarcode.Text + "'", "");
                if (tblItems.Rows.Count >= 1)
                {
                    try
                    {
                        cbxItems.SelectedValue =Convert.ToInt32(tblItems.Rows[0][0]);
                        string Product_Id = tblItems.Rows[0][0].ToString();
                        string Product_Name = tblItems.Rows[0][1].ToString();
                        string Product_Qty = "1";
                        string Product_Price = "0";
                        decimal Discount = 0;
                        string Product_Unit = tblItems.Rows[0][14].ToString();

                        Dgvsale.Rows.Add(1);
                        int rowIndex = Dgvsale.Rows.Count - 1;

                        Dgvsale.Rows[rowIndex].Cells[0].Value = Product_Id;
                        Dgvsale.Rows[rowIndex].Cells[1].Value = Product_Name;
                        Dgvsale.Rows[rowIndex].Cells[2].Value = Product_Unit;
                        Dgvsale.Rows[rowIndex].Cells[3].Value = Product_Qty;
                        tblUnit = db.readData("select * from Products_Unit where Pro_Id=" + Dgvsale.CurrentRow.Cells[0].Value + " and Unit_Name=N'" + Dgvsale.CurrentRow.Cells[2].Value + "'", "");
                        decimal realPrice = 0;
                        try
                        {
                            realPrice = Convert.ToDecimal(tblUnit.Rows[0][5]) / Convert.ToDecimal(tblUnit.Rows[0][3]);
                        }
                        catch (Exception) { }
                        Dgvsale.Rows[rowIndex].Cells[4].Value = realPrice;
                        decimal Total = Convert.ToDecimal(Product_Qty) * Convert.ToDecimal(realPrice);
                        Dgvsale.Rows[rowIndex].Cells[5].Value = Discount;
                        Dgvsale.Rows[rowIndex].Cells[6].Value = Total;
                    }
                    catch (Exception ex)
                    {


                    }
                    try
                    {
                        decimal TotalOrder = 0;
                        for (int i = 0; i <= Dgvsale.Rows.Count - 1; i++)
                        {
                            TotalOrder += Convert.ToDecimal(Dgvsale.Rows[i].Cells[6].Value);
                            Dgvsale.ClearSelection();
                            Dgvsale.FirstDisplayedScrollingRowIndex = Dgvsale.Rows.Count - 1;
                            Dgvsale.Rows[Dgvsale.Rows.Count - 1].Selected = true;
                        }
                        txtTotal.Text = Math.Round(TotalOrder, 2).ToString();
                        lblItemsCount.Text = Dgvsale.Rows.Count.ToString();
                    }
                    catch (Exception ex)
                    {

                    }
                }
                txtBarcode.Clear();
            }
        }

        private void btnDeleteItem_Click(object sender, EventArgs e)
        {
            if (Dgvsale.Rows.Count >= 1)
            {
                int index = Dgvsale.SelectedRows[0].Index;
                Dgvsale.Rows.RemoveAt(index);

                if (Dgvsale.Rows.Count <= 0)
                {
                    txtTotal.Text = "0";
                }

                try
                {
                    decimal TotalOrder = 0;
                    for (int i = 0; i <= Dgvsale.Rows.Count - 1; i++)
                    {
                        TotalOrder += Convert.ToDecimal(Dgvsale.Rows[i].Cells[6].Value);
                        Dgvsale.ClearSelection();
                        Dgvsale.FirstDisplayedScrollingRowIndex = Dgvsale.Rows.Count - 1;
                        Dgvsale.Rows[Dgvsale.Rows.Count - 1].Selected = true;
                    }
                    txtTotal.Text = Math.Round(TotalOrder, 2).ToString();
                    lblItemsCount.Text = Dgvsale.Rows.Count.ToString();
                }
                catch (Exception ex)
                {

                }

            }
        }

        private void Dgvsale_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            decimal Item_Qty = 0, Item_SalePrice = 0, Item_Discount = 0;
            try
            {
                int index = Dgvsale.SelectedRows[0].Index;
                Item_Qty = Convert.ToDecimal(Dgvsale.Rows[index].Cells[3].Value);
                Item_SalePrice = Convert.ToDecimal(Dgvsale.Rows[index].Cells[4].Value);
                Item_Discount = Convert.ToDecimal(Dgvsale.Rows[index].Cells[5].Value);
                decimal Total = 0;
                Total = (Item_Qty * Item_SalePrice) - Item_Discount;
                Dgvsale.Rows[index].Cells[6].Value = Total;
                decimal TotalOrder = 0;
                for (int i = 0; i <= Dgvsale.Rows.Count - 1; i++)
                {
                    TotalOrder += Convert.ToDecimal(Dgvsale.Rows[i].Cells[6].Value);
                }
                txtTotal.Text = Math.Round(TotalOrder, 2).ToString();
            }
            catch (Exception ex) { }
        }
    }
}