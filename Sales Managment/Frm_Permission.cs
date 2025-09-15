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
    public partial class Frm_Permission : DevExpress.XtraEditors.XtraForm
    {
        public Frm_Permission()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();
        DataTable tblUnit = new DataTable();
        private void AutoNumber()
        {
            tblUnit.Clear();
            tblUnit = db.readData("SELECT [User_Id] as'رقم المستخدم',[User_Name] as'اسم المستخدم',[Type] as'نوعه',[Rb7h] as'نسبه الربح'FROM [dbo].[Users]", "");
            DgvSearch.DataSource = tblUnit;
            tbl.Clear();
            tbl = db.readData("select MAX (User_Id) from Users;", "");
            if ((tbl.Rows[0][0].ToString() == DBNull.Value.ToString()))
            {
                txtId.Text = "1";
            }
            else
            {
                txtId.Text = (Convert.ToInt32(tbl.Rows[0][0]) + 1).ToString();
            }

            try
            {
                cbxStock.SelectedIndex = 0;
                cbxType.SelectedIndex = 0;

            }
            catch (Exception ex) { }
            FillUser();
            txtPassword.Clear();
            txtUserName.Clear();
            NudPrice.Value = 0;
            btnHidePassword_Click(null, null);
            btnAdd.Enabled = true;
            btnNew.Enabled = true;
            btnSave.Enabled = false;
            btnDelete.Enabled = false;


        }

        int row;
        private void show()
        {
            tbl.Clear();
            tbl = db.readData("Select * from Users", "");

            if (tbl.Rows.Count <= 0)
            {
                MessageBox.Show("لا يوجد بيانات في هذه الشاشة", "تنبيه");
            }
            else
            {
                txtId.Text = tbl.Rows[row][0].ToString();
                txtUserName.Text = tbl.Rows[row][1].ToString();
                txtPassword.Text = tbl.Rows[row][2].ToString();
                cbxType.Text = tbl.Rows[row][3].ToString();
                cbxStock.SelectedValue = Convert.ToDecimal(tbl.Rows[row][4]);
                NudPrice.Value = Convert.ToDecimal(tbl.Rows[row][5]);


            }
            btnAdd.Enabled = false;
            btnNew.Enabled = true;
            btnSave.Enabled = true;
            btnDelete.Enabled = true;

        }
        private void FillStock()
        {
            cbxStock.DataSource = db.readData("select * from Stock_Data", "");
            cbxStock.DisplayMember = "Stock_Name";
            cbxStock.ValueMember = "Stock_Id";
        }
        private void FillUser()
        {
            cbxUser1.DataSource = db.readData("select * from Users", "");
            cbxUser1.DisplayMember = "User_Name";
            cbxUser1.ValueMember = "User_Id";
            //***********************************************************
            cbxUser2.DataSource = db.readData("select * from Users", "");
            cbxUser2.DisplayMember = "User_Name";
            cbxUser2.ValueMember = "User_Id";
            //***********************************************************
            cbxUser3.DataSource = db.readData("select * from Users", "");
            cbxUser3.DisplayMember = "User_Name";
            cbxUser3.ValueMember = "User_Id";
            //***********************************************************
            cbxUser4.DataSource = db.readData("select * from Users", "");
            cbxUser4.DisplayMember = "User_Name";
            cbxUser4.ValueMember = "User_Id";
            //***********************************************************
            cbxUser5.DataSource = db.readData("select * from Users", "");
            cbxUser5.DisplayMember = "User_Name";
            cbxUser5.ValueMember = "User_Id";
            //***********************************************************
            cbxUser6.DataSource = db.readData("select * from Users", "");
            cbxUser6.DisplayMember = "User_Name";
            cbxUser6.ValueMember = "User_Id";
            //***********************************************************
            cbxUser7.DataSource = db.readData("select * from Users", "");
            cbxUser7.DisplayMember = "User_Name";
            cbxUser7.ValueMember = "User_Id";
            //***********************************************************
            cbxUser8.DataSource = db.readData("select * from Users", "");
            cbxUser8.DisplayMember = "User_Name";
            cbxUser8.ValueMember = "User_Id";
            //***********************************************************
            cbxUser9.DataSource = db.readData("select * from Users", "");
            cbxUser9.DisplayMember = "User_Name";
            cbxUser9.ValueMember = "User_Id";
            //***********************************************************
            cbxUser10.DataSource = db.readData("select * from Users", "");
            cbxUser10.DisplayMember = "User_Name";
            cbxUser10.ValueMember = "User_Id";
            //***********************************************************
            cbxUser11.DataSource = db.readData("select * from Users", "");
            cbxUser11.DisplayMember = "User_Name";
            cbxUser11.ValueMember = "User_Id";
            //***********************************************************
        }
        private void Frm_Permission_Load(object sender, EventArgs e)
        {
            try
            {
                FillStock();
                AutoNumber();
            }
            catch (Exception ex) { }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text == "" || txtUserName.Text == "")
            {
                MessageBox.Show("من فضلك اكمل البيانات", "تنبيه");
                return;
            }


            db.exceuteData("insert into Users Values (" + txtId.Text + ",N'" + txtUserName.Text + "',N'" + txtPassword.Text + "',N'" + cbxType.Text + "'," + cbxStock.SelectedValue + "," + NudPrice.Value + ")", "تم ادخال البيانات بنجاح");
            db.exceuteData("insert into User_Setting values(" + txtId.Text + ",0,0,0,0,0,0,0,0,0,0,0,0)", "");
            db.exceuteData("insert into User_Customer values(" + txtId.Text + ",0,0,0)", "");
            db.exceuteData("insert into User_Supplier values(" + txtId.Text + ",0,0,0)", "");
            db.exceuteData("insert into User_Buy values(" + txtId.Text + ",0,0)", "");
            db.exceuteData("insert into User_Sale values(" + txtId.Text + ",0,0,0)", "");
            db.exceuteData("insert into User_Return values(" + txtId.Text + ",0,0)", "");
            db.exceuteData("insert into User_StockBank values(" + txtId.Text + ",0,0,0,0,0,0,0,0,0)", "");
            db.exceuteData("insert into User_Deserved values(" + txtId.Text + ",0,0,0,0,0,0,0)", "");
            db.exceuteData("insert into User_Employee values(" + txtId.Text + ",0,0,0,0,0,0,0)", "");
            db.exceuteData("insert into User_Report values(" + txtId.Text + ",0,0,0,0,0,0)", "");
            db.exceuteData("insert into User_BackUp values(" + txtId.Text + ",0,0)", "");
            AutoNumber();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            AutoNumber();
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
                tbl = db.readData("select count (User_Id) from Users", "");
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
            tbl = db.readData("select count (User_Id) from Users", "");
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
            tbl = db.readData("select count (User_Id) from Users", "");
            row = Convert.ToInt32(tbl.Rows[0][0]) - 1;
            show();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text == "" || txtUserName.Text == "")
            {
                MessageBox.Show("من فضلك اكمل البيانات", "تنبيه");
                return;
            }


            db.exceuteData("update  Users set User_Name= N'" + txtUserName.Text + "',User_Password=N'" + txtPassword.Text + "',Type= N'" + cbxType.Text + "',Stock_Id=" + cbxStock.SelectedValue + ",Rb7h=" + NudPrice.Value + "where User_Id=" + txtId.Text + "", "تم تعديل البيانات بنجاح");
            AutoNumber();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متأكد من رغبتك في مسح البيانات ؟", "تحذير", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                db.readData("Delete from Users where User_Id=" + txtId.Text + "", "تم مسح البيانات بنجاح");
                DataTable tblUser = new DataTable();
                tblUser = db.readData("select * from Users", "");
                if (tblUser.Rows.Count <= 0)
                {
                    string type = "مدير";
                    db.exceuteData("insert into Users values (1,N'"+Properties.Settings.Default.USARNAME+"',N'"+Properties.Settings.Default.USARNAME+"',N'" + type + "',1,0)", "");
                }
                AutoNumber();
            }

        }



        private void btnHidePassword_Click(object sender, EventArgs e)
        {

            if (txtPassword.Text != "" && txtPassword.PasswordChar == '\0')
            {
                btnShowPassword.BringToFront();
                txtPassword.PasswordChar = '*';
            }

        }


        private void btnShowPassword_Click_1(object sender, EventArgs e)
        {

            if (txtPassword.Text != "" && txtPassword.PasswordChar == '*')
            {
                btnHidePassword.BringToFront();
                txtPassword.PasswordChar = '\0';
            }

        }
        DataTable tblSearch = new DataTable();
        private void cbxUser1_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                tblSearch.Clear();
                tblSearch = db.readData("select * from User_Setting where User_Id=" + cbxUser1.SelectedValue + "", "");
                if (tblSearch.Rows.Count >= 1)
                {
                    if (Convert.ToInt32(tblSearch.Rows[0][1]) == 1)
                    {
                        checkUnit.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][1]) == 0)
                    {
                        checkUnit.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][2]) == 1)
                    {
                        checkPermission.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][2]) == 0)
                    {
                        checkPermission.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][3]) == 1)
                    {
                        checkViewItems.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][3]) == 0)
                    {
                        checkViewItems.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][4]) == 1)
                    {
                        checkSetting.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][4]) == 0)
                    {
                        checkSetting.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][5]) == 1)
                    {
                        checkAddItem.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][5]) == 0)
                    {
                        checkAddItem.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][6]) == 1)
                    {
                        checkItemsGroup.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][6]) == 0)
                    {
                        checkItemsGroup.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][7]) == 1)
                    {
                        checkAddStore.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][7]) == 0)
                    {
                        checkAddStore.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][8]) == 1)
                    {
                        checkStoreGard.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][8]) == 0)
                    {
                        checkStoreGard.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][9]) == 1)
                    {
                        checkStoreTransfire.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][9]) == 0)
                    {
                        checkStoreTransfire.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][10]) == 1)
                    {
                        checkStoreOut.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][10]) == 0)
                    {
                        checkStoreOut.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][11]) == 1)
                    {
                        checkStoreTransfireReport.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][11]) == 0)
                    {
                        checkStoreTransfireReport.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][12]) == 1)
                    {
                        checkStoreOutReport.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][12]) == 0)
                    {
                        checkStoreOutReport.Checked = false;
                    }
                }
            }
            catch (Exception ex) { }
        }

        private void btnSave1_Click(object sender, EventArgs e)
        {
            try
            {
                int Unit = 0, User_Permisson = 0, Item_View = 0, Setting = 0, Item_Add = 0, Item_Group = 0, Store_Add = 0 , Store_Gard = 0 , Store_Transfire = 0 , Store_Out = 0 , Store_TransfireReport = 0 , Store_OutReport = 0;

                if (checkUnit.Checked == true)
                    Unit = 1;
                else
                    Unit = 0;
                //=============================
                if (checkPermission.Checked == true)
                    User_Permisson = 1;
                else
                    User_Permisson = 0;
                //=============================
                if (checkViewItems.Checked == true)
                    Item_View = 1;
                else
                    Item_View = 0;
                //=============================
                if (checkSetting.Checked == true)
                    Setting = 1;
                else
                    Setting = 0;
                //=============================
                if (checkAddItem.Checked == true)
                    Item_Add = 1;
                else
                    Item_Add = 0;
                //=============================
                if (checkItemsGroup.Checked == true)
                    Item_Group = 1;
                else
                    Item_Group = 0;
                //=============================
                if (checkAddStore.Checked == true)
                    Store_Add = 1;
                else
                    Store_Add = 0;
                //=============================
                //=============================
                if (checkStoreGard.Checked == true)
                    Store_Gard = 1;
                else
                    Store_Gard = 0;
                //=============================
                //=============================
                if (checkStoreTransfire.Checked == true)
                    Store_Transfire = 1;
                else
                    Store_Transfire = 0;
                //=============================
                //=============================
                if (checkStoreOut.Checked == true)
                    Store_Out = 1;
                else
                    Store_Out = 0;
                //=============================
                //=============================
                if (checkStoreTransfireReport.Checked == true)
                    Store_TransfireReport = 1;
                else
                    Store_TransfireReport = 0;
                //=============================
                //=============================
                if (checkStoreOutReport.Checked == true)
                    Store_OutReport = 1;
                else
                    Store_OutReport = 0;
                //=============================
                db.exceuteData("update User_Setting set Unit=" + Unit + ",User_Permisson=" + User_Permisson + ",Item_View=" + Item_View + ",Setting=" + Setting + ",Item_Add=" + Item_Add + ",Item_Group=" + Item_Group + ",Store_Add=" + Store_Add + ",Store_Gard="+Store_Gard+ ",Store_Transfire="+Store_Transfire+ ",Store_Out="+Store_Out+ ",Store_TransfireReport="+Store_TransfireReport+ ",Store_OutReport="+Store_OutReport+" where User_Id=" + cbxUser1.SelectedValue + "", "تم الحفظ بنجاح");
                cbxUser1.SelectedIndex = 0;
            }
            catch (Exception ex) { }
        }
      
        private void cbxUser2_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                tblSearch.Clear();
                tblSearch = db.readData("select * from User_Customer where User_Id=" + cbxUser2.SelectedValue + "", "");
                if (tblSearch.Rows.Count >= 1)
                {
                    if (Convert.ToInt32(tblSearch.Rows[0][1]) == 1)
                    {
                        checkCustomer.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][1]) == 0)
                    {
                        checkCustomer.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][2]) == 1)
                    {
                        checkCustomerMoney.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][2]) == 0)
                    {
                        checkCustomerMoney.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][3]) == 1)
                    {
                        checkCustomerReport.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][3]) == 0)
                    {
                        checkCustomerReport.Checked = false;
                    }
                    //========================================================================================

                }
            }
            catch (Exception ex) { }
        }

        private void btnSave2_Click(object sender, EventArgs e)
        {
            try
            {
                int Customer = 0, CustomerMoney = 0, CustomerReport = 0;

                if (checkCustomer.Checked == true)
                    Customer = 1;
                else
                    Customer = 0;
                //=============================
                if (checkCustomerMoney.Checked == true)
                    CustomerMoney = 1;
                else
                    CustomerMoney = 0;
                //=============================
                if (checkCustomerReport.Checked == true)
                    CustomerReport = 1;
                else
                    CustomerReport = 0;
                //=============================
                db.exceuteData("update User_Customer set Customer=" + Customer + ",CustomerMoney=" + CustomerMoney + ",CustomerReport=" + CustomerReport + "where User_Id=" + cbxUser2.SelectedValue + "", "تم الحفظ بنجاح");
                cbxUser2.SelectedIndex = 0;
            }
            catch (Exception ex) { }
        }

        private void cbxUser3_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                tblSearch.Clear();
                tblSearch = db.readData("select * from User_Supplier where User_Id=" + cbxUser3.SelectedValue + "", "");
                if (tblSearch.Rows.Count >= 1)
                {
                    if (Convert.ToInt32(tblSearch.Rows[0][1]) == 1)
                    {
                        checkSupplier.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][1]) == 0)
                    {
                        checkSupplier.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][2]) == 1)
                    {
                        checkSupplierMoney.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][2]) == 0)
                    {
                        checkSupplierMoney.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][3]) == 1)
                    {
                        checkSupplierReport.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][3]) == 0)
                    {
                        checkSupplierReport.Checked = false;
                    }
                    //========================================================================================

                }
            }
            catch (Exception ex) { }
        }

        private void btnSave3_Click(object sender, EventArgs e)
        {
            try
            {
                int Supp_Data = 0, Supp_Money = 0, Supp_Report = 0;

                if (checkSupplier.Checked == true)
                    Supp_Data = 1;
                else
                    Supp_Data = 0;
                //=============================
                if (checkSupplierMoney.Checked == true)
                    Supp_Money = 1;
                else
                    Supp_Money = 0;
                //=============================
                if (checkSupplierReport.Checked == true)
                    Supp_Report = 1;
                else
                    Supp_Report = 0;
                //=============================
                db.exceuteData("update User_Supplier set Supp_Data=" + Supp_Data + ",Supp_Money=" + Supp_Money + ",Supp_Report=" + Supp_Report + "where User_Id=" + cbxUser3.SelectedValue + "", "تم الحفظ بنجاح");
                cbxUser3.SelectedIndex = 0;
            }
            catch (Exception ex) { }
        }

        private void cbxUser4_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                tblSearch.Clear();
                tblSearch = db.readData("select * from User_Buy where User_Id=" + cbxUser4.SelectedValue + "", "");
                if (tblSearch.Rows.Count >= 1)
                {
                    if (Convert.ToInt32(tblSearch.Rows[0][1]) == 1)
                    {
                        checkBuy.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][1]) == 0)
                    {
                        checkBuy.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][2]) == 1)
                    {
                        checkBuyReport.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][2]) == 0)
                    {
                        checkBuyReport.Checked = false;
                    }
                    //========================================================================================
                    

                }
            }
            catch (Exception ex) { }
        }

        private void btnSave4_Click(object sender, EventArgs e)
        {
            try
            {
                int Buy = 0, Buy_Report = 0;

                if (checkBuy.Checked == true)
                    Buy = 1;
                else
                    Buy = 0;
                //=============================
                if (checkBuyReport.Checked == true)
                    Buy_Report = 1;
                else
                    Buy_Report = 0;
                //=============================
                
                db.exceuteData("update User_Buy set Buy=" + Buy + ",BuyReport=" + Buy_Report + "where User_Id=" + cbxUser4.SelectedValue + "", "تم الحفظ بنجاح");
                cbxUser4.SelectedIndex = 0;
            }
            catch (Exception ex) { }
        }

        private void cbxUser5_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                tblSearch.Clear();
                tblSearch = db.readData("select * from User_Sale where User_Id=" + cbxUser5.SelectedValue + "", "");
                if (tblSearch.Rows.Count >= 1)
                {
                    if (Convert.ToInt32(tblSearch.Rows[0][1]) == 1)
                    {
                        checkSale.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][1]) == 0)
                    {
                        checkSale.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][2]) == 1)
                    {
                        checkSaleReport.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][2]) == 0)
                    {
                        checkSaleReport.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][3]) == 1)
                    {
                        checkSaleRb7h.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][3]) == 0)
                    {
                        checkSaleRb7h.Checked = false;
                    }
                    //========================================================================================

                }
            }
            catch (Exception ex) { }
        }

        private void btnSave5_Click(object sender, EventArgs e)
        {
            try
            {
                int Sale = 0, SaleReport = 0, SaleRb7h = 0;

                if (checkSale.Checked == true)
                    Sale = 1;
                else
                    Sale = 0;
                //=============================
                if (checkSaleReport.Checked == true)
                    SaleReport = 1;
                else
                    SaleReport = 0;
                //=============================
                if (checkSaleRb7h.Checked == true)
                    SaleRb7h = 1;
                else
                    SaleRb7h = 0;
                //=============================
                db.exceuteData("update User_Sale set Sale=" + Sale + ",Sale_Report=" + SaleReport + ",Sale_Rb7h=" + SaleRb7h + "where User_Id=" + cbxUser5.SelectedValue + "", "تم الحفظ بنجاح");
                cbxUser5.SelectedIndex = 0;
            }
            catch (Exception ex) { }
        }

        private void cbxUser6_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                tblSearch.Clear();
                tblSearch = db.readData("select * from User_Return where User_Id=" + cbxUser6.SelectedValue + "", "");
                if (tblSearch.Rows.Count >= 1)
                {
                    if (Convert.ToInt32(tblSearch.Rows[0][1]) == 1)
                    {
                        checkReturn.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][1]) == 0)
                    {
                        checkReturn.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][2]) == 1)
                    {
                        checkReturnReport.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][2]) == 0)
                    {
                        checkReturnReport.Checked = false;
                    }
                    //========================================================================================


                }
            }
            catch (Exception ex) { }
        }

        private void btnSave6_Click(object sender, EventArgs e)
        {
            try
            {
                int Return_ = 0, ReturnReport = 0;

                if (checkReturn.Checked == true)
                    Return_ = 1;
                else
                    Return_ = 0;
                //=============================
                if (checkReturnReport.Checked == true)
                    ReturnReport = 1;
                else
                    ReturnReport = 0;
                //=============================

                db.exceuteData("update User_Return set Return_=" + Return_ + ",ReturnReport=" + ReturnReport + "where User_Id=" + cbxUser6.SelectedValue + "", "تم الحفظ بنجاح");
                cbxUser6.SelectedIndex = 0;
            }
            catch (Exception ex) { }
        }

        private void cbxUser8_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                tblSearch.Clear();
                tblSearch = db.readData("select * from User_StockBank where User_Id=" + cbxUser8.SelectedValue + "", "");
                if (tblSearch.Rows.Count >= 1)
                {
                    if (Convert.ToInt32(tblSearch.Rows[0][1]) == 1)
                    {
                        checkAddStock.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][1]) == 0)
                    {
                        checkAddStock.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][2]) == 1)
                    {
                        checkStockInsert.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][2]) == 0)
                    {
                        checkStockInsert.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][3]) == 1)
                    {
                        checkBankInsert.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][3]) == 0)
                    {
                        checkBankInsert.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][4]) == 1)
                    {
                        checkStockPull.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][4]) == 0)
                    {
                        checkStockPull.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][5]) == 1)
                    {
                        checkBankPull.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][5]) == 0)
                    {
                        checkBankPull.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][6]) == 1)
                    {
                        checkTransfireMoney.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][6]) == 0)
                    {
                        checkTransfireMoney.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][7]) == 1)
                    {
                        checkTransfireStockBank.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][7]) == 0)
                    {
                        checkTransfireStockBank.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][8]) == 1)
                    {
                        checkCurrentMoney.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][8]) == 0)
                    {
                        checkCurrentMoney.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][9]) == 1)
                    {
                        checkStockBankReport.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][9]) == 0)
                    {
                        checkStockBankReport.Checked = false;
                    }
                    //========================================================================================



                }
            }
            catch (Exception ex) { }
        }

        private void btnSave8_Click(object sender, EventArgs e)
        {
            try
            {
                int Add_Stock = 0, Stock_Insert = 0, Bank_Insert = 0, Stock_Pull = 0, Bank_Pull = 0, Transfire_Money = 0, Transfire_BankStock = 0, Current_Money = 0, StockBank_Report = 0;

                if (checkAddStock.Checked == true)
                    Add_Stock = 1;
                else
                    Add_Stock = 0;
                //=============================
                if (checkStockInsert.Checked == true)
                    Stock_Insert = 1;
                else
                    Stock_Insert = 0;
                //=============================
                if (checkBankInsert.Checked == true)
                    Bank_Insert = 1;
                else
                    Bank_Insert = 0;
                //=============================
                if (checkStockPull.Checked == true)
                    Stock_Pull = 1;
                else
                    Stock_Pull = 0;
                //=============================
                if (checkBankPull.Checked == true)
                    Bank_Pull = 1;
                else
                    Bank_Pull = 0;
                //=============================
                if (checkTransfireMoney.Checked == true)
                    Transfire_Money = 1;
                else
                    Transfire_Money = 0;
                //=============================
                if (checkTransfireStockBank.Checked == true)
                    Transfire_BankStock = 1;
                else
                    Transfire_BankStock = 0;
                //=============================
                if (checkCurrentMoney.Checked == true)
                    Current_Money = 1;
                else
                    Current_Money = 0;
                //=============================
                if (checkStockBankReport.Checked == true)
                    StockBank_Report = 1;
                else
                    StockBank_Report = 0;
                //=============================

                db.exceuteData("update User_StockBank set Add_Stock=" + Add_Stock + ",Stock_Insert=" + Stock_Insert + ",Bank_Insert=" + Bank_Insert + ",Stock_Pull=" + Stock_Pull + ",Bank_Pull=" + Bank_Pull + ",Transfire_Money=" + Transfire_Money + ",Transfire_BankStock=" + Transfire_BankStock + ",Current_Money=" + Current_Money + ",StockBank_Report=" + StockBank_Report + " where User_Id=" + cbxUser8.SelectedValue + "", "تم الحفظ بنجاح");
                cbxUser8.SelectedIndex = 0;
            }
            catch (Exception ex) { }
        }

        private void cbxUser7_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                tblSearch.Clear();
                tblSearch = db.readData("select * from User_Deserved where User_Id=" + cbxUser7.SelectedValue + "", "");
                if (tblSearch.Rows.Count >= 1)
                {
                    if (Convert.ToInt32(tblSearch.Rows[0][1]) == 1)
                    {
                        checkDesType.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][1]) == 0)
                    {
                        checkDesType.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][2]) == 1)
                    {
                        checkDesAdmin.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][2]) == 0)
                    {
                        checkDesAdmin.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][3]) == 1)
                    {
                        checkDesReport.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][3]) == 0)
                    {
                        checkDesReport.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][4]) == 1)
                    {
                        checkSandKabd.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][4]) == 0)
                    {
                        checkSandKabd.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][5]) == 1)
                    {
                        checkSandSarf.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][5]) == 0)
                    {
                        checkSandSarf.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][6]) == 1)
                    {
                        checkSandKabdSarfReport.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][6]) == 0)
                    {
                        checkSandKabdSarfReport.Checked = false;
                    }
                    //======================================================================================== 
                    if (Convert.ToInt32(tblSearch.Rows[0][7]) == 1)
                    {
                        checkTaxesReport.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][7]) == 0)
                    {
                        checkTaxesReport.Checked = false;
                    }
                    //======================================================================================== 

                }
            }
            catch (Exception ex) { }
        }

        private void btnSave7_Click(object sender, EventArgs e)
        {
            try
            {
                int Des_Type = 0, Des_Admin = 0, Des_Report = 0, Sand_Kabd = 0, Sand_Sarf = 0, Sand_KabdSarfReport = 0 , Taxes_Report = 0;

                if (checkDesType.Checked == true)
                    Des_Type = 1;
                else
                    Des_Type = 0;
                //=============================
                if (checkDesAdmin.Checked == true)
                    Des_Admin = 1;
                else
                    Des_Admin = 0;
                //=============================
                if (checkDesReport.Checked == true)
                    Des_Report = 1;
                else
                    Des_Report = 0;
                //=============================
                if (checkSandKabd.Checked == true)
                    Sand_Kabd = 1;
                else
                    Sand_Kabd = 0;
                //=============================
                if (checkSandSarf.Checked == true)
                    Sand_Sarf = 1;
                else
                    Sand_Sarf = 0;
                //=============================
                if (checkSandKabdSarfReport.Checked == true)
                    Sand_KabdSarfReport = 1;
                else
                    Sand_KabdSarfReport = 0;
                //=============================
                if (checkTaxesReport.Checked == true)
                    Taxes_Report = 1;
                else
                    Taxes_Report = 0;
                //=============================


                db.exceuteData("update User_Deserved set Des_Type=" + Des_Type + ",Des_Admin=" + Des_Admin + ",Des_Report=" + Des_Report + ",Sand_Kabd=" + Sand_Kabd + ",Sand_Sarf=" + Sand_Sarf + ",Sand_KabdSarfReport=" + Sand_KabdSarfReport + " , TaxesReport="+Taxes_Report+" where User_Id=" + cbxUser7.SelectedValue + "", "تم الحفظ بنجاح");
                cbxUser7.SelectedIndex = 0;
            }
            catch (Exception ex) { }
        }

        private void cbxUser9_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                tblSearch.Clear();
                tblSearch = db.readData("select * from User_Employee where User_Id=" + cbxUser9.SelectedValue + "", "");
                if (tblSearch.Rows.Count >= 1)
                {
                    if (Convert.ToInt32(tblSearch.Rows[0][1]) == 1)
                    {
                        checkNewEmp.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][1]) == 0)
                    {
                        checkNewEmp.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][2]) == 1)
                    {
                        checkEmpBorrowItems.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][2]) == 0)
                    {
                        checkEmpBorrowItems.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][3]) == 1)
                    {
                        checkEmpSalary.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][3]) == 0)
                    {
                        checkEmpSalary.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][4]) == 1)
                    {
                        checkEmpBorrowMoney.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][4]) == 0)
                    {
                        checkEmpBorrowMoney.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][5]) == 1)
                    {
                        checkBorrowItemsReport.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][5]) == 0)
                    {
                        checkBorrowItemsReport.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][6]) == 1)
                    {
                        checkSalaryReport.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][6]) == 0)
                    {
                        checkSalaryReport.Checked = false;
                    }
                    //======================================================================================== 
                    if (Convert.ToInt32(tblSearch.Rows[0][7]) == 1)
                    {
                        checkBorrowMoneyReport.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][7]) == 0)
                    {
                        checkBorrowMoneyReport.Checked = false;
                    }
                    //======================================================================================== 

                }
            }
            catch (Exception ex) { }
        }

        private void btnSave9_Click(object sender, EventArgs e)
        {
            try
            {
                int New_Emp = 0, Emp_BorrowItems = 0, Emp_Salary = 0, Emp_BorrowMoney = 0, Borrow_ItemsReport = 0, Salary_Report = 0, Borrow_MoneyReport=0;

                if (checkNewEmp.Checked == true)
                    New_Emp = 1;
                else
                    New_Emp = 0;
                //=============================
                if (checkEmpBorrowItems.Checked == true)
                    Emp_BorrowItems = 1;
                else
                    Emp_BorrowItems = 0;
                //=============================
                if (checkEmpSalary.Checked == true)
                    Emp_Salary = 1;
                else
                    Emp_Salary = 0;
                //=============================
                if (checkEmpBorrowMoney.Checked == true)
                    Emp_BorrowMoney = 1;
                else
                    Emp_BorrowMoney = 0;
                //=============================
                if (checkBorrowItemsReport.Checked == true)
                    Borrow_ItemsReport = 1;
                else
                    Borrow_ItemsReport = 0;
                //=============================
                if (checkSalaryReport.Checked == true)
                    Salary_Report = 1;
                else
                    Salary_Report = 0;
                //=============================
                if (checkBorrowMoneyReport.Checked == true)
                    Borrow_MoneyReport = 1;
                else
                    Borrow_MoneyReport = 0;
                //=============================


                db.exceuteData("update User_Employee set New_Emp=" + New_Emp + ",Emp_BorrowItems=" + Emp_BorrowItems + ",Emp_Salary=" + Emp_Salary + ",Emp_BorrowMoney=" + Emp_BorrowMoney + ",Borrow_ItemsReport=" + Borrow_ItemsReport + ",Salary_Report=" + Salary_Report + ",Borrow_MoneyReport="+ Borrow_MoneyReport + " where User_Id=" + cbxUser9.SelectedValue + "", "تم الحفظ بنجاح");
                cbxUser9.SelectedIndex = 0;
            }
            catch (Exception ex) { }
        }

        private void cbxUser10_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                tblSearch.Clear();
                tblSearch = db.readData("select * from User_Report where User_Id=" + cbxUser10.SelectedValue + "", "");
                if (tblSearch.Rows.Count >= 1)
                {
                    if (Convert.ToInt32(tblSearch.Rows[0][1]) == 1)
                    {
                        checkCustomer_Report.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][1]) == 0)
                    {
                        checkCustomer_Report.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][2]) == 1)
                    {
                        checkSupplier_Report.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][2]) == 0)
                    {
                        checkSupplier_Report.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][3]) == 1)
                    {
                        checkBuy_Report.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][3]) == 0)
                    {
                        checkBuy_Report.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][4]) == 1)
                    {
                        checkSale_Report.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][4]) == 0)
                    {
                        checkSale_Report.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][5]) == 1)
                    {
                        checkReturn_Report.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][5]) == 0)
                    {
                        checkReturn_Report.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][6]) == 1)
                    {
                        checkDeserved_Report.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][6]) == 0)
                    {
                        checkDeserved_Report.Checked = false;
                    }
                    //======================================================================================== 
                    

                }
            }
            catch (Exception ex) { }
        }

        private void btnSave10_Click(object sender, EventArgs e)
        {
            try
            {
                int Customer_Report = 0, Supplier_Report = 0, Buy_Report = 0, Sale_Report = 0, Return_Report = 0, Deserved_Report = 0;

                if (checkCustomer_Report.Checked == true)
                    Customer_Report = 1;
                else
                    Customer_Report = 0;
                //=============================
                if (checkSupplier_Report.Checked == true)
                    Supplier_Report = 1;
                else
                    Supplier_Report = 0;
                //=============================
                if (checkBuy_Report.Checked == true)
                    Buy_Report = 1;
                else
                    Buy_Report = 0;
                //=============================
                if (checkSale_Report.Checked == true)
                    Sale_Report = 1;
                else
                    Sale_Report = 0;
                //=============================
                if (checkReturn_Report.Checked == true)
                    Return_Report = 1;
                else
                    Return_Report = 0;
                //=============================
                if (checkDeserved_Report.Checked == true)
                    Deserved_Report = 1;
                else
                    Deserved_Report = 0;
                //=============================

                db.exceuteData("update User_Report set Customer_Report=" + Customer_Report + ",Supplier_Report=" + Supplier_Report + ",Buy_Report=" + Buy_Report + ",Sale_Report=" + Sale_Report + ",Return_Report=" + Return_Report + ",Deserved_Report=" + Deserved_Report + " where User_Id=" + cbxUser10.SelectedValue + "", "تم الحفظ بنجاح");
                cbxUser10.SelectedIndex = 0;
            }
            catch (Exception ex) { }
        }

        private void cbxUser11_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                tblSearch.Clear();
                tblSearch = db.readData("select * from User_BackUp where User_Id=" + cbxUser11.SelectedValue + "", "");
                if (tblSearch.Rows.Count >= 1)
                {
                    if (Convert.ToInt32(tblSearch.Rows[0][1]) == 1)
                    {
                        checkTakeBackUp.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][1]) == 0)
                    {
                        checkTakeBackUp.Checked = false;
                    }
                    //========================================================================================
                    if (Convert.ToInt32(tblSearch.Rows[0][2]) == 1)
                    {
                        checkReturnBackUp.Checked = true;
                    }
                    else if (Convert.ToInt32(tblSearch.Rows[0][2]) == 0)
                    {
                        checkReturnBackUp.Checked = false;
                    }
                    //========================================================================================
                   
                }
            }
            catch (Exception ex) { }
        }

        private void btnSave11_Click(object sender, EventArgs e)
        {
            try
            {
                int TakeBackUp = 0, ReturnBackUp = 0;

                if (checkTakeBackUp.Checked == true)
                    TakeBackUp = 1;
                else
                    TakeBackUp = 0;
                //=============================
                if (checkReturnBackUp.Checked == true)
                    ReturnBackUp = 1;
                else
                    ReturnBackUp = 0;
                //=============================
 
                db.exceuteData("update User_BackUp set TakeBackUp=" + TakeBackUp + ",ReturnBackUp="+ ReturnBackUp + " where User_Id=" + cbxUser11.SelectedValue + "", "تم الحفظ بنجاح");
                cbxUser11.SelectedIndex = 0;
            }
            catch (Exception ex) { }
        }

        
    }
}