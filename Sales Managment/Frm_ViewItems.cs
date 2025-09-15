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

namespace Sales_Managment.Properties
{
    public partial class Frm_ViewItems : DevExpress.XtraEditors.XtraForm
    {
        public Frm_ViewItems()
        {
            InitializeComponent();
        }
        Database db = new Database();
        DataTable tbl = new DataTable();
        private void FillGroup()
        {
            cbxGroup.DataSource = db.readData("select * from Products_Group", "");
            cbxGroup.DisplayMember = "Group_Name";
            cbxGroup.ValueMember = "Group_Id";

        }
        private void ShowAllItmes()
        {
            tbl.Clear();
            tbl = db.readData("SELECT [Pro_Id] as'رقم المنتج',[Pro_Name] as'اسم المنتج',[Main_UnitName] as'الوحدة الرئيسية',[Products].Qty as'الكمية الكلية',[Gomla_Price] as'سعر الجملة',[Sale_Price] as'سعر التجزئة',[Tax_Value] as'الضريبة',[Sale_PriceTax] as'السعر بعد الضريبة',[Sale_UnitName] as'وحدة البيع',[Buy_UnitName] as'وحدة الشراء',[Barcode] as'الباركود',[MinQty] as'الحد الأدنى',[MaxDiscount] as'أقصى خصم مسموح',[Is_Tax] as'هل المنتج خاضع للضريبة',Products_Group.Group_Name as'اسم المجموعة'FROM [dbo].[Products],Products_Group where Products_Group.Group_Id=Products.Group_Id", "");
            DgvSearch.DataSource = tbl;
            ShowTotal();
        }
        private void ShowTotal()
        {
            decimal totalQty = 0 , totalGomla=0 , totalPart=0 , totalAfterTax=0;
            for (int i = 0; i <= tbl.Rows.Count - 1; i++)
            {
                totalQty += Convert.ToDecimal(DgvSearch.Rows[i].Cells[3].Value);
                totalGomla += Convert.ToDecimal(DgvSearch.Rows[i].Cells[3].Value) * Convert.ToDecimal(DgvSearch.Rows[i].Cells[4].Value);
                totalPart += Convert.ToDecimal(DgvSearch.Rows[i].Cells[3].Value) * Convert.ToDecimal(DgvSearch.Rows[i].Cells[5].Value);
                totalAfterTax += Convert.ToDecimal(DgvSearch.Rows[i].Cells[3].Value) * Convert.ToDecimal(DgvSearch.Rows[i].Cells[7].Value);
            }
            txtTotalQty.Text = Math.Round(totalQty, 2).ToString();
            txtTotalGomla.Text= Math.Round(totalGomla, 2).ToString();
            txtTotalPart.Text= Math.Round(totalPart, 2).ToString();
            txtTotalAfterTax.Text= Math.Round(totalAfterTax, 2).ToString();
        }
        private void Frm_ViewItems_Load(object sender, EventArgs e)
        {
            FillGroup();
            ShowAllItmes();
           
        }

        private void btnSearchByGroup_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("SELECT [Pro_Id] as'رقم المنتج',[Pro_Name] as'اسم المنتج',[Main_UnitName] as'الوحدة الرئيسية',[Products].Qty as'الكمية الكلية',[Gomla_Price] as'سعر الجملة',[Sale_Price] as'سعر التجزئة',[Tax_Value] as'الضريبة',[Sale_PriceTax] as'السعر بعد الضريبة',[Sale_UnitName] as'وحدة البيع',[Buy_UnitName] as'وحدة الشراء',[Barcode] as'الباركود',[MinQty] as'الحد الأدنى',[MaxDiscount] as'أقصى خصم مسموح',[Is_Tax] as'هل المنتج خاضع للضريبة',Products_Group.Group_Name as'اسم المجموعة'FROM [dbo].[Products],Products_Group where Products_Group.Group_Id=Products.Group_Id and Products.Group_Id="+cbxGroup.SelectedValue+" ", "");
            DgvSearch.DataSource = tbl;
            ShowTotal();
        }

