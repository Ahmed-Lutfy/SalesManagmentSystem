namespace Sales_Managment
{
    partial class Frm_Setting
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Setting));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnSavePrinter = new DevExpress.XtraEditors.SimpleButton();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            this.cbxPrinter = new System.Windows.Forms.ComboBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btnSaveOrder = new DevExpress.XtraEditors.SimpleButton();
            this.txtPhone2 = new System.Windows.Forms.TextBox();
            this.labelControl7 = new DevExpress.XtraEditors.LabelControl();
            this.txtPhone1 = new System.Windows.Forms.TextBox();
            this.labelControl6 = new DevExpress.XtraEditors.LabelControl();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.txtName = new System.Windows.Forms.TextBox();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.btnDelete = new DevExpress.XtraEditors.SimpleButton();
            this.btnChoose = new DevExpress.XtraEditors.SimpleButton();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.pictureLogo = new System.Windows.Forms.PictureBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.btnSaveGenralSetting = new DevExpress.XtraEditors.SimpleButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbtn8cmBuy = new System.Windows.Forms.RadioButton();
            this.rbtnA4Buy = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rbtn8cmSales = new System.Windows.Forms.RadioButton();
            this.rbtnA4Sales = new System.Windows.Forms.RadioButton();
            this.checkBuyPrint = new System.Windows.Forms.CheckBox();
            this.checkSalePrint = new System.Windows.Forms.CheckBox();
            this.checkDiscount = new System.Windows.Forms.CheckBox();
            this.checkTaxes = new System.Windows.Forms.CheckBox();
            this.NudBuyNumber = new System.Windows.Forms.NumericUpDown();
            this.NudSaleNumber = new System.Windows.Forms.NumericUpDown();
            this.rbtnValue = new System.Windows.Forms.RadioButton();
            this.rbtnPresent = new System.Windows.Forms.RadioButton();
            this.labelControl10 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl9 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl8 = new DevExpress.XtraEditors.LabelControl();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureLogo)).BeginInit();
            this.tabPage3.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NudBuyNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NudSaleNumber)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.RightToLeftLayout = true;
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1040, 653);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.btnSavePrinter);
            this.tabPage1.Controls.Add(this.labelControl5);
            this.tabPage1.Controls.Add(this.cbxPrinter);
            this.tabPage1.Location = new System.Drawing.Point(4, 43);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1032, 606);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "اعدادات الطابعات";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnSavePrinter
            // 
            this.btnSavePrinter.Appearance.Font = new System.Drawing.Font("Droid Arabic Kufi", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSavePrinter.Appearance.Options.UseFont = true;
            this.btnSavePrinter.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnSavePrinter.ImageOptions.Image")));
            this.btnSavePrinter.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftTop;
            this.btnSavePrinter.Location = new System.Drawing.Point(377, 263);
            this.btnSavePrinter.Name = "btnSavePrinter";
            this.btnSavePrinter.Size = new System.Drawing.Size(299, 61);
            this.btnSavePrinter.TabIndex = 15;
            this.btnSavePrinter.Text = "حفظ بيانات الطابعة";
            this.btnSavePrinter.Click += new System.EventHandler(this.btnSavePrinter_Click);
            // 
            // labelControl5
            // 
            this.labelControl5.Appearance.Font = new System.Drawing.Font("Droid Arabic Kufi", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl5.Appearance.ForeColor = System.Drawing.Color.Red;
            this.labelControl5.Appearance.Options.UseFont = true;
            this.labelControl5.Appearance.Options.UseForeColor = true;
            this.labelControl5.Location = new System.Drawing.Point(377, 145);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(299, 38);
            this.labelControl5.TabIndex = 14;
            this.labelControl5.Text = "اختر الطابعة الرئيسية للبرنامج :";
            // 
            // cbxPrinter
            // 
            this.cbxPrinter.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbxPrinter.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbxPrinter.FormattingEnabled = true;
            this.cbxPrinter.Location = new System.Drawing.Point(287, 199);
            this.cbxPrinter.Name = "cbxPrinter";
            this.cbxPrinter.Size = new System.Drawing.Size(476, 42);
            this.cbxPrinter.TabIndex = 13;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.btnSaveOrder);
            this.tabPage2.Controls.Add(this.txtPhone2);
            this.tabPage2.Controls.Add(this.labelControl7);
            this.tabPage2.Controls.Add(this.txtPhone1);
            this.tabPage2.Controls.Add(this.labelControl6);
            this.tabPage2.Controls.Add(this.txtAddress);
            this.tabPage2.Controls.Add(this.txtDescription);
            this.tabPage2.Controls.Add(this.labelControl3);
            this.tabPage2.Controls.Add(this.labelControl4);
            this.tabPage2.Controls.Add(this.txtName);
            this.tabPage2.Controls.Add(this.labelControl2);
            this.tabPage2.Controls.Add(this.btnDelete);
            this.tabPage2.Controls.Add(this.btnChoose);
            this.tabPage2.Controls.Add(this.labelControl1);
            this.tabPage2.Controls.Add(this.pictureLogo);
            this.tabPage2.Location = new System.Drawing.Point(4, 43);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1032, 606);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "اعدادات الفاتورة";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnSaveOrder
            // 
            this.btnSaveOrder.Appearance.Font = new System.Drawing.Font("Droid Arabic Kufi", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveOrder.Appearance.Options.UseFont = true;
            this.btnSaveOrder.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnSaveOrder.ImageOptions.Image")));
            this.btnSaveOrder.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftTop;
            this.btnSaveOrder.Location = new System.Drawing.Point(23, 515);
            this.btnSaveOrder.Name = "btnSaveOrder";
            this.btnSaveOrder.Size = new System.Drawing.Size(299, 61);
            this.btnSaveOrder.TabIndex = 19;
            this.btnSaveOrder.Text = "حفظ اعدادات الفاتورة";
            this.btnSaveOrder.Click += new System.EventHandler(this.btnSaveOrder_Click);
            // 
            // txtPhone2
            // 
            this.txtPhone2.Font = new System.Drawing.Font("Droid Arabic Kufi", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPhone2.Location = new System.Drawing.Point(587, 535);
            this.txtPhone2.Name = "txtPhone2";
            this.txtPhone2.Size = new System.Drawing.Size(296, 42);
            this.txtPhone2.TabIndex = 18;
            this.txtPhone2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelControl7
            // 
            this.labelControl7.Appearance.Font = new System.Drawing.Font("Droid Arabic Kufi", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl7.Appearance.ForeColor = System.Drawing.Color.Red;
            this.labelControl7.Appearance.Options.UseFont = true;
            this.labelControl7.Appearance.Options.UseForeColor = true;
            this.labelControl7.Location = new System.Drawing.Point(889, 543);
            this.labelControl7.Name = "labelControl7";
            this.labelControl7.Size = new System.Drawing.Size(130, 34);
            this.labelControl7.TabIndex = 17;
            this.labelControl7.Text = "رقم التليفون 2 :";
            // 
            // txtPhone1
            // 
            this.txtPhone1.Font = new System.Drawing.Font("Droid Arabic Kufi", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPhone1.Location = new System.Drawing.Point(587, 469);
            this.txtPhone1.Name = "txtPhone1";
            this.txtPhone1.Size = new System.Drawing.Size(296, 42);
            this.txtPhone1.TabIndex = 18;
            this.txtPhone1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelControl6
            // 
            this.labelControl6.Appearance.Font = new System.Drawing.Font("Droid Arabic Kufi", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl6.Appearance.ForeColor = System.Drawing.Color.Red;
            this.labelControl6.Appearance.Options.UseFont = true;
            this.labelControl6.Appearance.Options.UseForeColor = true;
            this.labelControl6.Location = new System.Drawing.Point(889, 477);
            this.labelControl6.Name = "labelControl6";
            this.labelControl6.Size = new System.Drawing.Size(130, 34);
            this.labelControl6.TabIndex = 17;
            this.labelControl6.Text = "رقم التليفون 1 :";
            // 
            // txtAddress
            // 
            this.txtAddress.Font = new System.Drawing.Font("Droid Arabic Kufi", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddress.Location = new System.Drawing.Point(587, 394);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(296, 42);
            this.txtAddress.TabIndex = 18;
            this.txtAddress.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtDescription
            // 
            this.txtDescription.Font = new System.Drawing.Font("Droid Arabic Kufi", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescription.Location = new System.Drawing.Point(23, 329);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(371, 107);
            this.txtDescription.TabIndex = 18;
            this.txtDescription.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Droid Arabic Kufi", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.ForeColor = System.Drawing.Color.Red;
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Appearance.Options.UseForeColor = true;
            this.labelControl3.Location = new System.Drawing.Point(889, 402);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(67, 34);
            this.labelControl3.TabIndex = 17;
            this.labelControl3.Text = "العنوان :";
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Droid Arabic Kufi", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl4.Appearance.ForeColor = System.Drawing.Color.Red;
            this.labelControl4.Appearance.Options.UseFont = true;
            this.labelControl4.Appearance.Options.UseForeColor = true;
            this.labelControl4.Location = new System.Drawing.Point(400, 329);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(168, 34);
            this.labelControl4.TabIndex = 17;
            this.labelControl4.Text = "جملة اسفل الفاتورة :";
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Droid Arabic Kufi", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.Location = new System.Drawing.Point(584, 321);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(296, 42);
            this.txtName.TabIndex = 18;
            this.txtName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Droid Arabic Kufi", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl2.Appearance.ForeColor = System.Drawing.Color.Red;
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Appearance.Options.UseForeColor = true;
            this.labelControl2.Location = new System.Drawing.Point(889, 329);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(113, 34);
            this.labelControl2.TabIndex = 17;
            this.labelControl2.Text = "اسم المنشأة :";
            // 
            // btnDelete
            // 
            this.btnDelete.Appearance.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnDelete.Appearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btnDelete.Appearance.Font = new System.Drawing.Font("Droid Arabic Kufi", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Appearance.Options.UseBackColor = true;
            this.btnDelete.Appearance.Options.UseBorderColor = true;
            this.btnDelete.Appearance.Options.UseFont = true;
            this.btnDelete.Location = new System.Drawing.Point(346, 235);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(115, 40);
            this.btnDelete.TabIndex = 16;
            this.btnDelete.Text = "مسح الصورة";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnChoose
            // 
            this.btnChoose.Appearance.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnChoose.Appearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btnChoose.Appearance.Font = new System.Drawing.Font("Droid Arabic Kufi", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChoose.Appearance.Options.UseBackColor = true;
            this.btnChoose.Appearance.Options.UseBorderColor = true;
            this.btnChoose.Appearance.Options.UseFont = true;
            this.btnChoose.Location = new System.Drawing.Point(531, 235);
            this.btnChoose.Name = "btnChoose";
            this.btnChoose.Size = new System.Drawing.Size(115, 40);
            this.btnChoose.TabIndex = 16;
            this.btnChoose.Text = "اختر الصورة";
            this.btnChoose.Click += new System.EventHandler(this.btnChoose_Click);
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Droid Arabic Kufi", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.ForeColor = System.Drawing.Color.Red;
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Appearance.Options.UseForeColor = true;
            this.labelControl1.Location = new System.Drawing.Point(663, 94);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(85, 34);
            this.labelControl1.TabIndex = 15;
            this.labelControl1.Text = "اختر الشعار";
            // 
            // pictureLogo
            // 
            this.pictureLogo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureLogo.Location = new System.Drawing.Point(346, 18);
            this.pictureLogo.Name = "pictureLogo";
            this.pictureLogo.Size = new System.Drawing.Size(300, 200);
            this.pictureLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureLogo.TabIndex = 0;
            this.pictureLogo.TabStop = false;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.btnSaveGenralSetting);
            this.tabPage3.Controls.Add(this.groupBox1);
            this.tabPage3.Controls.Add(this.groupBox2);
            this.tabPage3.Controls.Add(this.checkBuyPrint);
            this.tabPage3.Controls.Add(this.checkSalePrint);
            this.tabPage3.Controls.Add(this.checkDiscount);
            this.tabPage3.Controls.Add(this.checkTaxes);
            this.tabPage3.Controls.Add(this.NudBuyNumber);
            this.tabPage3.Controls.Add(this.NudSaleNumber);
            this.tabPage3.Controls.Add(this.rbtnValue);
            this.tabPage3.Controls.Add(this.rbtnPresent);
            this.tabPage3.Controls.Add(this.labelControl10);
            this.tabPage3.Controls.Add(this.labelControl9);
            this.tabPage3.Controls.Add(this.labelControl8);
            this.tabPage3.Location = new System.Drawing.Point(4, 43);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1032, 606);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "اعدادات عامة";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // btnSaveGenralSetting
            // 
            this.btnSaveGenralSetting.Appearance.Font = new System.Drawing.Font("Droid Arabic Kufi", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveGenralSetting.Appearance.Options.UseFont = true;
            this.btnSaveGenralSetting.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnSaveGenralSetting.ImageOptions.Image")));
            this.btnSaveGenralSetting.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftTop;
            this.btnSaveGenralSetting.Location = new System.Drawing.Point(20, 500);
            this.btnSaveGenralSetting.Name = "btnSaveGenralSetting";
            this.btnSaveGenralSetting.Size = new System.Drawing.Size(299, 61);
            this.btnSaveGenralSetting.TabIndex = 20;
            this.btnSaveGenralSetting.Text = "حفظ الاعدادات";
            this.btnSaveGenralSetting.Click += new System.EventHandler(this.btnSaveGenralSetting_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbtn8cmBuy);
            this.groupBox1.Controls.Add(this.rbtnA4Buy);
            this.groupBox1.Font = new System.Drawing.Font("Droid Arabic Kufi", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.Blue;
            this.groupBox1.Location = new System.Drawing.Point(20, 238);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(396, 121);
            this.groupBox1.TabIndex = 19;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "طباعة فواتير المشتريات";
            // 
            // rbtn8cmBuy
            // 
            this.rbtn8cmBuy.AutoSize = true;
            this.rbtn8cmBuy.Checked = true;
            this.rbtn8cmBuy.ForeColor = System.Drawing.Color.Black;
            this.rbtn8cmBuy.Location = new System.Drawing.Point(139, 58);
            this.rbtn8cmBuy.Name = "rbtn8cmBuy";
            this.rbtn8cmBuy.Size = new System.Drawing.Size(237, 42);
            this.rbtn8cmBuy.TabIndex = 20;
            this.rbtn8cmBuy.TabStop = true;
            this.rbtn8cmBuy.Text = "طابعة حراري ( 8 سم )";
            this.rbtn8cmBuy.UseVisualStyleBackColor = true;
            // 
            // rbtnA4Buy
            // 
            this.rbtnA4Buy.AutoSize = true;
            this.rbtnA4Buy.ForeColor = System.Drawing.Color.Black;
            this.rbtnA4Buy.Location = new System.Drawing.Point(6, 58);
            this.rbtnA4Buy.Name = "rbtnA4Buy";
            this.rbtnA4Buy.Size = new System.Drawing.Size(127, 42);
            this.rbtnA4Buy.TabIndex = 21;
            this.rbtnA4Buy.Text = "طابعة A4";
            this.rbtnA4Buy.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rbtn8cmSales);
            this.groupBox2.Controls.Add(this.rbtnA4Sales);
            this.groupBox2.Font = new System.Drawing.Font("Droid Arabic Kufi", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.Blue;
            this.groupBox2.Location = new System.Drawing.Point(20, 70);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(396, 121);
            this.groupBox2.TabIndex = 19;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "طباعة فواتير المبيعات";
            // 
            // rbtn8cmSales
            // 
            this.rbtn8cmSales.AutoSize = true;
            this.rbtn8cmSales.Checked = true;
            this.rbtn8cmSales.ForeColor = System.Drawing.Color.Black;
            this.rbtn8cmSales.Location = new System.Drawing.Point(139, 55);
            this.rbtn8cmSales.Name = "rbtn8cmSales";
            this.rbtn8cmSales.Size = new System.Drawing.Size(237, 42);
            this.rbtn8cmSales.TabIndex = 20;
            this.rbtn8cmSales.TabStop = true;
            this.rbtn8cmSales.Text = "طابعة حراري ( 8 سم )";
            this.rbtn8cmSales.UseVisualStyleBackColor = true;
            // 
            // rbtnA4Sales
            // 
            this.rbtnA4Sales.AutoSize = true;
            this.rbtnA4Sales.ForeColor = System.Drawing.Color.Black;
            this.rbtnA4Sales.Location = new System.Drawing.Point(6, 55);
            this.rbtnA4Sales.Name = "rbtnA4Sales";
            this.rbtnA4Sales.Size = new System.Drawing.Size(127, 42);
            this.rbtnA4Sales.TabIndex = 21;
            this.rbtnA4Sales.Text = "طابعة A4";
            this.rbtnA4Sales.UseVisualStyleBackColor = true;
            // 
            // checkBuyPrint
            // 
            this.checkBuyPrint.AutoSize = true;
            this.checkBuyPrint.Checked = true;
            this.checkBuyPrint.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBuyPrint.Location = new System.Drawing.Point(621, 522);
            this.checkBuyPrint.Name = "checkBuyPrint";
            this.checkBuyPrint.Size = new System.Drawing.Size(329, 38);
            this.checkBuyPrint.TabIndex = 18;
            this.checkBuyPrint.Text = "تفعيل طباعة فواتير شاشة المشتريات";
            this.checkBuyPrint.UseVisualStyleBackColor = true;
            // 
            // checkSalePrint
            // 
            this.checkSalePrint.AutoSize = true;
            this.checkSalePrint.Checked = true;
            this.checkSalePrint.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkSalePrint.Location = new System.Drawing.Point(634, 458);
            this.checkSalePrint.Name = "checkSalePrint";
            this.checkSalePrint.Size = new System.Drawing.Size(316, 38);
            this.checkSalePrint.TabIndex = 18;
            this.checkSalePrint.Text = "تفعيل طباعة فواتير شاشة المبيعات";
            this.checkSalePrint.UseVisualStyleBackColor = true;
            // 
            // checkDiscount
            // 
            this.checkDiscount.AutoSize = true;
            this.checkDiscount.Checked = true;
            this.checkDiscount.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkDiscount.Location = new System.Drawing.Point(524, 397);
            this.checkDiscount.Name = "checkDiscount";
            this.checkDiscount.Size = new System.Drawing.Size(426, 38);
            this.checkDiscount.TabIndex = 18;
            this.checkDiscount.Text = "تفعيل امكانية الخصم على فواتير المبيعات للكاشير";
            this.checkDiscount.UseVisualStyleBackColor = true;
            // 
            // checkTaxes
            // 
            this.checkTaxes.AutoSize = true;
            this.checkTaxes.Checked = true;
            this.checkTaxes.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkTaxes.Location = new System.Drawing.Point(687, 338);
            this.checkTaxes.Name = "checkTaxes";
            this.checkTaxes.Size = new System.Drawing.Size(263, 38);
            this.checkTaxes.TabIndex = 18;
            this.checkTaxes.Text = "تفعيل ضريبة القيمة المضافة";
            this.checkTaxes.UseVisualStyleBackColor = true;
            // 
            // NudBuyNumber
            // 
            this.NudBuyNumber.Location = new System.Drawing.Point(484, 238);
            this.NudBuyNumber.Maximum = new decimal(new int[] {
            1215752192,
            23,
            0,
            0});
            this.NudBuyNumber.Name = "NudBuyNumber";
            this.NudBuyNumber.Size = new System.Drawing.Size(183, 42);
            this.NudBuyNumber.TabIndex = 17;
            this.NudBuyNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.NudBuyNumber.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // NudSaleNumber
            // 
            this.NudSaleNumber.Location = new System.Drawing.Point(485, 149);
            this.NudSaleNumber.Maximum = new decimal(new int[] {
            1215752192,
            23,
            0,
            0});
            this.NudSaleNumber.Name = "NudSaleNumber";
            this.NudSaleNumber.Size = new System.Drawing.Size(183, 42);
            this.NudSaleNumber.TabIndex = 17;
            this.NudSaleNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.NudSaleNumber.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // rbtnValue
            // 
            this.rbtnValue.AutoSize = true;
            this.rbtnValue.Checked = true;
            this.rbtnValue.Location = new System.Drawing.Point(734, 70);
            this.rbtnValue.Name = "rbtnValue";
            this.rbtnValue.Size = new System.Drawing.Size(126, 38);
            this.rbtnValue.TabIndex = 16;
            this.rbtnValue.TabStop = true;
            this.rbtnValue.Text = "قيمة نقدية";
            this.rbtnValue.UseVisualStyleBackColor = true;
            // 
            // rbtnPresent
            // 
            this.rbtnPresent.AutoSize = true;
            this.rbtnPresent.Location = new System.Drawing.Point(581, 70);
            this.rbtnPresent.Name = "rbtnPresent";
            this.rbtnPresent.Size = new System.Drawing.Size(126, 38);
            this.rbtnPresent.TabIndex = 16;
            this.rbtnPresent.Text = "نسبة مئوية";
            this.rbtnPresent.UseVisualStyleBackColor = true;
            // 
            // labelControl10
            // 
            this.labelControl10.Appearance.Font = new System.Drawing.Font("Droid Arabic Kufi", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl10.Appearance.ForeColor = System.Drawing.Color.Red;
            this.labelControl10.Appearance.Options.UseFont = true;
            this.labelControl10.Appearance.Options.UseForeColor = true;
            this.labelControl10.Location = new System.Drawing.Point(687, 242);
            this.labelControl10.Name = "labelControl10";
            this.labelControl10.Size = new System.Drawing.Size(328, 38);
            this.labelControl10.TabIndex = 15;
            this.labelControl10.Text = "عدد طباعة نسخ فواتير المشتريات :";
            // 
            // labelControl9
            // 
            this.labelControl9.Appearance.Font = new System.Drawing.Font("Droid Arabic Kufi", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl9.Appearance.ForeColor = System.Drawing.Color.Red;
            this.labelControl9.Appearance.Options.UseFont = true;
            this.labelControl9.Appearance.Options.UseForeColor = true;
            this.labelControl9.Location = new System.Drawing.Point(702, 148);
            this.labelControl9.Name = "labelControl9";
            this.labelControl9.Size = new System.Drawing.Size(314, 38);
            this.labelControl9.TabIndex = 15;
            this.labelControl9.Text = "عدد طباعة نسخ فواتير المبيعات :";
            // 
            // labelControl8
            // 
            this.labelControl8.Appearance.Font = new System.Drawing.Font("Droid Arabic Kufi", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl8.Appearance.ForeColor = System.Drawing.Color.Red;
            this.labelControl8.Appearance.Options.UseFont = true;
            this.labelControl8.Appearance.Options.UseForeColor = true;
            this.labelControl8.Location = new System.Drawing.Point(378, 17);
            this.labelControl8.Name = "labelControl8";
            this.labelControl8.Size = new System.Drawing.Size(638, 38);
            this.labelControl8.TabIndex = 15;
            this.labelControl8.Text = "هل تريد أن يكون الخصم على المنتج نسبه مئوية أم قيمة نقدية ؟  ";
            // 
            // Frm_Setting
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1064, 677);
            this.Controls.Add(this.tabControl1);
            this.Font = new System.Drawing.Font("Droid Arabic Kufi", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(6);
            this.MaximizeBox = false;
            this.Name = "Frm_Setting";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "اعدادات البرنامج";
            this.Load += new System.EventHandler(this.Frm_Setting_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureLogo)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NudBuyNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NudSaleNumber)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private System.Windows.Forms.ComboBox cbxPrinter;
        private DevExpress.XtraEditors.SimpleButton btnSavePrinter;
        private DevExpress.XtraEditors.SimpleButton btnDelete;
        private DevExpress.XtraEditors.SimpleButton btnChoose;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private System.Windows.Forms.PictureBox pictureLogo;
        private System.Windows.Forms.TextBox txtPhone2;
        private DevExpress.XtraEditors.LabelControl labelControl7;
        private System.Windows.Forms.TextBox txtPhone1;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.TextBox txtDescription;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private System.Windows.Forms.TextBox txtName;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.SimpleButton btnSaveOrder;
        private System.Windows.Forms.RadioButton rbtnValue;
        private System.Windows.Forms.RadioButton rbtnPresent;
        private DevExpress.XtraEditors.LabelControl labelControl10;
        private DevExpress.XtraEditors.LabelControl labelControl9;
        private DevExpress.XtraEditors.LabelControl labelControl8;
        private System.Windows.Forms.CheckBox checkBuyPrint;
        private System.Windows.Forms.CheckBox checkSalePrint;
        private System.Windows.Forms.CheckBox checkDiscount;
        private System.Windows.Forms.CheckBox checkTaxes;
        private System.Windows.Forms.NumericUpDown NudBuyNumber;
        private System.Windows.Forms.NumericUpDown NudSaleNumber;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbtn8cmBuy;
        private System.Windows.Forms.RadioButton rbtnA4Buy;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rbtn8cmSales;
        private System.Windows.Forms.RadioButton rbtnA4Sales;
        private DevExpress.XtraEditors.SimpleButton btnSaveGenralSetting;
    }
}