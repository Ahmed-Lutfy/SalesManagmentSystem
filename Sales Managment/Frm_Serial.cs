using DevExpress.XtraEditors;
using DevExpress.XtraPrinting.Native;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sales_Managment
{
    public partial class Frm_Serial : DevExpress.XtraEditors.XtraForm
    {
        public Frm_Serial()
        {
            InitializeComponent();
        }
        private string identifier(string wmiClass, string wmiProperty)
        //Return a hardware identifier
        {
            string result = "";
            System.Management.ManagementClass mc = new System.Management.ManagementClass(wmiClass);
            System.Management.ManagementObjectCollection moc = mc.GetInstances();
            foreach (System.Management.ManagementObject mo in moc)
            {
                //Only get the first one
                if (result == "")
                {
                    try
                    {
                        result = mo[wmiProperty].ToString();
                        break;
                    }
                    catch
                    {
                    }
                }
            }
            return result;
        }
        public string GetHardDiskSerialNo()
        {
            ManagementClass mangnmt = new ManagementClass("Win32_LogicalDisk");
            ManagementObjectCollection mcol = mangnmt.GetInstances();
            string result = "";
            foreach (ManagementObject strt in mcol)
            {
                result += Convert.ToString(strt["VolumeSerialNumber"]);
            }
            return result;
        }
        string x = "";
        private void Frm_Serial_Load(object sender, EventArgs e)
        {
            //string x = identifier("Win32_DiskDrive", "Signature");
            //label2.Text = x;
            //ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive");

            //string serial_number = "";

            //foreach (ManagementObject wmi_HD in searcher.Get())
            //{
            //    serial_number = wmi_HD["SerialNumber"].ToString();
            //}

            //label2.Text = serial_number;
            string signature = GetHardDiskSerialNo();
            label2.Text = signature;
            decimal numericKey1=Convert.ToDecimal( new string(signature.Where(Char.IsDigit).ToArray()));

            string cpuInfo = string.Empty;
            ManagementClass mc = new ManagementClass("win32_processor");
            ManagementObjectCollection moc = mc.GetInstances();

            foreach (ManagementObject mo in moc)
            {
                if (cpuInfo == "")
                {
                    //Get only the first CPU's ID
                    cpuInfo = mo.Properties["processorID"].Value.ToString();
                    break;
                }
            }
            label1.Text = cpuInfo;
            decimal numericKey2 =Convert.ToDecimal( new string(cpuInfo.Where(Char.IsDigit).ToArray()));
            decimal y =numericKey1 + numericKey2 + 1985 + 1992 + 2015 + 2019;
            x=y.ToString();
            txtSerial.Text = x;
            
        }

        private void btnactive_Click(object sender, EventArgs e)
        {
            if (txtSerial.Text == "")
            {
                MessageBox.Show("من فضلك ادخل كود التفعيل ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if(txtSerial.Text == x)
            {
                Properties.Settings.Default.Product_Key = "YES";
                Properties.Settings.Default.Save();
                MessageBox.Show("تم تفعيل البرنامج بنجاح ", "تعليمات", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
            }
            else
            {
                MessageBox.Show("كود التفعيل خطأ  ", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

        }
    }
}