        private void btnSearchByBarcode_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("SELECT [Pro_Id] as'رقم المنتج',[Pro_Name] as'اسم المنتج',[Main_UnitName] as'الوحدة الرئيسية',[Products].Qty as'الكمية الكلية',[Gomla_Price] as'سعر الجملة',[Sale_Price] as'سعر التجزئة',[Tax_Value] as'الضريبة',[Sale_PriceTax] as'السعر بعد الضريبة',[Sale_UnitName] as'وحدة البيع',[Buy_UnitName] as'وحدة الشراء',[Barcode] as'الباركود',[MinQty] as'الحد الأدنى',[MaxDiscount] as'أقصى خصم مسموح',[Is_Tax] as'هل المنتج خاضع للضريبة',Products_Group.Group_Name as'اسم المجموعة'FROM [dbo].[Products],Products_Group where Products_Group.Group_Id=Products.Group_Id and Products.Barcode=N'" + txtBarcode.Text + "'", "");
            DgvSearch.DataSource = tbl;
            ShowTotal();
        }

        private void btnSearchByName_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("SELECT [Pro_Id] as'رقم المنتج',[Pro_Name] as'اسم المنتج',[Main_UnitName] as'الوحدة الرئيسية',[Products].Qty as'الكمية الكلية',[Gomla_Price] as'سعر الجملة',[Sale_Price] as'سعر التجزئة',[Tax_Value] as'الضريبة',[Sale_PriceTax] as'السعر بعد الضريبة',[Sale_UnitName] as'وحدة البيع',[Buy_UnitName] as'وحدة الشراء',[Barcode] as'الباركود',[MinQty] as'الحد الأدنى',[MaxDiscount] as'أقصى خصم مسموح',[Is_Tax] as'هل المنتج خاضع للضريبة',Products_Group.Group_Name as'اسم المجموعة'FROM [dbo].[Products],Products_Group where Products_Group.Group_Id=Products.Group_Id and Pro_Name like N'%" + txtName.Text + "%'", "");
            DgvSearch.DataSource = tbl;
            ShowTotal();
        }

        private void txtBarcode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == (char)Keys.Enter)
            {
                tbl.Clear();
                tbl = db.readData("SELECT [Pro_Id] as'رقم المنتج',[Pro_Name] as'اسم المنتج',[Main_UnitName] as'الوحدة الرئيسية',[Products].Qty as'الكمية الكلية',[Gomla_Price] as'سعر الجملة',[Sale_Price] as'سعر التجزئة',[Tax_Value] as'الضريبة',[Sale_PriceTax] as'السعر بعد الضريبة',[Sale_UnitName] as'وحدة البيع',[Buy_UnitName] as'وحدة الشراء',[Barcode] as'الباركود',[MinQty] as'الحد الأدنى',[MaxDiscount] as'أقصى خصم مسموح',[Is_Tax] as'هل المنتج خاضع للضريبة',Products_Group.Group_Name as'اسم المجموعة'FROM [dbo].[Products],Products_Group where Products_Group.Group_Id=Products.Group_Id and Products.Barcode=N'" + txtBarcode.Text + "'", "");
                DgvSearch.DataSource = tbl;
                ShowTotal();
            }
        }

        private void txtName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                tbl.Clear();
                tbl = db.readData("SELECT [Pro_Id] as'رقم المنتج',[Pro_Name] as'اسم المنتج',[Main_UnitName] as'الوحدة الرئيسية',[Products].Qty as'الكمية الكلية',[Gomla_Price] as'سعر الجملة',[Sale_Price] as'سعر التجزئة',[Tax_Value] as'الضريبة',[Sale_PriceTax] as'السعر بعد الضريبة',[Sale_UnitName] as'وحدة البيع',[Buy_UnitName] as'وحدة الشراء',[Barcode] as'الباركود',[MinQty] as'الحد الأدنى',[MaxDiscount] as'أقصى خصم مسموح',[Is_Tax] as'هل المنتج خاضع للضريبة',Products_Group.Group_Name as'اسم المجموعة'FROM [dbo].[Products],Products_Group where Products_Group.Group_Id=Products.Group_Id and Pro_Name like N'%" + txtName.Text + "%'", "");
                DgvSearch.DataSource = tbl;
                ShowTotal();
            }
        }
    }
}