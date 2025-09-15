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
    public partial class Frm_Products : DevExpress.XtraEditors.XtraForm
    {
        public Frm_Products()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();
        private void AutoNumber()
        {
            tbl.Clear();
            tbl = db.readData("select MAX (Pro_Id) from Products;", "");
            if ((tbl.Rows[0][0].ToString() == DBNull.Value.ToString()))
            {
                txtId.Text = "1";
            }
            else
            {
                txtId.Text = (Convert.ToInt32(tbl.Rows[0][0]) + 1).ToString();
            }
            if (Properties.Settings.Default.Taxes == true)
            {
                checkTaxes.Checked = true;
            }
            else { checkTaxes.Checked = false; }
            txtBarcode.Clear();
            txtProName.Clear();
            txtProductSearch.Clear();
            NudSalePrice.Value = 1;
            NudAllQty.Value = 0;
            NudMinQty.Value = 0;
            NudQtyStore.Value = 1;
            NudBuyPriceStore.Value = 1;
            NudMaxDiscount.Value = 0;
            NudGomlaPrice.Value = 1;
            txtSalePriceTax.Text = "0";
            NudUnitPrice.Value = 1;
            NudQtyInMain.Value = 1;
            txtProductSearch.Clear();
            txtSearchBarcode.Clear();
            cbxProduct.SelectedValue = 1;
            try
            {
                DgvStore.Rows.Clear();
                DgvUnits.Rows.Clear();
            }
            catch (Exception) { }

            try
            {
                FillPro();

            }
            catch (Exception ex)
            {

            }
            try
            {
                cbxMianUnit.SelectedIndex = 0;
                cbxUnitSale.SelectedIndex = 0;
                cbxUnitBuy.SelectedIndex = 0;
                cbxGroup.SelectedIndex = 0;
                cbxUnit.SelectedIndex = 0;
                cbxStore.SelectedIndex = 0;

            }
            catch (Exception) { }
            btnAdd.Enabled = true;
            btnNew.Enabled = true;
            btnSave.Enabled = false;
            btnDelete.Enabled = false;
            btnDeleteAll.Enabled = false;
            btnPrintBarcode.Enabled = false;

        }

        int row;
        private void show()
        {
            tbl.Clear();
            tbl = db.readData("Select * from Products", "");

            if (tbl.Rows.Count <= 0)
            {
                MessageBox.Show("لا يوجد بيانات في هذه الشاشة", "تنبيه");
            }
            else
            {
                try
                {
                    txtId.Text = tbl.Rows[row][0].ToString();
                    txtProName.Text = tbl.Rows[row][1].ToString();
                    NudAllQty.Value = Convert.ToDecimal(tbl.Rows[row][2]);
                    NudGomlaPrice.Value = Convert.ToDecimal(tbl.Rows[row][3]);
                    NudSalePrice.Value = Convert.ToDecimal(tbl.Rows[row][4]);
                    NudTax.Value = Convert.ToDecimal(tbl.Rows[row][5]); 
                    txtBarcode.Text = tbl.Rows[row][6].ToString();
                    NudMinQty.Value = Convert.ToDecimal(tbl.Rows[row][7]);
                    NudMaxDiscount.Value = Convert.ToDecimal(tbl.Rows[row][8]);
                    txtSalePriceTax.Text = tbl.Rows[row][9].ToString();
                    if (tbl.Rows[row][10].ToString() == "خاضع لضريبة القيمة المضافة")
                    {
                        checkTaxes.Checked = true;
                    }
                    else
                    {
                        checkTaxes.Checked = false;
                    }
                    cbxGroup.SelectedValue = Convert.ToDecimal(tbl.Rows[row][11]);
                    cbxMianUnit.SelectedValue = Convert.ToDecimal(tbl.Rows[row][13]);
                    cbxUnitSale.SelectedValue = Convert.ToDecimal(tbl.Rows[row][15]);
                    cbxUnitBuy.SelectedValue = Convert.ToDecimal(tbl.Rows[row][17]);
                }
                catch (Exception ex) { }

                //*******************************************************************************************


                try
                {
                    DataTable tblStore = new DataTable();
                    tblStore.Clear();
                    tblStore = db.readData("select * from Products_Qty where Pro_Id=" + txtId.Text + "", "");
                    DgvStore.Rows.Clear();
                    if (tblStore.Rows.Count >= 0)
                    {
                        foreach (DataRow row in tblStore.Rows)
                        {
                            DgvStore.Rows.Add(1);
                            int indexrow = DgvStore.Rows.Count - 1;
                            DgvStore.Rows[indexrow].Cells[0].Value = row[2];
                            DgvStore.Rows[indexrow].Cells[1].Value = row[3];
                            DgvStore.Rows[indexrow].Cells[2].Value = row[4];
                        }
                    }

                }
                catch (Exception) { }
                //*******************************************************************************************

                try
                {
                    DataTable tblUnit = new DataTable();
                    tblUnit.Clear();
                    tblUnit = db.readData("select * from Products_Unit where Pro_Id=" + txtId.Text + "", "");
                    DgvUnits.Rows.Clear();
                    if (tblUnit.Rows.Count >= 0)
                    {
                        foreach (DataRow row in tblUnit.Rows)
                        {
                            DgvUnits.Rows.Add(1);
                            int indexrow = DgvUnits.Rows.Count - 1;
                            DgvUnits.Rows[indexrow].Cells[0].Value = row[2];
                            DgvUnits.Rows[indexrow].Cells[1].Value = row[3];
                            DgvUnits.Rows[indexrow].Cells[2].Value = row[4];
                        }
                    }

                }
                catch (Exception) { }

                //*******************************************************************************************

            }
            btnAdd.Enabled = false;
            btnNew.Enabled = true;
            btnSave.Enabled = true;
            btnDelete.Enabled = true;
            btnDeleteAll.Enabled = true;
            btnPrintBarcode.Enabled = true;
        }
        private void FillPro()
        {
            cbxProduct.DataSource = db.readData("select * from Products", "");
            cbxProduct.DisplayMember = "Pro_Name";
            cbxProduct.ValueMember = "Pro_Id";
        }
        private void FillStore()
        {
            cbxStore.DataSource = db.readData("select * from Store", "");
            cbxStore.DisplayMember = "Store_Name";
            cbxStore.ValueMember = "Store_Id";
        }
        private void FillUnit()
        {
            cbxMianUnit.DataSource = db.readData("select * from Unit", "");
            cbxMianUnit.DisplayMember = "Unit_Name";
            cbxMianUnit.ValueMember = "Unit_Id";

            cbxUnitSale.DataSource = db.readData("select * from Unit", "");
            cbxUnitSale.DisplayMember = "Unit_Name";
            cbxUnitSale.ValueMember = "Unit_Id";

            cbxUnitBuy.DataSource = db.readData("select * from Unit", "");
            cbxUnitBuy.DisplayMember = "Unit_Name";
            cbxUnitBuy.ValueMember = "Unit_Id";

            cbxUnit.DataSource = db.readData("select * from Unit", "");
            cbxUnit.DisplayMember = "Unit_Name";
            cbxUnit.ValueMember = "Unit_Id";
        }
        private void FillGroups()
        {
            cbxGroup.DataSource = db.readData("select * from Products_Group", "");
            cbxGroup.DisplayMember = "Group_Name";
            cbxGroup.ValueMember = "Group_Id";
        }

        private void Frm_Products_Load(object sender, EventArgs e)
        {
            try
            {
                AutoNumber();
                FillUnit();
                FillGroups();
                FillStore();


            }
            catch (Exception)
            {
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
                tbl = db.readData("select count (Pro_Id) from Products", "");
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
            tbl = db.readData("select count (Pro_Id) from Products", "");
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
            tbl = db.readData("select count (Pro_Id) from Products", "");
            row = Convert.ToInt32(tbl.Rows[0][0]) - 1;
            show();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            AutoNumber();
        }
        // Called when user add new product
        private bool productValidation()
        {
            if (txtProName.Text == "")
            {
                MessageBox.Show("من فضلك ادخل اسم المنتج أولا", "تنبيه");
                return false;
            }

            if (NudSalePrice.Value <= 0)
            {
                MessageBox.Show("لايمكن أن يكون سعر البيع أقل من 1", "تنبيه");
                return false;
            }
            if (NudMaxDiscount.Value >= NudSalePrice.Value)
            {
                MessageBox.Show("لايمكن أن يكون سعر الخصم أكبر من سعر البيع", "تنبيه");
                return false;
            }

            if (NudMinQty.Value > NudAllQty.Value)
            {
                MessageBox.Show(" لا يمكن أن يكون حد الطلب اكبر من الكمية الموجودة  ", "تنبيه");
                return false;
            }
            if (NudGomlaPrice.Value > Convert.ToDecimal(txtSalePriceTax.Text))
            {
                MessageBox.Show("لا يمكن أن يكون سعر الجملة أكبر من سعر التجزئة", "تنبيه");
                return false;
            }

            if (cbxMianUnit.Items.Count <= 0)
            {
                MessageBox.Show("من فضلك ادخل الوحدات أولا", "تنبيه");
                return false;
            }
            if (cbxGroup.Items.Count <= 0)
            {
                MessageBox.Show("من فضلك ادخل التصنيفات أولا", "تنبيه");
                return false;
            }
            if (DgvStore.Rows.Count <= 0)
            {
                MessageBox.Show("لا يمكن اضافة المنتج قبل اضافة كمية له", "تنبيه");
                return false;
            }

            return true;
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            bool check = false;
            check = productValidation();
            if (check == true)
            {
                string is_Tax = "";
                if (checkTaxes.Checked == true)
                {
                    is_Tax = "خاضع لضريبة القيمة المضافة";
                }
                else
                {
                    is_Tax = "غير خاضع لضريبة القيمة المضافة";
                }
                db.exceuteData("insert into Products Values (" + txtId.Text + ",N'" + txtProName.Text + "'," + NudAllQty.Value + "," + NudGomlaPrice.Value + "," + NudSalePrice.Value + "," + NudTax.Value + ",N'" + txtBarcode.Text + "'," + NudMinQty.Value + "," + NudMaxDiscount.Value + "," + txtSalePriceTax.Text + ",N'" + is_Tax + "'," + cbxGroup.SelectedValue + ",N'" + cbxMianUnit.Text + "'," + cbxMianUnit.SelectedValue + ",N'" + cbxUnitSale.Text + "'," + cbxUnitSale.SelectedValue + ",N'" + cbxUnitBuy.Text + "'," + cbxUnitBuy.SelectedValue + " )", "");
                for (int i = 0; i <= DgvStore.Rows.Count - 1; i++)
                {
                    int store_ID = 0;
                    try
                    {
                        store_ID = Convert.ToInt32(db.readData("select * from Store where Store_Name=N'" + DgvStore.Rows[i].Cells[0].Value + "'", "").Rows[0][0]);
                    }
                    catch (Exception ex) { }
                    db.exceuteData("insert into Products_Qty values(" + txtId.Text + "," + store_ID + ",N'" + DgvStore.Rows[i].Cells[0].Value + "'," + DgvStore.Rows[i].Cells[1].Value + "," + DgvStore.Rows[i].Cells[2].Value + "," + txtSalePriceTax.Text + ")", "");
                }
                for (int i = 0; i <= DgvUnits.Rows.Count - 1; i++)
                {
                    int unit_ID = 0;
                    try
                    {
                        unit_ID = Convert.ToInt32(db.readData("select * from Unit where Unit_Name=N'" + DgvUnits.Rows[i].Cells[0].Value + "'", "").Rows[0][0]);
                    }
                    catch (Exception ex) { }
                    db.exceuteData("insert into Products_Unit values(" + txtId.Text + "," + unit_ID + ",N'" + DgvUnits.Rows[i].Cells[0].Value + "'," + DgvUnits.Rows[i].Cells[1].Value + "," + DgvUnits.Rows[i].Cells[2].Value + "," + txtSalePriceTax.Text + ")", "");
                }
                db.exceuteData("insert into Products_Unit values(" + txtId.Text + "," + cbxMianUnit.SelectedValue + ",N'" + cbxMianUnit.Text + "',1," + txtSalePriceTax.Text + "," + txtSalePriceTax.Text + ")", "");

                MessageBox.Show("تم اضافة المنتج بنجاح", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AutoNumber();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bool check = false;
            check = productValidation();
            if (check == true)
            {
                string is_Tax = "";
                if (checkTaxes.Checked == true)
                {
                    is_Tax = "خاضع لضريبة القيمة المضافة";
                }
                else
                {
                    is_Tax = "غير خاضع لضريبة القيمة المضافة";
                }
                db.exceuteData("update Products set Pro_Name= N'" + txtProName.Text + "',Qty=" + NudAllQty.Value + ",Gomla_Price=" + NudGomlaPrice.Value + ",Sale_Price=" + NudSalePrice.Value + ",Tax_Value=" + NudTax.Value + ",Barcode=N'" + txtBarcode.Text + "',MinQty=" + NudMinQty.Value + ",MaxDiscount=" + NudMaxDiscount.Value + ",Sale_PriceTax=" + txtSalePriceTax.Text + ",Is_Tax=N'" + is_Tax + "',Group_Id=" + cbxGroup.SelectedValue + ",Main_UnitName=N'" + cbxMianUnit.Text + "',Main_UnitId=" + cbxMianUnit.SelectedValue + ",Sale_UnitName=N'" + cbxUnitSale.Text + "',Sale_UnitId=" + cbxUnitSale.SelectedValue + ",Buy_UnitName=N'" + cbxUnitBuy.Text + "',Buy_UnitId=" + cbxUnitBuy.SelectedValue + " where Pro_Id="+txtId.Text+"", "");
               
                
                db.exceuteData("delete from Products_Qty where Pro_Id="+txtId.Text+"", "");
                for (int i = 0; i <= DgvStore.Rows.Count - 1; i++)
                {
                    int store_ID = 0;
                    try
                    {
                        store_ID = Convert.ToInt32(db.readData("select * from Store where Store_Name=N'" + DgvStore.Rows[i].Cells[0].Value + "'", "").Rows[0][0]);
                    }
                    catch (Exception ex) { }
                    db.exceuteData("insert into Products_Qty values(" + txtId.Text + "," + store_ID + ",N'" + DgvStore.Rows[i].Cells[0].Value + "'," + DgvStore.Rows[i].Cells[1].Value + "," + DgvStore.Rows[i].Cells[2].Value + "," + txtSalePriceTax.Text + ")", "");
                }
              
                
                db.exceuteData("delete from Products_Unit where Pro_Id=" + txtId.Text + "", "");
                for (int i = 0; i <= DgvUnits.Rows.Count - 1; i++)
                {
                    int unit_ID = 0;
                    try
                    {
                        unit_ID = Convert.ToInt32(db.readData("select * from Unit where Unit_Name=N'" + DgvUnits.Rows[i].Cells[0].Value + "'", "").Rows[0][0]);
                    }
                    catch (Exception ex) { }
                    db.exceuteData("insert into Products_Unit values(" + txtId.Text + "," + unit_ID + ",N'" + DgvUnits.Rows[i].Cells[0].Value + "'," + DgvUnits.Rows[i].Cells[1].Value + "," + DgvUnits.Rows[i].Cells[2].Value + "," + txtSalePriceTax.Text + ")", "");
                }
                string unit_Name = cbxMianUnit.Text;
                for (int i = 0; i <= DgvUnits.Rows.Count - 1; i++)
                {
                    if (unit_Name == Convert.ToString(DgvUnits.Rows[i].Cells[0].Value))
                    {
                        MessageBox.Show("تم حفظ المنتج بنجاح", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        AutoNumber();
                        return;
                    }
                }
                
                db.exceuteData("insert into Products_Unit values(" + txtId.Text + "," + cbxMianUnit.SelectedValue + ",N'" + cbxMianUnit.Text + "',1," + txtSalePriceTax.Text + "," + txtSalePriceTax.Text + ")", "");

                MessageBox.Show("تم حفظ المنتج  بنجاح", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AutoNumber();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متأكد من رغبتك في مسح البيانات ؟", "تحذير", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                db.readData("Delete from Products_Qty where Pro_Id=" + txtId.Text + "", "");
                db.readData("Delete from Products_Unit where Pro_Id=" + txtId.Text + "", "");
                db.readData("Delete from Products where Pro_Id=" + txtId.Text + "", "تم مسح البيانات بنجاح");
                AutoNumber();
            }
        }

        private void btnDeleteAll_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متأكد من رغبتك في مسح البيانات ؟", "تحذير", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                db.readData("Delete from Products_Qty ", "");
                db.readData("Delete from Products_Unit ", "");
                db.readData("Delete from Products ", "تم مسح البيانات بنجاح");
                AutoNumber();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtProductSearch.Text != "")
            {
                DataTable tblSearch = new DataTable();
                tblSearch.Clear();
                tblSearch = db.readData("Select * from Products where Pro_Name like N'%" + txtProductSearch.Text + "%'", "");

                if (tbl.Rows.Count <= 0)
                {
                    MessageBox.Show("لا يوجد منتج بهذا الاسم");

                }
                else
                {
                    try
                    {
                        txtId.Text = tblSearch.Rows[0][0].ToString();
                        txtProName.Text = tblSearch.Rows[0][1].ToString();
                        NudAllQty.Value = Convert.ToDecimal(tblSearch.Rows[0][2]);
                        NudGomlaPrice.Value = Convert.ToDecimal(tblSearch.Rows[0][3]);
                        NudSalePrice.Value = Convert.ToDecimal(tblSearch.Rows[0][4]);
                        NudTax.Value = Convert.ToDecimal(tblSearch.Rows[0][5]);
                        txtBarcode.Text = tblSearch.Rows[0][6].ToString();
                        NudMinQty.Value = Convert.ToDecimal(tblSearch.Rows[0][7]);
                        NudMaxDiscount.Value = Convert.ToDecimal(tblSearch.Rows[0][8]);
                        txtSalePriceTax.Text = tblSearch.Rows[0][9].ToString();
                        if (tblSearch.Rows[0][10].ToString() == "خاضع لضريبة القيمة المضافة")
                        {
                            checkTaxes.Checked = true;
                        }
                        else
                        {
                            checkTaxes.Checked = false;
                        }
                        cbxGroup.SelectedValue = Convert.ToDecimal(tblSearch.Rows[0][11]);
                        cbxMianUnit.SelectedValue = Convert.ToDecimal(tblSearch.Rows[0][13]);
                        cbxUnitSale.SelectedValue = Convert.ToDecimal(tblSearch.Rows[0][15]);
                        cbxUnitBuy.SelectedValue = Convert.ToDecimal(tblSearch.Rows[0][17]);
                    }
                    catch (Exception ex) { }

                    //*******************************************************************************************


                    try
                    {
                        DataTable tblStore = new DataTable();
                        tblStore.Clear();
                        tblStore = db.readData("select * from Products_Qty where Pro_Id=" + txtId.Text + "", "");
                        DgvStore.Rows.Clear();
                        if (tblStore.Rows.Count >= 0)
                        {
                            foreach (DataRow row in tblStore.Rows)
                            {
                                DgvStore.Rows.Add(1);
                                int indexrow = DgvStore.Rows.Count - 1;
                                DgvStore.Rows[indexrow].Cells[0].Value = row[2];
                                DgvStore.Rows[indexrow].Cells[1].Value = row[3];
                                DgvStore.Rows[indexrow].Cells[2].Value = row[4];
                            }
                        }

                    }
                    catch (Exception) { }
                    //*******************************************************************************************

                    try
                    {
                        DataTable tblUnit = new DataTable();
                        tblUnit.Clear();
                        tblUnit = db.readData("select * from Products_Unit where Pro_Id=" + txtId.Text + "", "");
                        DgvUnits.Rows.Clear();
                        if (tblUnit.Rows.Count >= 0)
                        {
                            foreach (DataRow row in tblUnit.Rows)
                            {
                                DgvUnits.Rows.Add(1);
                                int indexrow = DgvUnits.Rows.Count - 1;
                                DgvUnits.Rows[indexrow].Cells[0].Value = row[2];
                                DgvUnits.Rows[indexrow].Cells[1].Value = row[3];
                                DgvUnits.Rows[indexrow].Cells[2].Value = row[4];
                            }
                        }

                    }
                    catch (Exception) { }
                }
            }
        }
        private void cbxProduct_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cbxProduct.Items.Count >= 1)
            {
                DataTable tblSearch = new DataTable();
                tblSearch.Clear();
                tblSearch = db.readData("Select * from Products where Pro_Id=" + cbxProduct.SelectedValue + "", "");

                if (tbl.Rows.Count <= 0)
                {

                }
                else
                {
                    try
                    {
                        txtId.Text = tblSearch.Rows[0][0].ToString();
                        txtProName.Text = tblSearch.Rows[0][1].ToString();
                        NudAllQty.Value = Convert.ToDecimal(tblSearch.Rows[0][2]);
                        NudGomlaPrice.Value = Convert.ToDecimal(tblSearch.Rows[0][3]);
                        NudSalePrice.Value = Convert.ToDecimal(tblSearch.Rows[0][4]);
                        NudTax.Value = Convert.ToDecimal(tblSearch.Rows[0][5]);
                        txtBarcode.Text = tblSearch.Rows[0][6].ToString();
                        NudMinQty.Value = Convert.ToDecimal(tblSearch.Rows[0][7]);
                        NudMaxDiscount.Value = Convert.ToDecimal(tblSearch.Rows[0][8]);
                        txtSalePriceTax.Text = tblSearch.Rows[0][9].ToString();
                        if (tblSearch.Rows[0][10].ToString() == "خاضع لضريبة القيمة المضافة")
                        {
                            checkTaxes.Checked = true;
                        }
                        else
                        {
                            checkTaxes.Checked = false;
                        }
                        cbxGroup.SelectedValue = Convert.ToDecimal(tblSearch.Rows[0][11]);
                        cbxMianUnit.SelectedValue = Convert.ToDecimal(tblSearch.Rows[0][13]);
                        cbxUnitSale.SelectedValue = Convert.ToDecimal(tblSearch.Rows[0][15]);
                        cbxUnitBuy.SelectedValue = Convert.ToDecimal(tblSearch.Rows[0][17]);
                    }
                    catch (Exception ex) { }

                    //*******************************************************************************************


                    try
                    {
                        DataTable tblStore = new DataTable();
                        tblStore.Clear();
                        tblStore = db.readData("select * from Products_Qty where Pro_Id=" + txtId.Text + "", "");
                        DgvStore.Rows.Clear();
                        if (tblStore.Rows.Count >= 0)
                        {
                            foreach (DataRow row in tblStore.Rows)
                            {
                                DgvStore.Rows.Add(1);
                                int indexrow = DgvStore.Rows.Count - 1;
                                DgvStore.Rows[indexrow].Cells[0].Value = row[2];
                                DgvStore.Rows[indexrow].Cells[1].Value = row[3];
                                DgvStore.Rows[indexrow].Cells[2].Value = row[4];
                            }
                        }

                    }
                    catch (Exception) { }
                    //*******************************************************************************************

                    try
                    {
                        DataTable tblUnit = new DataTable();
                        tblUnit.Clear();
                        tblUnit = db.readData("select * from Products_Unit where Pro_Id=" + txtId.Text + "", "");
                        DgvUnits.Rows.Clear();
                        if (tblUnit.Rows.Count >= 0)
                        {
                            foreach (DataRow row in tblUnit.Rows)
                            {
                                DgvUnits.Rows.Add(1);
                                int indexrow = DgvUnits.Rows.Count - 1;
                                DgvUnits.Rows[indexrow].Cells[0].Value = row[2];
                                DgvUnits.Rows[indexrow].Cells[1].Value = row[3];
                                DgvUnits.Rows[indexrow].Cells[2].Value = row[4];
                            }
                        }

                    }
                    catch (Exception) { }

                    //*******************************************************************************************

                }
                btnAdd.Enabled = false;
                btnNew.Enabled = true;
                btnSave.Enabled = true;
                btnDelete.Enabled = true;
                btnDeleteAll.Enabled = true;
                btnPrintBarcode.Enabled = true;
            }

        }

        private void NudSalePrice_ValueChanged(object sender, EventArgs e)
        {
            try
            {

                decimal taxVal = 0, salePrice = 0;
                salePrice = NudSalePrice.Value;
                taxVal = (salePrice / 100) * NudTax.Value;

                if (checkTaxes.Checked == true)
                {
                    txtSalePriceTax.Text = (salePrice + taxVal).ToString();
                }
                else
                {
                    txtSalePriceTax.Text = (salePrice).ToString();
                }
            }
            catch (Exception) { }
        }

        private void checkTaxes_CheckedChanged(object sender, EventArgs e)
        {
            if (checkTaxes.Checked == true)
            {
                NudTax.Value = 15;
            }
            else
            {
                NudTax.Value = 0;
            }
        }

        private void NudTax_ValueChanged(object sender, EventArgs e)
        {
            try
            {

                decimal taxVal = 0, salePrice = 0;
                salePrice = NudSalePrice.Value;
                taxVal = (salePrice / 100) * NudTax.Value;

                if (checkTaxes.Checked == true)
                {
                    txtSalePriceTax.Text = (salePrice + taxVal).ToString();
                }
                else
                {
                    txtSalePriceTax.Text = (salePrice).ToString();
                }
            }
            catch (Exception) { }
        }

        private void btnAddQty_Click(object sender, EventArgs e)
        {
            if (cbxStore.Items.Count >= 1)
            {
                if (NudBuyPriceStore.Value <= 0 || NudQtyStore.Value <= 0)
                {
                    MessageBox.Show("من فضلك ادخل الكمية وسعر الشراء", "تنبيه");
                    return;
                }
                DgvStore.Rows.Add(1);
                int indexrow = DgvStore.Rows.Count - 1;
                DgvStore.Rows[indexrow].Cells[0].Value = cbxStore.Text;
                DgvStore.Rows[indexrow].Cells[1].Value = NudQtyStore.Value;
                DgvStore.Rows[indexrow].Cells[2].Value = NudBuyPriceStore.Value;
                decimal total = 0;
                for (int i = 0; i <= DgvStore.Rows.Count - 1; i++)
                {
                    total += Convert.ToDecimal(DgvStore.Rows[i].Cells[1].Value);
                }
                NudAllQty.Value = total;
            }
        }

        private void btnRemoveStore_Click(object sender, EventArgs e)
        {
            if (DgvStore.Rows.Count >= 1)
            {
                DgvStore.Rows.RemoveAt(DgvStore.CurrentCell.RowIndex);
                decimal total = 0;
                for (int i = 0; i <= DgvStore.Rows.Count - 1; i++)
                {
                    total += Convert.ToDecimal(DgvStore.Rows[i].Cells[1].Value);
                }
                NudAllQty.Value = total;
            }
        }

        private void btnAddUnit_Click(object sender, EventArgs e)
        {
            if (cbxUnit.Items.Count >= 1)
            {
                if (NudQtyInMain.Value <= 0 || NudUnitPrice.Value <= 0)
                {
                    MessageBox.Show("من فضلك ادخل عدد القطع وسعر الوحدة", "تنبيه");
                    return;
                }
                if (Convert.ToInt32(cbxUnit.SelectedValue) == Convert.ToInt32(cbxMianUnit.SelectedValue))
                {
                    MessageBox.Show("لا يمكن اختيار الوحدة الصغرى مثل الوحدة الكبرى", "من فضلك راجع الوحدات");
                    return;
                }
                string unit_Name = cbxUnit.Text;
                for (int i = 0; i <= DgvUnits.Rows.Count - 1; i++)
                {
                    if (unit_Name == Convert.ToString(DgvUnits.Rows[i].Cells[0].Value))
                    {
                        MessageBox.Show("هذه الوحدة تم اضافتها من قبل", "تنبيه");
                        return;
                    }
                }

                DgvUnits.Rows.Add(1);
                int indexrow = DgvUnits.Rows.Count - 1;
                DgvUnits.Rows[indexrow].Cells[0].Value = cbxUnit.Text;
                DgvUnits.Rows[indexrow].Cells[1].Value = NudQtyInMain.Value;
                DgvUnits.Rows[indexrow].Cells[2].Value = NudUnitPrice.Value;

            }
        }

        private void btnRemoveUnit_Click(object sender, EventArgs e)
        {
            if (DgvUnits.Rows.Count >= 1)
            {
                DgvUnits.Rows.RemoveAt(DgvUnits.CurrentCell.RowIndex);
            }
        }

        private void btnShowGroup_Click(object sender, EventArgs e)
        {
            Frm_ProductGroup frm = new Frm_ProductGroup();
            frm.ShowDialog();
        }

        private void btnShowUnit_Click(object sender, EventArgs e)
        {
            Frm_Unit frm = new Frm_Unit();
            frm.ShowDialog();
        }

        private void NudQtyInMain_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                NudUnitPrice.Value = Convert.ToDecimal(txtSalePriceTax.Text) / NudQtyInMain.Value;
            }
            catch (Exception ex) { }
        }

        private void txtSearchBarcode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (txtSearchBarcode.Text != "")
                {
                    DataTable tblSearch = new DataTable();
                    tblSearch.Clear();
                    tblSearch = db.readData("Select * from Products where Barcode=N'" + txtSearchBarcode.Text + "'", "");

                    if (tbl.Rows.Count <= 0)
                    {

                    }
                    else
                    {
                        try
                        {
                            txtId.Text = tblSearch.Rows[0][0].ToString();
                            txtProName.Text = tblSearch.Rows[0][1].ToString();
                            NudAllQty.Value = Convert.ToDecimal(tblSearch.Rows[0][2]);
                            NudGomlaPrice.Value = Convert.ToDecimal(tblSearch.Rows[0][3]);
                            NudSalePrice.Value = Convert.ToDecimal(tblSearch.Rows[0][4]);
                            NudTax.Value = Convert.ToDecimal(tblSearch.Rows[0][5]);
                            txtBarcode.Text = tblSearch.Rows[0][6].ToString();
                            NudMinQty.Value = Convert.ToDecimal(tblSearch.Rows[0][7]);
                            NudMaxDiscount.Value = Convert.ToDecimal(tblSearch.Rows[0][8]);
                            txtSalePriceTax.Text = tblSearch.Rows[0][9].ToString();
                            if (tblSearch.Rows[0][10].ToString() == "خاضع لضريبة القيمة المضافة")
                            {
                                checkTaxes.Checked = true;
                            }
                            else
                            {
                                checkTaxes.Checked = false;
                            }
                            cbxGroup.SelectedValue = Convert.ToDecimal(tblSearch.Rows[0][11]);
                            cbxMianUnit.SelectedValue = Convert.ToDecimal(tblSearch.Rows[0][13]);
                            cbxUnitSale.SelectedValue = Convert.ToDecimal(tblSearch.Rows[0][15]);
                            cbxUnitBuy.SelectedValue = Convert.ToDecimal(tblSearch.Rows[0][17]);
                        }
                        catch (Exception ex) { }

                        //*******************************************************************************************


                        try
                        {
                            DataTable tblStore = new DataTable();
                            tblStore.Clear();
                            tblStore = db.readData("select * from Products_Qty where Pro_Id=" + txtId.Text + "", "");
                            DgvStore.Rows.Clear();
                            if (tblStore.Rows.Count >= 0)
                            {
                                foreach (DataRow row in tblStore.Rows)
                                {
                                    DgvStore.Rows.Add(1);
                                    int indexrow = DgvStore.Rows.Count - 1;
                                    DgvStore.Rows[indexrow].Cells[0].Value = row[2];
                                    DgvStore.Rows[indexrow].Cells[1].Value = row[3];
                                    DgvStore.Rows[indexrow].Cells[2].Value = row[4];
                                }
                            }

                        }
                        catch (Exception) { }
                        //*******************************************************************************************

                        try
                        {
                            DataTable tblUnit = new DataTable();
                            tblUnit.Clear();
                            tblUnit = db.readData("select * from Products_Unit where Pro_Id=" + txtId.Text + "", "");
                            DgvUnits.Rows.Clear();
                            if (tblUnit.Rows.Count >= 0)
                            {
                                foreach (DataRow row in tblUnit.Rows)
                                {
                                    DgvUnits.Rows.Add(1);
                                    int indexrow = DgvUnits.Rows.Count - 1;
                                    DgvUnits.Rows[indexrow].Cells[0].Value = row[2];
                                    DgvUnits.Rows[indexrow].Cells[1].Value = row[3];
                                    DgvUnits.Rows[indexrow].Cells[2].Value = row[4];
                                }
                            }

                        }
                        catch (Exception) { }
                    }
                    btnAdd.Enabled = false;
                    btnNew.Enabled = true;
                    btnSave.Enabled = true;
                    btnDelete.Enabled = true;
                    btnDeleteAll.Enabled = true;
                    btnPrintBarcode.Enabled = true;
                }
            }
        }

        private void txtProductSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (txtProductSearch.Text != "")
                {
                    DataTable tblSearch = new DataTable();
                    tblSearch.Clear();
                    tblSearch = db.readData("Select * from Products where Pro_Name like N'%" + txtProductSearch.Text + "%'", "");

                    if (tbl.Rows.Count <= 0)
                    {

                    }
                    else
                    {
                        try
                        {
                            txtId.Text = tblSearch.Rows[0][0].ToString();
                            txtProName.Text = tblSearch.Rows[0][1].ToString();
                            NudAllQty.Value = Convert.ToDecimal(tblSearch.Rows[0][2]);
                            NudGomlaPrice.Value = Convert.ToDecimal(tblSearch.Rows[0][3]);
                            NudSalePrice.Value = Convert.ToDecimal(tblSearch.Rows[0][4]);
                            NudTax.Value = Convert.ToDecimal(tblSearch.Rows[0][5]);
                            txtBarcode.Text = tblSearch.Rows[0][6].ToString();
                            NudMinQty.Value = Convert.ToDecimal(tblSearch.Rows[0][7]);
                            NudMaxDiscount.Value = Convert.ToDecimal(tblSearch.Rows[0][8]);
                            txtSalePriceTax.Text = tblSearch.Rows[0][9].ToString();
                            if (tblSearch.Rows[0][10].ToString() == "خاضع لضريبة القيمة المضافة")
                            {
                                checkTaxes.Checked = true;
                            }
                            else
                            {
                                checkTaxes.Checked = false;
                            }
                            cbxGroup.SelectedValue = Convert.ToDecimal(tblSearch.Rows[0][11]);
                            cbxMianUnit.SelectedValue = Convert.ToDecimal(tblSearch.Rows[0][13]);
                            cbxUnitSale.SelectedValue = Convert.ToDecimal(tblSearch.Rows[0][15]);
                            cbxUnitBuy.SelectedValue = Convert.ToDecimal(tblSearch.Rows[0][17]);
                        }
                        catch (Exception ex) { }

                        //*******************************************************************************************


                        try
                        {
                            DataTable tblStore = new DataTable();
                            tblStore.Clear();
                            tblStore = db.readData("select * from Products_Qty where Pro_Id=" + txtId.Text + "", "");
                            DgvStore.Rows.Clear();
                            if (tblStore.Rows.Count >= 0)
                            {
                                foreach (DataRow row in tblStore.Rows)
                                {
                                    DgvStore.Rows.Add(1);
                                    int indexrow = DgvStore.Rows.Count - 1;
                                    DgvStore.Rows[indexrow].Cells[0].Value = row[2];
                                    DgvStore.Rows[indexrow].Cells[1].Value = row[3];
                                    DgvStore.Rows[indexrow].Cells[2].Value = row[4];
                                }
                            }

                        }
                        catch (Exception) { }
                        //*******************************************************************************************

                        try
                        {
                            DataTable tblUnit = new DataTable();
                            tblUnit.Clear();
                            tblUnit = db.readData("select * from Products_Unit where Pro_Id=" + txtId.Text + "", "");
                            DgvUnits.Rows.Clear();
                            if (tblUnit.Rows.Count >= 0)
                            {
                                foreach (DataRow row in tblUnit.Rows)
                                {
                                    DgvUnits.Rows.Add(1);
                                    int indexrow = DgvUnits.Rows.Count - 1;
                                    DgvUnits.Rows[indexrow].Cells[0].Value = row[2];
                                    DgvUnits.Rows[indexrow].Cells[1].Value = row[3];
                                    DgvUnits.Rows[indexrow].Cells[2].Value = row[4];
                                }
                            }

                        }
                        catch (Exception) { }
                    }
                    btnAdd.Enabled = false;
                    btnNew.Enabled = true;
                    btnSave.Enabled = true;
                    btnDelete.Enabled = true;
                    btnDeleteAll.Enabled = true;
                    btnPrintBarcode.Enabled = true;
                }
            }
        }

        private void btnPrintBarcode_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.Pro_Name = txtProName.Text;
            Properties.Settings.Default.Pro_Barcode= txtBarcode.Text;
            Properties.Settings.Default.Pro_Price=Convert.ToDecimal( txtSalePriceTax.Text);
            Properties.Settings.Default.Save();
            Frm_PrintBarcode frm = new Frm_PrintBarcode();
            frm.ShowDialog();
            txtBarcode.Text = Properties.Settings.Default.Pro_Barcode;
        }
    }
}
