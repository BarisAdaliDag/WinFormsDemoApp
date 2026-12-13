namespace WinFormsDemo
{
    partial class Form1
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
            comboVehicle = new ComboBox();
            tbxRegNum = new TextBox();
            label1 = new Label();
            label2 = new Label();
            lblParkingStatus = new Label();
            btnPark = new Button();
            gbPark = new GroupBox();
            btnPay = new Button();
            gbPark.SuspendLayout();
            SuspendLayout();
            // 
            // comboVehicle
            // 
            comboVehicle.DropDownStyle = ComboBoxStyle.DropDownList;
            comboVehicle.FormattingEnabled = true;
            comboVehicle.Location = new Point(88, 73);
            comboVehicle.Name = "comboVehicle";
            comboVehicle.Size = new Size(184, 23);
            comboVehicle.TabIndex = 0;
            // 
            // tbxRegNum
            // 
            tbxRegNum.Location = new Point(88, 31);
            tbxRegNum.Name = "tbxRegNum";
            tbxRegNum.Size = new Size(184, 23);
            tbxRegNum.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 39);
            label1.Name = "label1";
            label1.Size = new Size(57, 15);
            label1.TabIndex = 2;
            label1.Text = "Reg Num";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 81);
            label2.Name = "label2";
            label2.Size = new Size(32, 15);
            label2.TabIndex = 3;
            label2.Text = "Type";
            // 
            // lblParkingStatus
            // 
            lblParkingStatus.Location = new Point(428, 44);
            lblParkingStatus.Name = "lblParkingStatus";
            lblParkingStatus.Size = new Size(192, 153);
            lblParkingStatus.TabIndex = 4;
            lblParkingStatus.Text = "Parking House";
            // 
            // btnPark
            // 
            btnPark.Location = new Point(87, 146);
            btnPark.Name = "btnPark";
            btnPark.Size = new Size(131, 44);
            btnPark.TabIndex = 5;
            btnPark.Text = "Park";
            btnPark.UseVisualStyleBackColor = true;
            btnPark.Click += btnPark_Click;
            // 
            // gbPark
            // 
            gbPark.Controls.Add(tbxRegNum);
            gbPark.Controls.Add(btnPark);
            gbPark.Controls.Add(comboVehicle);
            gbPark.Controls.Add(label1);
            gbPark.Controls.Add(label2);
            gbPark.Location = new Point(38, 44);
            gbPark.Name = "gbPark";
            gbPark.Size = new Size(334, 216);
            gbPark.TabIndex = 6;
            gbPark.TabStop = false;
            gbPark.Text = "Park Your vehicle";
            // 
            // btnPay
            // 
            btnPay.Location = new Point(570, 269);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(164, 46);
            btnPay.TabIndex = 7;
            btnPay.Text = "Pay Parking 10$";
            btnPay.UseVisualStyleBackColor = true;
            btnPay.Click += btnPay_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(890, 450);
            Controls.Add(btnPay);
            Controls.Add(gbPark);
            Controls.Add(lblParkingStatus);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Simple Calculator";
            gbPark.ResumeLayout(false);
            gbPark.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox comboVehicle;
        private TextBox tbxRegNum;
        private Label label1;
        private Label label2;
        private Label lblParkingStatus;
        private Button btnPark;
        private GroupBox gbPark;
        private Button btnPay;
    }
}
