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
    public partial class Frm_ProductsOutStore : DevExpress.XtraEditors.XtraForm
    {
        public Frm_ProductsOutStore()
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
        private void FillStore()
        {
            cbxStoreFrom.DataSource = db.readData("select * from Store", "");
            cbxStoreFrom.DisplayMember = "Store_Name";
            cbxStoreFrom.ValueMember = "Store_Id"; 
        }
        private void Frm_ProductsOutStore_Load(object sender, EventArgs e)
        {
            DtpDate.Text = DateTime.Now.ToShortDateString();
            FillPro();
            FillStore();
            
        }

        private void cbxProduct_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                cbxUnit.DataSource = db.readData("select * from Products_Unit where Pro_Id=" + cbxProduct.SelectedValue + "", "");
                cbxUnit.DisplayMember = "Unit_Name";
                cbxUnit.ValueMember = "Unit_Id";
            }
            catch (Exception) { }
        }

        private void txtBarcode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (txtBarcode.Text != "")
                {
                    tbl.Clear();
                    tbl = db.readData("select * from Products where Barcode=N'" + txtBarcode.Text + "'", "");
                    if (tbl.Rows.Count >= 1)
                    {
                        cbxProduct.SelectedValue = Convert.ToDecimal(tbl.Rows[0][0]);
                        //== To show unit with Barcode == With Me
                        try
                        {
                            cbxUnit.DataSource = db.readData("select * from Products_Unit where Pro_Id=" + cbxProduct.SelectedValue + "", "");
                            cbxUnit.DisplayMember = "Unit_Name";
                            cbxUnit.ValueMember = "Unit_Id";
                        }
                        catch (Exception) { }
                        //=======================================
                    }
                }
            }
        }
        // Call to update Qty in store
        private void UpdateQtyInStore(int Pro_Id, decimal realQty)
        {
            DataTable tblQty = new DataTable();
            decimal QtyInStoreFirstRow = 0;
            db.exceuteData("delete from Products_Qty where Qty<=0", "");
            tblQty.Clear();
            tblQty = db.readData("select Top 1 * from Products_Qty where Pro_Id=" + Pro_Id + "and Store_Id=" + cbxStoreFrom.SelectedValue + " ", "");
            QtyInStoreFirstRow = Convert.ToDecimal(tblQty.Rows[0][3]);
            if (QtyInStoreFirstRow - realQty >= 1)
            {
                db.exceuteData("update Products_Qty set Qty=Qty-" + realQty + " where Pro_Id=" + Pro_Id + "and Store_Id=" + cbxStoreFrom.SelectedValue + " and Qty=" + QtyInStoreFirstRow + "and Buy_Price=" + Convert.ToDecimal(tblQty.Rows[0][4]) + " ", "");

            }
            else if (QtyInStoreFirstRow - realQty == 0)
            {
                db.exceuteData("update Products_Qty set Qty=Qty-" + realQty + " where Pro_Id=" + Pro_Id + "and Store_Id=" + cbxStoreFrom.SelectedValue + " and Qty=" + QtyInStoreFirstRow + "and Buy_Price=" + Convert.ToDecimal(tblQty.Rows[0][4]) + " ", "");
                db.exceuteData("delete from Products_Qty where Qty<=0", "");
            }
            else if (QtyInStoreFirstRow - realQty < 0)
            {

                db.exceuteData("update Products_Qty set Qty=Qty-" + QtyInStoreFirstRow + " where Pro_Id=" + Pro_Id + "and Store_Id=" + cbxStoreFrom.SelectedValue + " and Qty=" + QtyInStoreFirstRow + "and Buy_Price=" + Convert.ToDecimal(tblQty.Rows[0][4]) + " ", "");
                db.exceuteData("delete from Products_Qty where Qty<=0", "");
                decimal baky = Math.Abs(QtyInStoreFirstRow - realQty);
                tblQty.Clear();
                tblQty = db.readData("select Top 1 * from Products_Qty where Pro_Id=" + Pro_Id + "and Store_Id=" + cbxStoreFrom.SelectedValue + " ", "");
                QtyInStoreFirstRow = Convert.ToDecimal(tblQty.Rows[0][3]);
                if (QtyInStoreFirstRow - baky >= 0)
                {
                    db.exceuteData("update Products_Qty set Qty=Qty-" + baky + " where Pro_Id=" + Pro_Id + "and Store_Id=" + cbxStoreFrom.SelectedValue + " and Qty=" + QtyInStoreFirstRow + "and Buy_Price=" + Convert.ToDecimal(tblQty.Rows[0][4]) + " ", "");
                    db.exceuteData("delete from Products_Qty where Qty<=0", "");
                }
                else if (QtyInStoreFirstRow - baky < 0)
                {
                    decimal secondbaky = Math.Abs(QtyInStoreFirstRow - baky);
                    db.exceuteData("update Products_Qty set Qty=Qty-" + QtyInStoreFirstRow + " where Pro_Id=" + Pro_Id + "and Store_Id=" + cbxStoreFrom.SelectedValue + " and Qty=" + QtyInStoreFirstRow + "and Buy_Price=" + Convert.ToDecimal(tblQty.Rows[0][4]) + " ", "");
                    db.exceuteData("delete from Products_Qty where Qty<=0", "");
                    tblQty.Clear();
                    tblQty = db.readData("select Top 1 * from Products_Qty where Pro_Id=" + Pro_Id + "and Store_Id=" + cbxStoreFrom.SelectedValue + " ", "");
                    QtyInStoreFirstRow = Convert.ToDecimal(tblQty.Rows[0][3]);
                    if (QtyInStoreFirstRow - secondbaky >= 0)
                    {
                        db.exceuteData("update Products_Qty set Qty=Qty-" + secondbaky + " where Pro_Id=" + Pro_Id + "and Store_Id=" + cbxStoreFrom.SelectedValue + " and Qty=" + QtyInStoreFirstRow + "and Buy_Price=" + Convert.ToDecimal(tblQty.Rows[0][4]) + " ", "");
                        db.exceuteData("delete from Products_Qty where Qty<=0", "");
                    }
                    else if (QtyInStoreFirstRow - secondbaky < 0)
                    {
                        decimal thirdbaky = Math.Abs(QtyInStoreFirstRow - secondbaky);
                        db.exceuteData("update Products_Qty set Qty=Qty-" + QtyInStoreFirstRow + " where Pro_Id=" + Pro_Id + "and Store_Id=" + cbxStoreFrom.SelectedValue + " and Qty=" + QtyInStoreFirstRow + "and Buy_Price=" + Convert.ToDecimal(tblQty.Rows[0][4]) + " ", "");
                        db.exceuteData("delete from Products_Qty where Qty<=0", "");
                        tblQty.Clear();
                        tblQty = db.readData("select Top 1 * from Products_Qty where Pro_Id=" + Pro_Id + "and Store_Id=" + cbxStoreFrom.SelectedValue + " ", "");
                        QtyInStoreFirstRow = Convert.ToDecimal(tblQty.Rows[0][3]);
                        if (QtyInStoreFirstRow - thirdbaky >= 0)
                        {
                            db.exceuteData("update Products_Qty set Qty=Qty-" + thirdbaky + " where Pro_Id=" + Pro_Id + "and Store_Id=" + cbxStoreFrom.SelectedValue + " and Qty=" + QtyInStoreFirstRow + "and Buy_Price=" + Convert.ToDecimal(tblQty.Rows[0][4]) + " ", "");
                            db.exceuteData("delete from Products_Qty where Qty<=0", "");
                        }
                        else if (QtyInStoreFirstRow - thirdbaky < 0)
                        {
                            decimal fourthdbaky = Math.Abs(QtyInStoreFirstRow - thirdbaky);
                            db.exceuteData("update Products_Qty set Qty=Qty-" + QtyInStoreFirstRow + " where Pro_Id=" + Pro_Id + "and Store_Id=" + cbxStoreFrom.SelectedValue + " and Qty=" + QtyInStoreFirstRow + "and Buy_Price=" + Convert.ToDecimal(tblQty.Rows[0][4]) + " ", "");
                            db.exceuteData("delete from Products_Qty where Qty<=0", "");
                            tblQty.Clear();
                            tblQty = db.readData("select Top 1 * from Products_Qty where Pro_Id=" + Pro_Id + "and Store_Id=" + cbxStoreFrom.SelectedValue + " ", "");
                            QtyInStoreFirstRow = Convert.ToDecimal(tblQty.Rows[0][3]);
                            if (QtyInStoreFirstRow - fourthdbaky >= 0)
                            {
                                db.exceuteData("update Products_Qty set Qty=Qty-" + fourthdbaky + " where Pro_Id=" + Pro_Id + "and Store_Id=" + cbxStoreFrom.SelectedValue + " and Qty=" + QtyInStoreFirstRow + "and Buy_Price=" + Convert.ToDecimal(tblQty.Rows[0][4]) + " ", "");
                                db.exceuteData("delete from Products_Qty where Qty<=0", "");
                            }
                            else if (QtyInStoreFirstRow - fourthdbaky < 0)
                            {
                                db.exceuteData("update Products_Qty set Qty=Qty-" + QtyInStoreFirstRow + " where Pro_Id=" + Pro_Id + "and Store_Id=" + cbxStoreFrom.SelectedValue + " and Qty=" + QtyInStoreFirstRow + "and Buy_Price=" + Convert.ToDecimal(tblQty.Rows[0][4]) + " ", "");
                                db.exceuteData("delete from Products_Qty where Qty<=0", "");
                            }

                        }
                    }
                }

            }
        }
        private void insertIntoProductOutStore()
        {
            string d = DtpDate.Value.ToString("dd/MM/yyyy");
            db.exceuteData("insert into Products_OutStore (Pro_Id,Pro_Name,Store_Name,Qty,Unit,Date,Name,Reason) values (" + cbxProduct.SelectedValue + ",N'" + cbxProduct.Text + "',N'" + cbxStoreFrom.Text + "'," + NudQty.Value + ",N'" + cbxUnit.Text + "',N'" + d + "',N'" + txtName.Text + "',N'" + txtReason.Text + "')", "");
        }
        private void AutoNumber()
        {
            try
            {
                cbxProduct.SelectedIndex = 0;
                cbxStoreFrom.SelectedIndex = 0; 
                cbxUnit.SelectedIndex = 0;
                 NudQty.Value = 1;
                txtBarcode.Clear();
                txtName.Clear();
                txtReason.Clear();
            }
            catch (Exception ex) { }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if(cbxProduct.Items.Count >= 1)
            {
                if(cbxUnit.Items.Count >= 1)
                {
                    if(cbxStoreFrom.Items.Count >= 1)
                    {
                        DataTable tblUnit = new DataTable();
                        decimal QtyInMain = 0, realQty = 0, totalQtyInStore = 0;
                        try
                        {
                            
                            
                            int Pro_Id = Convert.ToInt32(cbxProduct.SelectedValue);
                            tbl.Clear();
                            tbl = db.readData("select * from Products_Unit where Pro_Id=" + Pro_Id + " and Unit_Name=N'" + cbxUnit.Text + "'", "");
                            try
                            {
                                QtyInMain = Convert.ToDecimal(tbl.Rows[0][3]);
                            }
                            catch (Exception) { }
                            if (QtyInMain > 1)
                            {
                                realQty = NudQty.Value / QtyInMain;
                            }
                            else
                            {
                                realQty = NudQty.Value;
                            }
                            try
                            {
                                totalQtyInStore = Convert.ToDecimal(db.readData("select sum(Qty) from Products_Qty where Pro_Id=" + Pro_Id + " and Store_Id=" + cbxStoreFrom.SelectedValue + "", "").Rows[0][0]);
                            }
                            catch (Exception) { }
                            if (totalQtyInStore - realQty < 0)
                            {
                                MessageBox.Show("الكمية المطلوب اخراجها غير موجودة في المخزن", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            }
                            UpdateQtyInStore(Pro_Id, realQty);
                            MessageBox.Show("تمت العملية  بنجاح", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            insertIntoProductOutStore();
                            AutoNumber();

                        }
                        catch (Exception ex) { }
                    }
                }
                }
            }
        }
    }
