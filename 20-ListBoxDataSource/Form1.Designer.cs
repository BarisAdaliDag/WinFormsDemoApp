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
            lbxName = new ListBox();
            tbxName = new TextBox();
            btnAddName = new Button();
            btnClear = new Button();
            btnShowSelection = new Button();
            lblShowSelection = new Label();
            btnDelete = new Button();
            SuspendLayout();
            // 
            // lbxName
            // 
            lbxName.FormattingEnabled = true;
            lbxName.ItemHeight = 15;
            lbxName.Location = new Point(44, 27);
            lbxName.Name = "lbxName";
            lbxName.Size = new Size(266, 349);
            lbxName.TabIndex = 0;
            lbxName.SelectedIndexChanged += lbxName_SelectedIndexChanged;
            // 
            // tbxName
            // 
            tbxName.Font = new Font("Segoe UI", 12F);
            tbxName.Location = new Point(355, 53);
            tbxName.Name = "tbxName";
            tbxName.Size = new Size(179, 29);
            tbxName.TabIndex = 1;
            // 
            // btnAddName
            // 
            btnAddName.Location = new Point(355, 101);
            btnAddName.Name = "btnAddName";
            btnAddName.Size = new Size(179, 37);
            btnAddName.TabIndex = 2;
            btnAddName.Text = "Add Name";
            btnAddName.UseVisualStyleBackColor = true;
            btnAddName.Click += btnAddName_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(45, 395);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(110, 37);
            btnClear.TabIndex = 3;
            btnClear.Text = "Clear list";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnShowSelection
            // 
            btnShowSelection.Location = new Point(355, 155);
            btnShowSelection.Name = "btnShowSelection";
            btnShowSelection.Size = new Size(179, 34);
            btnShowSelection.TabIndex = 4;
            btnShowSelection.Text = "Show Selection";
            btnShowSelection.UseVisualStyleBackColor = true;
            btnShowSelection.Click += btnShowSelection_Click;
            // 
            // lblShowSelection
            // 
            lblShowSelection.AutoSize = true;
            lblShowSelection.Location = new Point(545, 165);
            lblShowSelection.Name = "lblShowSelection";
            lblShowSelection.Size = new Size(38, 15);
            lblShowSelection.TabIndex = 5;
            lblShowSelection.Text = "label1";
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(176, 395);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(106, 38);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(748, 520);
            Controls.Add(btnDelete);
            Controls.Add(lblShowSelection);
            Controls.Add(btnShowSelection);
            Controls.Add(btnClear);
            Controls.Add(btnAddName);
            Controls.Add(tbxName);
            Controls.Add(lbxName);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Simple Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lbxName;
        private TextBox tbxName;
        private Button btnAddName;
        private Button btnClear;
        private Button btnShowSelection;
        private Label lblShowSelection;
        private Button btnDelete;
    }
}
