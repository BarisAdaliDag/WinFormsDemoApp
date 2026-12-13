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
            SuspendLayout();
            // 
            // comboVehicle
            // 
            comboVehicle.DropDownStyle = ComboBoxStyle.DropDownList;
            comboVehicle.FormattingEnabled = true;
            comboVehicle.Location = new Point(163, 78);
            comboVehicle.Name = "comboVehicle";
            comboVehicle.Size = new Size(184, 23);
            comboVehicle.TabIndex = 0;
            // 
            // tbxRegNum
            // 
            tbxRegNum.Location = new Point(163, 36);
            tbxRegNum.Name = "tbxRegNum";
            tbxRegNum.Size = new Size(184, 23);
            tbxRegNum.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(104, 44);
            label1.Name = "label1";
            label1.Size = new Size(57, 15);
            label1.TabIndex = 2;
            label1.Text = "Reg Num";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(101, 86);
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
            btnPark.Location = new Point(162, 151);
            btnPark.Name = "btnPark";
            btnPark.Size = new Size(131, 44);
            btnPark.TabIndex = 5;
            btnPark.Text = "Park";
            btnPark.UseVisualStyleBackColor = true;
            btnPark.Click += btnPark_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(893, 450);
            Controls.Add(btnPark);
            Controls.Add(lblParkingStatus);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(tbxRegNum);
            Controls.Add(comboVehicle);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Simple Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboVehicle;
        private TextBox tbxRegNum;
        private Label label1;
        private Label label2;
        private Label lblParkingStatus;
        private Button btnPark;
    }
}
