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
            cbCheese = new CheckBox();
            cbMushrooms = new CheckBox();
            cbPepperoni = new CheckBox();
            lblPizzaSelection = new Label();
            btnOrder = new Button();
            SuspendLayout();
            // 
            // radioVisa
            // 
            radioVisa.AutoSize = true;
            radioVisa.Location = new Point(103, 54);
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
            radioCash.Location = new Point(103, 94);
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
            radioPayPal.Location = new Point(103, 135);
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
            lblSelection.Location = new Point(211, 95);
            lblSelection.Name = "lblSelection";
            lblSelection.Size = new Size(38, 15);
            lblSelection.TabIndex = 3;
            lblSelection.Text = "label1";
            // 
            // cbCheese
            // 
            cbCheese.AutoSize = true;
            cbCheese.Location = new Point(460, 75);
            cbCheese.Name = "cbCheese";
            cbCheese.Size = new Size(65, 19);
            cbCheese.TabIndex = 4;
            cbCheese.Text = "Cheese";
            cbCheese.UseVisualStyleBackColor = true;
            cbCheese.CheckedChanged += PizzaSelection_CheckedChanged;
            // 
            // cbMushrooms
            // 
            cbMushrooms.AutoSize = true;
            cbMushrooms.Location = new Point(460, 100);
            cbMushrooms.Name = "cbMushrooms";
            cbMushrooms.Size = new Size(91, 19);
            cbMushrooms.TabIndex = 5;
            cbMushrooms.Text = "Mushrooms";
            cbMushrooms.UseVisualStyleBackColor = true;
            cbMushrooms.CheckedChanged += PizzaSelection_CheckedChanged;
            // 
            // cbPepperoni
            // 
            cbPepperoni.AutoSize = true;
            cbPepperoni.Location = new Point(460, 125);
            cbPepperoni.Name = "cbPepperoni";
            cbPepperoni.Size = new Size(81, 19);
            cbPepperoni.TabIndex = 6;
            cbPepperoni.Text = "Pepperoni";
            cbPepperoni.UseVisualStyleBackColor = true;
            cbPepperoni.CheckedChanged += PizzaSelection_CheckedChanged;
            // 
            // lblPizzaSelection
            // 
            lblPizzaSelection.AutoSize = true;
            lblPizzaSelection.Location = new Point(447, 159);
            lblPizzaSelection.Name = "lblPizzaSelection";
            lblPizzaSelection.Size = new Size(38, 15);
            lblPizzaSelection.TabIndex = 7;
            lblPizzaSelection.Text = "label1";
            // 
            // btnOrder
            // 
            btnOrder.Location = new Point(446, 185);
            btnOrder.Name = "btnOrder";
            btnOrder.Size = new Size(145, 49);
            btnOrder.TabIndex = 8;
            btnOrder.Text = "Place Order";
            btnOrder.UseVisualStyleBackColor = true;
            btnOrder.Click += btnOrder_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(btnOrder);
            Controls.Add(lblPizzaSelection);
            Controls.Add(cbPepperoni);
            Controls.Add(cbMushrooms);
            Controls.Add(cbCheese);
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
        private CheckBox cbCheese;
        private CheckBox cbMushrooms;
        private CheckBox cbPepperoni;
        private Label lblPizzaSelection;
        private Button btnOrder;
    }
}
