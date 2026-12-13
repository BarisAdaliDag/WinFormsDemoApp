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
            btnDisplay = new Button();
            lblUserInformation = new Label();
            lblName = new Label();
            lblProfession = new Label();
            lblAge = new Label();
            lblError = new Label();
            SuspendLayout();
            // 
            // btnDisplay
            // 
            btnDisplay.Location = new Point(77, 195);
            btnDisplay.Name = "btnDisplay";
            btnDisplay.Size = new Size(175, 43);
            btnDisplay.TabIndex = 0;
            btnDisplay.Text = "Display Information";
            btnDisplay.UseVisualStyleBackColor = true;
            btnDisplay.Click += btnDisplay_Click;
            // 
            // lblUserInformation
            // 
            lblUserInformation.AutoSize = true;
            lblUserInformation.Location = new Point(12, 254);
            lblUserInformation.Name = "lblUserInformation";
            lblUserInformation.Size = new Size(294, 15);
            lblUserInformation.TabIndex = 1;
            lblUserInformation.Text = "Click the button to get the information about the user.";
            // 
            // lblName
            // 
            lblName.BorderStyle = BorderStyle.FixedSingle;
            lblName.Location = new Point(439, 161);
            lblName.Name = "lblName";
            lblName.Size = new Size(150, 31);
            lblName.TabIndex = 2;
            lblName.Text = "label1";
            lblName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblProfession
            // 
            lblProfession.BorderStyle = BorderStyle.FixedSingle;
            lblProfession.Location = new Point(439, 206);
            lblProfession.Name = "lblProfession";
            lblProfession.Size = new Size(150, 31);
            lblProfession.TabIndex = 3;
            lblProfession.Text = "label2";
            lblProfession.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAge
            // 
            lblAge.BorderStyle = BorderStyle.FixedSingle;
            lblAge.Location = new Point(439, 251);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(150, 31);
            lblAge.TabIndex = 4;
            lblAge.Text = "label3";
            lblAge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblError
            // 
            lblError.AutoSize = true;
            lblError.BackColor = Color.Red;
            lblError.Location = new Point(283, 325);
            lblError.Name = "lblError";
            lblError.Size = new Size(97, 15);
            lblError.TabIndex = 5;
            lblError.Text = "Error in program.";
            lblError.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblError);
            Controls.Add(lblAge);
            Controls.Add(lblProfession);
            Controls.Add(lblName);
            Controls.Add(lblUserInformation);
            Controls.Add(btnDisplay);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bank Application";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnDisplay;
        private Label lblUserInformation;
        private Label lblName;
        private Label lblProfession;
        private Label lblAge;
        private Label lblError;
    }
}
