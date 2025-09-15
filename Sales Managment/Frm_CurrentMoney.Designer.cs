namespace Sales_Managment
{
    partial class Frm_CurrentMoney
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_CurrentMoney));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblMoneyBank = new DevExpress.XtraEditors.LabelControl();
            this.lblMoneyStock = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            this.cbxStock = new System.Windows.Forms.ComboBox();
            this.btnStock = new DevExpress.XtraEditors.SimpleButton();
            this.btnBank = new DevExpress.XtraEditors.SimpleButton();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblMoneyBank);
            this.groupBox1.Controls.Add(this.lblMoneyStock);
            this.groupBox1.Controls.Add(this.labelControl2);
            this.groupBox1.Controls.Add(this.labelControl1);
            this.groupBox1.Controls.Add(this.labelControl5);
            this.groupBox1.Controls.Add(this.cbxStock);
            this.groupBox1.Location = new System.Drawing.Point(17, 23);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(480, 176);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            // 
            // lblMoneyBank
            // 
            this.lblMoneyBank.Appearance.Font = new System.Drawing.Font("Droid Arabic Kufi", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoneyBank.Appearance.ForeColor = System.Drawing.Color.Blue;
            this.lblMoneyBank.Appearance.Options.UseFont = true;
            this.lblMoneyBank.Appearance.Options.UseForeColor = true;
            this.lblMoneyBank.Location = new System.Drawing.Point(96, 119);
            this.lblMoneyBank.Name = "lblMoneyBank";
            this.lblMoneyBank.Size = new System.Drawing.Size(40, 43);
            this.lblMoneyBank.TabIndex = 30;
            this.lblMoneyBank.Text = ".....";
            // 
            // lblMoneyStock
            // 
            this.lblMoneyStock.Appearance.Font = new System.Drawing.Font("Droid Arabic Kufi", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoneyStock.Appearance.ForeColor = System.Drawing.Color.Blue;
            this.lblMoneyStock.Appearance.Options.UseFont = true;
            this.lblMoneyStock.Appearance.Options.UseForeColor = true;
            this.lblMoneyStock.Location = new System.Drawing.Point(96, 70);
            this.lblMoneyStock.Name = "lblMoneyStock";
            this.lblMoneyStock.Size = new System.Drawing.Size(40, 43);
            this.lblMoneyStock.TabIndex = 30;
            this.lblMoneyStock.Text = ".....";
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Droid Arabic Kufi", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl2.Appearance.ForeColor = System.Drawing.Color.Red;
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Appearance.Options.UseForeColor = true;
            this.labelControl2.Location = new System.Drawing.Point(231, 119);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(230, 43);
            this.labelControl2.TabIndex = 31;
            this.labelControl2.Text = "رصيد البنك الحالي هو :";
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Droid Arabic Kufi", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.ForeColor = System.Drawing.Color.Red;
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Appearance.Options.UseForeColor = true;
            this.labelControl1.Location = new System.Drawing.Point(224, 70);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(237, 43);
            this.labelControl1.TabIndex = 31;
            this.labelControl1.Text = "رصيد الخزنة الحالي هو :";
            // 
            // labelControl5
            // 
            this.labelControl5.Appearance.Font = new System.Drawing.Font("Droid Arabic Kufi", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl5.Appearance.ForeColor = System.Drawing.Color.Red;
            this.labelControl5.Appearance.Options.UseFont = true;
            this.labelControl5.Appearance.Options.UseForeColor = true;
            this.labelControl5.Location = new System.Drawing.Point(372, 30);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(89, 34);
            this.labelControl5.TabIndex = 29;
            this.labelControl5.Text = "اختر الخزنة :";
            // 
            // cbxStock
            // 
            this.cbxStock.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbxStock.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbxStock.FormattingEnabled = true;
            this.cbxStock.Location = new System.Drawing.Point(17, 25);
            this.cbxStock.Name = "cbxStock";
            this.cbxStock.Size = new System.Drawing.Size(336, 42);
            this.cbxStock.TabIndex = 28;
            this.cbxStock.SelectionChangeCommitted += new System.EventHandler(this.cbxStock_SelectionChangeCommitted);
            // 
            // btnStock
            // 
            this.btnStock.Appearance.Font = new System.Drawing.Font("Droid Arabic Kufi", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStock.Appearance.Options.UseFont = true;
            this.btnStock.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnTransfire.ImageOptions.Image")));
            this.btnStock.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftTop;
            this.btnStock.Location = new System.Drawing.Point(17, 221);
            this.btnStock.Name = "btnStock";
            this.btnStock.Size = new System.Drawing.Size(220, 61);
            this.btnStock.TabIndex = 41;
            this.btnStock.Text = "ايداع رصيد خزنة";
            this.btnStock.Click += new System.EventHandler(this.btnStock_Click);
            // 
            // btnBank
            // 
            this.btnBank.Appearance.Font = new System.Drawing.Font("Droid Arabic Kufi", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBank.Appearance.Options.UseFont = true;
            this.btnBank.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.btnBank.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftTop;
            this.btnBank.Location = new System.Drawing.Point(277, 221);
            this.btnBank.Name = "btnBank";
            this.btnBank.Size = new System.Drawing.Size(220, 61);
            this.btnBank.TabIndex = 41;
            this.btnBank.Text = "ايداع رصيد بنك";
            this.btnBank.Click += new System.EventHandler(this.btnBank_Click);
            // 
            // Frm_CurrentMoney
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(509, 307);
            this.Controls.Add(this.btnBank);
            this.Controls.Add(this.btnStock);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Droid Arabic Kufi", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Frm_CurrentMoney";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "رصيد الخزنة والبنك الحالي";
            this.Load += new System.EventHandler(this.Frm_CurrentMoney_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private DevExpress.XtraEditors.LabelControl lblMoneyBank;
        private DevExpress.XtraEditors.LabelControl lblMoneyStock;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private System.Windows.Forms.ComboBox cbxStock;
        private DevExpress.XtraEditors.SimpleButton btnStock;
        private DevExpress.XtraEditors.SimpleButton btnBank;
    }
}