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
            radioVisa = new RadioButton();
            radioCash = new RadioButton();
            radioPayPal = new RadioButton();
            lblSelection = new Label();
            SuspendLayout();
            // 
            // radioVisa
            // 
            radioVisa.AutoSize = true;
            radioVisa.Location = new Point(200, 120);
            radioVisa.Name = "radioVisa";
            radioVisa.Size = new Size(46, 19);
            radioVisa.TabIndex = 0;
            radioVisa.TabStop = true;
            radioVisa.Text = "Visa";
            radioVisa.UseVisualStyleBackColor = true;
            radioVisa.CheckedChanged += RadioButtonSelection_CheckedChanged;
            // 
            // radioCash
            // 
            radioCash.AutoSize = true;
            radioCash.Location = new Point(200, 160);
            radioCash.Name = "radioCash";
            radioCash.Size = new Size(51, 19);
            radioCash.TabIndex = 1;
            radioCash.TabStop = true;
            radioCash.Text = "Cash";
            radioCash.UseVisualStyleBackColor = true;
            radioCash.CheckedChanged += RadioButtonSelection_CheckedChanged;
            // 
            // radioPayPal
            // 
            radioPayPal.AutoSize = true;
            radioPayPal.Location = new Point(200, 201);
            radioPayPal.Name = "radioPayPal";
            radioPayPal.Size = new Size(60, 19);
            radioPayPal.TabIndex = 2;
            radioPayPal.TabStop = true;
            radioPayPal.Text = "PayPal";
            radioPayPal.UseVisualStyleBackColor = true;
            radioPayPal.CheckedChanged += RadioButtonSelection_CheckedChanged;
            // 
            // lblSelection
            // 
            lblSelection.AutoSize = true;
            lblSelection.Location = new Point(440, 182);
            lblSelection.Name = "lblSelection";
            lblSelection.Size = new Size(38, 15);
            lblSelection.TabIndex = 3;
            lblSelection.Text = "label1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(lblSelection);
            Controls.Add(radioPayPal);
            Controls.Add(radioCash);
            Controls.Add(radioVisa);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Simple Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton radioVisa;
        private RadioButton radioCash;
        private RadioButton radioPayPal;
        private Label lblSelection;
    }
}
