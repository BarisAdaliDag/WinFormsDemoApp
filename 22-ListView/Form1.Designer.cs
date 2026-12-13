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
            lvStudentInformation = new ListView();
            studentId = new ColumnHeader();
            studentName = new ColumnHeader();
            studentGrade = new ColumnHeader();
            tbxCode = new TextBox();
            tbxName = new TextBox();
            comboGrade = new ComboBox();
            btnAdd = new Button();
            btnDelete = new Button();
            SuspendLayout();
            // 
            // lvStudentInformation
            // 
            lvStudentInformation.Columns.AddRange(new ColumnHeader[] { studentId, studentName, studentGrade });
            lvStudentInformation.FullRowSelect = true;
            lvStudentInformation.Location = new Point(78, 92);
            lvStudentInformation.MultiSelect = false;
            lvStudentInformation.Name = "lvStudentInformation";
            lvStudentInformation.Size = new Size(509, 209);
            lvStudentInformation.TabIndex = 0;
            lvStudentInformation.UseCompatibleStateImageBehavior = false;
            lvStudentInformation.View = View.Details;
            lvStudentInformation.DoubleClick += lvStudentInformation_DoubleClick;
            // 
            // studentId
            // 
            studentId.Text = "Student Id";
            studentId.Width = 100;
            // 
            // studentName
            // 
            studentName.Text = "Student Name";
            studentName.Width = 150;
            // 
            // studentGrade
            // 
            studentGrade.Text = "Student Grade";
            studentGrade.Width = 75;
            // 
            // tbxCode
            // 
            tbxCode.Font = new Font("Segoe UI", 12F);
            tbxCode.Location = new Point(97, 330);
            tbxCode.Name = "tbxCode";
            tbxCode.Size = new Size(139, 29);
            tbxCode.TabIndex = 1;
            // 
            // tbxName
            // 
            tbxName.Font = new Font("Segoe UI", 12F);
            tbxName.Location = new Point(272, 330);
            tbxName.Name = "tbxName";
            tbxName.Size = new Size(139, 29);
            tbxName.TabIndex = 2;
            // 
            // comboGrade
            // 
            comboGrade.DropDownStyle = ComboBoxStyle.DropDownList;
            comboGrade.Font = new Font("Segoe UI", 12F);
            comboGrade.FormattingEnabled = true;
            comboGrade.Location = new Point(438, 330);
            comboGrade.Name = "comboGrade";
            comboGrade.Size = new Size(121, 29);
            comboGrade.TabIndex = 3;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 12F);
            btnAdd.Location = new Point(272, 377);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(126, 40);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Segoe UI", 12F);
            btnDelete.Location = new Point(271, 423);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(129, 42);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(672, 520);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(comboGrade);
            Controls.Add(tbxName);
            Controls.Add(tbxCode);
            Controls.Add(lvStudentInformation);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Information";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView lvStudentInformation;
        private ColumnHeader studentId;
        private ColumnHeader studentName;
        private ColumnHeader studentGrade;
        private TextBox tbxCode;
        private TextBox tbxName;
        private ComboBox comboGrade;
        private Button btnAdd;
        private Button btnDelete;
    }
}
