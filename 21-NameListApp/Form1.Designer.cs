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
            label1 = new Label();
            label2 = new Label();
            tbxName = new TextBox();
            comboGender = new ComboBox();
            btnAdd = new Button();
            lbxShowName = new ListBox();
            radioMale = new RadioButton();
            radioFemale = new RadioButton();
            radioAll = new RadioButton();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(85, 60);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 0;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(85, 94);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.TabIndex = 1;
            label2.Text = "Gender";
            // 
            // tbxName
            // 
            tbxName.Font = new Font("Segoe UI", 12F);
            tbxName.Location = new Point(140, 63);
            tbxName.Name = "tbxName";
            tbxName.Size = new Size(158, 29);
            tbxName.TabIndex = 2;
            // 
            // comboGender
            // 
            comboGender.DropDownStyle = ComboBoxStyle.DropDownList;
            comboGender.Font = new Font("Segoe UI", 12F);
            comboGender.FormattingEnabled = true;
            comboGender.Location = new Point(140, 93);
            comboGender.Name = "comboGender";
            comboGender.Size = new Size(121, 29);
            comboGender.TabIndex = 3;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(140, 143);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(158, 40);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add Name";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // lbxShowName
            // 
            lbxShowName.Font = new Font("Segoe UI", 12F);
            lbxShowName.FormattingEnabled = true;
            lbxShowName.ItemHeight = 21;
            lbxShowName.Location = new Point(381, 59);
            lbxShowName.Name = "lbxShowName";
            lbxShowName.Size = new Size(253, 256);
            lbxShowName.TabIndex = 5;
            // 
            // radioMale
            // 
            radioMale.AutoSize = true;
            radioMale.Location = new Point(381, 322);
            radioMale.Name = "radioMale";
            radioMale.Size = new Size(51, 19);
            radioMale.TabIndex = 6;
            radioMale.Text = "Male";
            radioMale.TabStop = true;
            radioMale.UseVisualStyleBackColor = true;
            radioMale.CheckedChanged += RadioGender_CheckedChange;
            // 
            // radioFemale
            // 
            radioFemale.AutoSize = true;
            radioFemale.Location = new Point(480, 322);
            radioFemale.Name = "radioFemale";
            radioFemale.Size = new Size(63, 19);
            radioFemale.TabIndex = 7;
            radioFemale.Text = "Female";
            radioFemale.TabStop = true;
            radioFemale.UseVisualStyleBackColor = true;
            radioFemale.CheckedChanged += RadioGender_CheckedChange;
            // 
            // radioAll
            // 
            radioAll.AutoSize = true;
            radioAll.Location = new Point(581, 322);
            radioAll.Name = "radioAll";
            radioAll.Size = new Size(39, 19);
            radioAll.TabIndex = 8;
            radioAll.Text = "All";
            radioAll.TabStop = true;
            radioAll.UseVisualStyleBackColor = true;
            radioAll.CheckedChanged += RadioGender_CheckedChange;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(748, 520);
            Controls.Add(radioAll);
            Controls.Add(radioFemale);
            Controls.Add(radioMale);
            Controls.Add(lbxShowName);
            Controls.Add(btnAdd);
            Controls.Add(comboGender);
            Controls.Add(tbxName);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Information";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox tbxName;
        private ComboBox comboGender;
        private Button btnAdd;
        private ListBox lbxShowName;
        private RadioButton radioMale;
        private RadioButton radioFemale;
        private RadioButton radioAll;
    }
}
