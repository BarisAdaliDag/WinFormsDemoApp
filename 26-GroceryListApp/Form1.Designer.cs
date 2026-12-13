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
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            groupBox1 = new GroupBox();
            btnRemove = new Button();
            btnAdd = new Button();
            comboUnits = new ComboBox();
            tbxAmount = new TextBox();
            tbxItem = new TextBox();
            label2 = new Label();
            label1 = new Label();
            lbxShoppingList = new ListBox();
            lblError = new Label();
            menuStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(617, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "File";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(93, 22);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnRemove);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Controls.Add(comboUnits);
            groupBox1.Controls.Add(tbxAmount);
            groupBox1.Controls.Add(tbxItem);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(29, 46);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(452, 97);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Item Description";
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(354, 60);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(90, 27);
            btnRemove.TabIndex = 6;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(354, 29);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(90, 27);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // comboUnits
            // 
            comboUnits.DropDownStyle = ComboBoxStyle.DropDownList;
            comboUnits.FormattingEnabled = true;
            comboUnits.Location = new Point(219, 64);
            comboUnits.Name = "comboUnits";
            comboUnits.Size = new Size(121, 23);
            comboUnits.TabIndex = 4;
            // 
            // tbxAmount
            // 
            tbxAmount.Location = new Point(93, 64);
            tbxAmount.Name = "tbxAmount";
            tbxAmount.Size = new Size(112, 23);
            tbxAmount.TabIndex = 3;
            // 
            // tbxItem
            // 
            tbxItem.Location = new Point(93, 32);
            tbxItem.Name = "tbxItem";
            tbxItem.Size = new Size(247, 23);
            tbxItem.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 66);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 1;
            label2.Text = "Amount";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 35);
            label1.Name = "label1";
            label1.Size = new Size(67, 15);
            label1.TabIndex = 0;
            label1.Text = "Description";
            // 
            // lbxShoppingList
            // 
            lbxShoppingList.Font = new Font("Courier New", 10F);
            lbxShoppingList.FormattingEnabled = true;
            lbxShoppingList.ItemHeight = 16;
            lbxShoppingList.Location = new Point(29, 149);
            lbxShoppingList.Name = "lbxShoppingList";
            lbxShoppingList.Size = new Size(541, 148);
            lbxShoppingList.TabIndex = 2;
            lbxShoppingList.SelectedIndexChanged += lbxShoppingList_SelectedIndexChanged;
            // 
            // lblError
            // 
            lblError.BackColor = Color.FromArgb(255, 128, 128);
            lblError.Dock = DockStyle.Bottom;
            lblError.ForeColor = Color.White;
            lblError.Location = new Point(0, 337);
            lblError.Name = "lblError";
            lblError.Size = new Size(617, 23);
            lblError.TabIndex = 3;
            lblError.Text = "label3";
            lblError.TextAlign = ContentAlignment.MiddleCenter;
            lblError.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(617, 360);
            Controls.Add(lblError);
            Controls.Add(lbxShoppingList);
            Controls.Add(groupBox1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Shopping List";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private GroupBox groupBox1;
        private Button btnRemove;
        private Button btnAdd;
        private ComboBox comboUnits;
        private TextBox tbxAmount;
        private TextBox tbxItem;
        private Label label2;
        private Label label1;
        private ListBox lbxShoppingList;
        private Label lblError;
    }
}
