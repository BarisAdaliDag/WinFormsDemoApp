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
            panelPark = new Panel();
            btnPay = new Button();
            tabControlParkingSystem = new TabControl();
            tabPagePay = new TabPage();
            tabPagePark = new TabPage();
            panelPark.SuspendLayout();
            tabControlParkingSystem.SuspendLayout();
            tabPagePay.SuspendLayout();
            tabPagePark.SuspendLayout();
            SuspendLayout();
            // 
            // comboVehicle
            // 
            comboVehicle.DropDownStyle = ComboBoxStyle.DropDownList;
            comboVehicle.FormattingEnabled = true;
            comboVehicle.Location = new Point(71, 73);
            comboVehicle.Name = "comboVehicle";
            comboVehicle.Size = new Size(184, 23);
            comboVehicle.TabIndex = 0;
            // 
            // tbxRegNum
            // 
            tbxRegNum.Location = new Point(71, 31);
            tbxRegNum.Name = "tbxRegNum";
            tbxRegNum.Size = new Size(184, 23);
            tbxRegNum.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 39);
            label1.Name = "label1";
            label1.Size = new Size(57, 15);
            label1.TabIndex = 2;
            label1.Text = "Reg Num";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(9, 81);
            label2.Name = "label2";
            label2.Size = new Size(32, 15);
            label2.TabIndex = 3;
            label2.Text = "Type";
            // 
            // lblParkingStatus
            // 
            lblParkingStatus.Location = new Point(65, 84);
            lblParkingStatus.Name = "lblParkingStatus";
            lblParkingStatus.Size = new Size(192, 153);
            lblParkingStatus.TabIndex = 4;
            lblParkingStatus.Text = "Parking House";
            // 
            // btnPark
            // 
            btnPark.Location = new Point(83, 110);
            btnPark.Name = "btnPark";
            btnPark.Size = new Size(131, 44);
            btnPark.TabIndex = 5;
            btnPark.Text = "Park";
            btnPark.UseVisualStyleBackColor = true;
            btnPark.Click += btnPark_Click;
            // 
            // panelPark
            // 
            panelPark.Controls.Add(tbxRegNum);
            panelPark.Controls.Add(btnPark);
            panelPark.Controls.Add(comboVehicle);
            panelPark.Controls.Add(label1);
            panelPark.Controls.Add(label2);
            panelPark.Location = new Point(61, 57);
            panelPark.Name = "panelPark";
            panelPark.Size = new Size(275, 196);
            panelPark.TabIndex = 6;
            // 
            // btnPay
            // 
            btnPay.Location = new Point(94, 51);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(164, 46);
            btnPay.TabIndex = 7;
            btnPay.Text = "Pay Parking 10$";
            btnPay.UseVisualStyleBackColor = true;
            btnPay.Click += btnPay_Click;
            // 
            // tabControlParkingSystem
            // 
            tabControlParkingSystem.Controls.Add(tabPagePay);
            tabControlParkingSystem.Controls.Add(tabPagePark);
            tabControlParkingSystem.Location = new Point(429, 74);
            tabControlParkingSystem.Name = "tabControlParkingSystem";
            tabControlParkingSystem.SelectedIndex = 0;
            tabControlParkingSystem.Size = new Size(400, 324);
            tabControlParkingSystem.TabIndex = 8;
            // 
            // tabPagePay
            // 
            tabPagePay.Controls.Add(btnPay);
            tabPagePay.Location = new Point(4, 24);
            tabPagePay.Name = "tabPagePay";
            tabPagePay.Padding = new Padding(3);
            tabPagePay.Size = new Size(392, 296);
            tabPagePay.TabIndex = 0;
            tabPagePay.Text = "Pay";
            tabPagePay.UseVisualStyleBackColor = true;
            // 
            // tabPagePark
            // 
            tabPagePark.Controls.Add(panelPark);
            tabPagePark.Location = new Point(4, 24);
            tabPagePark.Name = "tabPagePark";
            tabPagePark.Padding = new Padding(3);
            tabPagePark.Size = new Size(392, 296);
            tabPagePark.TabIndex = 1;
            tabPagePark.Text = "Park";
            tabPagePark.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(890, 450);
            Controls.Add(tabControlParkingSystem);
            Controls.Add(lblParkingStatus);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Simple Calculator";
            panelPark.ResumeLayout(false);
            panelPark.PerformLayout();
            tabControlParkingSystem.ResumeLayout(false);
            tabPagePay.ResumeLayout(false);
            tabPagePark.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ComboBox comboVehicle;
        private TextBox tbxRegNum;
        private Label label1;
        private Label label2;
        private Label lblParkingStatus;
        private Button btnPark;
        private Panel panelPark;
        private Button btnPay;
        private TabControl tabControlParkingSystem;
        private TabPage tabPagePay;
        private TabPage tabPagePark;
    }
}
