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
            btnShow = new Button();
            lblUserSelection = new Label();
            SuspendLayout();
            // 
            // btnShow
            // 
            btnShow.Location = new Point(297, 159);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(164, 56);
            btnShow.TabIndex = 0;
            btnShow.Text = "Show MessageBox";
            btnShow.UseVisualStyleBackColor = true;
            btnShow.Click += btnShow_Click;
            // 
            // lblUserSelection
            // 
            lblUserSelection.AutoSize = true;
            lblUserSelection.Location = new Point(338, 265);
            lblUserSelection.Name = "lblUserSelection";
            lblUserSelection.Size = new Size(38, 15);
            lblUserSelection.TabIndex = 1;
            lblUserSelection.Text = "label1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(765, 404);
            Controls.Add(lblUserSelection);
            Controls.Add(btnShow);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Information";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnShow;
        private Label lblUserSelection;
    }
}
