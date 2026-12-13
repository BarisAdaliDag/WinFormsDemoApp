namespace WinFormsDemo
{
    partial class frmMain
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
            btnShowAboutUs = new Button();
            SuspendLayout();
            // 
            // btnShowAboutUs
            // 
            btnShowAboutUs.Location = new Point(248, 39);
            btnShowAboutUs.Name = "btnShowAboutUs";
            btnShowAboutUs.Size = new Size(164, 61);
            btnShowAboutUs.TabIndex = 0;
            btnShowAboutUs.Text = "About Us";
            btnShowAboutUs.UseVisualStyleBackColor = true;
            btnShowAboutUs.Click += btnShowAboutUs_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(643, 370);
            Controls.Add(btnShowAboutUs);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Shopping List";
            ResumeLayout(false);
        }

        #endregion

        private Button btnShowAboutUs;
    }
}
