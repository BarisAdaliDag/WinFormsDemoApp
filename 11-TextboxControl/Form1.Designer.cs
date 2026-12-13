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
            tbxName = new TextBox();
            label1 = new Label();
            tbxProf = new TextBox();
            label2 = new Label();
            tbxUserId = new TextBox();
            label3 = new Label();
            tbxPassword = new TextBox();
            label4 = new Label();
            tbxAge = new TextBox();
            label5 = new Label();
            btnSubmit = new Button();
            lblSubmittedInformation = new Label();
            SuspendLayout();
            // 
            // tbxName
            // 
            tbxName.Font = new Font("Segoe UI", 13F);
            tbxName.Location = new Point(137, 77);
            tbxName.Name = "tbxName";
            tbxName.PlaceholderText = "Enter your name here....";
            tbxName.Size = new Size(370, 31);
            tbxName.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(93, 85);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 1;
            label1.Text = "Name";
            // 
            // tbxProf
            // 
            tbxProf.Font = new Font("Segoe UI", 13F);
            tbxProf.Location = new Point(137, 118);
            tbxProf.Name = "tbxProf";
            tbxProf.PlaceholderText = "Enter Profession";
            tbxProf.Size = new Size(370, 31);
            tbxProf.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(70, 126);
            label2.Name = "label2";
            label2.Size = new Size(62, 15);
            label2.TabIndex = 3;
            label2.Text = "Profession";
            // 
            // tbxUserId
            // 
            tbxUserId.Font = new Font("Segoe UI", 13F);
            tbxUserId.Location = new Point(137, 158);
            tbxUserId.Name = "tbxUserId";
            tbxUserId.PlaceholderText = "Enter user id";
            tbxUserId.Size = new Size(370, 31);
            tbxUserId.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(93, 166);
            label3.Name = "label3";
            label3.Size = new Size(43, 15);
            label3.TabIndex = 5;
            label3.Text = "User id";
            // 
            // tbxPassword
            // 
            tbxPassword.Font = new Font("Segoe UI", 13F);
            tbxPassword.Location = new Point(137, 198);
            tbxPassword.Name = "tbxPassword";
            tbxPassword.PlaceholderText = "Enter password";
            tbxPassword.Size = new Size(370, 31);
            tbxPassword.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(79, 206);
            label4.Name = "label4";
            label4.Size = new Size(57, 15);
            label4.TabIndex = 7;
            label4.Text = "Password";
            // 
            // tbxAge
            // 
            tbxAge.Font = new Font("Segoe UI", 13F);
            tbxAge.Location = new Point(137, 237);
            tbxAge.Name = "tbxAge";
            tbxAge.PlaceholderText = "Enter age";
            tbxAge.Size = new Size(370, 31);
            tbxAge.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(104, 245);
            label5.Name = "label5";
            label5.Size = new Size(28, 15);
            label5.TabIndex = 9;
            label5.Text = "Age";
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(226, 303);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(146, 52);
            btnSubmit.TabIndex = 10;
            btnSubmit.Text = "Submit Information";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // lblSubmittedInformation
            // 
            lblSubmittedInformation.Font = new Font("Segoe UI", 13F);
            lblSubmittedInformation.Location = new Point(559, 77);
            lblSubmittedInformation.Name = "lblSubmittedInformation";
            lblSubmittedInformation.Size = new Size(220, 184);
            lblSubmittedInformation.TabIndex = 11;
            lblSubmittedInformation.Text = "label6";
            lblSubmittedInformation.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblSubmittedInformation);
            Controls.Add(btnSubmit);
            Controls.Add(label5);
            Controls.Add(tbxAge);
            Controls.Add(label4);
            Controls.Add(tbxPassword);
            Controls.Add(label3);
            Controls.Add(tbxUserId);
            Controls.Add(label2);
            Controls.Add(tbxProf);
            Controls.Add(label1);
            Controls.Add(tbxName);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bank Application";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tbxName;
        private Label label1;
        private TextBox tbxProf;
        private Label label2;
        private TextBox tbxUserId;
        private Label label3;
        private TextBox tbxPassword;
        private Label label4;
        private TextBox tbxAge;
        private Label label5;
        private Button btnSubmit;
        private Label lblSubmittedInformation;
    }
}
