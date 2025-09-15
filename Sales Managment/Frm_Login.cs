using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sales_Managment
{
    public partial class Frm_Login : DevExpress.XtraEditors.XtraForm
    {
        Thread t;
        public Frm_Login()
        {
            InitializeComponent();
            //try
            //{
            //    t = new Thread(new ThreadStart(startSplash));
            //    t.Start();
            //    Thread.Sleep(5000);
            //    t.Abort();
            //}
            //catch (Exception ex) { }

        }

        //private void startSplash()
        //{
        //    try
        //    {
        //        Application.Run(new Splash());
        //    }
        //    catch (Exception ex) { }
        //}
        Database db = new Database();
        DataTable tbl = new DataTable();
        private void Frm_Login_Load(object sender, EventArgs e)
        {
            txtUserName.Clear();
            txtUserName.Focus();
            txtPassword.Clear();
        }

        private void txtUserName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                txtPassword.Focus();
            }
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                btnLogin_Click(null, null);
            }
        }



        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
        // To make program trial version
        private bool Trial()
        {
            int num = Properties.Settings.Default.Trial;
            int thisnum = num + 1;
            Properties.Settings.Default.Trial = thisnum;
            Properties.Settings.Default.Save();
            if (thisnum >= 50)
            {
                MessageBox.Show("هذه نسخه تجريبيه تم انتهائها لتفعيل النسخة الرجاء التواصل مع الدعم الفني جوال رقم / 966501226922", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            else
            {
                int baky = 50 - thisnum;
                MessageBox.Show(" هذه نسخة تجريبية ومتبقي لك عدد" + " " + baky + " " + "مرة / مرات لفتح البرنامج", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            return true;
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (Properties.Settings.Default.Product_Key == "NO")
            {
                Frm_Serial frm = new Frm_Serial();
                frm.ShowDialog();
            }
            else
            {
                tbl.Clear();
                if (rbtnManager.Checked == true)
                    tbl = db.readData("select * from Users where User_Name=N'" + txtUserName.Text + "' and User_Password=N'" + txtPassword.Text + "'and Type=N'مدير' ", "");
                else if (rbtnEmp.Checked == true)
                    tbl = db.readData("select * from Users where User_Name=N'" + txtUserName.Text + "' and User_Password=N'" + txtPassword.Text + "'and Type=N'مستخدم' ", "");


                if (tbl.Rows.Count <= 0)
                {
                    DataTable tblStock = new DataTable();
                    tblStock.Clear();
                    tblStock = db.readData("select * from Stock_Data", "");
                    if (tblStock.Rows.Count <= 0)
                    {
                        db.exceuteData("insert into Stock_Data values(1,N'الخزنة الرئيسية')", "");

                        string type = "مدير";
                        db.exceuteData("insert into Users values (1,N'" + Properties.Settings.Default.USARNAME + "',N'" + Properties.Settings.Default.USARNAME + "',N'" + type + "',1,0)", "");
                        db.exceuteData("insert into User_Setting values( 1,1,1,1,1,1,1,1,1,1,1,1,1)", "");
                        db.exceuteData("insert into User_Customer values(1,1,1,1)", "");
                        db.exceuteData("insert into User_Supplier values(1,1,1,1)", "");
                        db.exceuteData("insert into User_Buy values(1,1,1)", "");
                        db.exceuteData("insert into User_Sale values(1,1,1,1)", "");
                        db.exceuteData("insert into User_Return values(1,1,1)", "");
                        db.exceuteData("insert into User_StockBank values(1,1,1,1,1,1,1,1,1,1)", "");
                        db.exceuteData("insert into User_Deserved values(1,1,1,1,1,1,1,1)", "");
                        db.exceuteData("insert into User_Employee values(1,1,1,1,1,1,1,1)", "");
                        db.exceuteData("insert into User_Report values(1,1,1,1,1,1,1)", "");
                        db.exceuteData("insert into User_BackUp values(1,1,1)", "");
                    }
                    tbl.Clear();
                    if (rbtnManager.Checked == true)
                        tbl = db.readData("select * from Users where User_Name=N'" + txtUserName.Text + "' and User_Password=N'" + txtPassword.Text + "'and Type=N'مدير' ", "");
                    else if (rbtnEmp.Checked == true)
                        tbl = db.readData("select * from Users where User_Name=N'" + txtUserName.Text + "' and User_Password=N'" + txtPassword.Text + "'and Type=N'مستخدم' ", "");
                }
                if (tbl.Rows.Count >= 1)
                {
                    //bool check;
                    //check = Trial();
                    //if (check == false)
                    //{
                    //    return;
                    //}
                    Properties.Settings.Default.USARNAME = txtUserName.Text;
                    Properties.Settings.Default.Stock_Id = Convert.ToInt32(tbl.Rows[0][4]);
                    Properties.Settings.Default.Save();
                    this.Hide();
                    Form1 frm = new Form1();
                    frm.ShowDialog();
                }
                else
                {
                    MessageBox.Show("اسم المستخدم أو كلمة المرور خطأ", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }
    }
}