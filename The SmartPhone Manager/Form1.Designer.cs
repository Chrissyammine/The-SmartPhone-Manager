namespace The_SmartPhone_Manager
{
	partial class form1
	{
		/// <summary>
		///  Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		///  Clean up any resources being used.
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
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			groupBox1 = new GroupBox();
			txtModel = new TextBox();
			txtBrand = new TextBox();
			label3 = new Label();
			label2 = new Label();
			label1 = new Label();
			btnCreatePhone = new Button();
			groupBox2 = new GroupBox();
			label4 = new Label();
			numAmount = new NumericUpDown();
			btnChargeByAmount = new Button();
			btnCharge = new Button();
			groupBox3 = new GroupBox();
			lblbatterypercentage = new Label();
			pbBattery = new ProgressBar();
			btnDisplayStatus = new Button();
			lbloutput = new RichTextBox();
			btnOnOff = new Button();
			groupBox1.SuspendLayout();
			groupBox2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)numAmount).BeginInit();
			groupBox3.SuspendLayout();
			SuspendLayout();
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(btnOnOff);
			groupBox1.Controls.Add(txtModel);
			groupBox1.Controls.Add(txtBrand);
			groupBox1.Controls.Add(label3);
			groupBox1.Controls.Add(label2);
			groupBox1.Controls.Add(label1);
			groupBox1.Controls.Add(btnCreatePhone);
			groupBox1.Location = new Point(12, 12);
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size(384, 261);
			groupBox1.TabIndex = 0;
			groupBox1.TabStop = false;
			groupBox1.Text = "Initialization";
			// 
			// txtModel
			// 
			txtModel.Location = new Point(171, 133);
			txtModel.Name = "txtModel";
			txtModel.Size = new Size(150, 31);
			txtModel.TabIndex = 5;
			// 
			// txtBrand
			// 
			txtBrand.Location = new Point(171, 81);
			txtBrand.Name = "txtBrand";
			txtBrand.Size = new Size(150, 31);
			txtBrand.TabIndex = 4;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new Point(44, 136);
			label3.Name = "label3";
			label3.Size = new Size(63, 25);
			label3.TabIndex = 3;
			label3.Text = "Model";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(44, 81);
			label2.Name = "label2";
			label2.Size = new Size(58, 25);
			label2.TabIndex = 2;
			label2.Text = "Brand";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(44, 34);
			label1.Name = "label1";
			label1.Size = new Size(215, 25);
			label1.TabIndex = 1;
			label1.Text = "Phone Input and Creation";
			// 
			// btnCreatePhone
			// 
			btnCreatePhone.Location = new Point(44, 205);
			btnCreatePhone.Name = "btnCreatePhone";
			btnCreatePhone.Size = new Size(277, 34);
			btnCreatePhone.TabIndex = 0;
			btnCreatePhone.Text = "Create Your Own Phone";
			btnCreatePhone.UseVisualStyleBackColor = true;
			btnCreatePhone.Click += btnCreatePhone_Click;
			// 
			// groupBox2
			// 
			groupBox2.Controls.Add(label4);
			groupBox2.Controls.Add(numAmount);
			groupBox2.Controls.Add(btnChargeByAmount);
			groupBox2.Controls.Add(btnCharge);
			groupBox2.Location = new Point(12, 279);
			groupBox2.Name = "groupBox2";
			groupBox2.Size = new Size(384, 144);
			groupBox2.TabIndex = 1;
			groupBox2.TabStop = false;
			groupBox2.Text = "Actions (Overloading)";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Location = new Point(227, 93);
			label4.Name = "label4";
			label4.Size = new Size(99, 25);
			label4.TabIndex = 3;
			label4.Text = "by amount";
			// 
			// numAmount
			// 
			numAmount.Location = new Point(227, 47);
			numAmount.Name = "numAmount";
			numAmount.Size = new Size(134, 31);
			numAmount.TabIndex = 2;
			// 
			// btnChargeByAmount
			// 
			btnChargeByAmount.Location = new Point(14, 84);
			btnChargeByAmount.Name = "btnChargeByAmount";
			btnChargeByAmount.Size = new Size(170, 34);
			btnChargeByAmount.TabIndex = 1;
			btnChargeByAmount.Text = "Charge By Amount";
			btnChargeByAmount.UseVisualStyleBackColor = true;
			btnChargeByAmount.Click += btnChargeByAmount_Click;
			// 
			// btnCharge
			// 
			btnCharge.Location = new Point(14, 44);
			btnCharge.Name = "btnCharge";
			btnCharge.Size = new Size(170, 34);
			btnCharge.TabIndex = 0;
			btnCharge.Text = "Charge Battery";
			btnCharge.UseVisualStyleBackColor = true;
			btnCharge.Click += btnCharge_Click;
			// 
			// groupBox3
			// 
			groupBox3.Controls.Add(lblbatterypercentage);
			groupBox3.Controls.Add(pbBattery);
			groupBox3.Controls.Add(btnDisplayStatus);
			groupBox3.Controls.Add(lbloutput);
			groupBox3.Location = new Point(402, 12);
			groupBox3.Name = "groupBox3";
			groupBox3.Size = new Size(386, 411);
			groupBox3.TabIndex = 2;
			groupBox3.TabStop = false;
			groupBox3.Text = "Status and Output";
			// 
			// lblbatterypercentage
			// 
			lblbatterypercentage.AutoSize = true;
			lblbatterypercentage.Location = new Point(171, 338);
			lblbatterypercentage.Name = "lblbatterypercentage";
			lblbatterypercentage.Size = new Size(37, 25);
			lblbatterypercentage.TabIndex = 3;
			lblbatterypercentage.Text = "0%";
			// 
			// pbBattery
			// 
			pbBattery.Location = new Point(117, 324);
			pbBattery.Name = "pbBattery";
			pbBattery.Size = new Size(150, 51);
			pbBattery.TabIndex = 2;
			// 
			// btnDisplayStatus
			// 
			btnDisplayStatus.Location = new Point(22, 34);
			btnDisplayStatus.Name = "btnDisplayStatus";
			btnDisplayStatus.Size = new Size(337, 34);
			btnDisplayStatus.TabIndex = 1;
			btnDisplayStatus.Text = "Display Status";
			btnDisplayStatus.UseVisualStyleBackColor = true;
			btnDisplayStatus.Click += btnDisplayStatus_Click;
			// 
			// lbloutput
			// 
			lbloutput.Location = new Point(22, 74);
			lbloutput.Name = "lbloutput";
			lbloutput.Size = new Size(337, 225);
			lbloutput.TabIndex = 0;
			lbloutput.Text = "";
			// 
			// btnOnOff
			// 
			btnOnOff.Location = new Point(265, 29);
			btnOnOff.Name = "btnOnOff";
			btnOnOff.Size = new Size(112, 34);
			btnOnOff.TabIndex = 6;
			btnOnOff.Text = "Off";
			btnOnOff.UseVisualStyleBackColor = true;
			btnOnOff.Click += btnOnOff_Click;
			// 
			// form1
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(groupBox3);
			Controls.Add(groupBox2);
			Controls.Add(groupBox1);
			Name = "form1";
			Text = "SmartPhone";
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			groupBox2.ResumeLayout(false);
			groupBox2.PerformLayout();
			((System.ComponentModel.ISupportInitialize)numAmount).EndInit();
			groupBox3.ResumeLayout(false);
			groupBox3.PerformLayout();
			ResumeLayout(false);
		}

		#endregion

		private GroupBox groupBox1;
		private TextBox txtModel;
		private TextBox txtBrand;
		private Label label3;
		private Label label2;
		private Label label1;
		private GroupBox groupBox2;
		private Label label4;
		private NumericUpDown numAmount;
		private GroupBox groupBox3;
		private RichTextBox lbloutput;
		private Label lblbatterypercentage;
		private ProgressBar pbBattery;
		private Button btnCharge;
		private Button btnChargeByAmount;
		private Button btnCreatePhone;
		private Button btnDisplayStatus;
		private Button btnOnOff;
	}
}
