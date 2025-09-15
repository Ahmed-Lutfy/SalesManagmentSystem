using DevExpress.UIAutomation;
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
    public partial class Frm_StoreTransfire : DevExpress.XtraEditors.XtraForm
    {
        public Frm_StoreTransfire()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();
        private void FillPro()
        {
            cbxProduct.DataSource= db.readData("select * from Products", "");
            cbxProduct.DisplayMember = "Pro_Name";
            cbxProduct.ValueMember = "Pro_Id";
        }
        private void FillStore()
        {
            cbxStoreFrom.DataSource = db.readData("select * from Store", "");
            cbxStoreFrom.DisplayMember = "Store_Name";
            cbxStoreFrom.ValueMember = "Store_Id";

            cbxStoreTo.DataSource = db.readData("select * from Store", "");
            cbxStoreTo.DisplayMember = "Store_Name";
            cbxStoreTo.ValueMember = "Store_Id";
        }
        private void Frm_StoreTransfire_Load(object sender, EventArgs e)
        {
            DtpDate.Text = DateTime.Now.ToShortDateString();
            FillPro();
            FillStore();
        }

        private void txtBarcode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == 13)
            {
                if (txtBarcode.Text != "")
                {
                    tbl.Clear();
                    tbl = db.readData("select * from Products where Barcode=N'"+txtBarcode.Text+"'", "");
                    if(tbl.Rows.Count >=1)
                    {
                        cbxProduct.SelectedValue =Convert.ToDecimal(tbl.Rows[0][0]);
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

        private void cbxProduct_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                cbxUnit.DataSource = db.readData("select * from Products_Unit where Pro_Id=" + cbxProduct.SelectedValue + "", "");
                cbxUnit.DisplayMember = "Unit_Name";
                cbxUnit.ValueMember = "Unit_Id";
            } catch (Exception){ }
        }
        // Call to update Qty in store
        private void UpdateQtyInStore(int Pro_Id,decimal realQty)
        {
            DataTable tblQty=new DataTable();
            decimal QtyInStoreFirstRow = 0;
            db.exceuteData("delete from Products_Qty where Qty<=0", "");
            tblQty.Clear();
            tblQty = db.readData("select Top 1 * from Products_Qty where Pro_Id="+ Pro_Id + "and Store_Id="+cbxStoreFrom.SelectedValue+" ", "");
            QtyInStoreFirstRow = Convert.ToDecimal( tblQty.Rows[0][3] );
            if(QtyInStoreFirstRow - realQty >= 1)
            {
             db.exceuteData("update Products_Qty set Qty=Qty-" + realQty + " where Pro_Id=" + Pro_Id + "and Store_Id=" + cbxStoreFrom.SelectedValue + " and Qty=" + QtyInStoreFirstRow + "and Buy_Price=" + Convert.ToDecimal(tblQty.Rows[0][4]) + " ", "");

            }
            else if(QtyInStoreFirstRow - realQty ==0)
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
        private void insertQtyInStore(int Pro_Id,decimal realQty)
        {
            db.exceuteData("insert into Products_Qty values ("+Pro_Id+","+cbxStoreTo.SelectedValue+",N'"+cbxStoreTo.Text+"',"+realQty+","+NudBuyPrice.Value+","+NudSalePrice.Value+")", "");
        }
        private void AutoNumber()
        {
            try
            {
                cbxProduct.SelectedIndex = 0;
                cbxStoreFrom.SelectedIndex = 0;
                cbxStoreTo.SelectedIndex = 0;
                cbxUnit.SelectedIndex = 0;
                NudBuyPrice.Value = 1;
                NudSalePrice.Value = 1;
                NudQty.Value = 1;
                txtBarcode.Clear();
                txtName.Clear();
                txtReason.Clear();
            }
            catch (Exception ex) { }
        }
        private void insertIntoProductTransfire()
        {
            string d = DtpDate.Value.ToString("dd/MM/yyyy");
            db.exceuteData("insert into Products_Transfire (Pro_Id,Pro_Name,Store_From,Store_To,Qty,Unit,Buy_Price,Sale_Price,Date,Name,Reason) values ("+cbxProduct.SelectedValue+",N'"+cbxProduct.Text+"',N'"+cbxStoreFrom.Text+"',N'"+cbxStoreTo.Text+"',"+NudQty.Value+",N'"+cbxUnit.Text+"',"+NudBuyPrice.Value+","+NudSalePrice.Value+",N'"+d+"',N'"+txtName.Text+"',N'"+txtReason.Text+"')", "");
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            DataTable tblUnit=new DataTable();
            decimal QtyInMain = 0 , realQty=0 , totalQtyInStore=0;
            try
            {
                if(NudBuyPrice.Value<=0 || NudSalePrice.Value<=0)
                {
                    MessageBox.Show("من فضلك تأكد من ادخال سعر البيع وسعر الشراء للمنتج ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                if(Convert.ToInt32(cbxStoreFrom.SelectedValue)== Convert.ToInt32(cbxStoreTo.SelectedValue))
                {
                    MessageBox.Show("عفوا لا يمكن التحويل  الى نفس المخزن ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                int Pro_Id=Convert.ToInt32(cbxProduct.SelectedValue);
                tbl.Clear();
                tbl = db.readData("select * from Products_Unit where Pro_Id="+Pro_Id+ " and Unit_Name=N'"+cbxUnit.Text+"'", "");
                try
                {
                    QtyInMain =Convert.ToDecimal(tbl.Rows[0][3]);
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
                    totalQtyInStore =Convert.ToDecimal( db.readData("select sum(Qty) from Products_Qty where Pro_Id="+Pro_Id+ " and Store_Id="+cbxStoreFrom.SelectedValue+"", "").Rows[0][0]);
                }
                catch (Exception) { }
                if(totalQtyInStore- realQty < 0)
                {
                    MessageBox.Show("الكمية المطلوب تحويلها غير موجودة في المخزن", "تحذير",MessageBoxButtons.OK,MessageBoxIcon.Stop);
                }
                UpdateQtyInStore(Pro_Id, realQty);
                insertQtyInStore(Pro_Id, realQty);
                MessageBox.Show("تمت عملية التحويل بنجاح", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Information);
                insertIntoProductTransfire();
                AutoNumber();

            }
            catch (Exception ex) { }
        }
        
    }
}