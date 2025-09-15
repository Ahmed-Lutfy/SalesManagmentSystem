using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;
using DevExpress.XtraEditors.Repository;

namespace Sales_Managment
{
    class Database
    {
        // Connection To Database
        SqlConnection conn = new SqlConnection("Data Source=AHMED-LUTFY\\SQLEXPRESS;Initial Catalog=Sales_System;Integrated Security=True");
        SqlCommand cmd = new SqlCommand();


        // Function To Select Data 
        public DataTable readData(string stmt,string message)
        {
            DataTable tbl = new DataTable();
            try
            {
                cmd.Connection = conn;
                cmd.CommandText = stmt;
                conn.Open();
                //Load Data From Database To tbl
                tbl.Load(cmd.ExecuteReader());
                if (message != "")
                {
                    MessageBox.Show(message, "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return tbl;
        }

        // Function To Insert / Update / Delete Data
        public bool exceuteData(string stmt ,string message)
        {
            try
            {
                cmd.Connection = conn;
                cmd.CommandText = stmt;
                conn.Open();
                // Insert / Update / Delete 
                cmd.ExecuteNonQuery();
                conn.Close();
                if (message != "")
                {
                    MessageBox.Show(message, "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
            finally
            {
                conn.Close();
            }

        }
    }
}